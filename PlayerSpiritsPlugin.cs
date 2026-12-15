#nullable enable
using System;
using AmongUs.GameOptions;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Hazel;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using UnityEngine;

namespace PlayerSpirits;

[BepInPlugin("com.playerspirits.mod", "PlayerSpirits", "0.3.0")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[ReactorModFlags(ModFlags.None)]
public class PlayerSpiritsPlugin : BasePlugin
{
    public const string Id = "com.playerspirits.mod";
    public Harmony Harmony { get; } = new(Id);

    public override void Load()
    {
        Harmony.PatchAll();
        Logger<PlayerSpiritsPlugin>.Info("PlayerSpirits v0.3.0 (Host-Only Edition) Loaded!");
    }
}

public static class SpiritState
{
    public static readonly Dictionary<byte, bool> LastBoostedState = new();
    public static readonly Dictionary<byte, string> OriginalNames = new();
    public static readonly HashSet<byte> Doppelgangers = new(); public static readonly Dictionary<byte, List<string>> ExtraSpirits = new(); public static readonly System.Random Rng = new(); public static void EnsureSpirits(PlayerControl x) { if (x == null || x.Data == null || ExtraSpirits.ContainsKey(x.PlayerId)) return; OriginalNames[x.PlayerId] = x.Data.PlayerName; bool imp = x.Data.Role != null && x.Data.Role.IsImpostor; var pool = imp ? new[]{ "Night Witch Doctrine (+0.2x Lights Speed)", "Blitzkrieg Spearhead (-2s Kill CD)", "Deep Cover (+0.1x Alone Speed)" } : new[]{ "Paranoid Counter-Intel (+0.1x Alone Speed)", "Stakhanovite Drive (+0.15x Task Speed)", "Vigilant Border Guard (+0.15x Sabotage Speed)" }; ExtraSpirits[x.PlayerId] = pool.OrderBy(_ => Rng.Next()).Take(Rng.Next(1, 3)).ToList(); } public static readonly Dictionary<byte, float> LastSyncTime = new();

    public static void Reset()
    {
        LastBoostedState.Clear();
        OriginalNames.Clear();
        Doppelgangers.Clear();
    }

    public static PlainShipRoom? GetCurrentRoom(PlayerControl player)
    {
        if (ShipStatus.Instance == null || player == null) return null;
        var pos = player.GetTruePosition();
        foreach (var room in ShipStatus.Instance.AllRooms)
        {
            if (room != null && room.roomArea != null && room.roomArea.OverlapPoint(pos))
                return room;
        }
        return null;
    }

    public static void SyncTargetedOptions(PlayerControl target, float speedMod, float killCd)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost || target == null)
            return;

        if (target.AmOwner)
        {
            target.MyPhysics.Speed = speedMod;
            return;
        }

        var client = AmongUsClient.Instance.GetClient(target.OwnerId);
        if (client == null || GameOptionsManager.Instance.currentNormalGameOptions == null) return;

        var baseOpts = GameOptionsManager.Instance.currentNormalGameOptions;
        float oldSpeed = baseOpts.PlayerSpeedMod;
        float oldKillCd = baseOpts.KillCooldown;

        baseOpts.PlayerSpeedMod = speedMod;
        baseOpts.KillCooldown = killCd;

        byte[] bytes = GameOptionsManager.Instance.gameOptionsFactory.ToBytes(baseOpts.Cast<IGameOptions>(), false);

        baseOpts.PlayerSpeedMod = oldSpeed;
        baseOpts.KillCooldown = oldKillCd;

        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId,
            (byte)RpcCalls.SyncSettings,
            SendOption.Reliable,
            client.Id);
        writer.WriteBytesAndSize(bytes);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }

    public static void SendPrivateChat(PlayerControl recipient, string senderTitle, string message)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost || recipient == null)
            return;

        if (recipient.AmOwner)
        {
            HudManager.Instance.Chat.AddChat(recipient, $"[{senderTitle}] {message}");
            return;
        }

        var client = AmongUsClient.Instance.GetClient(recipient.OwnerId);
        if (client == null) return;

        string savedName = recipient.Data.PlayerName;
        recipient.RpcSetName(senderTitle);

        MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(
            PlayerControl.LocalPlayer.NetId,
            (byte)RpcCalls.SendChat,
            SendOption.Reliable,
            client.Id);
        writer.Write($"[{senderTitle}] {message}");
        AmongUsClient.Instance.FinishRpcImmediately(writer);

        
    }
}

[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.OnDestroy))]
public static class DoppelgangerSpiritPatch
{
    public static void Postfix()
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost)
            return;

        SpiritState.Reset();

        var allPlayers = PlayerControl.AllPlayerControls.ToArray()
            .Where(p => p != null && p.Data != null && !p.Data.Disconnected)
            .ToList();

        foreach (var x in allPlayers) {
            SpiritState.OriginalNames[x.PlayerId] = x.Data.PlayerName; bool imp = x.Data.Role != null && x.Data.Role.IsImpostor; var pool = imp ? new[]{ "Night Witch Doctrine (+0.2x Lights Speed)", "Blitzkrieg Spearhead (-2s Kill CD)", "Deep Cover (+0.1x Alone Speed)" } : new[]{ "Paranoid Counter-Intel (+0.1x Alone Speed)", "Stakhanovite Drive (+0.15x Task Speed)", "Vigilant Border Guard (+0.15x Sabotage Speed)" }; SpiritState.ExtraSpirits[x.PlayerId] = pool.OrderBy(_ => SpiritState.Rng.Next()).Take(SpiritState.Rng.Next(1, 3)).ToList();
        }
        var duplicateGroups = allPlayers
            .GroupBy(p => p.Data.PlayerName.Trim().ToLowerInvariant())
            .Where(g => g.Count() >= 2);

        foreach (var group in duplicateGroups)
        {
            var twins = group.ToList();
            int sharedColor = twins[0].Data.DefaultOutfit.ColorId;

            foreach (var twin in twins)
            {
                SpiritState.Doppelgangers.Add(twin.PlayerId);
                twin.RpcSetColor((byte)sharedColor);
                twin.RpcSetName("???");
            }
        }
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.FixedUpdate))]
public static class HostProximitySpiritsPatch
{
    public static void Postfix(PlayerControl __instance)
    {
        if (__instance == null || !__instance.AmOwner)
            return;

        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost)
            return;

        if (ShipStatus.Instance == null || MeetingHud.Instance != null || GameOptionsManager.Instance.currentNormalGameOptions == null)
            return;

        float baseSpeed = GameOptionsManager.Instance.currentNormalGameOptions.PlayerSpeedMod;
        float baseKillCd = GameOptionsManager.Instance.currentNormalGameOptions.KillCooldown;

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data == null || player.Data.IsDead || player.Data.Disconnected)
                continue;

            var myRoom = SpiritState.GetCurrentRoom(player);
            bool isImpostor = player.Data.Role != null && player.Data.Role.IsImpostor;
            bool enemyInSameRoom = false;

            if (myRoom != null)
            {
                foreach (var other in PlayerControl.AllPlayerControls)
                {
                    if (other == null || other == player || other.Data == null || other.Data.IsDead || other.Data.Disconnected)
                        continue;

                    bool otherIsImpostor = other.Data.Role != null && other.Data.Role.IsImpostor;
                    if (isImpostor != otherIsImpostor && SpiritState.GetCurrentRoom(other) == myRoom)
                    {
                        enemyInSameRoom = true;
                        break;
                    }
                }
            }

            if (!isImpostor)
            {
                bool prev = SpiritState.LastBoostedState.TryGetValue(player.PlayerId, out bool b) && b;
                if (enemyInSameRoom != prev && (!SpiritState.LastSyncTime.TryGetValue(player.PlayerId, out float lastT) || Time.time - lastT >= 1.5f)) { SpiritState.LastSyncTime[player.PlayerId] = Time.time;
                {
                    SpiritState.LastBoostedState[player.PlayerId] = enemyInSameRoom;
                    SpiritState.SyncTargetedOptions(player, enemyInSameRoom ? baseSpeed + 0.1f : baseSpeed, baseKillCd); }
                }
            }
            else
            {
                if (player.AmOwner && enemyInSameRoom && player.killTimer > 0f)
                {
                    player.SetKillTimer(Mathf.Max(0f, player.killTimer - Time.fixedDeltaTime));
                }

                bool prev = SpiritState.LastBoostedState.TryGetValue(player.PlayerId, out bool b) && b;
                if (enemyInSameRoom != prev && (!SpiritState.LastSyncTime.TryGetValue(player.PlayerId, out float lastT) || Time.time - lastT >= 1.5f)) { SpiritState.LastSyncTime[player.PlayerId] = Time.time;
                {
                    SpiritState.LastBoostedState[player.PlayerId] = enemyInSameRoom;
                    SpiritState.SyncTargetedOptions(player, baseSpeed, enemyInSameRoom ? Mathf.Max(5f, baseKillCd - 1f) : baseKillCd); }
                }
            }
        }
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
public static class GuardianShieldAlertPatch
{
    public static void Prefix(PlayerControl __instance, PlayerControl target)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost || target == null)
            return;

        if (target.protectedByGuardianId > -1)
        {
            foreach (var p in PlayerControl.AllPlayerControls)
            {
                if (p != null && p.Data != null && p.Data.IsDead &&
                    p.Data.Role != null && p.Data.Role.Role == RoleTypes.GuardianAngel)
                {
                    string oldName = p.Data.PlayerName;
                    p.RpcSetName("[SHIELD BROKEN!]");
                    Coroutines.Start(ResetNameAfterDelay(p, oldName, 3f));
                }
            }
        }
    }

    private static System.Collections.IEnumerator ResetNameAfterDelay(PlayerControl player, string oldName, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (player != null && player.Data != null && !player.Data.Disconnected)
            player.RpcSetName(oldName);
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSendChat))]
public static class SpiritChatInspectPatch
{
    public static bool Prefix(PlayerControl __instance, string chatText)
    {
        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost)
            return true;

        if (string.IsNullOrWhiteSpace(chatText) || !chatText.Trim().StartsWith("/spirit", StringComparison.OrdinalIgnoreCase))
            return true;

        HandleSpiritQuery(__instance, chatText.Trim());
        return false;
    }

    public static void HandleSpiritQuery(PlayerControl requester, string command)
    {
        string arg = command.Length > 8 ? command.Substring(8).Trim() : "";
        PlayerControl? target = requester;

        if (!string.IsNullOrEmpty(arg))
        {
            target = PlayerControl.AllPlayerControls.ToArray().FirstOrDefault(p =>
                p != null && p.Data != null &&
                (p.Data.PlayerName.Equals(arg, StringComparison.OrdinalIgnoreCase) ||
(SpiritState.OriginalNames.TryGetValue(p.PlayerId, out var orig) && orig.Equals(arg, StringComparison.OrdinalIgnoreCase))));
}
if (target == null || target.Data == null)
{
SpiritState.SendPrivateChat(requester, "Player Spirits", $"Player '{arg}' not found.");
return;
}
SpiritState.EnsureSpirits(target); bool requesterIsImp = requester.Data.Role != null && requester.Data.Role.IsImpostor;
bool targetIsImp = target.Data.Role != null && target.Data.Role.IsImpostor;
if (targetIsImp && !requesterIsImp)
{
SpiritState.SendPrivateChat(requester, "Player Spirits", "This player has no active spirits.");
return;
}
string report = !targetIsImp
? "Mobilization on the Border (+0.1x Speed near Impostor)"
: "Aggressive Battleplan (-1s Kill CD near Crewmate)";
if (SpiritState.ExtraSpirits.TryGetValue(target.PlayerId, out var ex)) foreach (var s in ex) report += " / " + s; if (SpiritState.Doppelgangers.Contains(target.PlayerId))
report += " | Doppelganger Network (Shared Color + ??? Alias)";
SpiritState.SendPrivateChat(requester, $"Spirits: {target.Data.PlayerName}", report);
    }
}




 Player Spirits (PS) v1.0.0 вЂ” Global Superpower Update

**Player Spirits (PS)** is an ultra-lightweight (**~38 KB**), **100% Host-Only** BepInEx mod for Among Us inspired by *Hearts of Iron IV*. Every player receives a **Political Ideology**, **National Spirits**, a **Meeting-Based Focus Tree (`/focus`)**, and a **Live Research Slot (`/research`)**вЂ”while vanilla players on **PC, Mobile, and Console** join your lobby with **zero downloads**.

---

## Major Features in v1.0.0
* **100% Host-Only & Standalone:** Only the host installs `PlayerSpirits.dll`. No Reactor dependency, no client downloads, and zero join disconnects.
* **4 HOI4 Ideologies:** Every player starts with a political alignment that grants passive buffs throughout the match.
* **Meeting-Based Focus Trees (`/focus`):** Earn **+1 Focus Point** at every meeting to upgrade **Industry**, **Politics**, or **Special Operations**.
* **Live Research Labs (`/research`):** Start 40-second tech breakthroughs for massive **300-second** combat, speed, and voting buffs (persisting across meetings).
* **22+ Dynamic National Spirits:** Every player rolls 1вЂ“2 secret doctrines each match (or 3 in `/preset chaos`).
* **14 Impostors vs. 1 Crewmate (`/14imps`):** Exclusive Hide & Seek survival mode pitting up to 14 nerfed Impostors against 1 buffed lone survivor.
* **3-Strike Anti-"Start" Protection:** Warns impatient players (`1/3`, `2/3`) who spam `"start"` before the lobby is full, and kicks on `3/3`.

---

## 1. Ideologies

| Ideology | Passive Bonus |
| :--- | :--- |
| **Democratic** | `+1` hidden vote weight during meetings when 5 or more players are alive. |
| **Communist** | `+0.08x` Speed per nearby living Crewmate (stacks up to `+0.25x`). |
| **Fascist** | `+0.15x` Speed during active Sabotages (Crew) or `-1.5s` Kill Cooldown (Impostors). |
| **Non-Aligned** | Balanced baseline alignment with full Focus & Research access. |

---

## 2. Focus Trees & Research (All Players)

### Focus Tree Commands (`/focus`)
Players start with **1 Focus Point** (`2` in `/preset chaos`) and earn **+1 Focus Point** at the start of every meeting:
* `/focus` вЂ” View your Ideology, current Focus Points, and upgrade levels.
* `/focus 1` вЂ” **Industrial Expansion (Max 3):** `+0.15x` Permanent Movement Speed per level.
* `/focus 2` вЂ” **Political Commissariat (Max 2):** `+1` Permanent Vote Weight per level.
* `/focus 3` вЂ” **Special Operations (Max 2):** `-2.0s` Permanent Kill Cooldown per level (Impostors).

### Research Lab Commands (`/research`)
Each player has **1 Research Slot** taking **40 seconds** to complete for a **300-second** buff (continues counting down during meetings):
* **Impostor `/research 1` вЂ” Asymmetric Strike:** Halves your current Kill Cooldown (`0.5x`) for **300s**.
* **Impostor `/research 2` вЂ” Signal Jamming Grid:** `+0.30x` Speed during Sabotages for **300s**.
* **Crewmate `/research 1` вЂ” Radar & Acoustic Array:** `+0.25x` Speed for **300s**.
* **Crewmate `/research 2` вЂ” Emergency Counter-Intel:** `+1` Vote Weight for **300s**.

---

## 3. National Spirits Roster (Classic Mode)

### Base Doctrines
* **Mobilization on the Border (Crewmates):** `+0.10x` Speed when in the same room as an Impostor.
* **Aggressive Battleplan (Impostors):** `-1.0s` Kill Cooldown + `-0.5s` extra per Crewmate in the room.

### Crewmate Spirits
* **Paranoid Counter-Intel:** `+0.10x` Speed while alone in a room.
* **Stakhanovite Drive:** `+0.15x` Speed once you finish 50% of your tasks.
* **Vigilant Border Guard:** `+0.15x` Speed during active Sabotages.
* **Secured Player:** 1 lucky player in a 5+ player room becomes silently unkillable.
* **Desperate Defense:** `+0.25x` Speed when 4 or fewer players remain alive.
* **Logistics & Supply Hub:** Completing a task grants nearby Crewmates `+0.25x` Speed for 6s.
* **War Economy:** Starts at `-0.35x` Speed and scales up to `+0.30x` Speed as total lobby tasks complete.
* **Five-Year Plan Completionist:** Grants `+0.15x` Speed to **all** living Crewmates who finish 100% of their tasks.
* **NKVD / Secret Police:** Sends a private `[NKVD INTEL]` chat alert when an Impostor vents nearby.
* **Martyrdom Cult:** Getting voted out while innocent permanently grants surviving Crewmates `+0.15x` Speed.

### Impostor Spirits
* **Night Witch Doctrine:** `+0.20x` Speed while Lights are sabotaged.
* **Blitzkrieg Spearhead:** `-2.0s` permanent Kill Cooldown reduction.
* **Deep Cover:** `+0.10x` Speed while alone in a room.
* **Roles Doctrine:** `-25%` Special Impostor Role ability cooldown.
* **Scorched Earth Doctrine:** Kills slow nearby players by `-35%` for 5s.
* **Heavy Tank Breakthrough:** `+0.45x` Speed for 2.5s after kills and `+0.20x` Speed during Lights/Comms.
* **Blitzkrieg Doctrine:** `+0.40x` Speed for 8s after a kill, followed by `-0.25x` Speed (*Out of Fuel*) for 10s.
* **False Flag Operation:** Sabotaging steals a random living Crewmate's color, hat, and skin for 12s.
* **State Censorship:** Drowns out chat broadcasts during the first 15s of any meeting.

### Shared Spirits
* **Vent Counter-Intel:** Reveals any enemy hiding inside the same vent network.
* **Schizophrenia / Paranoia:** Periodically hallucinates a nearby player's name as `IMPOSTOR?!` for 2s on your screen only.
* **Martial Law:** Grants `+1` hidden vote weight on dead body reports, or applies `-0.20x` Speed next round if you skip.
* **Doppelganger Network:** Players sharing identical names automatically share the same color and `???` alias.

---

## 4. Hide & Seek Mode (`/14imps`)
Active by default when hosting **Hide & Seek** (toggle anytime with `/14imps`):
* **1 Lone Crewmate:** Randomly chosen survivor gains `+0.25x` Speed and full vision.
* **Up to 14 Impostors:** Every other player spawns as an Impostor with `-25%` Speed and `50%` Lower Vision.

---

## Chat Commands

| Command | Who Can Use | Description |
| :--- | :--- | :--- |
| `/spirit` | Host | View your active National Spirits in private chat. |
| `/spirit <name>` | Host | Inspect another player's active spirits. |
| `/focus` / `/focus 1-3` | Everyone | View and spend Focus Points on permanent upgrades. |
| `/research` / `/research 1-2` | Everyone | Start a 40s research project for a 300s buff. |
| `/preset <mode>` | Host | Switch between `standard`, `chaos`, and `hardcore` presets. |
| `/14imps` | Host | Toggle **14 Impostors vs. 1 Crewmate** in Hide & Seek. |
| `/reroll` | Host | Reroll your own National Spirits. |

---

## Installation (Host Only)
1. Install **BepInEx 6 (Unity IL2CPP)** into your Among Us game folder.
2. Download **`PlayerSpirits.dll`** (~38 KB) from the [Releases](https://github.com) page.
3. Drop `PlayerSpirits.dll` into `Among Us\BepInEx\plugins\` (no Reactor required).
4. Launch Among Us and host an Online lobbyвЂ”vanilla players need zero downloads!

[README.md](https://github.com/user-attachments/files/36611457/README.md)
Player Spirits (PS) v2.0.0 � Diplomacy, Treaties & Espionage

Player Spirits (PS) is an ultra-lightweight (~48 KB), 100% Host-Only BepInEx mod for Among Us inspired by Hearts of Iron IV. Every player receives a Political Ideology, National Spirits, a Meeting-Based Focus Tree (/focus), a Live Research Slot (/research), and full Diplomacy & Espionage (/pact, /lendlease, /spy, /covert, /fortegreen)�while vanilla players on PC, Mobile, and Console join your lobby with zero downloads.

Major Features in v2.0.0

� 100% Host-Only & Standalone: Only the host installs PlayerSpirits.dll. No Reactor dependency, no client downloads, and zero join disconnects.
� Diplomacy & Treaties (/pact, /lendlease): Sign secret Non-Aggression Pacts that block the first betrayal kill, or transfer +0.25x Speed Lend-Lease aid once your tasks are done.
� Espionage & Fortegreen Camouflage (/spy, /covert, /fortegreen): Uncover player dossiers, go off-grid in glitched Fortegreen (ColorId = 18) for 30s, or toggle Fortegreen in the lobby for yourself or any player who requests it.
� 4 HOI4 Ideologies (Including Armed Neutrality): Every player starts with a political alignment granting passive buffs throughout the match.
� Meeting-Based Focus Trees (/focus): Earn +1 Focus Point at every meeting to upgrade Industry, Politics, or Special Operations.
� Live Research Labs (/research): Start 40-second tech breakthroughs for 300-second combat, speed, and voting buffs (with expiry alerts when the lab frees up).
� 22+ Dynamic National Spirits: Every player rolls 1�2 secret doctrines each match (or 3 in /preset chaos).
� 14 Impostors vs. 1 Crewmate (/14imps): Exclusive Hide & Seek survival mode pitting up to 14 nerfed Impostors against 1 buffed lone survivor.
� 3-Strike Anti-"Start" Protection: Warns impatient players (1/3, 2/3) who spam "start" before the lobby is full, and kicks on 3/3.

1. Diplomacy, Treaties & Espionage (v2.0.0)


Command	Who Can Use	Effect
/pact <name>
	All Living Players	Offer a secret Non-Aggression Pact (target types /pact <yourname> to accept). Blocks the first kill attempt between pact partners and broadcasts a betrayal alert.
/lendlease <name>
	Crewmates (100% Tasks)	Once you finish 100% of your tasks, transfer a permanent +0.25x Speed supply boost to another living Crewmate (once per match).
/spy <name>
	All Living Players	Once per match, uncover a player's Ideology, unspent Focus Points, and Research Lab status.
/covert
	All Living Players	Once per match, disguise yourself in glitched Fortegreen (ColorId = 18) for 30 seconds.
/fortegreen
	Everyone (Lobby) / Host	Toggle Among Us's classic glitched Fortegreen color (ColorId = 18) in the lobby (or anytime as Host).
/fortegreen <name>
	Host	Grant or remove glitched Fortegreen for any player in the lobby who wishes for it.

1. Diplomacy, Treaties & Espionage (v2.0.0)Export to Sheets

2. Ideologies


Ideology	Passive Bonus
Democratic
	+1 hidden vote weight during meetings when 5 or more players are alive.
Communist
	+0.08x Speed per nearby living Crewmate (stacks up to +0.25x).
Fascist
	+0.15x Speed during active Sabotages (Crew) or -1.5s Kill Cooldown (Impostors).
Non-Aligned
	Armed Neutrality: +0.12x Speed whenever no other living player is nearby, plus immunity to Martial Law skip penalties.

2. IdeologiesExport to Sheets

3. Focus Trees & Research (All Players)


Focus Tree Commands (/focus)

Players start with 1 Focus Point (2 in /preset chaos) and earn +1 Focus Point every time a meeting starts:
� /focus � View your Ideology, current Focus Points, and upgrade levels.
� /focus 1 � Industrial Expansion (Max 3): +0.15x Permanent Movement Speed per level.
� /focus 2 � Political Commissariat (Max 2): +1 Permanent Vote Weight per level.
� /focus 3 � Special Operations (Max 2): -2.0s Permanent Kill Cooldown per level (Impostors).

Research Lab Commands (/research)

Each player has 1 Research Slot taking 40 seconds to complete for a 300-second buff (continues counting down during meetings, and notifies you when it expires):
� Impostor /research 1 � Asymmetric Strike: Halves your current Kill Cooldown (0.5x) for 300s.
� Impostor /research 2 � Signal Jamming Grid: +0.30x Speed during Sabotages for 300s.
� Crewmate /research 1 � Radar & Acoustic Array: +0.25x Speed for 300s.
� Crewmate /research 2 � Emergency Counter-Intel: +1 Vote Weight for 300s.

4. National Spirits Roster (Classic Mode)


Base Doctrines

� Mobilization on the Border (Crewmates): +0.10x Speed when in the same room as an Impostor.
� Aggressive Battleplan (Impostors): -1.0s Kill Cooldown + -0.5s extra per Crewmate in the room.

Crewmate Spirits

� Paranoid Counter-Intel: +0.10x Speed while alone in a room.
� Stakhanovite Drive: +0.15x Speed once you finish 50% of your tasks.
� Vigilant Border Guard: +0.15x Speed during active Sabotages.
� Secured Player: 1 lucky player in a 5+ player room becomes silently unkillable.
� Desperate Defense: +0.25x Speed when 4 or fewer players remain alive.
� Logistics & Supply Hub: Completing a task grants nearby Crewmates +0.25x Speed for 6s.
� War Economy: Starts at -0.35x Speed and scales up to +0.30x Speed as total lobby tasks complete.
� Five-Year Plan Completionist: Grants +0.15x Speed to all living Crewmates who finish 100% of their tasks.
� NKVD / Secret Police: Sends a private [NKVD INTEL] chat alert when an Impostor vents nearby.
� Martyrdom Cult: Getting voted out while innocent permanently grants surviving Crewmates +0.15x Speed.

Impostor Spirits

� Night Witch Doctrine: +0.20x Speed while Lights are sabotaged.
� Blitzkrieg Spearhead: -2.0s permanent Kill Cooldown reduction.
� Deep Cover: +0.10x Speed while alone in a room.
� Roles Doctrine: -25% Special Impostor Role ability cooldown.
� Scorched Earth Doctrine: Kills slow nearby players by -35% for 5s.
� Heavy Tank Breakthrough: +0.45x Speed for 2.5s after kills and +0.20x Speed during Lights/Comms.
� Blitzkrieg Doctrine: +0.40x Speed for 8s after a kill, followed by -0.25x Speed (Out of Fuel) for 10s.
� False Flag Operation: Sabotaging steals a random living Crewmate's color, hat, and skin for 12s.
� State Censorship: Drowns out chat broadcasts during the first 15s of any meeting.

Shared Spirits

� Vent Counter-Intel: Reveals any enemy hiding inside the same vent network.
� Schizophrenia / Paranoia: Periodically hallucinates a nearby player's name as IMPOSTOR?! for 2s on your screen only.
� Martial Law: Grants +1 hidden vote weight on dead body reports, or applies -0.20x Speed next round if you skip.
� Doppelganger Network: Players sharing identical names automatically share the same color and ??? alias.

5. Hide & Seek Mode (/14imps) & Utility Commands

� /14imps � Toggle 14 Impostors vs. 1 Crewmate in Hide & Seek (1 buffed survivor at +0.25x Speed vs. up to 14 nerfed Impostors at -25% Speed & 50% Lower Vision).
� /spirit & /spirit <name> � Inspect your own (or another player's) Ideology and National Spirits.
� /preset <standard|chaos|hardcore> � Switch lobby rulesets (Host).
� /addtask <task> � Assign a specific task mid-match (e.g., /addtask scan to test Fortegreen on the MedBay scanner).
� /reroll � Reroll your own National Spirits (Host).

Installation (Host Only)

1. Install BepInEx 6 (Unity IL2CPP) into your Among Us game folder.
2. Download PlayerSpirits.dll (~48 KB) from the Releases page.
3. Drop PlayerSpirits.dll into Among Us\BepInEx\plugins\ (no Reactor required).
4. Launch Among Us and host an Online lobby�vanilla players need zero downloads!

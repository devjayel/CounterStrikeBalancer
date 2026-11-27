# Counter-Strike Balancer (Xtreme V6)

A Windows Forms desktop utility written in **VB.NET (.NET 10)** for managing, balancing, and toggling **Counter-Strike Xtreme V6** NST weapons, zombie classes, and human character configurations.

## Features

- **Automatic Installation Detection & Validation**
  - Verifies your Counter-Strike Xtreme V6 directory (`hl.exe`, `cstrike\addons\amxmodx`, launcher executable, and NST mod files).
  - Saves your selected game folder locally (`%LocalAppData%\CounterStrikeBalancer\settings.json`) so you only have to pick it once.
- **Automatic NST Backup & One-Click Restore**
  - Automatically creates a `counter strike balancer - nst backup` folder inside your game directory on first launch.
  - Restore all original `nst_*` configs and models anytime from the **Settings** tab.
- **Mod Weapons (`nst_wpn.ini`)**
  - Searchable list of all weapons with category grouping.
  - Edit weapon name, damage multiplier, recoil, fire speed, clip size, reserve ammo, cost, move speed (gravity), knockback, reload/deploy times, team (`All` / `T` / `CT`), and buyable flag.
  - Preserves all comments and weapon-specific tags when saving.
- **Mod Characters (`nst_zombie_class.ini` & `nst_player.ini`)**
  - Switch between **Zombie Classes** (HP, speed, gravity, knockback, gender, boss flag) and **Human Players** (team, gender, viewmodel hands).
  - Enable or disable individual classes/characters cleanly by commenting/uncommenting entries with `;`.
- **Advance / Classic Mode Tools**
  - One-click checkbox to disable all modded weapons in `nst_wpn.ini`.
  - One-click checkbox to disable custom human skins while keeping classic Counter-Strike characters (`terror`, `leet`, `arctic`, `guerilla`, `militia`, `urban`, `gsg9`, `sas`, `gign`, `spetsnaz`).
- **Run / Restart CS Extreme**
  - Launch `Counter Strike Xtreme.exe` directly from the dashboard header.
  - Automatically switches to **Restart CS Extreme** when the game is running so you can relaunch and apply saved changes.

## Requirements

- Windows 10 / 11 (x64)
- Counter-Strike Xtreme V6 installation
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) *(not required if using the self-contained release executable)*

## Building from Source

```powershell
dotnet build "Counter Strike Balancer\Counter Strike Balancer.vbproj" -c Release
```

To publish a standalone single-file executable:

```powershell
dotnet publish "Counter Strike Balancer\Counter Strike Balancer.vbproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o release
```

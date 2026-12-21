# Agy Drive

Concise voice desktop tasks using **CS** (Windows desktop control) and **AGY Browser**.

![Agy Drive Preview](Preview.png)

## Download

- Download **[AgyDrive.exe](AgyDrive.exe)** directly from this repository.

## Contents

- `AgyDrive.exe` — Windows executable for Agy Drive.
- `Preview.png` — Preview screenshot of the Agy Drive bar.
- `Source/`
  - `AgyDrive.cs` — Main C# WPF application source.
  - `Bar.xaml` — UI layout for the floating bar.
  - `agy_drive_bridge.py` — Optional CS session bridge for pause/busy/mouse-gate events.
  - `session.json` — Default session permissions and model configuration.
- `Glide/`
  - `plugin.json` — Plugin metadata (`Agy Drive` / `glide` v0.1.0).
  - `agents/glide.md` — Glide agent definition.
  - `skills/glide/SKILL.md` — Skill instructions for voice desktop control (supports Bangla, Banglish, and English).
  - `assets/logo.svg` — Plugin logo.

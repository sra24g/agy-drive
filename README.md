# Agy Drive

Concise voice desktop tasks using **CS** (Windows desktop control) and **AGY Browser**.

![Agy Drive Preview](Preview.png)

## Download & Setup

> **Important:** Download the **entire repository** (click **Code → Download ZIP** and extract it), not just `AgyDrive.exe`.  
> `AgyDrive.exe` requires the `Source/` folder (`Source/Bar.xaml` and `Source/session.json`) in the same directory to run.

### Requirements

1. **Windows** (uses Win32 APIs and WPF).
2. **Antigravity CLI (`agy.exe`)** installed at `%LOCALAPPDATA%\agy\bin\agy.exe` and signed in.
3. **`Glide` plugin** installed in Antigravity (located in the `Glide/` folder; launched with `--agent glide`).
4. **CS (`cs_cs`)** and **AGY Browser** MCP plugins installed and configured.
5. *(Optional)* Integrate `Source/agy_drive_bridge.py` with CS to enable live pause/busy/cursor-gate control (without it, the cursor toggle stays in `Connecting` state).

### Quick Start

1. Extract the repository ZIP to a folder on your PC.
2. Install the `Glide/` plugin in Antigravity so the `glide` agent is available.
3. Make sure **CS (`cs_cs`)** and **AGY Browser** are configured and running.
4. Run `AgyDrive.exe` from the extracted root folder (keeping `Source/` next to it).

## Contents

- `AgyDrive.exe` — Windows executable for Agy Drive.
- `Preview.png` — Preview screenshot of the Agy Drive bar.
- `Source/`
  - `AgyDrive.cs` — Main C# WPF application source.
  - `Bar.xaml` — UI layout for the floating bar.
  - `agy_drive_bridge.py` — Optional CS session bridge for pause/busy/mouse-gate events.
  - `session.json` — Default session permissions and model configuration (`Gemini Hydrogen (Low)`).
- `Glide/`
  - `plugin.json` — Plugin metadata (`Agy Drive` / `glide` v0.1.0).
  - `agents/glide.md` — Glide agent definition.
  - `skills/glide/SKILL.md` — Skill instructions for voice desktop control (supports Bangla, Banglish, and English).
  - `assets/logo.svg` — Plugin logo.

## Notes

- `AgyDrive.cs` starts Antigravity CLI with `--dangerously-skip-permissions --sandbox=false --settings Source\session.json`. Review `Source/AgyDrive.cs` and `Source/session.json` before running.
- `Source/session.json` sets `"model": "Gemini Hydrogen (Low)"`. Update it if you want a different model.
- `Glide/agents/glide.md` contains a sample PC-specific app name (`WhatsApp Web`). Adjust it if needed for your system.

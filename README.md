# OptimusOS

OptimusOS is a desktop operating system simulator built with .NET 10, WPF, and C# 14. It combines a simulated kernel, hardware, scheduler, and in-memory file system with a windowed desktop shell that launches fifteen built-in apps. The project is completely vibe coded, and the codebase reflects that goal through fast iteration, visible simulation rules, and self-contained UI behaviors instead of external system dependencies.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Screenshots](#screenshots)
- [Project Structure](#project-structure)
- [Key Design Decisions](#key-design-decisions)

---

## Overview

OptimusOS presents a simulated desktop environment for exploring operating system concepts through a WPF interface. It models CPU, RAM, storage, process scheduling, boot flow, mode switching, and a virtual file system, then exposes those systems through a desktop shell, a dock, movable windows, and application views. The project fits technical reviewers who want to evaluate UI composition, state management, and systems-oriented modeling in a single C# codebase.

---

## Features

- Boot flow
  - Configures RAM size, hard drive size, and CPU core count before boot.
  - Shows boot progress messages driven by the core BootLoader.
- Desktop shell
  - Switches from the boot screen to a desktop view after a successful kernel boot.
  - Displays a top system bar, a centered desktop app grid, a launchpad-style menu, and a bottom dock.
  - Manages movable, resizable, minimizable, maximizable, and closable windows.
- Kernel and hardware simulation
  - Models CPU cores, RAM allocation, hard drive allocation, process creation, and shutdown.
  - Tracks user mode and kernel mode, with privileged actions gated behind kernel mode.
  - Auto-starts the clock application during boot.
- Scheduling and process state
  - Uses process control blocks and a multilevel queue scheduler in the core library.
  - Surfaces running processes, memory usage, and process progress in the UI.
- Virtual file system
  - Stores files in memory in the core library rather than using the host file system.
  - Provides CRUD, copy, move, search, and directory listing operations in the core manager.
- Productivity apps
  - Notepad supports new, open, save, save as, undo, redo, cut, copy, paste, character count, and line count against a virtual document set.
  - Calculator performs interactive arithmetic, percent, sign toggling, decimal input, and error handling for invalid results.
  - File Manager navigates a simulated directory tree and supports folder creation, file creation, deletion, and file metadata display.
- Monitoring and control apps
  - System Monitor shows live CPU and RAM usage plus a process table, and it can end user-launched tasks.
  - Terminal exposes app launch, process listing, process termination, status, file commands, command history, and a large set of slang aliases and easter eggs.
- Entertainment and themed apps
  - Minesweeper is fully playable with difficulty selection, flags, timer, win detection, and loss handling.
  - Browser renders a set of virtual websites with navigation history and simulated loading.
  - Additional launchable views include Calendar, Clock, Music Player, Video Player, Image Viewer, Antivirus, Compression Tool, and Settings.

---

## Architecture

OptimusOS is split into two primary layers.

- OptimusOS.Core contains the simulation model. It defines hardware components, kernel orchestration, process scheduling, virtual files, and application metadata. This layer has no WPF dependencies.
- OptimusOS.UI contains the desktop shell and app windows. It uses MVVM-style view models, commands, observable collections, converters, and XAML views to project the core state into a desktop interface.

Within the UI layer, MainViewModel acts as the composition root for the desktop session. It boots the kernel, tracks operating mode, updates system metrics on a timer, launches applications, and maps running processes to open windows and taskbar items. WindowFrameView hosts application-specific controls, which keeps window chrome separate from app content. App-specific views often use their own local simulated data when they need richer interaction than the shared core model currently exposes.

---

## Technology Stack

| Layer | Technology | Purpose |
|---|---|---|
| Desktop UI | WPF | Renders the boot screen, desktop shell, windows, dock, and application views |
| Application logic | C# 14 | Implements view models, commands, simulations, and interactive app behaviors |
| Runtime | .NET 10 | Provides the target framework for the core library and Windows UI app |
| UI state pattern | MVVM | Separates view state, commands, and XAML presentation |
| Systems simulation | Custom core classes | Models CPU, RAM, hard drive, scheduler, boot flow, and virtual files |
| Styling | XAML resource dictionaries | Centralizes colors, styles, and converters used across the shell |

---

## Screenshots

![Boot configuration and startup progress](Screenshots/OS%20(1).png)

Caption: Boot configuration screen with adjustable hardware values and the OptimusOS startup sequence.

![Desktop shell and application launcher](Screenshots/OS%20(2).png)

Caption: Desktop view with the centered app grid, top status bar, and dock-based launcher.

![Windowed desktop workspace](Screenshots/OS%20(3).png)

Caption: Window management layer showing built-in applications running inside reusable desktop frames.

![System monitoring and process visibility](Screenshots/OS%20(4).png)

Caption: System-oriented workspace highlighting live process and resource information inside the simulated OS.

---

## Project Structure

```text
OptimusOS/
├── OptimusOS.Core/             Core simulation library for hardware, kernel, scheduler, apps, and files
│   ├── Apps/                   Application metadata and factory types
│   ├── FileSystem/             Virtual file and file manager models
│   ├── Hardware/               CPU, RAM, and hard drive simulations
│   └── Kernel/                 Boot loader, scheduler, PCB, and kernel manager
├── OptimusOS.UI/               WPF desktop shell and application views
│   ├── Assets/                 Shared colors, styles, converters, and logos
│   ├── MVVM/
│   │   ├── ViewModels/         Desktop state, commands, windows, taskbar, and process view models
│   │   └── Views/              Boot view, desktop view, window frame, and app user controls
│   └── Properties/             Publish profiles
├── Screenshots/                Project screenshots used in this README
├── LICENSE.txt                 Repository license file
└── OptimusOS.slnx              Solution file for the workspace
```

---

## Key Design Decisions

- The core simulation is separated from the WPF shell so desktop behaviors can evolve without rewriting the kernel, hardware, or scheduler models.
- The desktop is driven by a single session view model that owns boot state, windows, taskbar items, and process projections, which keeps cross-window coordination simple.
- The file system stays in memory, which makes the project deterministic and keeps app interactions isolated from the host machine.
- Window chrome is implemented once in a reusable frame, which lets every app share the same drag, resize, minimize, maximize, and close behavior.
- Several apps use local simulated datasets instead of external services or host integration, which keeps the project self-contained and makes the vibe-coded nature of the system explicit.
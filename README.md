# SHotkey for Visual Studio 2026

SHotkey is a free Visual Studio extension that makes it easy to find commands and discover their keyboard shortcuts. Search by command name, or switch to shortcut mode and press the key combination you are looking for.

This repository contains the Visual Studio 2026-compatible version of SHotkey. The extension targets Visual Studio 18.0 and later (including 64-bit Community, Professional, and Enterprise editions).

![SHotkey search window](Screenshot_1.png)

## Features

- Search the Visual Studio command list by name
- Use regular expressions when searching by command name
- Search by a keyboard shortcut
- Display each command together with its current shortcut
- Open **Tools > Customize Keyboard** directly from the search window
- Open SHotkey as a dialog or from a dockable tool window

## Using SHotkey

### Open the search window

Use the extension command **Tools > Search shortcut**, or assign and use a command shortcut through **Tools > Options > Environment > Keyboard**.

The repository also exposes **View > Other Windows > Searching keyboard shortcuts** as a tool-window command.

### Search by command name

1. Leave **Search by name** selected.
2. Type all or part of a command name.
3. Use a regular expression for more flexible matching, such as `build|debug` or `^View\.`.

### Search by shortcut

1. Select **Search by shortcut**.
2. Press the key or modifier combination you want to find.

The shortcut field captures modifiers such as Ctrl, Alt, and Shift. Toggle back to name search with the checkbox in the toolbar.

### Keyboard tips

- **Escape** closes the search dialog.
- **Up/Down** moves through the result list.
- Typing or changing the search mode resets the focused search field.
- Use the keyboard-settings button in the toolbar to open Visual Studio's **Customize Keyboard** dialog.
- Rebind SHotkey commands in **Tools > Options > Environment > Keyboard** if the default key sequence conflicts with another extension or your keyboard layout.

## Compatibility

This version is updated to work with **Visual Studio 2026** (`18.x` and later). It targets .NET Framework 4.7.2 and is configured for the 64-bit Visual Studio product editions.

## Installation

Install the published extension from the [Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=Mino.SHotkey), then restart Visual Studio if prompted.

To build and run locally:

1. Install Visual Studio 2026 with the Visual Studio extension development workload.
2. Open `SHotkey.sln`.
3. Build the solution.
4. Start the project to launch a Visual Studio experimental instance.

The repository includes the Unity and CommonServiceLocator assemblies needed by the project under `packages/`.

## Credits

SHotkey was originally created by **Miňo Martiniak** (@[Burgyn](https://github.com/Burgyn)) and published under the **MMLib** publisher name. The original project is [Burgyn/SHotkey](https://github.com/Burgyn/SHotkey).

This Visual Studio 2026 update is maintained in [derek3e01/SHotkey-VS2026](https://github.com/derek3e01/SHotkey-VS2026).

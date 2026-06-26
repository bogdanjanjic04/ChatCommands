# Chat Commands

Lets you run any SMAPI console command directly from the in-game chat box.

See the [NexusMods page (Nexus #2092)](http://www.nexusmods.com/stardewvalley/mods/2092) for screenshots and a download of the pre-built mod.

**Requires:** Stardew Valley 1.6+ · SMAPI 4.0.0+

---

## Features

- **Run any SMAPI command from the chat box** — type `/command args` just like in the SMAPI console.
- **Scrollable chat history** — old messages are never deleted; the window just scrolls.
- **Sent-message history** — use Up/Down arrows to cycle through messages you've sent.
- **Dynamic message limit** — larger windows show more messages automatically.
- **Full text cursor support** — Left/Right arrow keys let you edit anywhere in your message.
- **Console mirror** — toggle `/listen` to pipe SMAPI console output into the chat box.
- **Monospace font** for console output — characters render in fixed-width slots so columns line up.

---

## Built-in commands

| Command | Usage | Description |
|---|---|---|
| `/w` | `/w <playerName> <message>` | Whisper to one player. Chat-box only. |
| `/r` | `/r <message>` | Reply to the last whisper you received. Chat-box only. |
| `/listen` | `/listen` | Toggle piping SMAPI console output into the chat box. |

Any other command registered with SMAPI (by any mod) also works — just prefix it with `/`.

---

## How it works

The mod replaces two vanilla components:

1. **`ChatBox`** — swapped for `CommandChatBox`, which intercepts text before it is processed. Input starting with `/` is checked against registered SMAPI commands; if it matches, the command is run and its output is written back into the chat box. Anything that doesn't match a command is passed through normally.

2. **`Console.Out`** — replaced with `NotifyingTextWriter`, which forwards each write to both the original `Console.Out` *and* the chat box (when `/listen` is active).

Additional behaviours layered on top:
- Messages beyond the display limit are kept in memory and scrolled rather than discarded.
- Sent-message history piggybacks on the existing game history system.
- The message limit is recalculated from the current window height on each render pass.
- Text entry is rewritten so the cursor moves freely with Left/Right arrows.
- Console output is drawn in a fixed-width character grid to emulate a monospace font.

---

## Build from source

Requirements: [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) and Stardew Valley installed.

```bash
cd ChatCommands
dotnet build
```

`ModBuildConfig` auto-detects your game path and copies the compiled DLL + `manifest.json` into `Stardew Valley/Mods/ChatCommands/` automatically.

---

## SDV 1.6 port notes

Two breaking changes were fixed to port this mod from 1.5.x to 1.6:

**1. `ICommandHelper.Trigger` removed (SMAPI 4.x)**

`ICommandHelper.Trigger` was removed entirely from the public SMAPI API. The replacement in `CommandValidator.TryInvoke` now reflects into SMAPI's internal `CommandManager`, calls `CommandManager.Get(name)` to retrieve the registered `Command` object, then invokes `command.Callback(name, args)` directly — exactly what `Trigger` did internally.

**2. Stale reflection target in `CommandChatBox` constructor**

The constructor previously reflected a private field named `"e"` on the base `ChatBox` to unsubscribe its `OnEnterPressed` handler. That field name no longer exists in the 1.6 assembly. The unsubscribe was also never necessary: the subscription was on the original `ChatTextBox` object that gets immediately discarded and replaced by `CommandChatTextBox`, so it was already unreachable. The reflection call was removed.

**Project file updates:**

| Setting | 1.5.x | 1.6 |
|---|---|---|
| `TargetFramework` | `net452` | `net6.0` |
| `ModBuildConfig` version | `3.3.0` | `4.*` |
| `MinimumApiVersion` (manifest) | `3.x` | `4.0.0` |

# SimHub Data Logger

A SimHub plugin that logs all available game data to CSV files, one row per completed lap.

## Features

- Logs every `StatusDataBase` scalar property plus all registered plugin properties
- One CSV file per session; new file on genuine session restart
- Handles AMS2's transient `IsSessionRestart` / `CompletedLaps` flicker gracefully
- Optional timed logging mode (every N ms) for short diagnostic sessions
- Settings panel with live lap log inside SimHub

## Credits

### Plugin icon

![Floppy disk icon](Resources/floppy-disk.svg)

The floppy disk icon is derived from
[**3 5 floppy diskette.svg**](https://commons.wikimedia.org/wiki/File:3_5_floppy_diskette.svg)
by **Qurren**, published on Wikimedia Commons under the **Public Domain** (CC0).
It has been converted to monochrome and is stored in [`Resources/floppy-disk.svg`](Resources/floppy-disk.svg).
The WPF plugin icon is rendered from the same geometry at runtime via `FloppyDiskIcon.cs`.

# Vault - Key-Value Store CLI Tool

A simple command-line key-value store built with C# and SQLite. The CLI requires a command as the first argument and then additional arguments based on the command.

## Features

- **add**: store a key/value pair
- **remove**: delete a key
- **update**: update an existing key
- **get**: fetch a value by key
- **list**: list all keys
- Stores data in a per-user SQLite database

## Installation

### As a .NET global tool
```bash
dotnet tool install --global Vault.10.25.25.001
```

### From source
```bash
git clone <your-repo-url>
cd csharp
dotnet build
dotnet run -- <command> <args>
```

## Usage

The first argument is the command:

```bash
vault add <key> <value>
vault remove <key>
vault update <key> <value>
vault get <key>
vault list
```

Examples:

```bash
vault add mykey "my value"
vault get mykey
vault list
vault update mykey "new value"
vault remove mykey
```

If no command is provided, the app prints a message and exits.

## Database location

The SQLite database is created at:
- **Windows**: `C:\Users\{username}\.kvstore\store.db`
- **macOS**: `/Users/{username}/.kvstore/store.db`
- **Linux**: `/home/{username}/.kvstore/store.db`

## Requirements

- .NET 9.0 or later

## License

MIT License
# Meeting Alert Monitor

A desktop application that monitors your microphone activity and alerts a remote meeting status indicator.

## Features

- **Microphone Detection**: Automatically detects when any active microphone session is in use.
- **Remote Integration**: Sends a POST request to `http://meetings-alert.local:8080/color` when microphone status changes.
- **Tray Icon**: Runs minimized in the system tray.
- **Manual Overrides**: Manually set the status color to Red, Green, or Off from the tray menu.
- **Server Sync**: Synchronize state with the server using a GET request.

## How it works

1. The application uses the **NAudio** library to monitor Windows Core Audio sessions.
2. When a microphone session state changes to `Active`, it sends `{ "color": "red" }` to the server.
3. When no microphone sessions are active, it sends `{ "color": "green" }`.
4. Double-clicking the tray icon restores the main window (though it's primarily designed to run in the background).
5. Closing the main window minimizes the app back to the tray.

## Requirements

- Windows OS
- .NET 10.0 Runtime
- Access to `http://meetings-alert.local:8080`

## Installation & Running

Build the project using Rider or the .NET CLI:

```bash
dotnet build
dotnet run --project MeetingAlert
```

The application will start minimized to the system tray. Look for the application icon to manage your status.

## Development

The project is structured into three main components:

1. **MicActivityMonitor**: Handles interaction with the Windows audio subsystem.
2. **MeetingAlertClient**: Manages HTTP communication with the meeting alert server.
3. **Form1**: The main UI component handling the Tray Icon and user interaction.

## Testing

Unit tests are written using **XUnit** and **Moq**.

```bash
dotnet test
```

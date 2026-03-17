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

## Deployment

### Build for Production

To create a production-ready executable:

```bash
dotnet publish -c Release
```

The output will be in `MeetingAlert\bin\Release\net10.0-windows\publish\`.

### Setup with Windows Task Scheduler

To ensure the monitor starts automatically when you log in:

1. Open **Task Scheduler**.
2. Click **Create Basic Task...** in the Actions pane.
3. **Name**: `Meeting Alert Monitor`.
4. **Trigger**: Select **When I log on**.
5. **Action**: Select **Start a program**.
6. **Program/script**: Browse to `MeetingAlert.exe` in the publish folder.
7. **Finish**.
8. (Recommended) Right-click the new task, select **Properties**, go to the **Conditions** tab, and uncheck **Start the task only if the computer is on AC power** to ensure it runs on laptops.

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

# Meeting Alert System

Meeting Alert is a small hardware + software system that automatically lights up a physical indicator when your microphone is active during online meetings.

The goal is to provide a **simple, external "on-air" indicator** that others in the room can see when you're speaking in a meeting, without needing to watch your screen.

The project consists of two main components:

1. **A Windows desktop application (C#)** that detects microphone usage
2. **A WiFi-enabled microcontroller** that controls an LED indicator

These two systems communicate over the local network.

---

# Project Architecture

```
+---------------------------+
|  Windows Desktop App     |
|  (C# / .NET)             |
|                          |
|  Detects microphone use  |
|  Debounces state changes |
|  Sends HTTP commands     |
+------------+-------------+
             |
             | HTTP over LAN
             | (mDNS hostname)
             v
+---------------------------+
|  Microcontroller         |
|  (CircuitPython)         |
|                          |
|  WiFi enabled board      |
|  Minimal HTTP server     |
|  Controls LED indicator  |
+------------+-------------+
             |
             v
+---------------------------+
|  Physical LED Indicator  |
|                          |
|  Turns ON when mic live  |
|  Turns OFF when idle     |
+---------------------------+
```

---

# How It Works

### 1. Microphone Activity Detection

The Windows application monitors the system audio session state using Windows audio APIs. When the microphone becomes active, the application detects that an application is capturing audio.

A debounce timer prevents rapid state changes (for example when a mic briefly activates). Once the microphone has been active for a defined duration, the application considers the user to be **"in a meeting"**.

### 2. Network Command

When the meeting state changes, the desktop application sends an HTTP request to the microcontroller.

Examples:

```
http://meetings-alert.local/color
```

The device is located using **mDNS** so no fixed IP address is required.

### 3. LED Indicator

The microcontroller runs a small HTTP server. When it receives commands from the desktop app, it updates the LED indicator accordingly.

---

# Components

## Windows Application

Responsibilities:

- Detect microphone usage
- Maintain meeting state
- Debounce audio activity
- Send commands to the hardware device

Technology:

- C#
- .NET
- Windows Core Audio APIs
- Runs as a background desktop application

---

## Microcontroller Firmware

Responsibilities:

- Connect to WiFi
- Advertise itself via mDNS
- Host a minimal HTTP API
- Control the LED indicator

Technology:

- CircuitPython
- WiFi-enabled microcontroller (ESP32-based board)
- Lightweight socket server

---

# Network Discovery

The hardware device advertises itself using **mDNS** with the hostname:

```
meetings-alert.local
```

This allows the desktop application to communicate with the device without needing to configure static IP addresses.

---

# Repository Structure

```
/microcontroller
    CircuitPython code for the microcontroller

/desktop
    Windows application responsible for mic detection

```

---

# Project Goals

- Simple physical meeting indicator
- No cloud dependencies
- Local network only
- Minimal configuration
- Expandable for additional automation projects

---

# Future Improvements

Possible future enhancements include:

- Brightness control
- Multiple indicator states
- Web configuration interface
- Multiple device support
- Camera activity detection
- Cross-platform desktop client

---

# License

This project is licensed under the MIT License.

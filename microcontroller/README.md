# Meeting Alert Microcontroller

This project implements a simple HTTP server on a CircuitPython-based microcontroller to control an RGB LED for meeting status alerts.

## API Documentation

The server runs on port `8080` and is accessible via mDNS at `meetings-alert.local`.

### Endpoints

- **GET `/test/`**
  - Returns a simple JSON response: `{"hello": "world"}`.
- **GET `/color`**
  - Returns the current LED status: `{"color": "GREEN" | "RED" | "OFF"}`.
- **POST `/color`**
  - Changes the LED color.
  - **Body (JSON):** `{"color": "green" | "red" | "off"}`.
- **GET `/cpu-information/`**
  - Returns CPU temperature, frequency, and voltage.

## Configuration

Ensure your `settings.toml` file contains the following WiFi credentials:

```toml
CIRCUITPY_WIFI_SSID = "your-ssid"
CIRCUITPY_WIFI_PASSWORD = "your-password"
```

## Notes
- This uses `CircuitPython 10.x`
### CircuitPython WebWorker Flow
To disable the web worker flow native to the chip,
you must remove the following lines from `settings.toml`

```aiignore
CIRCUITPY_WEB_API_PASSWORD = "passw0rd"
CIRCUITPY_WEB_API_PORT = 80
```

## Circuit Setup
The Green side of the LED is connected to A0, the Red side to A1. These supply 3.3V power to the LED.
A 330 or 220 Ohm resistor is used to pull the LED to ground. The Board is powered by a 5V USB-C power supply.

## Required Libraries
From the `adafruit-circuitpython-bundle-10.x-mpy-20260226` library bundle:
- `adafruit_httpserver` directory
- `adafruit_pixelbuf.mpy` file
- `neopixel.mpy` file
![QT Py S3 LED schematic](images/qt_py_s3_led_schematic.svg)

## Links
- [mDNS Library](https://docs.circuitpython.org/en/latest/shared-bindings/mdns/)
- [CircuitPython Libraries](https://circuitpython.org/libraries)
- [CircuitPython Http Server](https://docs.circuitpython.org/projects/httpserver/en/latest/examples.html#server-with-mdns)
- [Adafruit QT Py S3 Guide](https://learn.adafruit.com/adafruit-qt-py-esp32-s3)
- [Adafruit QT Py S3 Datasheet](https://www.adafruit.com/product/5700)
- [Red/Green LED](https://www.adafruit.com/product/4042)

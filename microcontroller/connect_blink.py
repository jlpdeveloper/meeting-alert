# SPDX-FileCopyrightText: 2021 Kattni Rembor for Adafruit Industries
# SPDX-License-Identifier: MIT
"""CircuitPython blink example for built-in NeoPixel LED"""
import time
import board
import neopixel
from os import getenv
import ipaddress
import wifi
import socketpool

# Get WiFi details, ensure these are setup in settings.toml
ssid = getenv("CIRCUITPY_WIFI_SSID")
password = getenv("CIRCUITPY_WIFI_PASSWORD")

if None in [ssid, password]:
    raise RuntimeError(
        "WiFi settings are kept in settings.toml, "
        "please add them there. The settings file must contain "
        "'CIRCUITPY_WIFI_SSID', 'CIRCUITPY_WIFI_PASSWORD', "
        "at a minimum."
    )

pixel = neopixel.NeoPixel(board.NEOPIXEL, 1)

try:
    wifi.radio.connect(ssid, password)
    pixel.fill((0, 32, 0))
except TypeError:
    print("Could not find WiFi info. Check your settings.toml file!")
    pixel.fill((32, 0, 0))
time.sleep(1)
pixel.fill((0, 0, 0))
time.sleep(1)
pool = socketpool.SocketPool(wifi.radio)

ipv4 = ipaddress.ip_address("8.8.4.4")

if wifi.radio.ping(ipv4):
    pixel.fill((0, 32, 0))
else:
    pixel.fill((32, 0, 0))
time.sleep(1)
pixel.fill((0, 0, 0))
time.sleep(1)
pixel.fill((32,32,32))
time.sleep(1)
pixel.fill((0, 0, 0))
time.sleep(1)
while True:
    for i in range(256):
       # pixel.fill((1, 1, i))
        time.sleep(0.01)
    time.sleep(0.5)
    pixel.fill((0, 0, 0))
    time.sleep(0.5)

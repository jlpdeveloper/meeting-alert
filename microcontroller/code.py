import board
import socketpool
import wifi
import mdns
import neopixel
import time
from os import getenv

from adafruit_httpserver import JSONResponse, Request, Server

PORT = 8080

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

pixel.fill((0, 0, 32))
time.sleep(0.5)
try:
    wifi.radio.connect(ssid, password)
    pixel.fill((0, 32, 0))
except TypeError:
    print("Could not find WiFi info. Check your settings.toml file!")
    pixel.fill((32, 0, 0))
time.sleep(1)
pixel.fill((0, 0, 0))
time.sleep(1)


# --- mDNS setup ---
mdns_server = mdns.Server(wifi.radio)
mdns_server.hostname = "meetings-alert"
mdns_server.advertise_service(service_type="_http", protocol="_tcp", port=PORT)

print("mDNS hostname: meetings-alert.local")

# --- Simple HTTP server ---
pool = socketpool.SocketPool(wifi.radio)
server = Server(pool, debug=True)


@server.route("/test", append_slash=True)
def cpu_information_handler(request: Request):
    """
    Return the current CPU temperature, frequency, and voltage as JSON.
    """

    data = {
     "hello": "world"
    }

    return JSONResponse(request, data)

server.headers = {
    "Access-Control-Allow-Origin": "*",
}
server.serve_forever(str(wifi.radio.ipv4_address), port=PORT)
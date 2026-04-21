import board
import socketpool
import wifi
import mdns
import neopixel
import microcontroller
import time
from os import getenv
from digitalio import DigitalInOut, Direction
from adafruit_httpserver import JSONResponse, Request, Server, BAD_REQUEST_400

PORT = 8080
STATUS = 'OFF'
RED_PORT = DigitalInOut(board.A0)
RED_PORT.direction = Direction.OUTPUT
GREEN_PORT = DigitalInOut(board.A1)
GREEN_PORT.direction = Direction.OUTPUT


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
def test(request: Request):
    data = {
        "hello": "world"
    }

    return JSONResponse(request, data)

@server.route("/color", methods=["GET"])
def get_color(request: Request):
    global STATUS
    return JSONResponse(request, {"color": STATUS})


@server.route("/color", methods=["POST"])
def post_color(request: Request):
    try:
        r = request.json()
    except ValueError:
        return JSONResponse(request, {"error": "malformed JSON"}, status=BAD_REQUEST_400)
    if r is None:
        return JSONResponse(request, {"error": "missing JSON body"}, status=BAD_REQUEST_400)
    color = r.get('color')
    if color not in ['green', 'red', 'off']:
        return JSONResponse(request, {"error": "color parameter is required"}, status=BAD_REQUEST_400)
    toggle_led(color)
    return JSONResponse(request, {"message": "color changed successfully"})

@server.route("/cpu-information", append_slash=True)
def cpu_information_handler(request: Request):
    """
    Return the current CPU temperature, frequency, and voltage as JSON.
    """

    data = {
        "temperature": microcontroller.cpu.temperature,
        "frequency": microcontroller.cpu.frequency,
        "voltage": microcontroller.cpu.voltage,
    }

    return JSONResponse(request, data)

def toggle_led(color: str):
    global STATUS
    interval = 0.25
    GREEN_PORT.value = False
    RED_PORT.value = False
    if color == 'green':
        GREEN_PORT.value = True
        STATUS = 'GREEN'
        time.sleep(interval)
        GREEN_PORT.value = False
        time.sleep(interval)
        GREEN_PORT.value = True
    elif color == 'red':
        RED_PORT.value = True
        STATUS = 'RED'
        time.sleep(interval)
        RED_PORT.value = False
        time.sleep(interval)
        RED_PORT.value = True
    else:
        STATUS = 'OFF'


server.headers = {
    "Access-Control-Allow-Origin": "*",
    "Access-Control-Allow-Methods": "POST, OPTIONS, GET",
    "Access-Control-Allow-Headers": "Content-Type",
}
server.serve_forever(str(wifi.radio.ipv4_address), port=PORT)

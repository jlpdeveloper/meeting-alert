

## Notes
- This uses `CircuitPython 10.x`
### CircuitPython WebWorker Flow
To disable the web worker flow native to the chip,
you must remove the following lines from `settings.toml`

```aiignore
CIRCUITPY_WEB_API_PASSWORD = "passw0rd"
CIRCUITPY_WEB_API_PORT = 80
```
## Links
- [mDNS Library](https://docs.circuitpython.org/en/latest/shared-bindings/mdns/)
- [CircuitPython Libraries](https://circuitpython.org/libraries)
- [CircuitPython Http Server](https://docs.circuitpython.org/projects/httpserver/en/latest/examples.html#server-with-mdns)
- [Adafruit QT Py S3 Guid](https://learn.adafruit.com/adafruit-qt-py-esp32-s3)
- [Adafruit QT Py S3 Datasheet](https://www.adafruit.com/product/5700)
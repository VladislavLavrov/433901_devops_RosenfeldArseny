import json
from datetime import datetime, timezone
from http.server import BaseHTTPRequestHandler, HTTPServer

class Receiver(BaseHTTPRequestHandler):
    def do_POST(self):
        if self.path != '/alerts':
            self.send_error(404)
            return
        try:
            length = int(self.headers.get('Content-Length', '0'))
            if not 0 < length <= 1048576:
                self.send_error(413)
                return
            payload = json.loads(self.rfile.read(length))
            for alert in payload.get('alerts', []):
                print(json.dumps({
                    'received_at': datetime.now(timezone.utc).isoformat(),
                    'status': alert.get('status'),
                    'alert': alert.get('labels', {}).get('alertname'),
                    'summary': alert.get('annotations', {}).get('summary')
                }, ensure_ascii=False), flush=True)
        except (ValueError, TypeError, AttributeError):
            self.send_error(400)
            return
        self.send_response(200)
        self.end_headers()
        self.wfile.write(b'OK')

HTTPServer(('0.0.0.0', 8080), Receiver).serve_forever()

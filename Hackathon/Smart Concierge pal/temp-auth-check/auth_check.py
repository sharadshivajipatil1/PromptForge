import json, urllib.request, urllib.error

base = 'http://localhost:5189'
login_req = urllib.request.Request(
    base + '/api/auth/guest-login',
    data=json.dumps({'reservationCode': 'RES-8842'}).encode(),
    headers={'Content-Type': 'application/json'}
)
with urllib.request.urlopen(login_req, timeout=20) as resp:
    login_body = json.loads(resp.read().decode())
    print('LOGIN_STATUS', resp.status)
    print(json.dumps(login_body, indent=2))
    token = login_body.get('token')
    if token:
        req = urllib.request.Request(base + '/api/personalization/me', headers={'Authorization': 'Bearer ' + token})
        try:
            with urllib.request.urlopen(req, timeout=20) as resp2:
                print('PROTECTED_STATUS', resp2.status)
                print(resp2.read().decode())
        except urllib.error.HTTPError as e:
            print('PROTECTED_STATUS', e.code)
            print(e.read().decode())

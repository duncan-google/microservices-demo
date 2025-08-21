const selfsigned = require('selfsigned');
const fs = require('fs');
const path = require('path');

const certsPath = path.join(__dirname, 'certs');
if (!fs.existsSync(certsPath)) {
  fs.mkdirSync(certsPath);
}

const attrs = [{ name: 'commonName', value: 'localhost' }];
const pems = selfsigned.generate(attrs, { days: 365 });

fs.writeFileSync(path.join(certsPath, 'server.crt'), pems.cert);
fs.writeFileSync(path.join(certsPath, 'server.key'), pems.private);

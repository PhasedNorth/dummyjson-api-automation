import sys
import xml.etree.ElementTree as ET

if len(sys.argv) != 2:
    sys.exit("Usage: verify-test-results.py <trx-file>")

root = ET.parse(sys.argv[1]).getroot()
counters = root.find(".//{*}Counters")

if counters is None:
    sys.exit("FAIL: Test result counters are missing.")

expected = {
    "total": 9,
    "executed": 9,
    "passed": 9,
    "failed": 0
}

failures = []

for key, expected_value in expected.items():
    actual = int(counters.attrib.get(key, "-1"))

    print(f"{key}: {actual} (expected {expected_value})")

    if actual != expected_value:
        failures.append(key)

if failures:
    sys.exit("FAIL: Unexpected test results: " + ", ".join(failures))

print("PASS: All nine mandatory scenarios executed successfully.")

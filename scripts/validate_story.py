import json
import sys
from pathlib import Path

story = json.loads(Path("governance/story.json").read_text())

errors = []
if story.get("status") != "READY":
    errors.append("Story is not ready")
if not story.get("acceptanceCriteria"):
    errors.append("Acceptance criteria missing")
if not story.get("approvedBy"):
    errors.append("Approval missing")
if story.get("implementationAllowed") is not True:
    errors.append("Implementation not allowed")

if errors:
    for error in errors:
        print("BLOCKED:", error)
    sys.exit(1)

print("Story governance validation passed")

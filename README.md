# Orders API (.NET)

A **deliberately vulnerable** ASP.NET Core service for testing security scanners: an end-of-life runtime (.NET 6),
NuGet packages with known vulnerabilities, SQL and command injection, insecure deserialization, weak hashing, a
container that runs as root, a privileged Kubernetes manifest and example (non-working) AWS keys.

Do not deploy it.

The ShawSec workflow (`.github/workflows/shawsec.yml`) scans the code and the image built from the Dockerfile on each
push to main, and makes a release on each `v*` tag. It needs the `SHAWSEC_TOKEN` secret: a CI key from ShawSec
(Settings → API keys).

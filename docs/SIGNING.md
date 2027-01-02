# Code signing (F-07)

DriverMasterPro releases are currently **unsigned**. Windows Smart App Control
(and SmartScreen) therefore block `DriverMasterPro.exe` on launch for end users —
Code Integrity event 3077, policy `{0283ac0f-fff1-49ae-ada1-8a933130cad6}` was
observed locally with the published unsigned binary.

Publishing a ZIP and its SHA-256 is **not** a substitute for a signature. Until a
trusted Authenticode certificate is used, F-07 stays open.

## Option A — OV/EV certificate via the release job (already wired)

The `release` job in `.github/workflows/dotnet.yml` contains an optional step
"Sign the executable". It runs only when the secret `SIGNING_PFX_BASE64` is set,
so the workflow stays green for unsigned builds.

1. Obtain a code-signing certificate (`.pfx`) from a commercial CA (OV or EV).
2. Add repository secrets:
   - `SIGNING_PFX_BASE64` — `[Convert]::ToBase64String([IO.File]::ReadAllBytes('cert.pfx'))`
   - `SIGNING_PFX_PASSWORD` — the certificate password
3. Push a version tag. The job signs `publish\DriverMasterPro.exe` with
   `signtool sign /fd sha256 /tr http://timestamp.digicert.com /td sha256`,
   then verifies it with `signtool verify /pa /v` and fails if verification fails.

Verification after the release:

```powershell
Get-AuthenticodeSignature .\DriverMasterPro.exe | Format-List Status, SignerCertificate
```

Expected: `Status: Valid` and a signer certificate whose subject matches the publisher.

## Option B — Azure Trusted Signing

Azure Trusted Signing avoids shipping a `.pfx` and is typically cheaper for small
projects. It needs: a Trusted Signing account, a certificate profile, and an Azure
service principal with rights on that account.

1. Create the Trusted Signing account and certificate profile in Azure.
2. Create a service principal and store `AZURE_TENANT_ID`, `AZURE_CLIENT_ID`,
   `AZURE_CLIENT_SECRET`, `TRUSTED_SIGNING_ENDPOINT`, `TRUSTED_SIGNING_ACCOUNT`,
   `TRUSTED_SIGNING_PROFILE` as repository secrets.
3. Replace the optional PFX step with the
   `azure/trusted-signing-action` step (or the `trusted-signing-cli` tool) and
   sign `publish\DriverMasterPro.exe`.

## What a signature does and does not change

* It makes Windows able to verify the publisher and stops the *Smart App Control*
  block, provided the certificate chains to a trusted root.
* It does not change the application behaviour, the ZIP layout or the checksum
  workflow — the SHA-256 is computed from the signed archive, so the hash changes
  as soon as signing is enabled.
* A **self-signed** certificate is useful only for local testing; it does not make
  the binary trusted on an end user's machine.

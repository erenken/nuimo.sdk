# Nuimo SDK contributor guide

Keep Bluetooth discovery asynchronous. Build the SDK and demo together. Never add private signing
keys or assume that a build proves device behavior.

## Verification

Use Windows with UWP tooling and SDK 22621. Run nuget restore Nuimo/Nuimo.sln followed by msbuild
Nuimo/Nuimo.sln /warnaserror /p:Platform=x86 /p:Configuration=Debug
/p:AppxPackageSigningEnabled=false. Verify hardware separately.

## Pull requests

Use a branch named `work/<description>` and target `main`. Dependabot may use its own branches. Keep
documentation and tests with the change. Run
`npx --yes markdownlint-cli2@0.25.0 "**/*.md" ".github/**/*.md"` before submitting. Wait for all
required checks and resolve review conversations. Leave merges, tags and production releases to the
maintainer and configured automation.

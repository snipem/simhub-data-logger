# SimhubDataLogger

## Releasing

1. Bump `<Version>` in `SimhubDataLogger.csproj`
2. Commit: `git commit -m "chore: bump version to X.Y.Z"`
3. Tag: `git tag vX.Y.Z`
4. Push: `git push && git push --tags`

The `release` GitHub Actions workflow triggers on `v*` tags, builds the DLL, verifies the tag matches the version in the csproj, and publishes a GitHub Release with a zip artifact.

Use `workflow_dispatch` on the release workflow with `dry_run: true` to test the build without publishing.

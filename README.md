# FamilyGuard for Jellyfin

[Français](README.fr.md) · English

FamilyGuard is a local-first parental review workflow for Jellyfin. It helps an administrator decide which movies and series are available to each protected profile without moving, deleting, uploading, or analysing media files.

## What it does

- Supports multiple protected profiles, each with an allowed tag and a review tag.
- Can link a protected profile to a Jellyfin user and preview a reversible native allowed-tag policy update. When explicitly applied, the Jellyfin server enforces that policy for every authenticated client.
- Lets an administrator approve or reject a selection from a review queue.
- Provides explainable age-guidance presets (ages 3–4, 5–6, 7–9, and 10–12) that prefill conservative rules. Presets are starting points, not an age-rating authority.
- Provides a guided, confirmed library reconciliation (bounded to 1,000 media per run). It uses existing Jellyfin genres to put only media matching the child's configured scope into review; media outside the scope stays untagged and hidden.
- Scans newly indexed movies and series for every enabled child profile every 10 minutes. A safe match is auto-approved only when that profile explicitly enables automatic approval; otherwise it enters the parent review queue. The scheduled task never performs a full-library reconciliation or removes a parent approval.
- Cleans obsolete review tags during a full-library reconciliation without ever removing a media item that a parent already allowed.
- Deletes a child profile safely: only that profile's allowed/review tags are removed from movies and series, and only its allowed tag is removed from the linked Jellyfin account. Other profiles are preserved.
- Keeps the latest 500 tag decisions in the plugin's local Jellyfin configuration.
- Adds an administrative FamilyGuard entry in Jellyfin.

FamilyGuard complements Jellyfin's native parental controls. For each child account, keep native restrictions enabled and allow only that profile's configured **allowed tag**.

Native protection is opt-in. FamilyGuard shows the exact before/after tag policy and requires a second confirmation before changing it. It preserves unrelated allowed tags and can remove only the tags it previously added.

## Privacy and safety

- No cloud account, telemetry, analytics, external API, or remote classifier is used.
- FamilyGuard never transfers media files or library metadata outside the Jellyfin server.
- It never moves, renames, or deletes media files.
- The plugin changes only Jellyfin tags and its own local configuration.
- Decisions require an elevated Jellyfin administrator session.

Read the full [privacy notice](PRIVACY.md) and [security policy](SECURITY.md) before using the plugin for a family profile.

## Installation

Once a public release exists, add the following address in **Dashboard → Plugins → Repositories → Add**:

```text
https://github.com/morganiser20176-eng/jellyfin-familyguard/releases/latest/download/manifest.json
```

Restart Jellyfin after installation when requested, then open **Dashboard → Plugins → FamilyGuard**.

## First configuration

1. Use **Add or edit a child profile**, select the child account and an age-guidance preset, then save. FamilyGuard creates unique tags for that profile.
2. In **Prepare the child selection**, use **Preview child selection**. The result clearly separates child-scope matches, outside-scope media, blocked genres, and incomplete metadata.
3. Confirm **Update child selection**. Only in-scope candidates receive the review tag. Existing review tags on outside-scope media are removed; a parent-approved tag is never removed automatically.
4. In **Review suggested animated media**, approve or keep each selection hidden. Then activate the account protection so Jellyfin enforces the allowed tag on every client.

After setup, **FamilyGuard: scan new child media** appears under Dashboard → Scheduled Tasks. Its default interval is 10 minutes and can be adjusted there. It checks only newly indexed media inside the profile's configured recent-media window; use the guided full-library action when you deliberately want to reconcile an existing library.

FamilyGuard does not manufacture genres or age ratings. If Jellyfin metadata is incomplete, an in-scope item remains in the parent review queue; out-of-scope items remain hidden.

Deleting a protected profile deliberately removes its account filter. Do not let the child use that account until its replacement profile has been created and native protection activated again.

## Compatibility

The first public release targets Jellyfin `10.11.11` and .NET 9. Jellyfin plugins are ABI-sensitive: do not install this release on a server version outside its declared compatibility range.

## Community and feedback

Questions, compatibility reports, and feature ideas are welcome in the
[FamilyGuard Discussions](https://github.com/morganiser20176-eng/jellyfin-familyguard/discussions).
Please include the Jellyfin server version when reporting an issue.

## Development and releases

```bash
dotnet build FamilyGuard.slnx --configuration Release
```

The release workflow packages the plugin and publishes a repository manifest as a GitHub Release asset. Create a release tagged `v0.3.0.0` (or the matching version) to publish it. See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

FamilyGuard is distributed under the [GNU GPL v3.0](LICENSE).

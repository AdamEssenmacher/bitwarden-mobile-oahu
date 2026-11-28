# Step 10: third retest, G47–G51

Branch `oahu/10-retest-3`, cut from `oahu/09-retest-2` (cd348c71). All five issues step 9 filed (G47–G51 =
AdamE.Oahu #1423–#1427) are closed on OAHU main. This step moved the conversion to a preview with those fixes,
retested each, deleted the one workaround (G49) and reran every converted screen on both platforms. Gaps are in
[gaps.md](gaps.md) ("Step 10", a "Retested (step 10)" line under G47–G51, and G52–G53).

OAHU moved from `0.1.0-preview.g2b4b919e` to **`0.1.0-preview.t20261128172811.ge7191834`** (commit
`e7191834aa737e391319679ac0a821eac43fbe32`, #1441, 45 commits after step 9's preview), packed with
`eng/pack-preview.sh ~/RiderProjects/oahu-feed --commit e7191834…` from a throwaway worktree (3 minutes).

**Not current main.** origin/main was `c5253d4e` (#1444). Packing it failed: `Oahu.Cli` does not compile there.

```
src/tooling/Oahu.Cli/Setup.cs(43,29): error CS8129: No suitable 'Deconstruct' instance or extension method was found for type 'XmlFile', with 2 out parameters and a void return type.
```

`Setup.cs` line 43 (`var (document, _) = XmlFile.Read(project);`) comes from #1442; #1441, merged 10 seconds earlier,
changed `XmlFile.Read`. So `422ccf59` (#1442), `0de12b6a` (#1443) and `c5253d4e` (#1444) don't build the CLI. I packed
`e7191834`, the last commit before #1442. It holds all five fixes retested here (#1436, #1437, #1434, #1431, #1430), and
also #1441, #1438 and #1429; it lacks #1442, #1443 and #1444. The failed pack script still exited 0 under `time`
(output ended at the compiler error), and it published nothing to the feed.

Effort: about 40 minutes of wall-clock time to here (5 packing, 10 upgrading, 5 for #1425, 15 measuring, 15 on the
regression pass, overlapping), plus writing. Host load average 5–58 (6–20 at the upgrade, 18–30 during most device runs,
43–58 at the end), so timings are indicative only. iOS: "BW OAHU Repro977 HID" (iPhone 16 Pro, iOS 18.6),
`iossimulator-x64` Debug; it hung on its first boot (`mainScreenSurfaceNotFound`, launch: "The system shell probably
crashed") and booted after a shutdown. Android: `OAHU_Pixel_API36`, read-only, port 5742, Debug.

## Headline

- **All five closes hold.** Verified fixed: #1423 (tool update without `--allow-downgrade`), #1425 (setter mounts; the
  workaround is gone), #1426 (no next steps on the rerun). #1424: verified fixed for the conflict it describes (init
  now names both projects and `Directory.Build.props` and drops NuGet's advice), but the upgrade in step 9's order
  **no longer conflicts at all**, so init now succeeds silently with stale references (G52). #1427: fixed by
  documentation, cost unchanged, and now measured: **one re-map per second, about 0.1–0.4 ms of mapping for 85 rows**.
- **Upgrade: no breaks.** The tool update, init (in either order) and both builds worked first time; no source change,
  no renamed API, no new refusal. init changed only the five managed files it lists.
- **Nothing to reopen.** OAHU main is red at `c5253d4e` (above).

## Results

| Target | Build | Run |
|---|---|---|
| `net11.0-ios`, `iossimulator-x64`, Debug | Yes, first time (49 s), and after each change (58 s) | Every converted screen (regression table) |
| `net11.0-android`, Debug, `-t:Install` | Yes, first time (88 s), and after each change | Every converted screen |

New DEBUG switch: `BW_OAHU_MAPTIME=1` / `bwOahuMapTime 1` times the vault list's `FromCollection` mapper and logs
`OAHUDEBUG maptime …` every 5 s (`OahuDebugMapTimer.cs`).

## The upgrade

What an adopter does (Oahu.Cli package doc, maui.md "Pages in a class library"):

1. `dotnet tool update Oahu.Cli --version 0.1.0-preview.t20261128172811.ge7191834 --source ../oahu-feed/nuget` →
   `Tool 'oahu.cli' was successfully updated from version '0.1.0-preview.g2b4b919e' to version
   '0.1.0-preview.t20261128172811.ge7191834'`. No `--allow-downgrade`.
2. **Step 9's order on purpose**: `init --version <new>` while `Directory.Build.props` still said
   `<OahuVersion>0.1.0-preview.g2b4b919e</OahuVersion>`. init updated `Oahu.targets`, `AGENTS.md`, `Package.swift`,
   `libs.versions.toml` and `setup.json`, then `Already aligned oahu-screens with the restored NuGet bindings: 171 Maven
   constraint(s)`. **No failure, no warning** (4 s). `doctor` then printed
   `error OAHUCLI018: Core references Oahu.Maui 0.1.0-preview.g2b4b919e. Set it to preview version
   0.1.0-preview.t20261128172811.ge7191834, then restore the app. Edit …/Directory.Build.props.` and the same for
   `Core.Contracts`/`Oahu`. Why it passed: `Core.Contracts` asks for `Oahu >= g2b4b919e`, and the new `t…` version now
   sorts above it, so NuGet resolves the app to the new version instead of reporting NU1107. In step 9 the new version
   (`g2b4…`) sorted *below* the old one (`gc63d…`), which is what produced the conflict.
3. **To see #1437's message**, I made the conflict happen the other way: `OahuVersion` set to the new version, then
   `init --version 0.1.0-preview.g2b4b919e` (the old one). init printed:
   `warning OAHUCLI021: dotnet restore failed (…error NU1107: Version conflict detected for Oahu. … App -> Core.Contracts
   -> Oahu (>= 0.1.0-preview.t20261128172811.ge7191834) … App -> Oahu.CodeGen.Build 0.1.0-preview.g2b4b919e -> Oahu (=
   0.1.0-preview.g2b4b919e).), so oahu-screens is not aligned with the app's NuGet bindings yet.
   …/src/Core.Contracts/Core.Contracts.csproj references Oahu 0.1.0-preview.t20261128172811.ge7191834. Set it to preview
   version 0.1.0-preview.g2b4b919e. Edit …/Directory.Build.props. …/src/Core/Core.csproj references Oahu.Maui … Edit
   …/Directory.Build.props. Once the project restores, run dotnet tool run oahu versions --align-android --project …`
   followed by `Try: dotnet restore …/App.csproj -p:Configuration=Debug`. NuGet's "Install/reference Oahu … directly to
   project App" advice is gone; both projects and the file to edit are named. The `Try:` line still suggests a plain
   restore, which fails the same way until the declaration changes (G53).
4. **maui.md's current order** ("Before you rerun `init` with another `--version`, set `OahuVersion`"): `OahuVersion` =
   new, then `init --version <new>`: same five updates, aligned, no warning; the managed files were byte-identical to
   step 2's. `doctor`: no OAHUCLI018, only `warning OAHUCLI005: No Gradle resolution report …` (before the first Android
   build). Declared, feed and restored versions all read `0.1.0-preview.t20261128172811.ge7191834`, although the feed
   also holds the hash-only `g07145c0c`, `g2b4b919e` and `gc63d0aba`, so "newest in the feed" is right now.
5. Built both platforms; oahu-gen changed no generated file.

Committed: `.config/dotnet-tools.json`, `Directory.Build.props` (1 line) and the five managed files (`3fd032ce`).

### Upgrade notes

| # | What | Result |
|---|---|---|
| #1423 | `dotnet tool update` from `g2b4b919e` | **Fixed**: updated without `--allow-downgrade`. The doc now mentions `--allow-downgrade` for updates between two hash-only previews |
| #1424 | init with a stale `OahuVersion` | **Fixed for a real conflict** (message above); **no longer reproduces** on this upgrade, because the new version sorts higher; init then succeeds silently (G52). The documented order avoids both |
| #1426 | rerun's next steps | **Fixed**: neither run printed `Next for ios/android: Implement each …` (7 screens on each platform) |
| #1441 | init's XML edits | `App.csproj` and `Core.csproj` untouched (init does not edit them on a rerun); `Oahu.targets` diff is the four version lines only |
| #1438 | `Oahu.targets` line endings | LF (`file`: ASCII text, no CRLF) |
| #1429 | versioned Swift manifests | Not exercised: the screen package has only `Package.swift` |
| #1444 | doctor and named Swift runtime dependencies | Not in this preview (after the red commit). The preview's `doctor` found the path dependency: `Swift runtime 0.1.0-preview.t…: …/oahu-feed/swift/…/OahuRuntime` |
| renames | `OahuUnit` and others | None hit: no compiler error, no OAHU analyzer diagnostic |

## Verdicts

| Issue (gap) | Verdict | Evidence |
|---|---|---|
| #1423 (G47) | **Verified fixed** | Upgrade step 1. Versions are now `0.1.0-preview.t<UTC yyyyMMddHHmmss>.g<hash>`; doctor's declared/feed/restored lines agree on the newest |
| #1424 (G48) | **Verified fixed (message)**; the failure no longer happens on an upgrade, which exposes G52 | Upgrade steps 2–4 |
| #1425 (G49) | **Verified fixed, workaround deleted** | Below |
| #1426 (G50) | **Verified fixed** | No next-steps lines on either rerun |
| #1427 (G51) | **Fixed by documentation, cost unchanged; now measured** | Below |

### #1425: section mounts with a setter

`CipherAddEditPageViewModel.Sections.cs`: the two private `StateSource<long>`, the cached `OahuState.Derive(...)` and
its field became one `StateSource<CipherAddEditSections>` that is the contract member, and each `Mount` takes
`id => _sectionIds.Set(_sectionIds.Current with { Identity = id })` (and `Uris`). **−8/+6 lines** (`36892d95`); the
contract's one-record `IOahuState<CipherAddEditSections> Sections` is unchanged.

Verified, `BW_OAHU_SECTIONS=1`:

- **Android**: add-identity drew the identity section inside the parent form; typed `Sec10` in Name and `Bob` in First
  name, Save: `save type=Identity name='Sec10' … identity.first='Bob' … edits: Identity.FirstName=3, Name=5` (the
  section's editable, not the flat record). The page popped with no fault. Then **a second add page in the same
  process** (the vault's +): the URI section drew; typed `a.io`, New URI, `b.io`, Save: `uris=[a.io b.io] … edits:
  Name=5, UriSection.SetUriText=7`.
- **iOS**: add-identity drew; Return on Name moved focus into the section's First name; typed `Cy`, Save:
  `identity.first='Cy' … edits: Identity.FirstName=6, Name=18`; page popped, no fault. Second add page: URI section drew,
  typed `c.io`, Save: `uris=[c.io] … UriSection.SetUriText=10`.

So the setter's "zero after release" works across two openings in one process on both platforms. Not tried: two views
of one model at once (maui.md says that breaks with setters), and a fault during mount.

### #1427: what one re-map costs

inpc.md's "What it costs" bullet now says an item that notifies on a clock maps the whole list on every tick, and
links to "Values that change on a clock". **Would it have told step 9 what it needed?** Partly: it would have named
the cost and the fix without step 9 inferring them, but it gives no size and says nothing about how notifications from
many rows combine, which is what step 9 worried about. The class's XML doc does say a change is read "once in the next
delivery turn, however many notifications there were".

Measured with `BW_OAHU_MAPTIME=1`, `vault-large` (2,021 ciphers; every 25th bulk login has a TOTP key, so 84 TOTP
items). In this app only the "Verification codes" list ticks (one timer for the list; each item's update is posted to
the main thread on its own). Debug builds, simulator/emulator, x86_64.

| Platform, list | Load avg | Passes per second | Rows per pass | Mapper time per pass | Work item per pass (upper bound) |
|---|---|---|---|---|---|
| Android, Verification codes (ticking) | 25–29 | 0.96–1.13 | 85 | 0.11–0.23 ms | median about 2 ms; spikes 46–69 ms, 1,033 ms in the first window |
| iOS, Verification codes (ticking) | 29–38 | 1.00 (1.39 in the first window) | 85 | 0.30–0.39 ms | 1.5–2.0 ms (max 34 ms in the first window) |
| Android, Types > Login (no ticks; two fake syncs) | 27–29 | on change only | 2,016 | 7.8 and 26.8 ms | 68 and 880 ms |

- **How often**: once per second, not once per notifying row. 84 items notify on separate main-thread posts, and the
  adapter still read the collection once per tick (`map calls/s` ≈ 84–85 = one pass of 85 rows).
- **How long**: the mapping itself is well under a millisecond per tick for 85 rows. For 2,016 rows the Debug Android
  mapper took 8–27 ms per pass under load; the PR's figure (about 0.6 ms per turn for 2,000 rows) is the development
  Mac, managed side only, and presumably not a Debug x86_64 emulator. The "work item" column also holds whatever else
  ran in the same main-thread work item (the row comparison, the TOTP property sets, the load), so it is only an upper
  bound.
- No list in this app has 2,000 ticking rows, so step 9's worst case (re-map 2,000 rows every second) does not occur
  here. If it did, the Debug Android numbers suggest 1–3 % of a second of mapping per tick.

The verdict stays "cost unchanged": the adapter still maps every row on every tick, and the app has not adopted the
clock pattern.

## Regression pass

| Screen | iOS | Android |
|---|---|---|
| Folders | list; open a folder (edit page) | list; open a folder (edit page) |
| Vault list | draws (`vault` and `vault-large`); Verification codes drill-down ticks; select → item view; fake sync updated a row (`GitHub (synced 13:01:10)`) | draws (both); Verification codes; Types > Login (2,014); select → item view; two fake syncs |
| Item view | draws; eye reveals the password; TOTP counts down (19 → 13) | draws; eye reveals the password |
| Generator | draws; toggling `!@#$` regenerates | draws; toggling `!@#$` regenerates |
| Lock | typed `debug`, Unlock → vault | typed `debug`, Unlock → vault (focus on open) |
| Add/edit flat | add-identity: focus on open, Name and Notes typed, saved | add-identity: focus on open, Name and First name typed, saved (`Identity=3` edits) |
| Add/edit sectioned | identity and URI sections (#1425 above) | identity and URI sections (#1425 above) |

No fault in any run. Seen, not attributed to OAHU:

- iOS flat form: Return on Name went to **Notes**, not First name. The native cross-section order logged
  `cross order (1): parent.name` … `parent.notes`: the app's `CrossSection` recipe registers only the parent's own
  fields, and the flat identity fields are not in it. App code; step 9 tested Return only in the sectioned form.
- iOS, under load: the first `Cy` typed into the section's First name and the first `UriI` typed into Name did not
  appear (focus had not settled); the retries did. Same kind of one-off input loss as step 9 noted.

## Not done or not verified

- Current OAHU main (`c5253d4e`): it does not build; #1442, #1443, #1444 not retested.
- #1429 (no versioned manifest here); `--allow-downgrade` between two hash-only previews (no reason to downgrade).
- The 2,016-row re-map on iOS (scrolling to Types > Login through the simulator tool was slow; Android only).
- Release builds, devices, process death, theme switch, two simultaneous views of one model with setter mounts.
- Whether `Core` actually compiles against the old `Oahu.Maui` after the silent init (G52, inferred from NuGet's rules;
  I fixed `OahuVersion` before building).

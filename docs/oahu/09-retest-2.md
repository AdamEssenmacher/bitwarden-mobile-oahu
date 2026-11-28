# Step 9: second retest, on a preview of current OAHU main

Branch `oahu/09-retest-2`, cut from `oahu/08-cross-section` (1aa603b4). All 45 issues filed for G1–G46 are closed on
OAHU main. This step moved the conversion to a preview of current main, deleted each workaround a fix should make
unnecessary, and recorded what still stands. Gaps are in [gaps.md](gaps.md) ("Step 9", a "Retested (step 9)" line
under each retested gap, and G47–G51).

OAHU moved from `0.1.0-preview.gc63d0aba` to **`0.1.0-preview.g2b4b919e`** (commit
`2b4b919edfbc5cf3524da36d884ece9489dc1970`, origin/main on 2026-11-28 10:47, 190 commits later), packed with
`eng/pack-preview.sh ~/RiderProjects/oahu-feed --commit 2b4b919e…` from a throwaway worktree (about 4 minutes, first
time).

Effort: about 1 hour 50 minutes of wall-clock time (5 packing, 10 upgrading, 35 deleting workarounds, 45 on the
simulator and emulator, the rest writing). Host load average 18–246 (245 at the start, 30–50 during most device runs),
so timings are indicative only. iOS: "BW OAHU Repro977 HID" (iPhone 16 Pro, iOS 18.6), `iossimulator-x64` Debug.
Android: **`OAHU_Pixel_API36`, read-only, port 5730** (it started read-only this time), Debug.

## Headline

- **Upgrade: 4 breaks, all cheap; step 7's U1–U4 are fixed.** `init` reran over the app's edited `Package.swift` and
  module `build.gradle.kts` and the LF `gradlew.bat`, and `doctor` named the two stale projects. New: the tool update
  refuses the new preview as a downgrade (G47), init's own restore fails with NuGet's misleading advice before the
  stale projects are fixed (G48), and `Unit` → `OahuUnit` (one CS0246, three lines).
- **Workarounds: 8 of the 9 targeted were deleted outright; 1 (#974) was replaced by an equal-sized helper with the
  same payload.** Hand-written code: −426/+256 lines in the deletion commit, including generated code; about −250
  hand-written lines net (table below).
- **Nothing to reopen on the evidence here.** Two closes held only partly: #1084/#1085 (the documented recipe works but
  is still app code with a retry; no helper shipped) and #974 (helper, no payload change, as its PR says).
- **Still no mechanism:** app-wide values (#948/#941: 7 root contracts still carry the palette), per-second row values
  (#951: pattern documented, not adopted here), per-member recording exclusion (#959).

## Results

| Target | Build | Run |
|---|---|---|
| `net11.0-ios`, `iossimulator-x64`, Debug | Yes after the `OahuUnit` rename (96 s), and after each change | Every converted screen (regression table) |
| `net11.0-android`, Debug | Yes, first time after the upgrade (99 s), and after each change | Every converted screen, including lock, vault list and item view, which step 7 skipped |

New DEBUG switches (iOS env var `BW_OAHU_…`, Android extra `bwOahu…`):

| Switch | Effect |
|---|---|
| `FOCUS=nohold` / `bwOahuFocus nohold` | the add/edit focus source without `holdUntilFirstSubscriber` (the old default), no delay |
| `FOCUS=delay` | the old 400 ms delay before the name-field focus request |
| `MAUISCROLL=on` (iOS) | keep MAUI's keyboard scrolling (the step 8 state) |
| `SOFTINPUT=pan` / `bwOahuSoftInput pan` | keep MAUI's pan mode on the add/edit page (the step 8 state) |
| `BAR=toolbar` (iOS) | draw the Previous/Next bar as a keyboard toolbar instead of `safeAreaInset` (not run) |

`BW_OAHU_CROSS` is gone: the native cross-section recipe is always on, and C# forwards no focus into a section.

## The upgrade

What an adopter does (Oahu.Cli README; maui.md "Pages in a class library"):

1. `dotnet tool update Oahu.Cli --version 0.1.0-preview.g2b4b919e --add-source ../oahu-feed/nuget` → refused (U7).
   Rerun with `--allow-downgrade`: fine.
2. `dotnet tool run oahu init --project src/App/App.csproj --feed ../oahu-feed --version 0.1.0-preview.g2b4b919e --dry-run`:
   listed six updates, including `Package.swift` and the module `build.gradle.kts`, and no refusal. The real run took
   3 s and then failed its restore (U8).
3. Added `<OahuVersion>0.1.0-preview.g2b4b919e</OahuVersion>` to the root `Directory.Build.props` and
   `Version="$(OahuVersion)"` in `src/Core/Core.csproj` and `src/Core.Contracts/Core.Contracts.csproj`, as maui.md says.
   `dotnet restore` passed; `oahu versions --align-android` said "Already aligned: nothing changed" (171 constraints);
   `doctor` then reported both projects at the new version and no OAHUCLI018.
4. Built: iOS failed once on `Unit` (U9); Android built first time. No OAHU analyzer diagnostic on any contract.
   oahu-gen rewrote 25 generated files (enums now carry their C# values as raw values).

The app's own edits survived: the icon-font resource in `Package.swift` and the two Coil lines in the module
`build.gradle.kts` (init changed only the runtime path and the two OAHU dependency lines, now `libs.oahu.runtime` and
`libs.oahu.compose` from the managed catalog). `setup.json` no longer lists either file.

### Upgrade breaks

| # | What | Exact text | Signposted? | Fix and cost |
|---|---|---|---|---|
| U1 (#949) | **Fixed.** init reran over the edited `Package.swift` and `build.gradle.kts` | — | — | none |
| U2 (#1046) | **Fixed.** `gradlew.bat` as git holds it (LF, hash differs from `setup.json`) was accepted | — | — | none; the file was not pre-fixed |
| U3 (#1047, #931) | **Fixed by a check plus a documented property.** Before step 3, `doctor` printed `error OAHUCLI018: Core references Oahu.Maui 0.1.0-preview.gc63d0aba. Set it to preview version 0.1.0-preview.g2b4b919e, then restore the app.` and the same for `Core.Contracts`/`Oahu` | Yes | 3 lines once (`OahuVersion` in Directory.Build.props, two `$(OahuVersion)`); from now on 1 line per upgrade, because init does not define the property |
| U4 | **Fixed.** `setup.json` no longer records `Package.swift` or the module script | — | — | none |
| U7 (new, G47) | `dotnet tool update` refuses the preview | `The requested version 0.1.0-preview.g2b4b919e is lower than existing version 0.1.0-preview.gc63d0aba (manifest file …/.config/dotnet-tools.json). Use the --allow-downgrade option to allow this update.` | Yes, by the .NET SDK; OAHU's docs don't mention it | `--allow-downgrade`; a minute. Preview versions sort by commit hash, so about half of all upgrades hit this |
| U8 (new, G48) | init's restore fails while the stale projects still name the old version | `warning OAHUCLI021: dotnet restore failed (… error NU1107: Version conflict detected for Oahu. Install/reference Oahu 0.1.0-preview.gc63d0aba directly to project App to resolve this issue. … App -> Core.Contracts -> Oahu (>= 0.1.0-preview.gc63d0aba) … App -> Oahu.CodeGen.Build 0.1.0-preview.g2b4b919e -> Oahu (= 0.1.0-preview.g2b4b919e).), so oahu-screens is not aligned …` | Partly. The NuGet text names the stale path but advises the wrong fix (pin the *old* version in App); init doesn't run its own OAHUCLI018 check or name the project to edit. `doctor` does | Read the NuGet chain or run `doctor`; 5 minutes. Running init after editing the versions avoids it, but the docs say to change `OahuVersion` *after* rerunning init |
| U9 (new) | `Unit` renamed `OahuUnit` (#1052) | `Generator.cs(58,17): error CS0246: The type or namespace name 'Unit' could not be found (are you missing a using directive or an assembly reference?)` | No: plain compiler error; nothing in the docs says it was renamed (the remarks on `OahuUnit` say why it isn't `Unit`) | 3 lines (`IOahuEvents<OahuUnit>`, `EventSource<OahuUnit>`, `OahuUnit.Value` for `Unit.Default`); 2 minutes |
| U10 (papercut, G50) | A rerun prints `Next for ios: Implement each SwiftUI screen in a file named {Contract}.oahu-screen.swift …` and the same for Android although all 7 screens exist | — | — | Noise only |

In passing: **#938** `--kotlin-package com.x8bit.bitwarden.screens --dry-run` said `The Kotlin package would change
from com.oahu.appapp to com.x8bit.bitwarden.screens. Change the package line of each Kotlin file you wrote under …`
(not applied; the existing setup kept `com.oahu.appapp`, as documented). **#932/#933**: no NU1605 and no OAHUVER on the
first Android build (the app already pins its AndroidX packages, so this does not retest the original case).
**#934**: not hit (every contract has a screen file).

## Verdicts

| Issue (gap) | Verdict | Evidence |
|---|---|---|
| #949 (G17), #1046 (G37) | **Verified fixed** | U1, U2, U4 above |
| #1047 (G38), #931 (G1) | **Verified fixed** (check + documented property); init still doesn't own the version (G48) | U3, U8 |
| #938 (G8) | **Verified fixed** (dry run) | above |
| #1048 (G39) | **Verified fixed, workaround deleted** | `OahuView.ConfigureSections` set in the page constructor under the DEBUG switch; the `#if IOS/#elif ANDROID` `OahuScreens.Mount<T>` block (13 lines), the `TornDown` disposal and `MountSections`/`DisposeSections` (about 30 lines) are gone; +18 lines. Sections drew, typing in a section saved (`identity.first='Al'` iOS; `identity.first='Zed'`, `identity.email='b@x.io'` Android), URI section add/type/save on Android (`uris=[… x.org]`), page pop with no fault on both. Limit: `Mount` takes a `StateSource<long>` per section, so the app's one-record `Sections` state became `OahuState.Derive` over two sources (G49) |
| #947 (G15) | **Verified fixed, workaround deleted** | `GroupingsRowsProjection` (108 lines: its own `KeyedListSource`, collection and per-TOTP-item subscriptions, main-thread coalescing, duplicate guard) replaced by `OahuKeyedList.FromCollection(GroupedItems, isHeader, (item, header) => …)` plus a 20-line key function: −112/+25. Vault list, a section drill-down and the TOTP countdown (25 → 19 s between screenshots) worked on both platforms; select → item view worked. The cost moved: the adapter re-maps every row on any item change, so each TOTP tick re-maps the whole list in C# (G51, inferred) |
| #960 (G28), #1050 (G41) | **Verified fixed on iOS, workaround deleted** | Lock page: `OahuTextField(…, selection: $secretSelection)`, set from `SecretFocus.Cursor` (+5/−2). Typed `abcdef`, showed it, moved the cursor left 3, hid and showed again (each toggle asks for the cursor at the end), typed `X`: **`abcdefX`** (step 7: `abcYdeX`, cursor kept where it was). `.focused()` on `OahuTextField` now matches the docs |
| #974 (G31) | **Fixed as documented; workaround replaced, not removed; payload unchanged** | Flat identity on Compose now uses `model.identity.rememberTextFieldState(text, update)` instead of `collectAsMutableState` + value-based `OutlinedTextField` (+15/−14). Typing `xyz` saved `identity.first='Alicexyz'` with `Identity=3` edits, each the whole 17-string record, as the helper's docs say. The sectioned form (one string per keystroke) stays the answer for payload |
| #979 (G36) | **Verified fixed, accessor deleted** | `OahuRowTexts<EditFieldRow> { switch $0 { … } }` replaces the `editText` extension (−9/+7: the switch moved inline). Custom-field rows drew and typing saved (`Recovery email … example.comz`) |
| #1084, #1085, #1049 (G40, G44, G45) | **Fixed by documentation; the recipe is still app code; C# route deleted** | contracts.md "Focus and scrolling across sections" matches step 8's `CrossSection.swift`/`.kt` almost line for line (shared `@FocusState` in the environment, `scrollTo` then set-until-it-holds; Compose `FocusRequester` registry). No helper shipped (#1136: "needs a ruling first"; #1049 closed not planned). Following it, the contract's `MoveFocus`, `ForwardFocusToSection`, the identity section's `Focus` event and their native handlers were deleted (about −55 lines incl. 6 contract lines); `CrossSection` stays (143 lines). Verified: Return on Name → First name (iOS, no C#); Save with empty Email (iOS: focus in Notes, Email off screen) scrolled to Email and focused it, **kept on attempt 5**, so the retry is still needed; Android: Email focused via the registry |
| #1051, #976 (G33, G42) | **Verified fixed, delay deleted** | Focus source `new EventSource<FormFocus>(holdUntilFirstSubscriber: true)`, request published at once, screen applies it once. iOS add-note: **hold 6/6** request received and focus kept 1.5 s later; **old default without delay 0/4 received** (reproduces #976's original failure); 400 ms delay 2/2. Android: **hold 4/4** received with the keyboard shown; old default 0/3. Load average 18–53. The old doc comment ("held until the screen listens") was wrong for the default source, which is exactly the #976 bug |
| #1086 (G46), #978 (G35) | **Verified fixed by the documented settings** | iOS: `KeyboardAutoManagerScroll.Disconnect()` in the page constructor + the existing `safeAreaInset` bar: the bar showed on every focus seen (about 8 presentations, first focus included), and a low field (Notes) sat just above the bar. Android: resize in `OnAppearing`/pan in `OnDisappearing`: MAUI's bar and Save stay on screen, and the bar under `imePadding()` sits directly above the keyboard (step 8: behind it). Cost: iOS's call is app-wide, so MAUI stops moving `Entry`s on the app's own pages (not checked here); +25 lines. The keyboard-toolbar variant (`BAR=toolbar`) was not run |
| #936, #937, #940, #950, #952, #953, #955 | **Fixed by documentation** | One line each below |
| #948 (G16), #941 (G11) | **Closed without a mechanism** | below |
| #951 (G19) | **Closed with a documented pattern; not adopted; cost unchanged** | below |
| #959 (G27) | **Closed not planned; cost unchanged** | below |
| #932, #933, #934 | Not retested in their original form | above |

### Docs-only closes

- **#936 (G6)**: maui.md "Navigating from the page's code-behind" shows the plain C# event the conversion invented.
  Would have saved the step 2 design time; per-page cost (event + subscription) unchanged.
- **#937 (G7)**: localization.md derives the copy record from `OahuCulture.Current` with `OahuState.Derive`, so no
  `StateSource` per screen. The copy record and its member per screen remain (#1116 open). Not adopted here.
- **#940 (G10)**: maui.md "iOS app extensions" says the extensions load the framework, OAHU does nothing there until
  used, and how to keep it out. Would have turned step 2's inference into a fact; no change for this app.
- **#950 (G18)**: hosting.md's Coil example now lists `coil-compose-android` and `coil-android`. It would have saved
  step 3's XA4241 hunt (about 20 minutes).
- **#952 (G20)**: native-screens.md "Saved state is the host's": each MAUI page is its own fragment and owner, so the
  pushed vault drill-down needs no IDs (inferred from MAUI's source, #1109 open). Would have closed the step 3 worry;
  no code change.
- **#953 (G21)**: hosting.md "One asset in both screen libraries" (symlink in Swift, `srcDirs` in Gradle, or use the
  app's `MauiFont`). Would have avoided the two font copies; not adopted here (the copies remain).
- **#955 (G23)**: inpc.md "Nested objects" says `FromProperty` hears only its owner and gives the two fixes the
  conversion already used. Would have saved step 3's diagnosis; cost unchanged.

## What still has no mechanism

- **App-wide values (#948, D26; #941).** Nothing new on main: contracts.md "Values every screen needs" says to declare
  the value on each contract and that nothing checks it. All **7** root contracts still declare
  `IOahuState<AppPalette> Palette`; per screen: one contract line, one view-model line, about 10 native lines per
  platform. #941's closing assessment (wait for a second app with a non-palette value; the transport works; adding it
  later breaks nobody) holds for this app: the cost is real but small and the live theme switch works.
- **Per-second row values (#951).** Ruling: rows are replaced whole; send the clock's inputs once and draw the
  countdown natively. Not adopted: the vault list still sends seconds and progress in each TOTP row every second. The
  pattern would remove those per-second row updates, but the code itself changes every 30 s and is computed in C# (it
  needs the secret), so a row update every 30 s remains. With #947's adapter the C# side now re-maps the whole list per
  tick (G51).
- **Recording exclusion (#959).** Deferred to the design of session recording. The reasoning holds here: the
  conversion records nothing, and the lock page's secret crosses only while typed.

## Lines

| Workaround | Removed | Added | Notes |
|---|---|---|---|
| #1048 section mounts | ~45 | ~18 | page + view model; contract unchanged via `Derive` |
| #947 vault projection | 112 | 25 | |
| #960 cursor | 2 | 5 | was a comment saying the cursor is ignored |
| #974 record text field | 14 | 15 | same payload |
| #979 union accessor | 9 | 7 | |
| #1084/#1085 C# focus route | ~55 | ~6 | contract −6; `CrossSection` (143) stays |
| #1051 focus delay | ~10 | ~22 | most added lines are the DEBUG comparison switches |
| #1086/#978 keyboard settings | 0 | ~37 | new settings, plus the toolbar comparison variant |

Commits: `3a43a742` upgrade (hand-written: 10 lines in 6 files), `ed4af588` DEBUG fake fix, `6262bc84` deletions
(17 files, +256/−426 including generated code).

## Regression pass

| Screen | iOS | Android |
|---|---|---|
| Folders | list, open a folder (edit page) | list, open a folder (edit page) |
| Vault list | draws; TOTP drill-down counts down; select opens item; fake sync updates a row | same |
| Item view | draws; eye reveals the password | same |
| Generator | draws; toggling `!@#$` regenerates | draws (no interaction) |
| Lock | focus on open, cursor placement (#960), wrong password alert + refocus, unlock → vault | unlock → vault |
| Add/edit flat | custom field typed and saved (#979); focus on open (#1051) | flat identity typed and saved (#974); focus on open |
| Add/edit sectioned | identity: Return into the section, type, Save, validation scroll-to-Email (#1084) | identity: type, Save, validation focus on Email, keyboard bar (#1086); URI section add/type/save |

Two crashes on unlock-into-vault (iOS once, Android once) were in the DEBUG fake vault, not OAHU: the fake sync adds to
a `List<Cipher>` on a thread-pool thread while a load enumerates it
(`FakeVault.GetAllDecryptedAsync`, `FakeVault.cs:93`, Android stack). Fixed in `ed4af588`; the next unlock on Android
had no fault. The iOS crash's stack was not captured; same cause inferred.

## Not done or not verified

- The iOS keyboard-toolbar variant (`BAR=toolbar`), and MAUI pages with an `Entry` after `KeyboardAutoManagerScroll.Disconnect()`.
- iOS URI section (Android only this time); process death; theme switch; Release builds; devices.
- One-off input oddities under load, not reproduced and not attributed: on the iOS lock page, after the cursor test,
  deleting 7 and typing `debug` left `deXg` (a clean retry gave `debug`); one of two characters typed into an iOS
  custom field arrived; on Android the lock field took 4 of 5 characters during an input-dispatch ANR whose main
  thread was idle in the looper (as in step 7).
- The C# cost of #947's re-map per TOTP tick (G51) was not measured.
- #932, #933, #934 in their original form.

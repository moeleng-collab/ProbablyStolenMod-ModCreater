
# ModuleCrafter validation (current)

## 3.0.3 release package (2026-12-15 Asia/Shanghai)

- Version bumped from 3.0.2 to 3.0.3: manifest ModVersion, AssemblyFileVersion 3.0.3.0, AssemblyInformationalVersion 3.0.3, AssemblyVersion 3.0.3.0, README current version, CHANGELOG 3.0.3 section.
- Package includes electronic tray compatibility (common_electronic_tray accepted by the material slot, always on, no settings toggle; tray units count toward recipes and are consumed with MaterialCompactorHelper.ConsumeUnit; cancel/refund keeps tray count) and the compacted_scrap_metal double-click flood fix (ModuleCrafterFurnaceOutputPatch no longer calls MachineHelper.GetModules on non-machine parents). User confirmed the double-click fix in game (2026-12-15).
- Previous release backed up to release/ModuleCrafter-3.0.2-backup (581 files, 529,335 bytes, DLL SHA256 68735D2A02BD0C5490F3658FEDEC3A7BC7DA6E647AB220AE41DCEB6AE286CC45). release/ModuleCrafter-3.0.2.zip kept unchanged.
- python Modding/ModuleCrafter/run_tests.py: All rules assertions passed.
- python Modding/ModuleCrafter/build.py (release): installed to Mods/ModuleCrafter.
- Release directory release/ModuleCrafter: 581 files, 531,383 bytes, manifest + DLL + Textures + Sounds. No debug.on, PDB, source or docs. Textures and Sounds identical to 3.0.2.
- Release, build and installed DLL are byte-identical, 164,864 bytes, SHA256 2E9E09AE89D240ECF320E1D0F237F61FD7B0EBB2AEB0AB2B81EBD7CDCADA3111. Assembly version 3.0.3.0, file version 3.0.3.0, product version 3.0.3.
- Release manifest ModVersion 3.0.3, ID module_crafter, <Capabilities />, GameVersions 0.46D (unchanged, same as 3.0.2).
- Scanner on build DLL: Error: <none>, Refused: False, MethodsScanned: 525, Capabilities: <none>, HardFlags: 0, Findings: 0.
- Zip release/ModuleCrafter-3.0.3.zip: root ModuleCrafter/, 581 entries, 532,798 bytes, SHA256 DCBD5A0A90C2226C2075112D7C6982BECA35322884E41F4075387CA9486BB22F, written 2026-12-15 17:40:56 Asia/Shanghai. Created the same way as 3.0.2 was reproduced: Python zipfile, ZIP_DEFLATED default level, entries sorted by ordinal path.
- Not uploaded, not committed, not pushed. Electronic tray insertion and consumption in game were not observed by the agent.
Date: 2026-12-13 Asia/Shanghai

## 3.0.2 release package (2026-12-13 Asia/Shanghai)

- Version bumped from 3.0.1 to 3.0.2: manifest ModVersion, AssemblyFileVersion 3.0.2.0, AssemblyInformationalVersion 3.0.2, AssemblyVersion 3.0.2.0, README current version. Initialization reads ModVersion from the manifest; no hardcoded mod version in source.
- Package includes the scanner-5 compatibility change (manifest <Capabilities />, evaporator patch uses AccessTools.TypeByName literal) and the control-button rule (both buttons stay visible; while crafting and progress is not 0, 开造 and 取消 clicks do nothing; at progress 0 after start, 取消 still refunds).
- Previous release backed up to release/ModuleCrafter-3.0.1-backup (581 files, 528,906 bytes, DLL SHA256 CA57248A05222E4C32EFEC9C0D7E0954F9BBFFE892DD5300CD006F8B2E86696F).
- python Modding/ModuleCrafter/run_tests.py: All rules assertions passed.
- python Modding/ModuleCrafter/build.py (release): installed to Mods/ModuleCrafter. Installed debug.on removed by the release build.
- Release directory release/ModuleCrafter: 581 files, 529,335 bytes, manifest + DLL + Textures + Sounds. No debug.on, PDB, or source.
- Release, build and installed DLL are byte-identical, 162,816 bytes, SHA256 68735D2A02BD0C5490F3658FEDEC3A7BC7DA6E647AB220AE41DCEB6AE286CC45. Assembly version 3.0.2.0, file version 3.0.2.0, product version 3.0.2.
- Release manifest ModVersion 3.0.2, <Capabilities />, GameVersions still 0.46D. The local 3.0.1 install with GameVersions 0.46D had already loaded under game 1.0.1.5, so GameVersions was left unchanged.
- Scanner 5 on release DLL: Refused: False, MethodsScanned: 519, Capabilities: <none>, Findings: 0, HardFlags: 0, Pending: 0, DeprecatedCapabilities: <none>.
- Zip release/ModuleCrafter-3.0.2.zip: root ModuleCrafter/, 581 entries, 532,050 bytes, SHA256 216BACC0F18B71D841EFE621F8B88A31C6438406EA1D25C92DC7032719A4D5E4. Previous Workshop uploads used the release directory, not a zip.
- Not uploaded, not committed, not pushed. Workshop subscription directory was not modified and still contains 3.0.1 with reflection-external.

## 3.0.1 control buttons: ignore clicks while progress is not 0 (2026-12-13 Asia/Shanghai)

- User decision: keep both 开造 and 取消 visible; while crafting progress is not 0, clicks on both buttons do nothing.
- Progress meaning: MachineProgressHelper.StartProgressTypeMachine sets MACHINE_PROGRESS_CURRENT_TAG to 0, and night processing (ContinueProgressTypeMachine) adds CURRENT_PROCESSING_SPEED_TAG. So right after 开造 and before the first night advance, progress is 0; at that point 取消 still cancels and refunds, 开造 still does nothing.
- Change: TryStart and TryCancel first call ShouldIgnoreControlClick. It reads GetMachineState and GetProgress; ModuleCrafterRules.ShouldIgnoreControlClick(isWorking, current) returns true only when the machine is working and current != 0. Ignored clicks only refresh the preview. Idle machines are never treated as having progress, even if current holds a leftover value.
- Debug log: only when debug.on exists in the loaded mod folder, logs button, working, progress current/target and ignored. debug.on in the project and install state were not changed.
- Files: src/ModuleCrafterMachine.cs, src/ModuleCrafterRules.cs, tests/RulesTests.cs, CHANGELOG.md, docs/behavior-spec.md, docs/validation-current.md.
- python Modding/ModuleCrafter/run_tests.py: All rules assertions passed.
- python Modding/ModuleCrafter/build.py (release): built and installed to Mods/ModuleCrafter. Build and installed DLL SHA-256 both D9EDD4D9A916CD0C3CDDFDA401B8E3F2F59258C9C49A0B7E146FEEB960F0292A.
- Scanner 5 on installed DLL: Refused: False, MethodsScanned: 519, Capabilities: <none>, Findings: 0, HardFlags: 0, Pending: 0. Manifest stays <Capabilities />, version 3.0.1.
- Not verified in game: button behavior during play still needs a full game restart.

## 3.0.1 scanner-5 compatibility (game 1.0.1.5 / VERSION 101-Rev5)

- Game update 1.0.1.5 refuses mods that declare retiring capabilities. `ModCapability.Retiring` includes `reflection-external` (`native`, `dynamic-code`, `threads` likewise). Manifest declaration alone blocks enablement with the Chinese reason「通过映射访问系统和引擎的内部实现」.
- Root cause in this mod: `ModuleCrafterEvaporatorPatch` used `Type.GetMethods` / `Type.GetField` on runtime-computed nested/closure types. Scanner 5 records those as `reflection-external: ... on a computed type` and the manifest had to declare the same capability.
- Fix (behavior unchanged): keep the evaporator quality-cap transpiler. Resolve the compiler-generated closure with `AccessTools.TypeByName("MachineEvaporator+<>c__DisplayClass0_0")` and `AccessTools.Method` / `AccessTools.Field` so scanner 5 can run `ClassifyLiteralTypeName` on the literal game type name. Target remains `<Evaporator>b__7`, which is still the only closure method whose IL contains `ldc 100` for `Math.Clamp(currentQualityBonus, 0, 100)`. Cap formula remains `100 + SoftCapOverflow(highestEnhancedQualityLevel)` via `ModuleCrafterEnhanceState.EvaporatorQualityCap`.
- Manifest: removed `reflection-external`; capabilities are now `<Capabilities />`. ModVersion stays **3.0.1** (compatibility repair, not a feature release). Workshop item was not modified or uploaded.
- Build / scan / install results (2026-12-13 Asia/Shanghai):
  - Rules tests: `All rules assertions passed`.
  - Release build installed to `Mods/ModuleCrafter`. Build and installed DLL are byte-identical, 162,304 bytes, SHA256 `07b9825de33a9d55837068740431dc589d08b46bdd8d7a8fd6c2cd8266e484e0`. Source and installed manifests are byte-identical, version 3.0.1, `<Capabilities />` (no `reflection-external`).
  - Official scanner rebuilt against current `Assembly-CSharp.dll`: `Scanner VERSION = 5`, `REFUSE_UNSCANNABLE_CAPABILITIES = True`.
  - Scan of `build/ModuleCrafter.dll`: `Error: <none>`, `Refused: False`, `MethodsScanned: 516`, `Capabilities: <none>`, `Findings: 0`, `HardFlags: 0`, `Pending: 0`, `DeprecatedCapabilities: <none>`.
  - Runtime name check (outside the game): `AccessTools.TypeByName("MachineEvaporator+<>c__DisplayClass0_0")` resolves; `AccessTools.Field(..., "machine")` and `AccessTools.Method(..., "<Evaporator>b__7", ...)` succeed. The `/` nested-name form returns null and is not used.
  - Game process was still running during install. A full exit and restart is required before the local DLL can load. Workshop item `3840773884` was not changed; while testing the local `Mods/ModuleCrafter` copy, disable or unsubscribe that Workshop item so the loader does not keep the old refused package. In-game enablement, `Initialized`, and the evaporator quality-cap patch log were not verified in this session.

## Historical validation (before 2026-12-13 scanner-5 fix)

Date: 2026-11-21 Asia/Shanghai

## 3.0.1 release isolation and package

- Developer mode is now a separate `MC_DEBUG` compilation configuration. `python Modding/ModuleCrafter/build.py --dev` compiles the F9 commands, copies `debug.on` and adds `files` only to the development manifest. The default build excludes `ModuleCrafterDebug.cs`, removes the installed marker and publishes only `reflection-external`.
- Both configurations were built and checked. Development scan: `MethodsScanned: 578`, `Refused: False`, `HardFlags: 0`, `Findings: 2`. Default release scan: `MethodsScanned: 516`, `Refused: False`, `HardFlags: 0`, `Findings: 2` (the same existing evaporator findings). The release DLL contains no `MC3:` command text and its manifest has no `files` capability.
- Release DLL and packaged DLL are byte-identical, SHA256 `ca57248a05222e4c32efec9c0d7e0954f9bbffe892dd5300cd006f8b2e86696f`. The clean release directory contains 581 required files and 528,906 bytes: the 3.0.1 manifest, DLL, textures and sounds only. No `debug.on`, source, PDB, logs, design-review files or temporary tools are included.
- Rule tests passed before both builds. The release package is ready for the existing public Workshop item `3840773884`; upload outcome and remote metadata are recorded separately below after confirmation.

## 3.0.0 expansion implementation

- Added the manufacturer starting scenario, 19 specialized recipes with themed/universal variants, universal fabrication components, fixed-workload crafting, legal/contraband stock channels, all 28 module enhancement paths, special-effect milestones, five Wild network upgrades, V0 pricing and save migration.
- Existing 9 module recipes keep their numeric IDs and behavior. Specialized modules are capped at +8 until `MODULE_CRAFTER_PRECISION` is unlocked, then reach +12. Special effects advance only at +10 and +12; +11 keeps the +10 effect.
- Legacy jobs preserve their workload, materials, success rate and progress. Universal components are planned and consumed by `unitCount`, including split/remainder return paths. Furnace bonus outputs are deduplicated per machine and day.
- Pure-rule assertions passed with `All rules assertions passed`, including all 19 recipe definitions and capacity limits, workload calculations, precision caps, all 19 special-effect mappings and native catalog prices, new cost tables and the revised 560% top-level price curve.
- Compilation and local installation succeeded. The installed DLL is byte-identical to the build: 175,104 bytes, SHA256 `d156317db1133557910712eb9b892f3c1c25240c6060a5511f823ac56fecaab9`. Installed manifest is 3.0.0 and byte-identical to the source; `debug.on` is present. Item registration now logs all 28 chips and the universal component to help distinguish registration failures from spawner filtering.
- Official scan: `Refused: False`, `MethodsScanned: 578`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the two existing evaporator findings). The manifest still declares `files` for the development-marker check.
- 18:22 follow-up: the universal component now explicitly keeps the native electronic component's 3×2 shape instead of deriving a 1×2 footprint from transparent margins. All one-shot, advanced and hypertech turbo boosters are gated by `ShouldAllowTurboBoost`: the crafter must be working, its output must be empty and its battery must support the next cycle. Idle, output-blocked or unpowered use is rejected before native charge/item consumption; non-turbo tools keep their existing behavior. Rules assertions cover all gates.
- Initialization fix: the supplied log showed `PlayerStore..ctor` throwing during `NetworkUpgrade.RegisterModUpgrade` when Wild registration ran immediately in `OnEnable`. Registration now runs through `OnGameLoadedLate`, after the store exists. The later supplied log confirms `Registered 28 recipe chips and the universal fabrication component.`
- Battery targeting regression: native drag-and-drop performs generic container insertion before `Target()`. With an occupied battery slot, the new battery therefore entered the materials grid before the swap callback could run. A narrow `MayHaveValidInventorySlot` postfix now skips generic insertion only for a different battery targeting a crafter with an occupied battery slot, allowing `RouteOntoMachine()` to swap the batteries. The earlier crafter-only target vote remains in place.
- F9 regression: `debug.on` detection now uses `ModHelper.ModFileExists` instead of manually combining the loaded folder path. Registration logs the enabled state, marker result and resolved folder before adding all existing `MC` and `MC3` entries to the native Modding panel. The supplied 16:41 test log confirms `enabled=True`, `debug.on=True` and successful F9 registration.
- 16:41 acceptance fixes: genetics recipe text now uses `PlantGeneticsText`; universal components define both stack amount and add limits; specialized module V0 lookup now compares module IDs instead of chip IDs and repairs saved `V0<=1` snapshots; high-level prices use the revised curve; enhancement UI shows actual current/next special effects.
- 18:08 approved art integration: the manufacturer scenario now uses its custom 19×19 icon through the native `module_crafter:<sprite>` UI key; all five Wild upgrades use their own 36×36 icons through the same native mechanism; the universal component uses its approved 48×32 sprite; all 19 specialized chips use unique approved 32×16 sprites; specialized +9 to +12 overlays now load 95 approved alpha-fit color PNGs (including +12 blink frames) instead of runtime grid outlines. All installed textures are byte-identical to the approved source assets. Actual rendered UI still requires restart acceptance.
- Follow-up fixes installed at 17:16: the universal component name in the crafter control panel now uses the mod's `component_name` text, and purchasing Module Manufacturing Master immediately calls `RestoreAll()` so existing +1 to +12 modules receive the 10% bonus while +0 values remain unchanged. A prior installation attempt was blocked by `WinError 1224`; the combined build later installed successfully after the DLL was released.
- No Workshop upload or visibility change was performed for 3.0.0.
- Verification boundary: all seven 16:41 reports still require in-game acceptance after restart. In particular, battery replacement, stacking beyond one, repaired legacy V0, actual machine outputs at +10/+12 and the generated border pixels cannot be proven by compilation or scanning. Scenario registration and item grants, themed/universal switching, component split/refund transactions, real machine progress, native machine effects, Wild purchase callbacks, save migration and disable/re-enable behavior also remain acceptance items.

## 2.1.8 housing sources and Tinkerer enhancement update

- The retired merchant now stocks one corrupt and one ruined housing per offer, with an independent 50% chance of one additional copy of each. The new ruined-housing roll is appended after all legacy rolls, preserving their random sequence.
- Each primary scavenging result keeps the existing 8% catalyst roll first, then independently rolls 20% for one additional housing and splits corrupt/ruined 50%/50%. The vanilla main table and scanner second draw are unchanged.
- Enhancement now uses the public `StartingPerk.IsTinkerer()` check. With the perk, a 20% roll after normal affordability checks waives gold, catalysts and any result-driven clip consumption. Success chances and failure outcomes are unchanged; a free ruined attempt returns zero catalysts because none were consumed.
- Rules tests passed with `All rules assertions passed`, including merchant quantities, housing-roll boundaries and type split, no-perk/no-roll behavior, the 20% perk boundary, free ruin without catalyst refund and free clip protection without clip consumption.
- Compilation succeeded. Official scan of the new build: `Refused: False`, `MethodsScanned: 414`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings). Build DLL SHA256 is `d0a63983cdda58fb80110a38bcd1409319efe0a85584910e2b50a76c94af9fc0`; the source manifest is 2.1.8.
- An initial installation attempt returned `WinError 1224` while the game was running. After the user confirmed a full exit, build and local installation succeeded. The post-install official scan again reported `Refused: False`, `MethodsScanned: 414`, `HardFlags: 0` and the same two declared findings. Build and installed DLLs are byte-identical, SHA256 `d0a63983cdda58fb80110a38bcd1409319efe0a85584910e2b50a76c94af9fc0`. Source and installed manifests are byte-identical, SHA256 `f9b1346cb21d7a7898bfc8799a1f5bd88dd21ae4752d3b9f7726cfa18de5aef4`, and the installed manifest is 2.1.8.
- Actual merchant stock, scavenging drops and all paid/free enhancement result paths require in-game acceptance after installation and restart.
- Version 2.1.8 was published to the existing public Steam Workshop item `3840773884`; no new item was created. The release contained 460 files and 439,971 bytes. The Workshop description was reduced to 4,896 characters by removing historical bug-fix sections while retaining features and usage instructions. Post-upload metadata confirmed `file_size=439971`, `time_updated=1794993635`, `hcontent_file=905369440770419263`, `visibility=0` and `banned=0`; the rendered page showed Version 2.1.8 and the simplified feature description.

## 2.1.7 idle current-converter billing hotfix

- User reported that sleeping still charged the current-converter fee for an idle module crafter. Current-game reference inspection confirms that `CurrentConverterHelper.UpdateServiceCost()` sums each converter host's `machinery_drawn_power` without checking job state; the crafter previously kept that tag at its working value while idle.
- `ModuleCrafterMachine.cs` now synchronizes that tag on creation, inventory/UI refresh, night callbacks, cancellation, completion and game load. Idle machines and working machines paused by an occupied output report zero; active unblocked jobs report the working draw calculated with the vanilla efficiency/performance module formula. `CanPowerForWork()` checks the actual working draw rather than the zero idle value.
- Rules tests passed with `All rules assertions passed`, including idle/paused/active billing gates and vanilla-compatible power-draw calculations. Existing rules assertions also passed.
- Compilation succeeded. Official scan of the new build: `Refused: False`, `MethodsScanned: 410`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings). Build DLL is 117760 bytes, SHA256 `b58f2cf14dc24362d49a48f06228578fef203b8284c8ef834909848ca5da41bf`; source manifest is 2.1.7.
- An initial installation attempt returned `WinError 1224` while the game was running. After the user confirmed a full exit, build and local installation succeeded. The installed DLL is byte-identical to the verified build, SHA256 `b58f2cf14dc24362d49a48f06228578fef203b8284c8ef834909848ca5da41bf`; the installed manifest is 2.1.7. The post-install official scan again reported `Refused: False`, `MethodsScanned: 410`, `HardFlags: 0` and the same two declared findings.
- Actual idle/active service billing, power-gated start, normal battery draw and vanilla-machine regressions still require in-game acceptance after restart.

## 2.1.6 crafter self-target recursion hotfix

- User reported intermittent native crashes while inserting a module chip or electronic components, then isolated a 100% reproducible crash when moving the module crafter. The crash therefore involved the crafter's own item-targeting path rather than only a particular ingredient.
- `ModuleCrafterMachine.cs` now short-circuits both `mayItemTargetItemFunc` and `canItemTargetItemFunc` when `incoming != machine && target == machine`. This prevents the machine from recursively evaluating itself as a target of its own incoming item while preserving the existing manufacturing, enhancement and shop rules.
- Rules tests passed with `All rules assertions passed`. Official scan: `Refused: False`, `MethodsScanned: 405`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Build and installed DLLs are byte-identical, SHA256 `14afea4e1a78f0f5a4e832c853e214ae039d31ecde555c276d94e6699e4db769`. Source, installed and release manifests are all version 2.1.6.
- Initial in-game acceptance: after installing the fix, the user reported `现在暂时没有崩溃了`. This is preliminary evidence, not a complete regression of every chip, material, machine-move and save/load path.
- Version 2.1.6 was published to the existing public Steam Workshop item `3840773884`; no new Workshop item was created. The release directory contained 460 files and 437,923 bytes. Post-upload remote metadata reported `file_size=437923`, `time_updated=1794923466`, `hcontent_file=8287093524558073467`, `visibility=0` and `banned=0`; the Workshop description and changelog include 2.1.6 and 2.1.5.

## 2.1.5 seller-supply ownership hotfix

- User reported that a scavenger's enhancement catalyst could not be bought and remained after the seller left. The supplied runtime log confirms `Enhancement catalyst added by seller scavenger.` and contains no purchase exception for that interaction.
- Current-game reference inspection shows that direct-sale items need no separate client list: `DismissCurrentClient()` removes every non-owned item from both counters. The shared catalyst/clip stack predicate compared only item IDs, while grid placement prioritizes stacking. A seller's unowned supply could therefore merge into an existing player-owned stack, making the merged stack non-purchasable and exempt from departure cleanup.
- `CanStackSupplies()` now requires matching non-empty IDs and matching ownership. The catalyst and stabilizing-clip factories both use this rule; seller dialogues, probabilities, prices and other stock sources are unchanged.
- Rules tests passed with `All rules assertions passed`, including same-owner stacks allowed, mixed-owner stacks rejected in both directions, different IDs rejected and null IDs rejected. Build and local installation passed; installed manifest version is 2.1.5.
- Official scan: `Refused: False`, `MethodsScanned: 405`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Installed and build DLLs are byte-identical, SHA256 `0313bae247309f57e7c0f6a347bce15d6f3a796ed21b366e0ff53bbd18fa0dfe`. Installed and source manifests are byte-identical, SHA256 `6ba6a9996e7eab97f2cc2c3df20578e7d4cab401addf7a5f58af58ec8e839582`.
- In-game acceptance is still required after a full restart: with an owned catalyst stack on the counter, the scavenger's separate catalyst must be purchasable, become player-owned after purchase, and be removed with the seller if left unbought. Existing player stack quantity, original scavenger items, other sellers and retired-merchant stock require regression checks. Build and scan results are not transaction-lifecycle verification.

## 2.1.4 visual lifecycle and scheduler hotfix

- The supplied `Player.log` records `NullReferenceException` in `UnityEngine.Behaviour.get_enabled`, called by `ModuleCrafterEnhanceVisuals.RefreshModifiers()` during scene-resource cleanup. The old path read `element.background.image.enabled` and `element.fakeBackground.image.enabled` without checking whether those UI objects had already been destroyed.
- `RefreshModifiers()` now isolates visual exceptions and delegates to a guarded core refresh. It skips incomplete real/drag backgrounds, containers and images, checks the active-modifier collection and each modifier image, and preserves the accepted 2.1.3 refresh order, visibility restoration and fake-overlay color. No drag coordinates are written and no periodic `Validate()`／`ValidateSelect()` call was restored.
- `Tick()` now reschedules in `finally`; one visual exception can no longer leave `_running=true` with no future tick. Identical exception type/stack signatures are logged only once, and the suppression state resets on shutdown. This evidence does not establish any connection to the earlier native crash.
- Rules tests passed with `All rules assertions passed`. The normal build and local installation passed with no running game process. Official scan: `Refused: False`, `MethodsScanned: 404`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Installed DLL and build DLL are byte-identical, 116224 bytes, SHA256 `768e6bb8d3636649cec2505b7197447fd30c15d0516ec354295ed26eb3dd8ea1`. Installed and source manifests are byte-identical, SHA256 `f9a40a641fb285f83b6aac219a3779922082820834518f112b58113ec998dd1d`. Installed file version is 2.1.4.0 and informational version is 2.1.4.
- In-game acceptance is still required after a full restart: repeated scene transitions, +12 dragging across blink frames, and every success/failure result animation. Build and scan results are not gameplay verification.

## 2.1.3 +12 drag-position hotfix

- User reported that +12 dragging was broken again in installed 2.1.2. The runtime log confirms 2.1.2 was active and all three sounds loaded; no related exception was recorded.
- Current-game reference inspection found the remaining drag reset: `ValidateSelect(false)` skips `ToggleFakeBackground(false)` but still calls `UpdateRectTransform()`, whose final line writes `fakeMiddle.rectTransform.anchoredPosition = middle.rectTransform.anchoredPosition`. The 50 ms animation scheduler therefore kept snapping the dragged visual back to its inventory position.
- The refresh path now calls only `HandleInnateModSprite()` and `SpriteAnimationHelper.SyncSpriteAnimation()`, with no `Validate()`／`ValidateSelect()` layout call. It records real/fake visibility and the fake color, restores real-overlay enabled states through `GetActiveInnateSpriteMods()`, and restores fake overlays only when the dragged visual was already visible. It does not write drag coordinates.
- Rules tests passed and the compile-only 2.1.3 build succeeded. Official scan: `Refused: False`, `MethodsScanned: 402`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Build and local installation passed after the user confirmed a full game exit. The installed manifest is 2.1.3. Installed DLL SHA256: `2e7da98826a9dfa4d1a9e52f80a4c2c344a8b25d9cdadba2b9cd9853c493d44f`; manifest SHA256: `8288ca7ec6f180f1bcc1b6437a0ecb818eea86e296dc67db962eb1dac12ebcdc`. Installed DLL, manifest and all three WAV files are byte-identical to the verified build/source copies.
- In-game acceptance passed at 13:22: the user confirmed that +12 dragging and the result animations were working normally. The subsequent crash investigation did not change this build or revert its drag fix.

## 13:22 native crash investigation

- The 13:22 `Player.log` contains successful ModuleCrafter 2.1.3 initialization and all three audio loads, but no ModuleCrafter exception stack. The same native crash also occurred at 12:46.
- Both Windows application-error records report exception `0xc0000005` in `ntdll.dll` 10.0.26100.9711 at offset `0x4a612`. Both dump exception parameters show an attempted read of `0xffffffffffffffff`.
- Disassembly identifies the faulting instruction as `movaps xmmword ptr [rsp + 0x220], xmm6` in `RtlDosApplyFileIsolationRedirection_Ustr+0x192`. In both dumps `RSP mod 16 == 8`, so the aligned SIMD write targets a misaligned stack address. The direct crash mechanism is therefore a native stack-alignment failure, not an ordinary C# null reference.
- The raw native stack contains `mono-2.0-bdwgc.dll`, `UnityPlayer.dll` and `gameoverlayrenderer64.dll`, but available symbols do not establish which mod, native call or injected component triggered the misalignment. No specific responsible mod or Steam Overlay has been proven.
- The log also contains 216 repetitions of `[Next Opening: Suppliers & Odin]: Could not refresh item highlights. Object reference not set to an instance of an object`. This comes from `NextOpeningVisitors/src/DemandHighlightUI.cs` (`DemandHighlightHost.Update()`), which logs only `exception.Message`. The same error exists in older logs from 2026-11-02 and 2026-11-05, so it is a separate long-standing defect and is not by itself evidence of causing this crash.
- ModuleCrafter 2.1.3 no longer calls `GameItemElement.Validate()`／`ValidateSelect()` from its periodic refresh; Next Opening patches `GameItemElement.Validate`. Do not revert the accepted 2.1.3 drag fix during this investigation.
- Evidence and both dumps were copied to `.kimi-tmp/crash-20261117-1322/`. Recommended single-variable A/B order: first temporarily disable Next Opening's three item-highlight options and repeat the same save/+12-drag actions; if the identical crash remains, test Steam Overlay disabled. Do not disable or modify another mod without the user's approval.

## 2.1.2 stock, animation-refresh and enhancement-audio update

- Jackson now independently stocks common/advanced chips, catalysts and refund tickets at 50%, and reflux cores/stabilizing clips at 20%. Existing machine chances, day gates, the common-chip guarantee and the old random-roll sequence are preserved; neural chips are not added.
- The animation refresh path now uses `GameItemElement.ValidateSelect(updateBackground: false)`. Current-game reference inspection confirms that this retains `HandleInnateModSprite()` and `SpriteAnimationHelper.SyncSpriteAnimation(this)` while skipping the `ToggleFakeBackground(false)` drag reset caused by full validation.
- Added original PCM effects: a 0.62-second hammer strike for success, a 0.36-second dull metallic clunk for stay/drop/clip reset, and a 1.05-second heavy strike with metallic fragments for unprotected +11→+12 ruin. All three are 44100 Hz, mono, 16-bit WAV files loaded from the official `Sounds/` directory through `ModHelper.PlaySound`; playback failures are logged without changing the transaction.
- Rules tests passed, including every result-to-sound-key mapping. Compile-only build passed while the game was running; after a later process check showed no running game process, the normal build and local installation also passed. WAV format, duration and non-empty file checks passed.
- Official scan of the installed build: `Refused: False`, `MethodsScanned: 402`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Installed DLL SHA256: `20ee093277b2292e2d9856ef010ef5fd0bb6348c346382a9d70687d493029522`; installed manifest SHA256: `6715f2585352c97abe8eaf98ab102e5b3c9882ac94f63ac22967581931b41a90`. Sound SHA256 values: success `fc492097ba4b903e50c54de3bfd92adfe212c4b7a9513b1a4316993c93f5f210`, failure `c61bff324d4144ede02efaadefb0e0f0456af8f71b29e65795324dda7bf16981`, ruined `0376b7114dab4dd7bfa61525688f47eeafd4ddadc20b00496be7428dc3638b6d`.
- The installed manifest is 2.1.2. Installed DLL, manifest and all three WAV files are byte-identical to the verified build/source copies. Actual initialization, animation playback, +12 dragging, 3×3 occupancy, all three sounds and Jackson probabilities still require in-game acceptance after restart.

## 2.1.1 drag and machine-footprint hotfix

- User reported that a module could not be dragged after reaching +12, and requested the same machine footprint for the enhancer and crafter.
- Confirmed in the current game reference that `GameItemElement.Validate()` calls `ToggleFakeBackground(false, ...)`. The old +12 scheduler invoked it every 50 ms, repeatedly resetting the drag visual. All animation scheduler/play/expiry refresh paths now call the native `HandleInnateModSprite()` overlay-only path for `GameItemElement`; full validation remains only as a non-UI fallback.
- Both machine PNGs are 48×48, but centre-cell sampling produced nine opaque cells for the crafter and only seven for the anvil. Enhancer creation and load now explicitly apply `111111111` on a three-column grid, matching the crafter's full 3×3 footprint and migrating existing items.
- Rules tests passed, including full-machine-shape assertions. Build and local installation passed; installed manifest is 2.1.1.
- Official scan: `Refused: False`, `MethodsScanned: 400`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Installed DLL SHA256: `7578cc25bf0fd6a0ea372455fba8ed94df67866bac71b29c6bc699be8220a335`; manifest SHA256: `2fc4b3bbc16332430fa8fec1d4b07d20014aded41b3e54307215f4f7a6d390eb`. Installed files are byte-identical to the verified build/source copies.
- Actual dragging across multiple +12 blink transitions, result-animation expiry and inventory boundaries, plus new/existing enhancer 3×3 occupancy, still requires in-game acceptance after restart.

## 2.1.0 independent module enhancer

- Added the independent `module_crafter_enhancer` with its verified 48×48 anvil texture, shared material grid, instant daytime enhancement, stat/cap/failure previews and atomic scrap exchange. The crafter no longer exposes the enhancement tab; legacy slot contents are returned to the store inventory on load.
- The enhancer costs 400. Jackson uses the existing 70% unowned / 15% owned machine-stock chances after the old stock rolls; the retired merchant always lists one. Rules assertions cover item mapping, unlocks, probability boundaries, merchant quantity, craft-material exclusion and vanilla-cap preview boundaries.
- Preserved the user-confirmed 2.0.6 success-rate table, 120 ms result frames, T-shaped stabilizing clip and damaged/ruined-only common housing rules; the older conflicting values in the new handoff tables were not restored.
- Rules tests passed with `All rules assertions passed`. Build and local installation passed; the installed manifest is 2.1.0 and still declares `reflection-external`.
- Official scan: `Refused: False`, `MethodsScanned: 399`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Installed DLL SHA256: `b09662efdf1a32207d9751a54ec35e9de502611a36b59e4f9329213dbd84f297`; manifest SHA256: `0e536a42441da24472f241ee65a32163b0ebdf61132b5cc8e0df3ba17e9f992f`; enhancer PNG SHA256: `720672226d33827ff2350d6b6197933ca792984a7a9b0f99bab4cc0b33d2699a`. Each installed file is byte-identical to its verified build/source counterpart.
- No post-install game restart has yet been supplied for this version. Actual initialization, old-slot migration, machine/window appearance, material isolation, shop stocking, transactions, animations, save/load and original crafting regressions remain pending in-game acceptance.

## 2.0.6 material, clip-shape and success-rate update

- User confirmed that enhancement animation playback is working in 2.0.5. The separate badge-placement acceptance remains unconfirmed.
- Common recipes no longer fall back from damaged/ruined housings to intact modules, and the former intact-housing +5% bonus is removed. Explicit intact-module inputs for advanced recipes are unchanged.
- The stabilizing clip now uses explicit `111010` data on a three-column grid and a matching 48×32 T-shaped texture. Pixel checks passed: all three top-cell centers and the lower-middle center are opaque; both lower side centers are transparent.
- From +7 onward, enhancement success rates are the original values plus 30 percentage points: 80%, 70%, 60%, 55%, 45% for +7→+8 through +11→+12. Other levels and failure rules are unchanged.
- Rules tests passed, including rejected intact-only common-material plans, accepted damaged/ruined plans, unchanged advanced intact-module inputs and the complete updated success-rate table.
- Build and installation passed after the user closed the game. The installed manifest is 2.0.6; the installed DLL, manifest and stabilizing-clip PNG are byte-identical to the verified build/source copies.
- Official scan: `Refused: False`, `MethodsScanned: 366`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Material UI behavior, clip occupancy and displayed chances still require in-game acceptance; build and scan results are not gameplay verification.

## 2.0.5 animation scheduler and T-shape hotfix

- Runtime result for 2.0.4: the log confirmed `Initialized: 模组制造机 v2.0.4` and successful enhancement transactions, but the user observed a frozen effect frame and the badge still outside the artwork.
- Confirmed scheduler root cause: `OnEnable` runs before `LoadedMod.IsEnabled` is assigned. `ModHelper.Delay` therefore returns `null`; the old visual scheduler still set `_running=true`, preventing every later retry. Only direct item validations changed the displayed effect frame.
- Lifecycle fix: start the visual scheduler from `OnGameLoadedLate`, unregister it on disable, and reset `_running` when the official delay request returns `null` so a later start can retry.
- Confirmed atlas dimensions: vanilla L sprites are 48×32, while T sprites are 32×48. The old code treated both L and T as 48 pixels wide and T as 32 pixels high, displacing T badges and effect centers by 16 pixels.
- Rules tests: passed. Build and install: passed after the user closed the game. Installed manifest is 2.0.5; installed DLL and manifest are byte-identical to the verified build/source copies.
- Official scan: `Refused: False`, `MethodsScanned: 366`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- The user subsequently confirmed that enhancement animation playback is working. Effect cleanup and corrected badge placement still require separate user confirmation.

## 2.0.4 visual feedback hotfix

- User-reported symptoms in 2.0.3: success/failure animations were not perceptible, and low-level badges were too far from the module artwork.
- Evidence: enhancement results and all animation textures were present in the runtime log. The original timing was only 50 ms per frame, including a transparent final frame, and rapid confirmations replace the preceding animation.
- Changes: result animations now use 120 ms per frame with the original frame counts and interruption behavior; +1 through +8 badges are inset 4 pixels left and 4 pixels down from the previous grid-edge position.
- Rules tests: passed with the updated timing assertion. Build and install: passed after the user closed the game. Installed manifest is 2.0.4; installed DLL and manifest are byte-identical to the verified build/source copies.
- Official scan: `Refused: False`, `MethodsScanned: 366`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same declared evaporator reflection findings).
- Actual animation visibility, frame pacing and badge placement still require user confirmation after restarting; build and scan results are not visual acceptance.

## 2.0.3 initialization hotfix

- Logged root cause in 2.0.2: the unrelated static callback `<>c::<Evaporator>b__0_0` has no captured `machine` field, but the transpiler still threw `Evaporator closure no longer captures machine` instead of passing it through.
- Fix: closures without a `machine` field and methods without the intended quality-cap call site now return unchanged. Only a successful replacement logs the patched method name.
- Rules tests: passed. Build and install: passed. Official scan: `Refused: False`, `MethodsScanned: 366`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2`; installed DLL and manifest match the verified copies.
- Runtime verification after a full restart: `Initialized: 模组制造机 v2.0.3`, `Evaporator quality cap patched in <Evaporator>b__7.`, `Enabled`, and audit `running=True`.
- The restarted log has no `Init failed`, `HarmonyException`, other exception/error entries, Quantum Console activation error, missing `module_crafter` item warnings or child-item load failures. The initialization cause of the Quantum Console problem is resolved.
- Gameplay acceptance remains separate and is still required as listed below; initialization evidence alone does not verify enhancement rules, UI, saves or evaporator behavior during play.

## 2.0.2 initialization hotfix

- Symptom: the game's Quantum Console command input appeared after activation; the mod was not actually running.
- Logged root cause: `Evaporator quality cap call site was not found` in `<Evaporator>b__2`. The selector included unrelated three-parameter callbacks before the real night callback.
- Current-game IL verification: the quality calculation is in `<Evaporator>b__7`; its first `Math.Clamp(int,int,int)` quality cap is preceded by `ldc.i4.s 100`. The later liquid-distribution clamp is separate.
- Fix: nonmatching closures pass through unchanged; a successful replacement logs `Evaporator quality cap patched in <method>`.
- Rules tests: passed. Build and install: passed. Installed manifest is 2.0.2 with `reflection-external`; installed DLL and manifest match the verified build/source copies.
- Official scan: `Refused: False`, `MethodsScanned: 366`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2`.
- Runtime initialization and the successful `b__7` patch log still require the next game restart. The earlier missing-item/dummy warnings were consequences of initialization failing; the affected session should not be saved over the original save.

## 2.0.1 activation hotfix

- Root cause: the game refused activation because scanner capability `reflection-external` was not declared in `manifest.xml`.
- Fix: version 2.0.1 declares `<Capability>reflection-external</Capability>`; no gameplay rules changed.
- Rules tests: passed. Build: passed; DLL size 104960 bytes.
- Official scan: `Refused: False`, `MethodsScanned: 366`, `Capabilities: reflection-external`, `HardFlags: 0`, `Findings: 2` (the same two narrow evaporator reflection findings).
- Source manifest verification: version 2.0.1 and the required capability are present.
- Install: passed after the user closed the game. Installed manifest is version 2.0.1 with `reflection-external`; installed DLL and manifest are byte-identical to the verified source/build copies. Actual in-game activation still requires the user to restart and approve the declared capability if prompted.

## 2.0.0 build

- Version: 2.0.0. Target game: 0.46D. Manifest ID remains `module_crafter`; Workshop ID remains `3840773884`.
- Rules tests: passed with `All rules assertions passed` (`python Modding/ModuleCrafter/run_tests.py`). Coverage includes the original crafting rules and all enhancement F/G values, costs, success rates, failure results, prices, learning limits, soft caps, exchange and source chances.
- Build: passed (`python Modding/ModuleCrafter/build.py`). Final DLL size: 104960 bytes.
- Install: `Mods/ModuleCrafter/`; the final installed DLL was byte-identical to `Modding/ModuleCrafter/build/ModuleCrafter.dll`.
- Assets: 219 enhancement PNGs are available in the flat runtime texture mapping. All 94 level/overlay/blink/animation paths generated by the runtime naming rules exist; no missing files were found.
- F9 debug console remains disabled for 2.0.0 and is only registered by 0.x development versions.

## Official scan

Command: `python Modding/ModuleCrafter/run_scan.py`.

- `Refused: False`
- `MethodsScanned: 366`
- `Capabilities: reflection-external`
- `HardFlags: 0`
- `Findings: 2`
- Finding 1: `reflection-external: ModuleCrafterEvaporatorPatch.Transpiler -> Type.GetField on a computed type`.
- Finding 2: `reflection-external: ModuleCrafterEnhanceSources` has no finding; the second finding is `ModuleCrafterEvaporatorPatch/<TargetMethods>d__0.MoveNext -> Type.GetMethods on a computed type`.

Both findings belong to the narrow evaporator closure lookup/field access used by the Harmony transpiler. They are reported as findings, not hard flags or refusal.

## Verification boundary

Compilation, pure-rule assertions, asset presence and scanner output do not prove gameplay correctness. The following still require in-game acceptance:

1. Nine module types from +0 through +12, including all five result branches, costs, stacking consumption, catalyst refund, clip reset and rapid-click/interrupt behavior.
2. Backpack, tooltip, enhancement panel and installed-slot visuals at +0, +1, +8, +9 and +12.
3. Learning algorithm, degradation, overvolt, premium/inferior and all shapes across save/load and disable/enable restoration.
4. Retired merchant daily cache, each additional seller chance, stolen flags and the single scavenging bonus without scanner-double-roll duplication.
5. Crafting preview/final soft-cap agreement and the evaporator quality-cap change without altering liquid distribution.
6. Chinese/English layout and legacy 1.0 crafting, cancellation, refund, morning-report and machine-targeting regressions.

Version 2.1.6 was uploaded to the existing public Workshop item without changing its visibility. Git commit and push state are recorded by the repository history.

## Compacted scrap double-click flood (ModuleCrafter furnace postfix)

- **Status:** fixed in source; gameplay retest pending after full game restart.
- **Cause:** `ModuleCrafterFurnaceOutputPatch` called `MachineHelper.GetModules` on non-machine inventory parents when `scrap_metal` was placed via `EmporiumTryAdd`, throwing `InvalidCastException`, blocking `TakeOneOut.RemoveUnit` and `ItemMouseDoubleClickHandler.OnEventReset`.
- **Fix:** require `STANDARD_MACHINE_TAG`, safe `as GameGridInventory` module bay lookup, try/catch around postfix.
- **Docs:** `docs/features/furnace-output-emporium-guard.md`, `docs/technical/furnace-output-emporium-guard.md`.

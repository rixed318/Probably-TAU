# Unity Presentation & Day 01 Playable Scene Handoff

**Дата:** 29.11.2026  
**Ветка:** `integration/all-branches`  
**Unity:** `6000.5.8f1` (2D / URP-ready / New Input System)

## 1. Что сделано

1. **Интеграция веток и локальный Unity-проект (`unity/`):**
   - Объединены ветки `docs/gate-c0-approval`, `docs/adr-c0-002-due-events`, `feature/core-2`, `feature/npc-4`, `feature/content-7`, `feature/ui-5`, `feature/save-6`.
   - Создан реальный проект Unity `6000.5.8f1` в `unity/` и зарегистрирован в Unity Hub (`~/.config/unityhub/projects-v1.json`).
   - Ядро симуляции (`Runtime/Core`, `Runtime/Npc`) подключено как локальный UPM-пакет `com.tau.simulation` (`Runtime/package.json`) с `TAU.Core.asmdef` и `TAU.Npc.asmdef` (`noEngineReferences: true`).
   - Отключены устаревшие настройки: `activeInputHandler: 1` (New Input System) и `m_DynamicBatching: 0`.

2. **Исправленные ошибки:**
   - `ArgumentException: PCG increment must be odd` в `TauDay01Controller.ResetDay01()`: заменён вызов `new RandomStreamSnapshotDto("events", ..., 0UL)` на канонический `Pcg32.FromSeed(20261129UL, 1UL)` с нечётным инкрементом.
   - Устранён каскадный `NullReferenceException` в `RefreshAllUI()` после падения `Start()`.
   - `InvalidOperationException: Day01 flow requires DayIndex 0` в `TauDay01Controller.OnEndDay()`: добавлена проверка `liveState.Header.DayIndex == 0` в `OnEndDay()`, `RefreshAllUI()` и `UpdateChoiceButton()`, чтобы кнопка завершения дня блокировалась сразу после закрытия Дня 01.
   - Белый фон и отсутствующие спрайты в `Main.unity` (`m_Sprite: {fileID: 0}`): в `TauSceneBuilder.ConfigureSprites()` добавлен принудительный `AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport)`, `SpriteImportMode.Single` и fallback через `LoadAllAssetsAtPath`; после пересборки все 43 спрайта (`office_bg`, 12 UI-спрайтов, 30 кадров персонажей) привязаны реальными GUID в `Main.unity`.

3. **2D-интерьер, полный штат преподавателей/работников и анимация разговора:**
   - `unity/Assets/Art/office_bg.png` — стилизованный 2D pixel-art интерьер кабинета президента (окно, часы, эмблема, книжный шкаф, фикус, стол с лампой и папкой).
   - 10 персонажей (по 3 кадра `closed`, `open`, `blink` = 30 спрайтов):
     - Вера Лисина (секретарь приёмной)
     - Ирина Корнеева (координатор цифровых дисциплин, DOC-01)
     - Даша Полынская (организатор студенческих проектов, DOC-02)
     - Марк Свиридов (представитель «Пульс Инжиниринг», DOC-03)
     - Олег Воронов (зав. кафедрой прикладной информатики)
     - Елена Соколова (декан факультета управления)
     - Сергей Мельников (проректор по учебной работе)
     - Наталья Крылова (главный бухгалтер)
     - Виктор Громов (комендант корпуса «Лира»)
     - Анна Белова (куратор проектного центра)
   - `TalkingAvatar2D.cs` — синхронизация рта (`closed`/`open`) с печатью текста, моргание и лёгкое дыхание.

4. **Уникальные UI-ассеты и сборка сцены в Hierarchy/Inspector:**
   - В `unity/Assets/Art/UI/` (сгенерированы через Codex) добавлены 12 уникальных 9-slice pixel-art спрайтов: `btn_queue_card`, `btn_inspect`, `btn_choice_approve`, `btn_choice_alt`, `btn_choice_reject`, `btn_end_day`, `btn_dialogue_next`, `btn_staff_roster`, `btn_restart`, `panel_dark_frame`, `panel_paper_frame`, `panel_dialogue_frame`.
   - `Assets/Editor/TauSceneBuilder.cs` (`TAU → Rebuild Day 01 Scene`) автоматически настраивает `Sprite` / `Point` / `Uncompressed` / `spriteBorder (16,16,16,16)`, строит всю иерархию UI в `Assets/Scenes/Main.unity` (включая `StaffRosterPanel` на 10 сотрудников) и связывает все поля `TauDay01Controller` в Inspector.

5. **URP, Главное меню, 3 сложности, Звук/Голоса, Русские метрики и Карта ТАУ:**
   - Подключён `com.unity.render-pipelines.universal` (`17.5.0`) + `Assets/Settings/UniversalRP.asset` & `Renderer2D.asset` (из `TAOM2D`) для устранения предупреждения о deprecated Built-in Render Pipeline.
   - Добавлен `TauAudioManager.cs`: фоновая музыка меню (`bgm_menu.wav`), музыка кабинета (`bgm_office.wav`), звук клика (`sfx_click.wav`) и **10 уникальных голосов** (`Assets/Audio/Voices/voice_*.wav`) для каждого сотрудника/посетителя.
   - Добавлено главное меню (`MainMenuPanel`) с **3 режимами сложности** (`Спокойный`, `Обычный`, `Кризис`), настройками звука (`Master`, `Music`, `Voices`) и выходом.
   - Показатели `Q/S/M/E/R` переведены на понятный русский язык (`Качество`, `Студенты`, `Сотрудники`, `Партнёры`, `Репутация` + подробная расшифровка в отчёте).
   - Добавлена интерактивная **«Карта кампуса ТАУ»** (`CampusMapPanel` + `tau_campus_map.png`): корпуса **A, B, C, E**, этажи **1–3**, по **6 кабинетов** на каждом этаже (`A-101..A-106`, ..., `E-301..E-306`, с подсветкой спорной `B-204 / Л-204`).

6. **Нарезка спрайт-листов (Sprite Editor), Pixel Perfect (320×180), Point Filtering и Sprite Atlas:**
   - `Assets/Art/World/office_world_320x180.png` — нативный 320×180 фон мира кабинета (`OfficeWorldRoot`).
   - `Assets/Art/Props/office_props_sheet.png` — нарезается через `SpriteDataProviderFactories` на 6 отдельных пропсов (`prop_desk`, `prop_lamp`, `prop_folder`, `prop_clock`, `prop_plant`, `prop_bookshelf`), размещённых в 2D-мире 320×180.
   - `Assets/Art/Documents/doc_templates_sheet.png` — нарезается на 3 уникальных бланка (`doc01_procurement_blank`, `doc02_student_proposal_blank`, `doc03_partner_letter_blank`, 192×240), динамически подставляемых на `RightDocumentPanel`.
   - `Assets/Art/UI/hud_icons_sheet.png` — нарезается на 12 иконок 16×16 (`icon_budget`, `icon_calendar`, ...).
   - `Main Camera` оснащена `PixelPerfectCamera` (`320×180`, `assetsPPU = 1`, `CropFrame.Letterbox`), все текстуры используют `FilterMode.Point` и `Uncompressed`, включён `m_SpritePackerMode: 5` и собирается `Assets/Art/TAU_MasterAtlas.spriteatlas`.

## 2. Проверка

- `dotnet` (Unity SDK): `TAU.Core.GoldenRunner` (5/5 PASS), `NpcConditionGolden` (3/3 PASS).
- `Unity -batchmode -executeMethod TAU.Editor.TauSceneBuilder.BuildDay01SceneBatch`: `EXIT=0`, без ошибок компиляции (`TAU.Core.dll`, `TAU.Npc.dll`, `TAU.Presentation.dll` собраны).

## 3. Следующие шаги

- Переход к Дню 02+ и подключению `Runtime/Npc/EventConditionEvaluator` + отложенных событий (`ADR_C0_002_DUE_EVENTS`).
- Подключение озвучки/звуков печати и кликов.
- Интеграция Save/Load (`docs/SAVE_SPEC.md`).

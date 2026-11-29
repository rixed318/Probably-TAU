using System.Collections.Generic;
using System.IO;
using TAU.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace TAU.Editor
{
    public static class TauSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string AtlasPath = "Assets/Art/TAU_MasterAtlas.spriteatlas";

        [MenuItem("TAU/Rebuild Day 01 Scene")]
        public static void BuildDay01SceneMenu()
        {
            BuildDay01Scene();
            Debug.Log("[TAU] Rebuilt Assets/Scenes/Main.unity with PixelPerfect (320x180), Sprite Slicing, Point Filtering, SpriteAtlas, URP, Audio, and TAU Map.");
        }

        public static void BuildDay01SceneBatch()
        {
            BuildDay01Scene();
            AssetDatabase.SaveAssets();
        }

        public static void BuildDay01Scene()
        {
            ConfigureSpritesAndPipeline();
            SliceSpriteSheets();
            BuildOrUpdateSpriteAtlas();

            if (!Directory.Exists("Assets/Scenes"))
                Directory.CreateDirectory("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Pixel Perfect Camera (320x180 logical world)
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 90f;
            cam.backgroundColor = Hex("#0B1917");
            cam.clearFlags = CameraClearFlags.SolidColor;
            var ppc = camGo.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = 1;
            ppc.refResolutionX = 320;
            ppc.refResolutionY = 180;
            ppc.cropFrame = PixelPerfectCamera.CropFrame.Letterbox;
            camGo.AddComponent<AudioListener>();

            // 320x180 Pixel-Art Office World Stage
            var worldRoot = new GameObject("OfficeWorldRoot");
            CreateWorldSprite("OfficeWall", worldRoot.transform, LoadSprite("Assets/Art/World/office_world_320x180.png"), Vector3.zero, 0);

            var props = LoadSubSprites("Assets/Art/Props/office_props_sheet.png");
            CreateWorldSprite("PropBookshelf", worldRoot.transform, GetSub(props, "prop_bookshelf"), new Vector3(110f, 10f, 0f), 10);
            CreateWorldSprite("PropPlant", worldRoot.transform, GetSub(props, "prop_plant"), new Vector3(54f, -2f, 0f), 12);
            CreateWorldSprite("PropClock", worldRoot.transform, GetSub(props, "prop_clock"), new Vector3(-46f, 56f, 0f), 12);
            CreateWorldSprite("PropDesk", worldRoot.transform, GetSub(props, "prop_desk"), new Vector3(0f, -67f, 0f), 20);
            CreateWorldSprite("PropLamp", worldRoot.transform, GetSub(props, "prop_lamp"), new Vector3(-124f, -34f, 0f), 25);
            CreateWorldSprite("PropFolder", worldRoot.transform, GetSub(props, "prop_folder"), new Vector3(0f, -58f, 0f), 26);

            // EventSystem (New Input System)
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // Canvas (scales cleanly for both PC 16:9 and Android screens)
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            Sprite panelDark = LoadSprite("Assets/Art/UI/panel_dark_frame.png");
            Sprite panelPaper = LoadSprite("Assets/Art/UI/panel_paper_frame.png");
            Sprite panelDlg = LoadSprite("Assets/Art/UI/panel_dialogue_frame.png");
            Sprite queueSprite = LoadSprite("Assets/Art/UI/btn_queue_card.png");
            Sprite endDaySprite = LoadSprite("Assets/Art/UI/btn_end_day.png");
            Sprite staffSprite = LoadSprite("Assets/Art/UI/btn_staff_roster.png");
            Sprite dlgNextSprite = LoadSprite("Assets/Art/UI/btn_dialogue_next.png");
            Sprite inspectSprite = LoadSprite("Assets/Art/UI/btn_inspect.png");
            Sprite approveSprite = LoadSprite("Assets/Art/UI/btn_choice_approve.png");
            Sprite altSprite = LoadSprite("Assets/Art/UI/btn_choice_alt.png");
            Sprite rejectSprite = LoadSprite("Assets/Art/UI/btn_choice_reject.png");
            Sprite restartSprite = LoadSprite("Assets/Art/UI/btn_restart.png");

            var icons = LoadSubSprites("Assets/Art/UI/hud_icons_sheet.png");
            var docTemplates = LoadSubSprites("Assets/Art/Documents/doc_templates_sheet.png");
            Sprite doc01Sprite = GetSub(docTemplates, "doc01_procurement_blank");
            Sprite doc02Sprite = GetSub(docTemplates, "doc02_student_proposal_blank");
            Sprite doc03Sprite = GetSub(docTemplates, "doc03_partner_letter_blank");

            // ==================== GAMEPLAY ROOT ====================
            var gameplayRoot = new GameObject("GameplayRoot");
            gameplayRoot.transform.SetParent(canvasGo.transform, false);
            StretchFull(gameplayRoot.AddComponent<RectTransform>());

            // Top HUD
            var hudPanel = CreatePanel("TopHUD", gameplayRoot.transform, panelDark, Color.white);
            SetRect(hudPanel.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -84f), new Vector2(-24f, -16f));

            var calIcon = CreateImage("CalendarIcon", hudPanel.transform, GetSub(icons, "icon_calendar"), Color.white, Image.Type.Simple);
            SetRect(calIcon.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, -14f), new Vector2(46f, 14f));
            var hudDay = CreateText("DayText", hudPanel.transform, uiFont, 21, TextAnchor.MiddleLeft, Hex("#C6A36C"), "ДЕНЬ 01");
            SetRect(hudDay.rectTransform, new Vector2(0f, 0f), new Vector2(0.16f, 1f), new Vector2(54f, 0f), Vector2.zero);

            var budgetIcon = CreateImage("BudgetIcon", hudPanel.transform, GetSub(icons, "icon_budget"), Color.white, Image.Type.Simple);
            SetRect(budgetIcon.GetComponent<RectTransform>(), new Vector2(0.16f, 0.5f), new Vector2(0.16f, 0.5f), new Vector2(0f, -14f), new Vector2(28f, 14f));
            var hudBudget = CreateText("BudgetText", hudPanel.transform, uiFont, 21, TextAnchor.MiddleLeft, Hex("#EDE2C9"), "Бюджет: 2 000 000 ₽");
            SetRect(hudBudget.rectTransform, new Vector2(0.16f, 0f), new Vector2(0.35f, 1f), new Vector2(34f, 0f), Vector2.zero);

            var hudMetrics = CreateText("MetricsText", hudPanel.transform, uiFont, 18, TextAnchor.MiddleCenter, Hex("#85BA9B"), "Качество:52  Студенты:48  Сотрудники:50  Партнёры:45  Репутация:47");
            SetRect(hudMetrics.rectTransform, new Vector2(0.35f, 0f), new Vector2(0.73f, 1f), Vector2.zero, Vector2.zero);

            var hudInspections = CreateText("InspectionsText", hudPanel.transform, uiFont, 18, TextAnchor.MiddleCenter, Hex("#EDE2C9"), "Проверки: 2/2");
            SetRect(hudInspections.rectTransform, new Vector2(0.73f, 0f), new Vector2(0.83f, 1f), Vector2.zero, Vector2.zero);

            var (hudMapBtn, _) = CreateSpriteButton("HudMapButton", hudPanel.transform, uiFont, staffSprite, "Карта", Hex("#EDE2C9"), 16);
            SetRect(hudMapBtn.GetComponent<RectTransform>(), new Vector2(0.835f, 0.14f), new Vector2(0.89f, 0.86f), Vector2.zero, Vector2.zero);

            var (hudAudioBtn, _) = CreateSpriteButton("HudAudioButton", hudPanel.transform, uiFont, dlgNextSprite, "Звук", Hex("#EDE2C9"), 16);
            SetRect(hudAudioBtn.GetComponent<RectTransform>(), new Vector2(0.895f, 0.14f), new Vector2(0.945f, 0.86f), Vector2.zero, Vector2.zero);

            var (hudMenuBtn, _) = CreateSpriteButton("HudMenuButton", hudPanel.transform, uiFont, rejectSprite, "Меню", Hex("#F7EFDF"), 16);
            SetRect(hudMenuBtn.GetComponent<RectTransform>(), new Vector2(0.95f, 0.14f), new Vector2(0.99f, 0.86f), Vector2.zero, Vector2.zero);

            // Left Queue Panel
            var queuePanel = CreatePanel("LeftQueuePanel", gameplayRoot.transform, panelDark, Color.white);
            SetRect(queuePanel.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(24f, 24f), new Vector2(360f, -104f));

            var queueTitle = CreateText("QueueTitle", queuePanel.transform, uiFont, 24, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Очередь на приём");
            SetRect(queueTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -64f), new Vector2(-20f, -16f));

            var (doc1Btn, doc1Txt) = CreateSpriteButton("Doc01Button", queuePanel.transform, uiFont, queueSprite, "DOC-01\nИрина Корнеева", Hex("#EDE2C9"), 20);
            SetRect(doc1Btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -180f), new Vector2(-20f, -84f));

            var (doc2Btn, doc2Txt) = CreateSpriteButton("Doc02Button", queuePanel.transform, uiFont, queueSprite, "DOC-02\nДаша Полынская", Hex("#EDE2C9"), 20);
            SetRect(doc2Btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -296f), new Vector2(-20f, -200f));

            var (doc3Btn, doc3Txt) = CreateSpriteButton("Doc03Button", queuePanel.transform, uiFont, queueSprite, "DOC-03\nМарк Свиридов", Hex("#EDE2C9"), 20);
            SetRect(doc3Btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -412f), new Vector2(-20f, -316f));

            var (staffBtn, _) = CreateSpriteButton("StaffRosterButton", queuePanel.transform, uiFont, staffSprite, "Штат и кафедра (10)", Hex("#EDE2C9"), 20);
            SetRect(staffBtn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 140f), new Vector2(-20f, 212f));

            var (endDayBtn, _) = CreateSpriteButton("EndDayButton", queuePanel.transform, uiFont, endDaySprite, "Завершить день\nи открыть отчёт", Hex("#0B1917"), 22);
            SetRect(endDayBtn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 20f), new Vector2(-20f, 120f));

            // Center Stage: Talking Avatar + Dialogue Box
            var portraitGo = CreateImage("AvatarPortrait", gameplayRoot.transform, LoadSprite("Assets/Art/vera_lisina_closed.png"), Color.white, Image.Type.Simple);
            portraitGo.GetComponent<Image>().preserveAspect = true;
            SetRect(portraitGo.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340f, -80f), new Vector2(60f, 320f));
            var talkingAvatar = portraitGo.AddComponent<TalkingAvatar2D>();

            var dlgPanel = CreatePanel("DialogueBox", gameplayRoot.transform, panelDlg, Color.white);
            SetRect(dlgPanel.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(384f, 24f), new Vector2(-620f, 280f));

            var speakerName = CreateText("SpeakerName", dlgPanel.transform, uiFont, 26, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Вера Лисина");
            SetRect(speakerName.rectTransform, new Vector2(0f, 1f), new Vector2(0.65f, 1f), new Vector2(24f, -52f), new Vector2(0f, -12f));

            var speakerRole = CreateText("SpeakerRole", dlgPanel.transform, uiFont, 18, TextAnchor.MiddleRight, Hex("#85BA9B"), "Секретарь приёмной");
            SetRect(speakerRole.rectTransform, new Vector2(0.55f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(-24f, -12f));

            var dlgBody = CreateText("DialogueBody", dlgPanel.transform, uiFont, 22, TextAnchor.UpperLeft, Hex("#F7EFDF"), "");
            SetRect(dlgBody.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 74f), new Vector2(-24f, -62f));

            var (dlgNextBtn, dlgNextTxt) = CreateSpriteButton("DialogueNextButton", dlgPanel.transform, uiFont, dlgNextSprite, "Далее ▸", Hex("#EDE2C9"), 20);
            SetRect(dlgNextBtn.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-300f, 16f), new Vector2(-20f, 64f));

            // Right Document Panel (backed by sliced 192x240 document template!)
            var docPanel = CreatePanel("RightDocumentPanel", gameplayRoot.transform, doc01Sprite != null ? doc01Sprite : panelPaper, Color.white);
            SetRect(docPanel.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-596f, 24f), new Vector2(-24f, -104f));

            var docTitle = CreateText("DocTitle", docPanel.transform, uiFont, 23, TextAnchor.UpperLeft, Hex("#263E36"), "Документ");
            SetRect(docTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -126f), new Vector2(-28f, -66f));

            var docDetails = CreateText("DocDetails", docPanel.transform, uiFont, 19, TextAnchor.UpperLeft, Hex("#263E36"), "");
            SetRect(docDetails.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -290f), new Vector2(-28f, -130f));

            var (inspectBtn, _) = CreateSpriteButton("InspectButton", docPanel.transform, uiFont, inspectSprite, "Проверить сведения (бесплатно)", Hex("#0B1917"), 20);
            SetRect(inspectBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -356f), new Vector2(-28f, -300f));

            var inspectRes = CreateText("InspectionResult", docPanel.transform, uiFont, 18, TextAnchor.UpperLeft, Hex("#193A31"), "");
            SetRect(inspectRes.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -470f), new Vector2(-28f, -366f));

            var (ch1Btn, ch1Txt) = CreateSpriteButton("Choice1Button", docPanel.transform, uiFont, approveSprite, "Выбор 1", Hex("#F7EFDF"), 18);
            SetRect(ch1Btn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(28f, 224f), new Vector2(-28f, 294f));

            var (ch2Btn, ch2Txt) = CreateSpriteButton("Choice2Button", docPanel.transform, uiFont, altSprite, "Выбор 2", Hex("#F7EFDF"), 18);
            SetRect(ch2Btn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(28f, 134f), new Vector2(-28f, 204f));

            var (ch3Btn, ch3Txt) = CreateSpriteButton("Choice3Button", docPanel.transform, uiFont, rejectSprite, "Выбор 3", Hex("#F7EFDF"), 18);
            SetRect(ch3Btn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(28f, 44f), new Vector2(-28f, 114f));

            // Staff Roster Overlay
            var staffPanel = CreatePanel("StaffRosterPanel", gameplayRoot.transform, panelDark, Color.white);
            SetRect(staffPanel.GetComponent<RectTransform>(), new Vector2(0.18f, 0.12f), new Vector2(0.82f, 0.88f), Vector2.zero, Vector2.zero);

            var staffTitle = CreateText("StaffRosterTitle", staffPanel.transform, uiFont, 24, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Преподавательский состав и работники ТАУ (нажмите для реплики)");
            SetRect(staffTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0.84f, 1f), new Vector2(28f, -68f), new Vector2(0f, -16f));

            var (closeStaffBtn, _) = CreateSpriteButton("CloseStaffRosterButton", staffPanel.transform, uiFont, rejectSprite, "Закрыть", Hex("#F7EFDF"), 18);
            SetRect(closeStaffBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-170f, -66f), new Vector2(-24f, -18f));

            var staffBtns = new Button[10];
            var staffTxts = new Text[10];
            for (int i = 0; i < 10; i++)
            {
                int col = i % 2;
                int row = i / 2;
                float xMin = col == 0 ? 0.03f : 0.51f;
                float xMax = col == 0 ? 0.49f : 0.97f;
                float yMax = 0.84f - row * 0.16f;
                float yMin = yMax - 0.135f;
                var (sb, st) = CreateSpriteButton($"StaffMember_{i + 1}", staffPanel.transform, uiFont, queueSprite, $"Сотрудник {i + 1}", Hex("#EDE2C9"), 18);
                st.supportRichText = true;
                SetRect(sb.GetComponent<RectTransform>(), new Vector2(xMin, yMin), new Vector2(xMax, yMax), Vector2.zero, Vector2.zero);
                staffBtns[i] = sb;
                staffTxts[i] = st;
            }
            staffPanel.SetActive(false);

            // End-of-Day Report Overlay
            var reportPanel = CreatePanel("EndDayReportPanel", gameplayRoot.transform, panelDlg, Color.white);
            SetRect(reportPanel.GetComponent<RectTransform>(), new Vector2(0.12f, 0.08f), new Vector2(0.88f, 0.92f), Vector2.zero, Vector2.zero);

            var reportBody = CreateText("ReportBody", reportPanel.transform, uiFont, 21, TextAnchor.UpperLeft, Hex("#F7EFDF"), "");
            reportBody.supportRichText = true;
            SetRect(reportBody.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(40f, 110f), new Vector2(-40f, -36f));

            var (restartBtn, _) = CreateSpriteButton("RestartButton", reportPanel.transform, uiFont, restartSprite, "Начать День 01 заново", Hex("#0B1917"), 20);
            SetRect(restartBtn.GetComponent<RectTransform>(), new Vector2(0.16f, 0f), new Vector2(0.48f, 0f), new Vector2(0f, 24f), new Vector2(0f, 88f));

            var (reportMenuBtn, _) = CreateSpriteButton("ReportToMenuButton", reportPanel.transform, uiFont, staffSprite, "В главное меню", Hex("#EDE2C9"), 20);
            SetRect(reportMenuBtn.GetComponent<RectTransform>(), new Vector2(0.52f, 0f), new Vector2(0.84f, 0f), new Vector2(0f, 24f), new Vector2(0f, 88f));
            reportPanel.SetActive(false);

            // ==================== MAIN MENU PANEL ====================
            var mainMenuPanel = CreatePanel("MainMenuPanel", canvasGo.transform, panelDark, new Color(1f, 1f, 1f, 0.95f));
            SetRect(mainMenuPanel.GetComponent<RectTransform>(), new Vector2(0.20f, 0.10f), new Vector2(0.80f, 0.90f), Vector2.zero, Vector2.zero);

            var mmTitle = CreateText("MenuTitle", mainMenuPanel.transform, uiFont, 42, TextAnchor.MiddleCenter, Hex("#C6A36C"), "ТАУ: ПРЕЗИДЕНТ АКАДЕМИИ");
            SetRect(mmTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -96f), new Vector2(-24f, -24f));

            var mmSub = CreateText("MenuSubtitle", mainMenuPanel.transform, uiFont, 20, TextAnchor.MiddleCenter, Hex("#EDE2C9"), "Управленческий симулятор · Тольяттинская академия управления");
            SetRect(mmSub.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -138f), new Vector2(-24f, -96f));

            var diffTitle = CreateText("DiffLabel", mainMenuPanel.transform, uiFont, 22, TextAnchor.MiddleCenter, Hex("#85BA9B"), "Выберите режим сложности:");
            SetRect(diffTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -200f), new Vector2(-24f, -156f));

            var (diffCalmBtn, _) = CreateSpriteButton("DiffCalmButton", mainMenuPanel.transform, uiFont, approveSprite, "Спокойный", Hex("#F7EFDF"), 22);
            SetRect(diffCalmBtn.GetComponent<RectTransform>(), new Vector2(0.08f, 1f), new Vector2(0.35f, 1f), new Vector2(0f, -276f), new Vector2(0f, -210f));

            var (diffNormalBtn, _) = CreateSpriteButton("DiffNormalButton", mainMenuPanel.transform, uiFont, inspectSprite, "Обычный", Hex("#0B1917"), 22);
            SetRect(diffNormalBtn.GetComponent<RectTransform>(), new Vector2(0.37f, 1f), new Vector2(0.63f, 1f), new Vector2(0f, -276f), new Vector2(0f, -210f));

            var (diffCrisisBtn, _) = CreateSpriteButton("DiffCrisisButton", mainMenuPanel.transform, uiFont, rejectSprite, "Кризис", Hex("#F7EFDF"), 22);
            SetRect(diffCrisisBtn.GetComponent<RectTransform>(), new Vector2(0.65f, 1f), new Vector2(0.92f, 1f), new Vector2(0f, -276f), new Vector2(0f, -210f));

            var diffDesc = CreateText("DiffDescription", mainMenuPanel.transform, uiFont, 20, TextAnchor.MiddleCenter, Hex("#EDE2C9"), "");
            SetRect(diffDesc.rectTransform, new Vector2(0.06f, 1f), new Vector2(0.94f, 1f), new Vector2(0f, -340f), new Vector2(0f, -284f));

            var (startBtn, _) = CreateSpriteButton("StartGameButton", mainMenuPanel.transform, uiFont, endDaySprite, "Начать рабочий день", Hex("#0B1917"), 26);
            SetRect(startBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0f), new Vector2(0.76f, 0f), new Vector2(0f, 290f), new Vector2(0f, 370f));

            var (menuMapBtn, _) = CreateSpriteButton("MenuMapButton", mainMenuPanel.transform, uiFont, staffSprite, "Карта кампуса ТАУ (A / B / C / E)", Hex("#EDE2C9"), 21);
            SetRect(menuMapBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0f), new Vector2(0.76f, 0f), new Vector2(0f, 204f), new Vector2(0f, 272f));

            var (menuAudioBtn, _) = CreateSpriteButton("MenuAudioButton", mainMenuPanel.transform, uiFont, dlgNextSprite, "Настройки звука и музыки", Hex("#EDE2C9"), 21);
            SetRect(menuAudioBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0f), new Vector2(0.76f, 0f), new Vector2(0f, 120f), new Vector2(0f, 188f));

            var (quitBtn, _) = CreateSpriteButton("QuitGameButton", mainMenuPanel.transform, uiFont, rejectSprite, "Выход", Hex("#F7EFDF"), 20);
            SetRect(quitBtn.GetComponent<RectTransform>(), new Vector2(0.34f, 0f), new Vector2(0.66f, 0f), new Vector2(0f, 36f), new Vector2(0f, 100f));

            // ==================== AUDIO SETTINGS PANEL ====================
            var audioPanel = CreatePanel("AudioSettingsPanel", canvasGo.transform, panelDlg, Color.white);
            SetRect(audioPanel.GetComponent<RectTransform>(), new Vector2(0.25f, 0.22f), new Vector2(0.75f, 0.78f), Vector2.zero, Vector2.zero);

            var audioTitle = CreateText("AudioTitle", audioPanel.transform, uiFont, 30, TextAnchor.MiddleCenter, Hex("#C6A36C"), "Настройки звука");
            SetRect(audioTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -72f), new Vector2(-20f, -20f));

            var (masterSlider, masterVal) = CreateSliderRow("MasterVolumeRow", audioPanel.transform, uiFont, "Общая громкость", 0.76f);
            var (musicSlider, musicVal) = CreateSliderRow("MusicVolumeRow", audioPanel.transform, uiFont, "Фоновая музыка", 0.56f);
            var (voiceSlider, voiceVal) = CreateSliderRow("VoiceVolumeRow", audioPanel.transform, uiFont, "Голоса и эффекты", 0.36f);

            var (closeAudioBtn, _) = CreateSpriteButton("CloseAudioButton", audioPanel.transform, uiFont, endDaySprite, "Готово", Hex("#0B1917"), 22);
            SetRect(closeAudioBtn.GetComponent<RectTransform>(), new Vector2(0.32f, 0f), new Vector2(0.68f, 0f), new Vector2(0f, 28f), new Vector2(0f, 92f));
            audioPanel.SetActive(false);

            // ==================== CAMPUS MAP PANEL ====================
            var mapPanel = CreatePanel("CampusMapPanel", canvasGo.transform, panelDark, Color.white);
            SetRect(mapPanel.GetComponent<RectTransform>(), new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.92f), Vector2.zero, Vector2.zero);

            var mapTitle = CreateText("CampusMapTitle", mapPanel.transform, uiFont, 28, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Карта кампуса ТАУ · Корпуса A, B, C, E (этажи 1–3, по 6 кабинетов)");
            SetRect(mapTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0.84f, 1f), new Vector2(28f, -68f), new Vector2(0f, -16f));

            var (closeMapBtn, _) = CreateSpriteButton("CloseCampusMapButton", mapPanel.transform, uiFont, rejectSprite, "Закрыть", Hex("#F7EFDF"), 18);
            SetRect(closeMapBtn.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-170f, -66f), new Vector2(-24f, -18f));

            var mapPreview = CreateImage("CampusMapImage", mapPanel.transform, LoadSprite("Assets/Art/tau_campus_map.png"), Color.white, Image.Type.Simple);
            mapPreview.GetComponent<Image>().preserveAspect = true;
            SetRect(mapPreview.GetComponent<RectTransform>(), new Vector2(0.02f, 0.30f), new Vector2(0.46f, 0.86f), Vector2.zero, Vector2.zero);

            var bBtns = new Button[4];
            string[] bLabels = { "Корпус A", "Корпус B", "Корпус C", "Корпус E" };
            for (int i = 0; i < 4; i++)
            {
                float x0 = 0.48f + i * 0.125f;
                var (bb, _) = CreateSpriteButton($"Building_{bLabels[i]}", mapPanel.transform, uiFont, staffSprite, bLabels[i], Hex("#EDE2C9"), 18);
                SetRect(bb.GetComponent<RectTransform>(), new Vector2(x0, 0.78f), new Vector2(x0 + 0.115f, 0.87f), Vector2.zero, Vector2.zero);
                bBtns[i] = bb;
            }

            var fBtns = new Button[3];
            for (int i = 0; i < 3; i++)
            {
                float x0 = 0.48f + i * 0.165f;
                var (fb, _) = CreateSpriteButton($"Floor_{i + 1}", mapPanel.transform, uiFont, dlgNextSprite, $"{i + 1} этаж", Hex("#EDE2C9"), 18);
                SetRect(fb.GetComponent<RectTransform>(), new Vector2(x0, 0.67f), new Vector2(x0 + 0.15f, 0.75f), Vector2.zero, Vector2.zero);
                fBtns[i] = fb;
            }

            var rBtns = new Button[6];
            var rTxts = new Text[6];
            for (int i = 0; i < 6; i++)
            {
                int col = i % 2;
                int row = i / 2;
                float x0 = col == 0 ? 0.48f : 0.73f;
                float x1 = col == 0 ? 0.71f : 0.96f;
                float y1 = 0.63f - row * 0.12f;
                float y0 = y1 - 0.10f;
                var (rb, rt) = CreateSpriteButton($"Room_{i + 1}", mapPanel.transform, uiFont, queueSprite, $"Кабинет {i + 1}", Hex("#EDE2C9"), 17);
                rt.supportRichText = true;
                SetRect(rb.GetComponent<RectTransform>(), new Vector2(x0, y0), new Vector2(x1, y1), Vector2.zero, Vector2.zero);
                rBtns[i] = rb;
                rTxts[i] = rt;
            }

            var campusInfo = CreateText("CampusInfoText", mapPanel.transform, uiFont, 20, TextAnchor.UpperLeft, Hex("#F7EFDF"), "");
            campusInfo.supportRichText = true;
            SetRect(campusInfo.rectTransform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.27f), Vector2.zero, Vector2.zero);
            mapPanel.SetActive(false);

            // ==================== AUDIO MANAGER ====================
            var audioGo = new GameObject("TauAudioManager");
            var audioMgr = audioGo.AddComponent<TauAudioManager>();
            var audioSo = new SerializedObject(audioMgr);
            audioSo.FindProperty("bgmMenu").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/bgm_menu.wav");
            audioSo.FindProperty("bgmOffice").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/bgm_office.wav");
            audioSo.FindProperty("sfxClick").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_click.wav");

            string[] ids = { "vera", "irina", "dasha", "mark", "oleg", "elena", "sergey", "natalia", "viktor", "anna" };
            float[] pitches = { 1.02f, 0.98f, 1.08f, 0.95f, 0.92f, 1.00f, 0.96f, 0.99f, 0.90f, 1.05f };
            var voicesProp = audioSo.FindProperty("characterVoices");
            voicesProp.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
            {
                var elem = voicesProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("id").stringValue = ids[i];
                elem.FindPropertyRelative("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/Voices/voice_{ids[i]}.wav");
                elem.FindPropertyRelative("basePitch").floatValue = pitches[i];
            }
            audioSo.ApplyModifiedPropertiesWithoutUndo();

            // ==================== CONTROLLER ====================
            var ctrlGo = new GameObject("TauDay01Controller");
            var ctrl = ctrlGo.AddComponent<TauDay01Controller>();
            var so = new SerializedObject(ctrl);
            so.FindProperty("audioManager").objectReferenceValue = audioMgr;
            so.FindProperty("mainMenuPanel").objectReferenceValue = mainMenuPanel;
            so.FindProperty("startGameButton").objectReferenceValue = startBtn;
            so.FindProperty("menuAudioButton").objectReferenceValue = menuAudioBtn;
            so.FindProperty("menuMapButton").objectReferenceValue = menuMapBtn;
            so.FindProperty("quitGameButton").objectReferenceValue = quitBtn;
            so.FindProperty("diffCalmButton").objectReferenceValue = diffCalmBtn;
            so.FindProperty("diffNormalButton").objectReferenceValue = diffNormalBtn;
            so.FindProperty("diffCrisisButton").objectReferenceValue = diffCrisisBtn;
            so.FindProperty("difficultyDescriptionText").objectReferenceValue = diffDesc;

            so.FindProperty("audioSettingsPanel").objectReferenceValue = audioPanel;
            so.FindProperty("masterVolumeSlider").objectReferenceValue = masterSlider;
            so.FindProperty("musicVolumeSlider").objectReferenceValue = musicSlider;
            so.FindProperty("voiceVolumeSlider").objectReferenceValue = voiceSlider;
            so.FindProperty("masterVolumeValueText").objectReferenceValue = masterVal;
            so.FindProperty("musicVolumeValueText").objectReferenceValue = musicVal;
            so.FindProperty("voiceVolumeValueText").objectReferenceValue = voiceVal;
            so.FindProperty("closeAudioSettingsButton").objectReferenceValue = closeAudioBtn;

            so.FindProperty("campusMapPanel").objectReferenceValue = mapPanel;
            so.FindProperty("closeCampusMapButton").objectReferenceValue = closeMapBtn;
            SetObjectArray(so.FindProperty("buildingButtons"), bBtns);
            SetObjectArray(so.FindProperty("floorButtons"), fBtns);
            SetObjectArray(so.FindProperty("roomButtons"), rBtns);
            SetObjectArray(so.FindProperty("roomButtonTexts"), rTxts);
            so.FindProperty("campusInfoText").objectReferenceValue = campusInfo;

            so.FindProperty("gameplayRoot").objectReferenceValue = gameplayRoot;
            so.FindProperty("avatar").objectReferenceValue = talkingAvatar;
            so.FindProperty("hudDayText").objectReferenceValue = hudDay;
            so.FindProperty("hudBudgetText").objectReferenceValue = hudBudget;
            so.FindProperty("hudMetricsText").objectReferenceValue = hudMetrics;
            so.FindProperty("hudInspectionsText").objectReferenceValue = hudInspections;
            so.FindProperty("hudMapButton").objectReferenceValue = hudMapBtn;
            so.FindProperty("hudAudioButton").objectReferenceValue = hudAudioBtn;
            so.FindProperty("hudMenuButton").objectReferenceValue = hudMenuBtn;
            so.FindProperty("speakerNameText").objectReferenceValue = speakerName;
            so.FindProperty("speakerRoleText").objectReferenceValue = speakerRole;
            so.FindProperty("dialogueBodyText").objectReferenceValue = dlgBody;
            so.FindProperty("dialogueNextButton").objectReferenceValue = dlgNextBtn;
            so.FindProperty("dialogueNextLabel").objectReferenceValue = dlgNextTxt;
            so.FindProperty("doc01Button").objectReferenceValue = doc1Btn;
            so.FindProperty("doc01ButtonText").objectReferenceValue = doc1Txt;
            so.FindProperty("doc02Button").objectReferenceValue = doc2Btn;
            so.FindProperty("doc02ButtonText").objectReferenceValue = doc2Txt;
            so.FindProperty("doc03Button").objectReferenceValue = doc3Btn;
            so.FindProperty("doc03ButtonText").objectReferenceValue = doc3Txt;
            so.FindProperty("endDayButton").objectReferenceValue = endDayBtn;
            so.FindProperty("documentPanel").objectReferenceValue = docPanel;
            so.FindProperty("documentPaperImage").objectReferenceValue = docPanel.GetComponent<Image>();
            SetObjectArray(so.FindProperty("documentTemplateSprites"), new[] { doc01Sprite, doc02Sprite, doc03Sprite });
            so.FindProperty("docTitleText").objectReferenceValue = docTitle;
            so.FindProperty("docDetailsText").objectReferenceValue = docDetails;
            so.FindProperty("inspectButton").objectReferenceValue = inspectBtn;
            so.FindProperty("inspectionResultText").objectReferenceValue = inspectRes;
            so.FindProperty("choice1Button").objectReferenceValue = ch1Btn;
            so.FindProperty("choice1Text").objectReferenceValue = ch1Txt;
            so.FindProperty("choice2Button").objectReferenceValue = ch2Btn;
            so.FindProperty("choice2Text").objectReferenceValue = ch2Txt;
            so.FindProperty("choice3Button").objectReferenceValue = ch3Btn;
            so.FindProperty("choice3Text").objectReferenceValue = ch3Txt;
            so.FindProperty("reportPanel").objectReferenceValue = reportPanel;
            so.FindProperty("reportBodyText").objectReferenceValue = reportBody;
            so.FindProperty("restartButton").objectReferenceValue = restartBtn;
            so.FindProperty("reportToMenuButton").objectReferenceValue = reportMenuBtn;
            so.FindProperty("staffRosterButton").objectReferenceValue = staffBtn;
            so.FindProperty("staffRosterPanel").objectReferenceValue = staffPanel;
            so.FindProperty("closeStaffRosterButton").objectReferenceValue = closeStaffBtn;
            SetObjectArray(so.FindProperty("staffMemberButtons"), staffBtns);
            SetObjectArray(so.FindProperty("staffMemberButtonTexts"), staffTxts);

            var portraitsProp = so.FindProperty("portraits");
            string[] prefixes =
            {
                "vera_lisina", "irina_korneeva", "dasha_polynskaya", "mark_sviridov",
                "oleg_voronov", "elena_sokolova", "sergey_melnikov", "natalia_krylova", "viktor_gromov", "anna_belova"
            };
            portraitsProp.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
            {
                var elem = portraitsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("id").stringValue = ids[i];
                elem.FindPropertyRelative("closed").objectReferenceValue = LoadSprite($"Assets/Art/{prefixes[i]}_closed.png");
                elem.FindPropertyRelative("open").objectReferenceValue = LoadSprite($"Assets/Art/{prefixes[i]}_open.png");
                elem.FindPropertyRelative("blink").objectReferenceValue = LoadSprite($"Assets/Art/{prefixes[i]}_blink.png");
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void ConfigureSpritesAndPipeline()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);

            var urpAsset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
            if (urpAsset != null)
            {
                GraphicsSettings.defaultRenderPipeline = urpAsset;
                QualitySettings.renderPipeline = urpAsset;
            }

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" });
            int configured = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                bool isSheet = path.EndsWith("_sheet.png");
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }
                var targetMode = isSheet ? SpriteImportMode.Multiple : SpriteImportMode.Single;
                if (importer.spriteImportMode != targetMode)
                {
                    importer.spriteImportMode = targetMode;
                    dirty = true;
                }
                if (importer.filterMode != FilterMode.Point)
                {
                    importer.filterMode = FilterMode.Point;
                    dirty = true;
                }
                if (importer.mipmapEnabled)
                {
                    importer.mipmapEnabled = false;
                    dirty = true;
                }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    dirty = true;
                }
                if (Mathf.Abs(importer.spritePixelsPerUnit - 1f) > 0.01f)
                {
                    importer.spritePixelsPerUnit = 1f;
                    dirty = true;
                }
                if (path.Contains("/Art/UI/") && !isSheet)
                {
                    var expectedBorder = new Vector4(16f, 16f, 16f, 16f);
                    if (importer.spriteBorder != expectedBorder)
                    {
                        importer.spriteBorder = expectedBorder;
                        dirty = true;
                    }
                }
                if (dirty)
                    importer.SaveAndReimport();
                else if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null && !isSheet)
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                configured++;
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log($"[TAU] Configured sprites: {configured}, URP active: {GraphicsSettings.defaultRenderPipeline != null}");
        }

        private static void SliceSpriteSheets()
        {
            SliceSheet("Assets/Art/Props/office_props_sheet.png", new[]
            {
                MakeRect("prop_desk", 0, 82, 192, 46),
                MakeRect("prop_lamp", 192, 80, 32, 48),
                MakeRect("prop_folder", 224, 96, 48, 32),
                MakeRect("prop_clock", 272, 104, 24, 24),
                MakeRect("prop_plant", 0, 4, 40, 68),
                MakeRect("prop_bookshelf", 48, 0, 80, 80),
            });

            SliceSheet("Assets/Art/Documents/doc_templates_sheet.png", new[]
            {
                MakeRect("doc01_procurement_blank", 0, 0, 192, 240),
                MakeRect("doc02_student_proposal_blank", 192, 0, 192, 240),
                MakeRect("doc03_partner_letter_blank", 384, 0, 192, 240),
            });

            string[] iconNames =
            {
                "icon_budget", "icon_calendar", "icon_quality", "icon_students",
                "icon_staff", "icon_employers", "icon_reputation", "icon_inspect",
                "icon_map", "icon_audio", "icon_menu", "icon_check"
            };
            var iconRects = new SpriteRect[iconNames.Length];
            for (int i = 0; i < iconNames.Length; i++)
                iconRects[i] = MakeRect(iconNames[i], i * 16, 0, 16, 16);
            SliceSheet("Assets/Art/UI/hud_icons_sheet.png", iconRects);
        }

        private static SpriteRect MakeRect(string name, float x, float y, float w, float h)
        {
            return new SpriteRect
            {
                name = name,
                spriteID = GUID.Generate(),
                rect = new Rect(x, y, w, h),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            };
        }

        private static void SliceSheet(string path, SpriteRect[] rects)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            if (provider == null) return;
            provider.InitSpriteEditorDataProvider();
            provider.SetSpriteRects(rects);
            provider.Apply();
            importer.SaveAndReimport();
        }

        private static void BuildOrUpdateSpriteAtlas()
        {
            var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(AtlasPath);
            if (atlas == null)
            {
                atlas = new SpriteAtlas();
                AssetDatabase.CreateAsset(atlas, AtlasPath);
            }
            atlas.SetPackingSettings(new SpriteAtlasPackingSettings
            {
                blockOffset = 1,
                enableRotation = false,
                enableTightPacking = false,
                padding = 2
            });
            atlas.SetTextureSettings(new SpriteAtlasTextureSettings
            {
                readable = false,
                generateMipMaps = false,
                sRGB = true,
                filterMode = FilterMode.Point
            });
            var artFolder = AssetDatabase.LoadAssetAtPath<Object>("Assets/Art");
            if (artFolder != null)
            {
                atlas.Remove(atlas.GetPackables());
                atlas.Add(new[] { artFolder });
            }
            EditorUtility.SetDirty(atlas);
            AssetDatabase.SaveAssets();
            SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);
        }

        private static void CreateWorldSprite(string name, Transform parent, Sprite sprite, Vector3 pos, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
        }

        private static Dictionary<string, Sprite> LoadSubSprites(string path)
        {
            var dict = new Dictionary<string, Sprite>();
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
                if (obj is Sprite sp) dict[sp.name] = sp;
            return dict;
        }

        private static Sprite GetSub(Dictionary<string, Sprite> dict, string key)
        {
            return dict.TryGetValue(key, out var sp) ? sp : null;
        }

        private static (Slider, Text) CreateSliderRow(string name, Transform parent, Font font, string title, float anchorY)
        {
            var row = new GameObject(name);
            row.transform.SetParent(parent, false);
            var rowRt = row.AddComponent<RectTransform>();
            SetRect(rowRt, new Vector2(0.08f, anchorY - 0.08f), new Vector2(0.92f, anchorY + 0.08f), Vector2.zero, Vector2.zero);

            var label = CreateText("Title", row.transform, font, 22, TextAnchor.MiddleLeft, Hex("#EDE2C9"), title);
            SetRect(label.rectTransform, new Vector2(0f, 0f), new Vector2(0.38f, 1f), Vector2.zero, Vector2.zero);

            var sliderGo = new GameObject("Slider");
            sliderGo.transform.SetParent(row.transform, false);
            var sRt = sliderGo.AddComponent<RectTransform>();
            SetRect(sRt, new Vector2(0.40f, 0.25f), new Vector2(0.84f, 0.75f), Vector2.zero, Vector2.zero);

            var bg = CreateImage("Background", sliderGo.transform, null, Hex("#193A31"), Image.Type.Simple);
            StretchFull(bg.GetComponent<RectTransform>());

            var fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(sliderGo.transform, false);
            StretchFull(fillArea.AddComponent<RectTransform>(), 4f);
            var fill = CreateImage("Fill", fillArea.transform, null, Hex("#C6A36C"), Image.Type.Simple);
            StretchFull(fill.GetComponent<RectTransform>());

            var handleArea = new GameObject("HandleArea");
            handleArea.transform.SetParent(sliderGo.transform, false);
            StretchFull(handleArea.AddComponent<RectTransform>());
            var handle = CreateImage("Handle", handleArea.transform, null, Hex("#EDE2C9"), Image.Type.Simple);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(22f, 34f);

            var slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;

            var valTxt = CreateText("Value", row.transform, font, 22, TextAnchor.MiddleRight, Hex("#85BA9B"), "90%");
            SetRect(valTxt.rectTransform, new Vector2(0.86f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);

            return (slider, valTxt);
        }

        private static void SetObjectArray<T>(SerializedProperty prop, T[] items) where T : Object
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        private static Sprite LoadSprite(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
                if (obj is Sprite sub) return sub;
            Debug.LogError($"[TAU] Failed to load Sprite at {path}");
            return null;
        }

        private static GameObject CreatePanel(string name, Transform parent, Sprite sprite, Color color)
        {
            return CreateImage(name, parent, sprite, color, sprite != null ? Image.Type.Sliced : Image.Type.Simple);
        }

        private static GameObject CreateImage(string name, Transform parent, Sprite sprite, Color color, Image.Type imageType)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = imageType;
            return go;
        }

        private static Text CreateText(string name, Transform parent, Font font, int size, TextAnchor align, Color color, string content)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = font;
            txt.fontSize = size;
            txt.alignment = align;
            txt.color = color;
            txt.text = content;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            return txt;
        }

        private static (Button, Text) CreateSpriteButton(string name, Transform parent, Font font, Sprite sprite, string label, Color fg, int fontSize)
        {
            var go = CreateImage(name, parent, sprite, Color.white, sprite != null ? Image.Type.Sliced : Image.Type.Simple);
            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.disabledColor = new Color(0.65f, 0.65f, 0.65f, 0.55f);
            btn.colors = colors;

            var txt = CreateText("Label", go.transform, font, fontSize, TextAnchor.MiddleCenter, fg, label);
            StretchFull(txt.rectTransform, 10f);
            return (btn, txt);
        }

        private static void StretchFull(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        private static void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        private static Color Hex(string hex, float alpha = 1f)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            c.a = alpha;
            return c;
        }
    }
}

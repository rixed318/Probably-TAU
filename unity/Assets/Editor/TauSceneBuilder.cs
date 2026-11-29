using System.IO;
using TAU.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TAU.Editor
{
    public static class TauSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("TAU/Rebuild Day 01 Scene")]
        public static void BuildDay01SceneMenu()
        {
            BuildDay01Scene();
            Debug.Log("[TAU] Rebuilt Assets/Scenes/Main.unity");
        }

        public static void BuildDay01SceneBatch()
        {
            BuildDay01Scene();
            AssetDatabase.SaveAssets();
        }

        public static void BuildDay01Scene()
        {
            ConfigureSprites();

            if (!Directory.Exists("Assets/Scenes"))
                Directory.CreateDirectory("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = Hex("#0B1917");
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();

            // EventSystem (New Input System)
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // Canvas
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

            // Background
            var bgGo = CreateImage("OfficeBackground", canvasGo.transform, LoadSprite("Assets/Art/office_bg.png"), Color.white, Image.Type.Simple);
            StretchFull(bgGo.GetComponent<RectTransform>());

            // Subtle vignette
            var shadeGo = CreateImage("BackdropTint", canvasGo.transform, null, new Color(0.04f, 0.10f, 0.09f, 0.25f), Image.Type.Simple);
            StretchFull(shadeGo.GetComponent<RectTransform>());

            // Top HUD
            var hudPanel = CreatePanel("TopHUD", canvasGo.transform, panelDark, Color.white);
            SetRect(hudPanel.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -84f), new Vector2(-24f, -16f));

            var hudDay = CreateText("DayText", hudPanel.transform, uiFont, 24, TextAnchor.MiddleLeft, Hex("#C6A36C"), "ДЕНЬ 01");
            SetRect(hudDay.rectTransform, new Vector2(0f, 0f), new Vector2(0.25f, 1f), new Vector2(24f, 0f), Vector2.zero);

            var hudBudget = CreateText("BudgetText", hudPanel.transform, uiFont, 26, TextAnchor.MiddleCenter, Hex("#EDE2C9"), "Бюджет: 2 000 000 ₽");
            SetRect(hudBudget.rectTransform, new Vector2(0.25f, 0f), new Vector2(0.50f, 1f), Vector2.zero, Vector2.zero);

            var hudMetrics = CreateText("MetricsText", hudPanel.transform, uiFont, 22, TextAnchor.MiddleCenter, Hex("#85BA9B"), "Q:52  S:48  M:50  E:45  R:47");
            SetRect(hudMetrics.rectTransform, new Vector2(0.50f, 0f), new Vector2(0.82f, 1f), Vector2.zero, Vector2.zero);

            var hudInspections = CreateText("InspectionsText", hudPanel.transform, uiFont, 22, TextAnchor.MiddleRight, Hex("#EDE2C9"), "Проверки: 2/2");
            SetRect(hudInspections.rectTransform, new Vector2(0.82f, 0f), new Vector2(1f, 1f), Vector2.zero, new Vector2(-24f, 0f));

            // Left Queue Panel
            var queuePanel = CreatePanel("LeftQueuePanel", canvasGo.transform, panelDark, Color.white);
            SetRect(queuePanel.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(24f, 24f), new Vector2(360f, -104f));

            var queueTitle = CreateText("QueueTitle", queuePanel.transform, uiFont, 24, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Очередь на приём");
            SetRect(queueTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -64f), new Vector2(-20f, -16f));

            Sprite queueSprite = LoadSprite("Assets/Art/UI/btn_queue_card.png");
            var (doc1Btn, doc1Txt) = CreateSpriteButton("Doc01Button", queuePanel.transform, uiFont, queueSprite, "DOC-01\nИрина Корнеева", Hex("#EDE2C9"), 20);
            SetRect(doc1Btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -180f), new Vector2(-20f, -84f));

            var (doc2Btn, doc2Txt) = CreateSpriteButton("Doc02Button", queuePanel.transform, uiFont, queueSprite, "DOC-02\nДаша Полынская", Hex("#EDE2C9"), 20);
            SetRect(doc2Btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -296f), new Vector2(-20f, -200f));

            var (doc3Btn, doc3Txt) = CreateSpriteButton("Doc03Button", queuePanel.transform, uiFont, queueSprite, "DOC-03\nМарк Свиридов", Hex("#EDE2C9"), 20);
            SetRect(doc3Btn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -412f), new Vector2(-20f, -316f));

            var (staffBtn, _) = CreateSpriteButton("StaffRosterButton", queuePanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_staff_roster.png"), "Штат и кафедра (10)", Hex("#EDE2C9"), 20);
            SetRect(staffBtn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 140f), new Vector2(-20f, 212f));

            var (endDayBtn, _) = CreateSpriteButton("EndDayButton", queuePanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_end_day.png"), "Завершить день\nи открыть отчёт", Hex("#0B1917"), 22);
            SetRect(endDayBtn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 20f), new Vector2(-20f, 120f));

            // Center Stage: Talking Avatar + Dialogue Box
            var portraitGo = CreateImage("AvatarPortrait", canvasGo.transform, LoadSprite("Assets/Art/vera_lisina_closed.png"), Color.white, Image.Type.Simple);
            portraitGo.GetComponent<Image>().preserveAspect = true;
            SetRect(portraitGo.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340f, -80f), new Vector2(60f, 320f));
            var talkingAvatar = portraitGo.AddComponent<TalkingAvatar2D>();

            var dlgPanel = CreatePanel("DialogueBox", canvasGo.transform, panelDlg, Color.white);
            SetRect(dlgPanel.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(384f, 24f), new Vector2(-620f, 280f));

            var speakerName = CreateText("SpeakerName", dlgPanel.transform, uiFont, 26, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Вера Лисина");
            SetRect(speakerName.rectTransform, new Vector2(0f, 1f), new Vector2(0.65f, 1f), new Vector2(24f, -52f), new Vector2(0f, -12f));

            var speakerRole = CreateText("SpeakerRole", dlgPanel.transform, uiFont, 18, TextAnchor.MiddleRight, Hex("#85BA9B"), "Секретарь приёмной");
            SetRect(speakerRole.rectTransform, new Vector2(0.55f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(-24f, -12f));

            var dlgBody = CreateText("DialogueBody", dlgPanel.transform, uiFont, 22, TextAnchor.UpperLeft, Hex("#F7EFDF"), "");
            SetRect(dlgBody.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(24f, 74f), new Vector2(-24f, -62f));

            var (dlgNextBtn, dlgNextTxt) = CreateSpriteButton("DialogueNextButton", dlgPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_dialogue_next.png"), "Далее ▸", Hex("#EDE2C9"), 20);
            SetRect(dlgNextBtn.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-300f, 16f), new Vector2(-20f, 64f));

            // Right Document Panel
            var docPanel = CreatePanel("RightDocumentPanel", canvasGo.transform, panelPaper, Color.white);
            SetRect(docPanel.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-596f, 24f), new Vector2(-24f, -104f));

            var docTitle = CreateText("DocTitle", docPanel.transform, uiFont, 24, TextAnchor.UpperLeft, Hex("#263E36"), "Документ");
            SetRect(docTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -84f), new Vector2(-24f, -20f));

            var docDetails = CreateText("DocDetails", docPanel.transform, uiFont, 20, TextAnchor.UpperLeft, Hex("#263E36"), "");
            SetRect(docDetails.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -260f), new Vector2(-24f, -92f));

            var (inspectBtn, _) = CreateSpriteButton("InspectButton", docPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_inspect.png"), "Проверить сведения (бесплатно)", Hex("#0B1917"), 20);
            SetRect(inspectBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -330f), new Vector2(-24f, -274f));

            var inspectRes = CreateText("InspectionResult", docPanel.transform, uiFont, 19, TextAnchor.UpperLeft, Hex("#193A31"), "");
            SetRect(inspectRes.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -450f), new Vector2(-24f, -342f));

            var (ch1Btn, ch1Txt) = CreateSpriteButton("Choice1Button", docPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_choice_approve.png"), "Выбор 1", Hex("#F7EFDF"), 19);
            SetRect(ch1Btn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(24f, 224f), new Vector2(-24f, 294f));

            var (ch2Btn, ch2Txt) = CreateSpriteButton("Choice2Button", docPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_choice_alt.png"), "Выбор 2", Hex("#F7EFDF"), 19);
            SetRect(ch2Btn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(24f, 134f), new Vector2(-24f, 204f));

            var (ch3Btn, ch3Txt) = CreateSpriteButton("Choice3Button", docPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_choice_reject.png"), "Выбор 3", Hex("#F7EFDF"), 19);
            SetRect(ch3Btn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(24f, 44f), new Vector2(-24f, 114f));

            // Staff Roster Overlay (10 academy staff/faculty members)
            var staffPanel = CreatePanel("StaffRosterPanel", canvasGo.transform, panelDark, Color.white);
            SetRect(staffPanel.GetComponent<RectTransform>(), new Vector2(0.20f, 0.14f), new Vector2(0.80f, 0.88f), Vector2.zero, Vector2.zero);

            var staffTitle = CreateText("StaffRosterTitle", staffPanel.transform, uiFont, 26, TextAnchor.MiddleLeft, Hex("#C6A36C"), "Преподавательский состав и работники ТАУ (нажмите для реплики)");
            SetRect(staffTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0.84f, 1f), new Vector2(28f, -68f), new Vector2(0f, -16f));

            var (closeStaffBtn, _) = CreateSpriteButton("CloseStaffRosterButton", staffPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_choice_reject.png"), "Закрыть", Hex("#F7EFDF"), 18);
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
            var reportPanel = CreatePanel("EndDayReportPanel", canvasGo.transform, panelDlg, Color.white);
            SetRect(reportPanel.GetComponent<RectTransform>(), new Vector2(0.12f, 0.1f), new Vector2(0.88f, 0.9f), Vector2.zero, Vector2.zero);

            var reportBody = CreateText("ReportBody", reportPanel.transform, uiFont, 24, TextAnchor.UpperLeft, Hex("#F7EFDF"), "");
            reportBody.supportRichText = true;
            SetRect(reportBody.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(40f, 110f), new Vector2(-40f, -40f));

            var (restartBtn, _) = CreateSpriteButton("RestartButton", reportPanel.transform, uiFont, LoadSprite("Assets/Art/UI/btn_restart.png"), "Начать День 01 заново", Hex("#0B1917"), 22);
            SetRect(restartBtn.GetComponent<RectTransform>(), new Vector2(0.3f, 0f), new Vector2(0.7f, 0f), new Vector2(0f, 28f), new Vector2(0f, 92f));
            reportPanel.SetActive(false);

            // Controller GameObject
            var ctrlGo = new GameObject("TauDay01Controller");
            var ctrl = ctrlGo.AddComponent<TauDay01Controller>();
            var so = new SerializedObject(ctrl);
            so.FindProperty("avatar").objectReferenceValue = talkingAvatar;
            so.FindProperty("hudDayText").objectReferenceValue = hudDay;
            so.FindProperty("hudBudgetText").objectReferenceValue = hudBudget;
            so.FindProperty("hudMetricsText").objectReferenceValue = hudMetrics;
            so.FindProperty("hudInspectionsText").objectReferenceValue = hudInspections;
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
            so.FindProperty("staffRosterButton").objectReferenceValue = staffBtn;
            so.FindProperty("staffRosterPanel").objectReferenceValue = staffPanel;
            so.FindProperty("closeStaffRosterButton").objectReferenceValue = closeStaffBtn;

            var staffBtnsProp = so.FindProperty("staffMemberButtons");
            var staffTxtsProp = so.FindProperty("staffMemberButtonTexts");
            staffBtnsProp.arraySize = staffBtns.Length;
            staffTxtsProp.arraySize = staffTxts.Length;
            for (int i = 0; i < staffBtns.Length; i++)
            {
                staffBtnsProp.GetArrayElementAtIndex(i).objectReferenceValue = staffBtns[i];
                staffTxtsProp.GetArrayElementAtIndex(i).objectReferenceValue = staffTxts[i];
            }

            var portraitsProp = so.FindProperty("portraits");
            string[] ids = { "vera", "irina", "dasha", "mark", "oleg", "elena", "sergey", "natalia", "viktor", "anna" };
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

        private static void ConfigureSprites()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" });
            int configured = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }
                if (importer.filterMode != FilterMode.Point)
                {
                    importer.filterMode = FilterMode.Point;
                    dirty = true;
                }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    dirty = true;
                }
                if (path.Contains("/Art/UI/"))
                {
                    var expectedBorder = new Vector4(16f, 16f, 16f, 16f);
                    if (importer.spriteBorder != expectedBorder)
                    {
                        importer.spriteBorder = expectedBorder;
                        dirty = true;
                    }
                }
                if (dirty)
                {
                    importer.SaveAndReimport();
                }
                else if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null)
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                }
                configured++;
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log($"[TAU] Configured sprites: {configured}");
        }

        private static Sprite LoadSprite(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (obj is Sprite sub) return sub;
            }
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
            StretchFull(txt.rectTransform, 12f);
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

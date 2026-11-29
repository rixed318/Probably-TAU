using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TAU.President.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TAU.Presentation
{
    /// <summary>
    /// Interactive Day 01 presentation controller ("Три подписи, одна аудитория"),
    /// with Main Menu, 3 Difficulty Modes, Audio Settings, 10-Staff Roster,
    /// TAU Campus Map (Buildings A/B/C/E, floors 1-3, 6 rooms each), and TAU.Core integration.
    /// </summary>
    public sealed class TauDay01Controller : MonoBehaviour
    {
        public enum DifficultyLevel
        {
            Calm = 0,
            Normal = 1,
            Crisis = 2
        }

        [Serializable]
        public sealed class CharacterPortraitSet
        {
            public string id;
            public Sprite closed;
            public Sprite open;
            public Sprite blink;
        }

        [Header("Audio")]
        [SerializeField] private TauAudioManager audioManager;

        [Header("Main Menu")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button menuAudioButton;
        [SerializeField] private Button menuMapButton;
        [SerializeField] private Button quitGameButton;
        [SerializeField] private Button diffCalmButton;
        [SerializeField] private Button diffNormalButton;
        [SerializeField] private Button diffCrisisButton;
        [SerializeField] private Text difficultyDescriptionText;

        [Header("Audio Settings Panel")]
        [SerializeField] private GameObject audioSettingsPanel;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider voiceVolumeSlider;
        [SerializeField] private Text masterVolumeValueText;
        [SerializeField] private Text musicVolumeValueText;
        [SerializeField] private Text voiceVolumeValueText;
        [SerializeField] private Button closeAudioSettingsButton;

        [Header("Campus Map Panel (A, B, C, E)")]
        [SerializeField] private GameObject campusMapPanel;
        [SerializeField] private Button closeCampusMapButton;
        [SerializeField] private Button[] buildingButtons; // A, B, C, E
        [SerializeField] private Button[] floorButtons;    // 1, 2, 3
        [SerializeField] private Button[] roomButtons;     // 6 rooms per floor
        [SerializeField] private Text[] roomButtonTexts;
        [SerializeField] private Text campusInfoText;

        [Header("Office Gameplay Root & HUD")]
        [SerializeField] private GameObject gameplayRoot;
        [SerializeField] private TalkingAvatar2D avatar;
        [SerializeField] private Text hudDayText;
        [SerializeField] private Text hudBudgetText;
        [SerializeField] private Text hudMetricsText;
        [SerializeField] private Text hudInspectionsText;
        [SerializeField] private Button hudMapButton;
        [SerializeField] private Button hudAudioButton;
        [SerializeField] private Button hudMenuButton;

        [Header("Dialogue")]
        [SerializeField] private Text speakerNameText;
        [SerializeField] private Text speakerRoleText;
        [SerializeField] private Text dialogueBodyText;
        [SerializeField] private Button dialogueNextButton;
        [SerializeField] private Text dialogueNextLabel;

        [Header("Visitor Queue")]
        [SerializeField] private Button doc01Button;
        [SerializeField] private Text doc01ButtonText;
        [SerializeField] private Button doc02Button;
        [SerializeField] private Text doc02ButtonText;
        [SerializeField] private Button doc03Button;
        [SerializeField] private Text doc03ButtonText;
        [SerializeField] private Button endDayButton;

        [Header("Document Panel")]
        [SerializeField] private GameObject documentPanel;
        [SerializeField] private Image documentPaperImage;
        [SerializeField] private Sprite[] documentTemplateSprites;
        [SerializeField] private Text docTitleText;
        [SerializeField] private Text docDetailsText;
        [SerializeField] private Button inspectButton;
        [SerializeField] private Text inspectionResultText;
        [SerializeField] private Button choice1Button;
        [SerializeField] private Text choice1Text;
        [SerializeField] private Button choice2Button;
        [SerializeField] private Text choice2Text;
        [SerializeField] private Button choice3Button;
        [SerializeField] private Text choice3Text;

        [Header("End-of-Day Report")]
        [SerializeField] private GameObject reportPanel;
        [SerializeField] private Text reportBodyText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button reportToMenuButton;

        [Header("Staff Roster")]
        [SerializeField] private Button staffRosterButton;
        [SerializeField] private GameObject staffRosterPanel;
        [SerializeField] private Button closeStaffRosterButton;
        [SerializeField] private Button[] staffMemberButtons;
        [SerializeField] private Text[] staffMemberButtonTexts;

        [Header("Portraits")]
        [SerializeField] private CharacterPortraitSet[] portraits;

        private sealed class ChoiceSpec
        {
            public string label;
            public string commandId;
            public bool requiresInspection;
            public DocumentDecisionEffects effects;
        }

        private sealed class DocSpec
        {
            public string docId;
            public string visitorId;
            public string visitorName;
            public string visitorRole;
            public string title;
            public string summary;
            public string inspectionFact;
            public string[] dialogueLines;
            public ChoiceSpec[] choices;
        }

        private sealed class StaffMemberSpec
        {
            public string portraitId;
            public string fullName;
            public string role;
            public string quote;
        }

        private static readonly StaffMemberSpec[] StaffRoster =
        {
            new StaffMemberSpec { portraitId = "vera", fullName = "Вера Лисина", role = "Секретарь приёмной", quote = "Слежу за расписанием, очередью посетителей и сводками диспетчера." },
            new StaffMemberSpec { portraitId = "irina", fullName = "Ирина Корнеева", role = "Координатор цифровых дисциплин", quote = "Отвечаю за компьютерные классы и цифровую базу занятий." },
            new StaffMemberSpec { portraitId = "dasha", fullName = "Даша Полынская", role = "Организатор студенческих проектов", quote = "Собираю студенческие команды и готовлю показы к Дню открытых дверей." },
            new StaffMemberSpec { portraitId = "mark", fullName = "Марк Свиридов", role = "Партнёр «Пульс Инжиниринг»", quote = "Предлагаю практические кейсы и стажировки для старших курсов." },
            new StaffMemberSpec { portraitId = "oleg", fullName = "Олег Воронов", role = "Зав. кафедрой прикладной информатики", quote = "Нагрузка на преподавателей высокая, но мы готовы запускать новые модули." },
            new StaffMemberSpec { portraitId = "elena", fullName = "Елена Соколова", role = "Декан факультета управления", quote = "Главное — удержать баланс между качеством программ и сроками сессии." },
            new StaffMemberSpec { portraitId = "sergey", fullName = "Сергей Мельников", role = "Проректор по учебной работе", quote = "Любое расширение классов нужно сверять с учебным планом и аккредитацией." },
            new StaffMemberSpec { portraitId = "natalia", fullName = "Наталья Крылова", role = "Главный бухгалтер", quote = "ФОТ пятницы и обязательные платежи должны закрываться без кассовых разрывов." },
            new StaffMemberSpec { portraitId = "viktor", fullName = "Виктор Громов", role = "Комендант корпусов A/B/C/E", quote = "На каждом этаже по 6 кабинетов, а аудитория B-204 (Л-204) сегодня нарасхват!" },
            new StaffMemberSpec { portraitId = "anna", fullName = "Анна Белова", role = "Куратор проектного центра", quote = "При подтверждённом договоре помогу вывести студенческие группы на защиту." }
        };

        private static readonly string[] BuildingLetters = { "A", "B", "C", "E" };
        private static readonly string[] BuildingNames =
        {
            "Корпус A — Главный административный корпус (приёмная президента, деканат, бухгалтерия)",
            "Корпус B — Учебный корпус «Лира» (лекционные и компьютерные аудитории, здесь же спорная B-204 / Л-204)",
            "Корпус C — Проектно-аналитический корпус (коворкинги, студенческие команды и защита проектов)",
            "Корпус E — Лабораторный корпус (инженерные мастерские, серверная и партнёрские практикумы)"
        };

        private DurableGameStateSnapshot liveState;
        private readonly Dictionary<string, Day01DocumentChoice> stagedChoices = new Dictionary<string, Day01DocumentChoice>(StringComparer.Ordinal);
        private readonly HashSet<string> inspectedDocs = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> chosenLabels = new Dictionary<string, string>(StringComparer.Ordinal);

        private DifficultyLevel selectedDifficulty = DifficultyLevel.Normal;
        private int maxInspectionsForDifficulty = 2;
        private int inspectionsRemaining = 2;
        private int activeDocIndex = -1;
        private bool showingIntro = true;
        private int dialogueLineIndex;
        private string currentSpeakerId = "vera";
        private string[] currentLines = Array.Empty<string>();
        private Coroutine typingRoutine;
        private bool isTyping;

        private int mapBuildingIndex;
        private int mapFloorIndex = 1; // 0->1эт, 1->2эт, 2->3эт
        private int mapSelectedRoomIndex;

        private DocSpec[] docs;

        private void Start()
        {
            BuildDay01Content();
            WireButtons();
            SetupAudioSliders();
            SelectDifficulty(DifficultyLevel.Normal);
            ShowMainMenu();
        }

        private void BuildDay01Content()
        {
            docs = new[]
            {
                new DocSpec
                {
                    docId = "DOC-01",
                    visitorId = "irina",
                    visitorName = "Ирина Корнеева",
                    visitorRole = "Координатор цифровых дисциплин",
                    title = "DOC-01 · Закупочная заявка (IT-класс)",
                    summary = "Запрос: 35 ПК-мест на сумму 220 000 ₽.\nСлот: День 04, 14:00–17:00, корпус B («Лира»), ауд. B-204 (Л-204).\nПримечание: монтаж занимает 4 часа.",
                    inspectionFact = "Проверка плана БТИ: в B-204 (Л-204) помещается максимум 20 рабочих мест. Доступна поэтапная закупка на 20 мест за 160 000 ₽!",
                    dialogueLines = new[]
                    {
                        "Здравствуйте! У нас половина занятия уходит на вопрос, какой компьютер сегодня запустится.",
                        "Число «35 мест» я перенесла из старого шаблона. Новую схему аудитории приложила… кажется."
                    },
                    choices = new[]
                    {
                        new ChoiceSpec
                        {
                            label = "LAB-1: Согласовать 35 мест (220 000 ₽)",
                            commandId = "doc-01:lab-1",
                            effects = new DocumentDecisionEffects("LAB-1", -22000000L, 3, 0, 2, 0, 0)
                        },
                        new ChoiceSpec
                        {
                            label = "LAB-2: 20 мест поэтапно (160 000 ₽) [нужна проверка]",
                            commandId = "doc-01:lab-2",
                            requiresInspection = true,
                            effects = new DocumentDecisionEffects("LAB-2", -16000000L, 2, 0, 1, 0, 0)
                        },
                        new ChoiceSpec
                        {
                            label = "LAB-3: Вернуть на доработку (0 ₽)",
                            commandId = "doc-01:lab-3",
                            effects = new DocumentDecisionEffects("LAB-3", 0L, 0, 0, -1, 0, 0)
                        }
                    }
                },
                new DocSpec
                {
                    docId = "DOC-02",
                    visitorId = "dasha",
                    visitorName = "Даша Полынская",
                    visitorRole = "Организатор студенческих проектов",
                    title = "DOC-02 · Студенческий фестиваль работ",
                    summary = "Запрос: Фестиваль проектов перед Днём открытых дверей, 65 000 ₽.\nСлот: День 04, 14:00–17:00, ауд. B-204 / Л-204 (статус: запрос).",
                    inspectionFact = "Проверка диспетчерской: устная договорённость не является бронью. B-204 не закреплена, но есть мобильный формат в корпусе C за 35 000 ₽.",
                    dialogueLines = new[]
                    {
                        "Привет! Хотим показать абитуриентам, что у нас не только зачёты и дедлайны.",
                        "Почему B-204? Там стабильный интернет. И нам сказали, что вроде свободно… наверное."
                    },
                    choices = new[]
                    {
                        new ChoiceSpec
                        {
                            label = "STUDENT-1: Полный фестиваль в B-204 (65 000 ₽)",
                            commandId = "doc-02:student-1",
                            effects = new DocumentDecisionEffects("STUDENT-1", -6500000L, 0, 3, 0, 0, 1)
                        },
                        new ChoiceSpec
                        {
                            label = "STUDENT-2: Мобильный показ в корпусе C (35 000 ₽)",
                            commandId = "doc-02:student-2",
                            effects = new DocumentDecisionEffects("STUDENT-2", -3500000L, 0, 1, 0, 0, 0)
                        },
                        new ChoiceSpec
                        {
                            label = "STUDENT-3: Перенести без бюджета (0 ₽)",
                            commandId = "doc-02:student-3",
                            effects = new DocumentDecisionEffects("STUDENT-3", 0L, 0, -2, 0, 0, 0)
                        }
                    }
                },
                new DocSpec
                {
                    docId = "DOC-03",
                    visitorId = "mark",
                    visitorName = "Марк Свиридов",
                    visitorRole = "Представитель «Пульс Инжиниринг»",
                    title = "DOC-03 · Партнёрский практикум (8 стажировок)",
                    summary = "Оферта: практикум с реальными кейсами. Выплата 120 000 ₽ ПОСЛЕ проведения (на Дне 05, 0 ₽ сегодня).\nСлот: День 04, 14:00–17:00, B-204.",
                    inspectionFact = "Проверка приложения Б: на День 02 потребуется куратор за 40 000 ₽. Доступен дистанционный формат: куратор 25 000 ₽, доход 90 000 ₽, без B-204!",
                    dialogueLines = new[]
                    {
                        "Добрый день. Мы готовы дать реальные инженерные кейсы, а не просто логотип на баннере.",
                        "Сто двадцать тысяч поступят только после отчёта о практикуме — это зафиксировано в приложении Б."
                    },
                    choices = new[]
                    {
                        new ChoiceSpec
                        {
                            label = "PARTNER-1: Очный практикум в B-204 (0 ₽ сегодня)",
                            commandId = "doc-03:partner-1",
                            effects = new DocumentDecisionEffects("PARTNER-1", 0L, 0, 0, 0, 2, 0)
                        },
                        new ChoiceSpec
                        {
                            label = "PARTNER-2: Дистанционный практикум (0 ₽ сегодня) [нужна проверка]",
                            commandId = "doc-03:partner-2",
                            requiresInspection = true,
                            effects = new DocumentDecisionEffects("PARTNER-2", 0L, 0, 0, 0, 1, 0)
                        },
                        new ChoiceSpec
                        {
                            label = "PARTNER-3: Отклонить предложение (0 ₽)",
                            commandId = "doc-03:partner-3",
                            effects = new DocumentDecisionEffects("PARTNER-3", 0L, 0, 0, 0, -2, 0)
                        }
                    }
                }
            };
        }

        private void WireButtons()
        {
            // Main Menu
            if (startGameButton != null) startGameButton.onClick.AddListener(() => { Click(); StartOfficeGameplay(); });
            if (menuAudioButton != null) menuAudioButton.onClick.AddListener(() => { Click(); OpenAudioSettings(); });
            if (menuMapButton != null) menuMapButton.onClick.AddListener(() => { Click(); OpenCampusMap(); });
            if (quitGameButton != null) quitGameButton.onClick.AddListener(() => { Click(); Application.Quit(); });
            if (diffCalmButton != null) diffCalmButton.onClick.AddListener(() => { Click(); SelectDifficulty(DifficultyLevel.Calm); });
            if (diffNormalButton != null) diffNormalButton.onClick.AddListener(() => { Click(); SelectDifficulty(DifficultyLevel.Normal); });
            if (diffCrisisButton != null) diffCrisisButton.onClick.AddListener(() => { Click(); SelectDifficulty(DifficultyLevel.Crisis); });

            // Audio & Map Overlays
            if (closeAudioSettingsButton != null) closeAudioSettingsButton.onClick.AddListener(() => { Click(); if (audioSettingsPanel != null) audioSettingsPanel.SetActive(false); });
            if (closeCampusMapButton != null) closeCampusMapButton.onClick.AddListener(() => { Click(); if (campusMapPanel != null) campusMapPanel.SetActive(false); });
            if (hudMapButton != null) hudMapButton.onClick.AddListener(() => { Click(); OpenCampusMap(); });
            if (hudAudioButton != null) hudAudioButton.onClick.AddListener(() => { Click(); OpenAudioSettings(); });
            if (hudMenuButton != null) hudMenuButton.onClick.AddListener(() => { Click(); ShowMainMenu(); });

            // Campus Map navigation
            if (buildingButtons != null)
            {
                for (int i = 0; i < buildingButtons.Length; i++)
                {
                    int idx = i;
                    if (buildingButtons[idx] != null)
                        buildingButtons[idx].onClick.AddListener(() => { Click(); mapBuildingIndex = idx; RefreshCampusMap(); });
                }
            }
            if (floorButtons != null)
            {
                for (int i = 0; i < floorButtons.Length; i++)
                {
                    int idx = i;
                    if (floorButtons[idx] != null)
                        floorButtons[idx].onClick.AddListener(() => { Click(); mapFloorIndex = idx; RefreshCampusMap(); });
                }
            }
            if (roomButtons != null)
            {
                for (int i = 0; i < roomButtons.Length; i++)
                {
                    int idx = i;
                    if (roomButtons[idx] != null)
                        roomButtons[idx].onClick.AddListener(() => { Click(); mapSelectedRoomIndex = idx; RefreshCampusMap(); });
                }
            }

            // Office gameplay
            if (doc01Button != null) doc01Button.onClick.AddListener(() => { Click(); SelectDocument(0); });
            if (doc02Button != null) doc02Button.onClick.AddListener(() => { Click(); SelectDocument(1); });
            if (doc03Button != null) doc03Button.onClick.AddListener(() => { Click(); SelectDocument(2); });
            if (dialogueNextButton != null) dialogueNextButton.onClick.AddListener(() => { Click(); OnDialogueNext(); });
            if (inspectButton != null) inspectButton.onClick.AddListener(() => { Click(); OnInspectActiveDocument(); });
            if (choice1Button != null) choice1Button.onClick.AddListener(() => { Click(); ChooseOption(0); });
            if (choice2Button != null) choice2Button.onClick.AddListener(() => { Click(); ChooseOption(1); });
            if (choice3Button != null) choice3Button.onClick.AddListener(() => { Click(); ChooseOption(2); });
            if (endDayButton != null) endDayButton.onClick.AddListener(() => { Click(); OnEndDay(); });
            if (restartButton != null) restartButton.onClick.AddListener(() => { Click(); ResetDay01(); });
            if (reportToMenuButton != null) reportToMenuButton.onClick.AddListener(() => { Click(); ShowMainMenu(); });
            if (staffRosterButton != null) staffRosterButton.onClick.AddListener(() => { Click(); ToggleStaffRoster(); });
            if (closeStaffRosterButton != null) closeStaffRosterButton.onClick.AddListener(() =>
            {
                Click();
                if (staffRosterPanel != null) staffRosterPanel.SetActive(false);
            });
            WireStaffRosterButtons();
        }

        private void Click()
        {
            if (audioManager != null) audioManager.PlayClick();
        }

        private void SetupAudioSliders()
        {
            if (audioManager == null) return;
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.SetValueWithoutNotify(audioManager.MasterVolume);
                masterVolumeSlider.onValueChanged.AddListener(v => { audioManager.SetMasterVolume(v); UpdateAudioLabels(); });
            }
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(audioManager.MusicVolume);
                musicVolumeSlider.onValueChanged.AddListener(v => { audioManager.SetMusicVolume(v); UpdateAudioLabels(); });
            }
            if (voiceVolumeSlider != null)
            {
                voiceVolumeSlider.SetValueWithoutNotify(audioManager.VoiceVolume);
                voiceVolumeSlider.onValueChanged.AddListener(v => { audioManager.SetVoiceVolume(v); UpdateAudioLabels(); });
            }
            UpdateAudioLabels();
        }

        private void UpdateAudioLabels()
        {
            if (audioManager == null) return;
            if (masterVolumeValueText != null) masterVolumeValueText.text = $"{Mathf.RoundToInt(audioManager.MasterVolume * 100f)}%";
            if (musicVolumeValueText != null) musicVolumeValueText.text = $"{Mathf.RoundToInt(audioManager.MusicVolume * 100f)}%";
            if (voiceVolumeValueText != null) voiceVolumeValueText.text = $"{Mathf.RoundToInt(audioManager.VoiceVolume * 100f)}%";
        }

        private void SelectDifficulty(DifficultyLevel level)
        {
            selectedDifficulty = level;
            if (difficultyDescriptionText != null)
            {
                switch (level)
                {
                    case DifficultyLevel.Calm:
                        difficultyDescriptionText.text = "Режим «Спокойный»: Бюджет 2 500 000 ₽ · 3 проверки · +5 к стартовым показателям Академии";
                        break;
                    case DifficultyLevel.Crisis:
                        difficultyDescriptionText.text = "Режим «Кризис»: Бюджет 1 500 000 ₽ · 1 проверка · −5 к стартовым показателям Академии";
                        break;
                    default:
                        difficultyDescriptionText.text = "Режим «Обычный»: Бюджет 2 000 000 ₽ · 2 проверки · Сбалансированный старт";
                        break;
                }
            }
        }

        private void ShowMainMenu()
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            isTyping = false;
            if (avatar != null) avatar.SetTalking(false);

            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            if (gameplayRoot != null) gameplayRoot.SetActive(false);
            if (audioSettingsPanel != null) audioSettingsPanel.SetActive(false);
            if (campusMapPanel != null) campusMapPanel.SetActive(false);
            if (staffRosterPanel != null) staffRosterPanel.SetActive(false);
            if (reportPanel != null) reportPanel.SetActive(false);

            if (audioManager != null) audioManager.PlayMenuMusic();
        }

        private void StartOfficeGameplay()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (gameplayRoot != null) gameplayRoot.SetActive(true);
            if (audioManager != null) audioManager.PlayOfficeMusic();
            ResetDay01();
        }

        private void OpenAudioSettings()
        {
            UpdateAudioLabels();
            if (audioSettingsPanel != null) audioSettingsPanel.SetActive(true);
        }

        private void OpenCampusMap()
        {
            if (campusMapPanel != null) campusMapPanel.SetActive(true);
            RefreshCampusMap();
        }

        private void RefreshCampusMap()
        {
            string bLetter = BuildingLetters[Mathf.Clamp(mapBuildingIndex, 0, BuildingLetters.Length - 1)];
            int floor = Mathf.Clamp(mapFloorIndex, 0, 2) + 1;

            if (roomButtons != null)
            {
                for (int i = 0; i < roomButtons.Length && i < 6; i++)
                {
                    int roomNum = floor * 100 + (i + 1);
                    string code = $"{bLetter}-{roomNum}";
                    bool isConflictRoom = code == "B-204";
                    if (roomButtonTexts != null && i < roomButtonTexts.Length && roomButtonTexts[i] != null)
                    {
                        string status = isConflictRoom ? "Спорная (3 заявки)" : GetRoomPurpose(bLetter, floor, i + 1);
                        roomButtonTexts[i].text = $"<b>{code}</b>\n<size=14>{status}</size>";
                    }
                }
            }

            if (campusInfoText != null)
            {
                int selNum = floor * 100 + (Mathf.Clamp(mapSelectedRoomIndex, 0, 5) + 1);
                string selCode = $"{bLetter}-{selNum}";
                string bDesc = BuildingNames[Mathf.Clamp(mapBuildingIndex, 0, BuildingNames.Length - 1)];
                string extra = selCode == "B-204"
                    ? "ВНИМАНИЕ (День 01): На 14:00–17:00 Дня 04 претендуют сразу 3 заявки (Ирина, Даша, Марк). Вместимость по плану БТИ: 20 мест."
                    : $"Назначение: {GetRoomPurpose(bLetter, floor, mapSelectedRoomIndex + 1)} · Этаж {floor} · Вместимость: 18–30 чел.";
                campusInfoText.text = $"<b>{bDesc}</b>\nВыбран кабинет: <b>{selCode}</b> — {extra}";
            }
        }

        private static string GetRoomPurpose(string building, int floor, int index)
        {
            if (building == "A")
                return floor == 1 ? $"Приёмная / Канцелярия {index}" : (floor == 2 ? $"Кабинет руководства {index}" : $"Методический отдел {index}");
            if (building == "B")
                return floor == 2 && index == 4 ? "Л-204 · IT-аудитория" : $"Учебная аудитория {index}";
            if (building == "C")
                return $"Проектная студия {index}";
            return $"Лаборатория / Мастерская {index}";
        }

        private void WireStaffRosterButtons()
        {
            if (staffMemberButtons == null) return;
            for (int i = 0; i < staffMemberButtons.Length && i < StaffRoster.Length; i++)
            {
                int idx = i;
                var spec = StaffRoster[idx];
                if (staffMemberButtonTexts != null && idx < staffMemberButtonTexts.Length && staffMemberButtonTexts[idx] != null)
                    staffMemberButtonTexts[idx].text = $"{spec.fullName}\n<size=14>{spec.role}</size>";
                if (staffMemberButtons[idx] != null)
                {
                    staffMemberButtons[idx].onClick.AddListener(() =>
                    {
                        Click();
                        showingIntro = false;
                        ShowDialogue(spec.portraitId, spec.fullName, spec.role, new[] { spec.quote });
                    });
                }
            }
        }

        private void ToggleStaffRoster()
        {
            if (staffRosterPanel == null) return;
            staffRosterPanel.SetActive(!staffRosterPanel.activeSelf);
        }

        public void ResetDay01()
        {
            long openingKopecks = selectedDifficulty == DifficultyLevel.Calm
                ? 250000000L
                : (selectedDifficulty == DifficultyLevel.Crisis ? 150000000L : 200000000L);
            int delta = selectedDifficulty == DifficultyLevel.Calm
                ? 5
                : (selectedDifficulty == DifficultyLevel.Crisis ? -5 : 0);
            maxInspectionsForDifficulty = selectedDifficulty == DifficultyLevel.Calm
                ? 3
                : (selectedDifficulty == DifficultyLevel.Crisis ? 1 : 2);

            var metrics = new AcademyMetricsDto(52 + delta, 48 + delta, 50 + delta, 45 + delta, 47 + delta);
            var rng = Pcg32.FromSeed(20261129UL, 1UL);
            string diffId = selectedDifficulty.ToString().ToLowerInvariant();

            var header = new GameStateSnapshotDto(
                revision: 0,
                campaignId: "day01-unity",
                campaignSeed: 20261129UL,
                difficultyId: diffId,
                contentVersion: "0.1.0",
                dayIndex: 0,
                isFinished: false,
                metrics: metrics,
                openingBalanceKopecks: openingKopecks,
                balanceKopecks: openingKopecks,
                randomStreams: new[] { new RandomStreamSnapshotDto("events", rng.State, rng.Increment) },
                processedCommandIds: Array.Empty<string>(),
                processedDayKeys: Array.Empty<string>(),
                pendingEventIds: Array.Empty<string>(),
                completedEventIds: Array.Empty<string>());

            var finance = new DurableFinanceSnapshot(
                header,
                new LedgerSnapshot(openingKopecks, Array.Empty<LedgerEntry>()),
                Array.Empty<DurableCommandReceipt>());

            liveState = new DurableGameStateSnapshot(
                finance,
                new ScheduledEventQueueSnapshot(Array.Empty<ScheduledEventOccurrence>(), Array.Empty<string>()),
                new DurablePayablesSnapshot(Array.Empty<DurablePayable>()));

            stagedChoices.Clear();
            inspectedDocs.Clear();
            chosenLabels.Clear();
            inspectionsRemaining = maxInspectionsForDifficulty;
            activeDocIndex = -1;
            showingIntro = true;

            if (reportPanel != null) reportPanel.SetActive(false);
            if (documentPanel != null) documentPanel.SetActive(false);
            if (staffRosterPanel != null) staffRosterPanel.SetActive(false);

            ShowDialogue(
                "vera",
                "Вера Лисина",
                "Секретарь приёмной",
                new[]
                {
                    "Доброе утро! На сегодня три посетителя, и у каждого уже готов план.",
                    "Обратите внимание на приложения и номер аудитории (B-204 / Л-204) — иногда там больше правды, чем на первой странице."
                });

            RefreshAllUI();
        }

        private void SelectDocument(int index)
        {
            if (index < 0 || index >= docs.Length) return;
            showingIntro = false;
            activeDocIndex = index;
            var doc = docs[index];
            if (documentPanel != null) documentPanel.SetActive(true);
            ShowDialogue(doc.visitorId, doc.visitorName, doc.visitorRole, doc.dialogueLines);
            RefreshAllUI();
        }

        private void ShowDialogue(string portraitId, string speaker, string role, string[] lines)
        {
            currentSpeakerId = portraitId;
            SetPortrait(portraitId);
            if (speakerNameText != null) speakerNameText.text = speaker;
            if (speakerRoleText != null) speakerRoleText.text = role;

            currentLines = lines ?? Array.Empty<string>();
            dialogueLineIndex = 0;
            StartTypingCurrentLine();
        }

        private void SetPortrait(string portraitId)
        {
            if (avatar == null || portraits == null) return;
            foreach (var p in portraits)
            {
                if (p != null && string.Equals(p.id, portraitId, StringComparison.Ordinal))
                {
                    avatar.SetCharacterSprites(p.closed, p.open, p.blink);
                    return;
                }
            }
        }

        private void StartTypingCurrentLine()
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            if (currentLines.Length == 0)
            {
                if (dialogueBodyText != null) dialogueBodyText.text = string.Empty;
                if (avatar != null) avatar.SetTalking(false);
                isTyping = false;
                UpdateDialogueNextLabel();
                return;
            }
            typingRoutine = StartCoroutine(TypeLineRoutine(currentLines[dialogueLineIndex]));
        }

        private IEnumerator TypeLineRoutine(string line)
        {
            isTyping = true;
            UpdateDialogueNextLabel();
            if (avatar != null) avatar.SetTalking(true);
            if (dialogueBodyText != null) dialogueBodyText.text = string.Empty;

            var sb = new StringBuilder(line.Length);
            int voiceStep = 0;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                sb.Append(ch);
                if (dialogueBodyText != null) dialogueBodyText.text = sb.ToString();

                if (!char.IsWhiteSpace(ch) && !char.IsPunctuation(ch))
                {
                    if (voiceStep % 3 == 0 && audioManager != null)
                        audioManager.PlayVoiceBlip(currentSpeakerId);
                    voiceStep++;
                }

                yield return new WaitForSeconds(0.022f);
            }

            isTyping = false;
            if (avatar != null) avatar.SetTalking(false);
            UpdateDialogueNextLabel();
        }

        private void OnDialogueNext()
        {
            if (isTyping)
            {
                if (typingRoutine != null) StopCoroutine(typingRoutine);
                isTyping = false;
                if (dialogueBodyText != null && dialogueLineIndex < currentLines.Length)
                    dialogueBodyText.text = currentLines[dialogueLineIndex];
                if (avatar != null) avatar.SetTalking(false);
                UpdateDialogueNextLabel();
                return;
            }

            if (dialogueLineIndex + 1 < currentLines.Length)
            {
                dialogueLineIndex++;
                StartTypingCurrentLine();
            }
            else if (showingIntro)
            {
                SelectDocument(0);
            }
        }

        private void UpdateDialogueNextLabel()
        {
            if (dialogueNextLabel == null) return;
            if (isTyping)
                dialogueNextLabel.text = "Пропустить";
            else if (dialogueLineIndex + 1 < currentLines.Length)
                dialogueNextLabel.text = "Далее ▸";
            else if (showingIntro)
                dialogueNextLabel.text = "К первому посетителю ▸";
            else
                dialogueNextLabel.text = "Реплика завершена";
        }

        private void OnInspectActiveDocument()
        {
            if (activeDocIndex < 0 || activeDocIndex >= docs.Length) return;
            var doc = docs[activeDocIndex];
            if (inspectedDocs.Contains(doc.docId) || inspectionsRemaining <= 0) return;

            inspectedDocs.Add(doc.docId);
            inspectionsRemaining--;
            RefreshAllUI();
        }

        private void ChooseOption(int optionIndex)
        {
            if (activeDocIndex < 0 || activeDocIndex >= docs.Length) return;
            var doc = docs[activeDocIndex];
            if (optionIndex < 0 || optionIndex >= doc.choices.Length) return;

            var spec = doc.choices[optionIndex];
            if (spec.requiresInspection && !inspectedDocs.Contains(doc.docId)) return;

            stagedChoices[doc.docId] = new Day01DocumentChoice(spec.commandId, spec.effects);
            chosenLabels[doc.docId] = spec.label;

            for (int i = 0; i < docs.Length; i++)
            {
                if (!stagedChoices.ContainsKey(docs[i].docId))
                {
                    SelectDocument(i);
                    return;
                }
            }

            RefreshAllUI();
        }

        private void OnEndDay()
        {
            if (stagedChoices.Count != 3 || liveState.Header.DayIndex != 0 || liveState.Header.IsFinished) return;

            var ordered = new List<Day01DocumentChoice>(3);
            foreach (var doc in docs)
                ordered.Add(stagedChoices[doc.docId]);

            var result = DurableDay01Flow.Prepare(
                liveState,
                liveState.Header.Revision,
                liveState.Header.DayIndex,
                ordered);

            liveState = result.Next;
            RefreshAllUI();
            ShowReport(result);
        }

        private void ShowReport(DurableDay01Result result)
        {
            if (reportPanel != null) reportPanel.SetActive(true);
            if (reportBodyText == null) return;

            var h = result.Next.Header;
            var m = h.Metrics;
            var sb = new StringBuilder();
            sb.AppendLine("<b>ДЕНЬ 01 ЗАВЕРШЁН (ядро TAU.Core)</b>");
            sb.AppendLine();
            sb.AppendLine($"Начальный баланс: <b>{FormatRub(h.OpeningBalanceKopecks)}</b>");
            sb.AppendLine($"Итоговый баланс:  <b>{FormatRub(h.BalanceKopecks)}</b>");
            sb.AppendLine($"Изменение:        <b>{FormatRub(h.BalanceKopecks - h.OpeningBalanceKopecks)}</b>");
            sb.AppendLine();
            sb.AppendLine("<b>Показатели Академии:</b>");
            sb.AppendLine($"• Качество обучения (Q): <b>{m.EducationQuality}/100</b> — уровень программ и техники");
            sb.AppendLine($"• Студенты (S): <b>{m.StudentSatisfaction}/100</b> — удовлетворённость и активность студентов");
            sb.AppendLine($"• Сотрудники (M): <b>{m.StaffMorale}/100</b> — настрой и нагрузка преподавателей и штата");
            sb.AppendLine($"• Партнёры (E): <b>{m.EmployerTrust}/100</b> — доверие компаний-работодателей");
            sb.AppendLine($"• Репутация (R): <b>{m.PublicReputation}/100</b> — престиж Академии среди абитуриентов и города");
            sb.AppendLine();
            sb.AppendLine("<b>Проводки Ledger:</b>");
            if (result.Next.Finance.Ledger.Entries.Count == 0)
            {
                sb.AppendLine("• Денежных списаний сегодня не было.");
            }
            else
            {
                foreach (var entry in result.Next.Finance.Ledger.Entries)
                    sb.AppendLine($"• {entry.SourceId}: {FormatRub(entry.DeltaKopecks)}");
            }

            sb.AppendLine();
            sb.AppendLine("<b>Событие конца дня:</b>");
            sb.AppendLine("Вера приносит сводку диспетчера по аудитории B-204 / Л-204 (День 04, 14:00–17:00) — последствия проявятся на Днях 02–05.");

            reportBodyText.text = sb.ToString();
        }

        private void RefreshAllUI()
        {
            if (liveState == null) return;
            long previewCash = liveState.Header.BalanceKopecks;
            int q = liveState.Header.Metrics.EducationQuality;
            int s = liveState.Header.Metrics.StudentSatisfaction;
            int m = liveState.Header.Metrics.StaffMorale;
            int e = liveState.Header.Metrics.EmployerTrust;
            int r = liveState.Header.Metrics.PublicReputation;

            if (liveState.Header.DayIndex == 0 && !liveState.Header.IsFinished)
            {
                foreach (var c in stagedChoices.Values)
                {
                    previewCash += c.Effects.ImmediateCashDeltaKopecks;
                    q += c.Effects.QualityDelta;
                    s += c.Effects.StudentsDelta;
                    m += c.Effects.StaffDelta;
                    e += c.Effects.EmployersDelta;
                    r += c.Effects.ReputationDelta;
                }
            }

            if (hudDayText != null) hudDayText.text = "ДЕНЬ 01 · 1 СЕНТЯБРЯ";
            if (hudBudgetText != null) hudBudgetText.text = $"Бюджет: {FormatRub(previewCash)}";
            if (hudMetricsText != null)
                hudMetricsText.text = $"Качество:{q}  Студенты:{s}  Сотрудники:{m}  Партнёры:{e}  Репутация:{r}";
            if (hudInspectionsText != null) hudInspectionsText.text = $"Проверки: {inspectionsRemaining}/{maxInspectionsForDifficulty}";

            UpdateQueueButton(doc01ButtonText, docs[0]);
            UpdateQueueButton(doc02ButtonText, docs[1]);
            UpdateQueueButton(doc03ButtonText, docs[2]);

            bool canActDay01 = liveState.Header.DayIndex == 0 && !liveState.Header.IsFinished;
            if (endDayButton != null)
                endDayButton.interactable = stagedChoices.Count == 3 && canActDay01;

            if (activeDocIndex >= 0 && activeDocIndex < docs.Length)
            {
                var doc = docs[activeDocIndex];
                if (documentPaperImage != null && documentTemplateSprites != null && activeDocIndex < documentTemplateSprites.Length && documentTemplateSprites[activeDocIndex] != null)
                {
                    documentPaperImage.sprite = documentTemplateSprites[activeDocIndex];
                    documentPaperImage.type = Image.Type.Simple;
                    documentPaperImage.preserveAspect = false;
                }
                if (docTitleText != null) docTitleText.text = doc.title;
                if (docDetailsText != null)
                {
                    string chosen = chosenLabels.TryGetValue(doc.docId, out var lbl)
                        ? $"\n\n<color=#85BA9B>Выбрано: {lbl}</color>"
                        : string.Empty;
                    docDetailsText.text = doc.summary + chosen;
                }

                bool isInspected = inspectedDocs.Contains(doc.docId);
                if (inspectButton != null)
                    inspectButton.interactable = !isInspected && inspectionsRemaining > 0 && canActDay01;
                if (inspectionResultText != null)
                    inspectionResultText.text = isInspected
                        ? $"<b>Результат проверки:</b> {doc.inspectionFact}"
                        : "Нажмите «Проверить сведения», чтобы изучить приложения и скрытые условия.";

                UpdateChoiceButton(choice1Button, choice1Text, doc.choices[0], isInspected);
                UpdateChoiceButton(choice2Button, choice2Text, doc.choices[1], isInspected);
                UpdateChoiceButton(choice3Button, choice3Text, doc.choices[2], isInspected);
            }
        }

        private void UpdateQueueButton(Text label, DocSpec doc)
        {
            if (label == null) return;
            string mark = stagedChoices.ContainsKey(doc.docId) ? "✓ " : "• ";
            label.text = $"{mark}{doc.docId}\n{doc.visitorName}";
        }

        private void UpdateChoiceButton(Button btn, Text label, ChoiceSpec spec, bool isInspected)
        {
            if (label != null) label.text = spec.label;
            if (btn != null)
                btn.interactable = liveState != null && liveState.Header.DayIndex == 0 && !liveState.Header.IsFinished && (!spec.requiresInspection || isInspected);
        }

        private static string FormatRub(long kopecks)
        {
            long rub = kopecks / 100L;
            var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            nfi.NumberGroupSeparator = " ";
            return rub.ToString("#,0", nfi) + " ₽";
        }
    }
}

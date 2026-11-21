using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using TMPro;

namespace TheGodAbove.UI.Editor
{
    public static class WireUpHUDLayout
    {
        private const string UIAssetPath = "Assets/the_god_above_ui_assets/";

        [MenuItem("The God Above/Wire Up Full HUD Layout")]
        public static void WireUp()
        {
            var uiScenePath = "Assets/Scenes/GameUIScene.unity";
            var worldScenePath = "Assets/Scenes/GameWorld.unity";
            var prefabPath = "Assets/Prefabs/UI/GameHUD.prefab";

            // 1. Open GameUIScene
            var uiScene = EditorSceneManager.OpenScene(uiScenePath, OpenSceneMode.Single);

            // Ensure EventSystem
            var es = Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (es == null)
            {
                var esGO = new GameObject("EventSystem");
                esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esGO.AddComponent<InputSystemUIInputModule>();
            }

            var canvasGO = GameObject.Find("GameHUD_Canvas");
            if (canvasGO == null)
            {
                Debug.LogError("[WireUpHUDLayout] GameHUD_Canvas not found in GameUIScene!");
                return;
            }

            if (PrefabUtility.IsPartOfPrefabInstance(canvasGO))
            {
                PrefabUtility.UnpackPrefabInstance(canvasGO, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            }

            // Ensure CanvasScaler is 1920x1080
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // Ensure GraphicRaycaster
            var raycaster = canvasGO.GetComponent<GraphicRaycaster>();
            if (raycaster == null) raycaster = canvasGO.AddComponent<GraphicRaycaster>();
            raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;
            raycaster.ignoreReversedGraphics = true;

            // Ensure HUDController
            var hud = canvasGO.GetComponent<HUDController>();
            if (hud == null) hud = canvasGO.AddComponent<HUDController>();
            var so = new SerializedObject(hud);

            // StaticReferenceLayout should fill the screen
            Transform root = canvasGO.transform.Find("StaticReferenceLayout");
            if (root == null) root = canvasGO.transform;
            else
            {
                var rootRT = root.GetComponent<RectTransform>();
                rootRT.anchorMin = Vector2.zero;
                rootRT.anchorMax = Vector2.one;
                rootRT.offsetMin = Vector2.zero;
                rootRT.offsetMax = Vector2.zero;
                rootRT.pivot = new Vector2(0.5f, 0.5f);
            }

            // Load key sprites
            var sGodStatuePanel = LoadSprite("god_statue_panel.png");
            var sSmallPanel = LoadSprite("small_dialog_panel.png");
            var sDarkActionBtn = LoadSprite("dark_action_button.png");
            var sGoldUpgBtn = LoadSprite("gold_upgrade_button.png");
            var sStatusPillGreen = LoadSprite("status_pill_green.png");
            var sGreenProgressBar = LoadSprite("green_progress_bar.png");
            var sBlueMoistureBar = LoadSprite("blue_moisture_bar.png");
            var sOrnateDivider = LoadSprite("ornate_divider_1.png");
            var sHelpBtn = LoadSprite("help_button.png");
            var sPauseBtn = LoadSprite("pause_button.png");
            var sGearBtn = LoadSprite("gear_button.png");
            var sBackBtn = LoadSprite("back_button.png");
            var sFwdBtn = LoadSprite("forward_button.png");
            var sSunIcon = LoadSprite("sun_status_icon.png");
            var sPeopleIcon = LoadSprite("population_icon.png");
            var sLeafIcon = LoadSprite("leaf_icon.png");
            var sWarningIcon = LoadSprite("warning_icon.png");
            var sHappyIcon = LoadSprite("happiness_icon.png");
            var sRestartBtn = LoadSprite("restart_button.png");
            var sSelectedGlow = LoadSprite("square_selected_glow.png");
            var sSquareBtn = LoadSprite("empty_square_button_1.png");
            var sCdRing = LoadSprite("cooldown_ring_2.png");
            var sCoinsCounter = LoadSprite("currency_coins_counter.png");
            var sGemsCounter = LoadSprite("currency_gems_counter.png");
            var sCoinIcon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/Procedural/icon_coin.png");

            // ==========================================
            // 1. TOP-LEFT: CURRENCIES
            // ==========================================
            var currT = root.Find("TopLeft_Currencies");
            if (currT != null)
            {
                var rt = currT.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(24f, -16f);
                rt.sizeDelta = new Vector2(420f, 56f);

                var coinsCounter = currT.Find("CoinsCounter");
                if (coinsCounter != null)
                {
                    var cRT = coinsCounter.GetComponent<RectTransform>();
                    cRT.anchorMin = new Vector2(0f, 1f);
                    cRT.anchorMax = new Vector2(0f, 1f);
                    cRT.pivot = new Vector2(0f, 1f);
                    cRT.anchoredPosition = Vector2.zero;
                    cRT.sizeDelta = new Vector2(220f, 56f);
                    var img = coinsCounter.GetComponent<Image>();
                    if (img != null) { img.sprite = sCoinsCounter; img.preserveAspect = true; img.raycastTarget = false; }
                }

                var gemsCounter = currT.Find("GemsCounter");
                if (gemsCounter != null)
                {
                    var gRT = gemsCounter.GetComponent<RectTransform>();
                    gRT.anchorMin = new Vector2(0f, 1f);
                    gRT.anchorMax = new Vector2(0f, 1f);
                    gRT.pivot = new Vector2(0f, 1f);
                    gRT.anchoredPosition = new Vector2(236f, 0f);
                    gRT.sizeDelta = new Vector2(170f, 56f);
                    var img = gemsCounter.GetComponent<Image>();
                    if (img != null) { img.sprite = sGemsCounter; img.preserveAspect = true; img.raycastTarget = false; }
                }
            }

            var coinsVal = FindComponent<TMP_Text>(root, "CoinsValue");
            var gemsVal = FindComponent<TMP_Text>(root, "GemsValue");
            SetProperty(so, "coinsText", coinsVal);
            SetProperty(so, "gemsText", gemsVal);

            EnsureButton(root, "AddCoins", () => {
                if (Economy.EconomyManager.Instance != null) Economy.EconomyManager.Instance.AddCoins(100);
            });
            EnsureButton(root, "AddGems", () => {
                if (Economy.EconomyManager.Instance != null) Economy.EconomyManager.Instance.AddGems(10);
            });

            // ==========================================
            // 2. LEFT PANEL: GOD PROGRESSION (Seamless)
            // ==========================================
            var oldPortrait = root.Find("GodPortrait");
            if (oldPortrait != null)
            {
                Object.DestroyImmediate(oldPortrait.gameObject);
            }

            var leftPanelT = root.Find("LeftPanel_GodProgression");
            if (leftPanelT != null)
            {
                var rt = leftPanelT.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(24f, -85f); // Placed below TopLeft_Currencies
                rt.sizeDelta = new Vector2(284f, 704f); // Exact native size of god_statue_panel.png

                var img = leftPanelT.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = sGodStatuePanel;
                    img.type = Image.Type.Simple;
                    img.preserveAspect = true;
                    img.color = Color.white;
                    img.raycastTarget = false;
                }

                // Hide redundant laurels
                var laurels = leftPanelT.Find("Laurels");
                if (laurels != null) laurels.gameObject.SetActive(false);

                // God Level Label
                var lvlLabel = FindTransform(leftPanelT, "GodLevelLabel");
                if (lvlLabel != null)
                {
                    SetAnchor(lvlLabel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -305f), new Vector2(200f, 26f));
                    var txt = lvlLabel.GetComponent<TMP_Text>();
                    if (txt != null) { txt.fontSize = 16f; txt.alignment = TextAlignmentOptions.Center; txt.color = Color.white; txt.fontStyle = FontStyles.Bold; }
                }

                // God Level Number
                var lvlNum = FindTransform(leftPanelT, "GodLevelNumber");
                if (lvlNum != null)
                {
                    SetAnchor(lvlNum, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -345f), new Vector2(90f, 50f));
                    var txt = lvlNum.GetComponent<TMP_Text>();
                    if (txt != null) { txt.fontSize = 38f; txt.alignment = TextAlignmentOptions.Center; txt.color = Color.white; txt.fontStyle = FontStyles.Bold; }
                }

                // Upgrade Button
                var upgBtnT = leftPanelT.Find("UpgradeButton");
                if (upgBtnT != null)
                {
                    SetAnchor(upgBtnT, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -425f), new Vector2(214f, 60f));

                    var bImg = upgBtnT.GetComponent<Image>();
                    if (bImg != null) { bImg.sprite = sGoldUpgBtn; bImg.type = Image.Type.Simple; bImg.preserveAspect = true; bImg.raycastTarget = true; }

                    var upgLbl = upgBtnT.Find("UpgradeLabel");
                    if (upgLbl != null)
                    {
                        SetAnchor(upgLbl, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(15f, 7f), new Vector2(150f, 22f));
                        var txt = upgLbl.GetComponent<TMP_Text>();
                        if (txt != null) { txt.fontSize = 16f; txt.alignment = TextAlignmentOptions.Center; txt.color = new Color(0.24f, 0.15f, 0.03f); txt.fontStyle = FontStyles.Bold; }
                    }

                    var upgCost = upgBtnT.Find("UpgradeCost");
                    if (upgCost != null)
                    {
                        SetAnchor(upgCost, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(15f, -12f), new Vector2(150f, 20f));
                        var txt = upgCost.GetComponent<TMP_Text>();
                        if (txt != null) { txt.fontSize = 13f; txt.alignment = TextAlignmentOptions.Center; txt.color = new Color(0.35f, 0.22f, 0.05f); txt.fontStyle = FontStyles.Bold; txt.text = "500 coins"; }
                    }
                }

                // Divider under UpgradeButton
                var div0 = leftPanelT.Find("GoldDivider");
                if (div0 != null)
                {
                    SetAnchor(div0, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -468f), new Vector2(240f, 6f));
                    var dImg = div0.GetComponent<Image>();
                    if (dImg != null) { dImg.sprite = sOrnateDivider; dImg.preserveAspect = false; }
                }

                // Stats rows
                AlignStatRow(leftPanelT, "StatIcon0", "StatLabel0", "StatValue0", -494f, sRestartBtn, "Power Cooldown", "-20%");
                AlignStatRow(leftPanelT, "StatIcon1", "StatLabel1", "StatValue1", -526f, sLeafIcon, "Production Time", "+20%");
                AlignStatRow(leftPanelT, "StatIcon2", "StatLabel2", "StatValue2", -558f, sCoinIcon != null ? sCoinIcon : sHappyIcon, "Coin Yield", "+15%");

                // Happiness Row
                var hIcon = leftPanelT.Find("HappinessIcon");
                if (hIcon != null)
                {
                    SetAnchor(hIcon, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(24f, -614f), new Vector2(24f, 24f));
                    var imgC = hIcon.GetComponent<Image>();
                    if (imgC != null) { imgC.sprite = sHappyIcon; imgC.preserveAspect = true; imgC.raycastTarget = false; }
                }
                var hLbl = leftPanelT.Find("HappinessLabel");
                if (hLbl != null)
                {
                    SetAnchor(hLbl, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(56f, -614f), new Vector2(120f, 24f));
                    var txt = hLbl.GetComponent<TMP_Text>();
                    if (txt != null) { txt.fontSize = 14f; txt.color = Color.white; txt.fontStyle = FontStyles.Normal; }
                }
                var hPct = leftPanelT.Find("HappinessPercent");
                if (hPct != null)
                {
                    SetAnchor(hPct, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-24f, -614f), new Vector2(65f, 24f));
                    var txt = hPct.GetComponent<TMP_Text>();
                    if (txt != null) { txt.fontSize = 15f; txt.color = Color.white; txt.fontStyle = FontStyles.Bold; txt.alignment = TextAlignmentOptions.Right; }
                }

                // Status Pill (Centered, wide enough for VERY HAPPY, white text inside!)
                var pillT = leftPanelT.Find("HappyPill");
                if (pillT != null)
                {
                    SetAnchor(pillT, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -648f), new Vector2(144f, 28f));
                    var pImg = pillT.GetComponent<Image>();
                    if (pImg != null)
                    {
                        pImg.sprite = sStatusPillGreen;
                        pImg.type = Image.Type.Sliced;
                        pImg.raycastTarget = false;
                        pImg.color = Color.white;
                    }

                    var stateT = leftPanelT.Find("HappyState");
                    if (stateT != null)
                    {
                        SetAnchor(stateT, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -648f), new Vector2(144f, 28f));
                        stateT.SetSiblingIndex(pillT.GetSiblingIndex() + 1);
                        var txt = stateT.GetComponent<TMP_Text>();
                        if (txt != null)
                        {
                            txt.text = "Happy";
                            txt.fontSize = 13f;
                            txt.fontStyle = FontStyles.Bold;
                            txt.alignment = TextAlignmentOptions.Center;
                            txt.color = Color.white;
                            txt.raycastTarget = false;
                        }
                    }
                }

                // Happiness Progress Bar
                var hBarT = leftPanelT.Find("HappinessBar");
                if (hBarT != null)
                {
                    SetAnchor(hBarT, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -676f), new Vector2(236f, 14f));
                    var bImg = hBarT.GetComponent<Image>();
                    if (bImg != null)
                    {
                        bImg.sprite = sGreenProgressBar;
                        bImg.type = Image.Type.Filled;
                        bImg.fillMethod = Image.FillMethod.Horizontal;
                        bImg.preserveAspect = false;
                        bImg.raycastTarget = false;
                    }
                }
            }

            var godLvlTxt = FindComponent<TMP_Text>(root, "GodLevelNumber");
            var upgBtn = EnsureButton(root, "UpgradeButton");
            var upgCostTxt = FindComponent<TMP_Text>(root, "UpgradeCost");
            var statCoolTxt = FindComponent<TMP_Text>(root, "StatValue0");
            var statProdTxt = FindComponent<TMP_Text>(root, "StatValue1");
            var happyPctTxt = FindComponent<TMP_Text>(root, "HappinessPercent");
            var happyStateTxt = FindComponent<TMP_Text>(root, "HappyState");
            var happyBar = FindComponent<Image>(root, "HappinessBar");
            var happySlider = EnsureSlider(root, "HappinessBar", happyBar);
            var happyPillImg = FindComponent<Image>(root, "HappyPill");

            SetProperty(so, "godLevelText", godLvlTxt);
            SetProperty(so, "upgradeButton", upgBtn);
            SetProperty(so, "upgradeCostText", upgCostTxt);
            SetProperty(so, "cooldownStatText", statCoolTxt);
            SetProperty(so, "productionStatText", statProdTxt);
            SetProperty(so, "happinessPercentText", happyPctTxt);
            SetProperty(so, "happinessStateText", happyStateTxt);
            SetProperty(so, "happinessSlider", happySlider);
            SetProperty(so, "happinessPillImage", happyPillImg);

            // ==========================================
            // 3. TOP-RIGHT: QUICK MENU & WORLD INFO CARD
            // ==========================================
            var topMenuT = root.Find("TopRight_MenuButtons");
            if (topMenuT != null)
            {
                var rt = topMenuT.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-24f, -16f);
                rt.sizeDelta = new Vector2(180f, 54f);

                AlignSquareButton(topMenuT, "Help", -124f, sHelpBtn);
                AlignSquareButton(topMenuT, "Pause", -62f, sPauseBtn);
                AlignSquareButton(topMenuT, "Settings", 0f, sGearBtn);
            }

            var pauseBtn = EnsureButton(root, "Pause");
            var settingsBtn = EnsureButton(root, "Settings");
            var helpBtn = EnsureButton(root, "Help");
            SetProperty(so, "pauseButton", pauseBtn);
            SetProperty(so, "settingsButton", settingsBtn);
            SetProperty(so, "helpButton", helpBtn);

            var worldInfoT = root.Find("WorldInfoPanel");
            if (worldInfoT != null)
            {
                var rt = worldInfoT.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-24f, -85f);
                rt.sizeDelta = new Vector2(330f, 230f);

                var img = worldInfoT.GetComponent<Image>();
                if (img != null) { img.sprite = sSmallPanel; img.type = Image.Type.Sliced; img.preserveAspect = false; img.raycastTarget = false; }

                // Day Row
                var prevDay = worldInfoT.Find("PreviousDay");
                if (prevDay != null) SetAnchor(prevDay, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(16f, -22f), new Vector2(20f, 26f));
                var sunDay = worldInfoT.Find("DaySun");
                if (sunDay != null) { SetAnchor(sunDay, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(-48f, -22f), new Vector2(32f, 24f)); var sImg = sunDay.GetComponent<Image>(); if (sImg != null) sImg.preserveAspect = true; }
                var dayLbl = worldInfoT.Find("DayLabel");
                if (dayLbl != null) SetAnchor(dayLbl, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(15f, -22f), new Vector2(100f, 28f));
                var nextDay = worldInfoT.Find("NextDay");
                if (nextDay != null) SetAnchor(nextDay, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-16f, -22f), new Vector2(20f, 26f));

                // Dividers
                var divW0 = worldInfoT.Find("GoldDivider");
                if (divW0 != null) SetAnchor(divW0, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -48f), new Vector2(290f, 4f));

                // People Row
                var pIcon = worldInfoT.Find("PeopleIcon");
                if (pIcon != null) { SetAnchor(pIcon, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(18f, -74f), new Vector2(26f, 22f)); var pImg = pIcon.GetComponent<Image>(); if (pImg != null) pImg.preserveAspect = true; }
                var pLbl = worldInfoT.Find("PeopleLabel");
                if (pLbl != null) SetAnchor(pLbl, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(54f, -74f), new Vector2(80f, 22f));
                var pVal = worldInfoT.Find("PeopleValue");
                if (pVal != null) SetAnchor(pVal, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-110f, -74f), new Vector2(50f, 22f));
                var pTrend = worldInfoT.Find("PeopleTrend");
                if (pTrend != null) { SetAnchor(pTrend, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-18f, -74f), new Vector2(85f, 22f)); var txt = pTrend.GetComponent<TMP_Text>(); if (txt != null) txt.text = "<color=#64FF64>+2 / day</color>"; }

                // Temperature Row
                var tIcon = worldInfoT.Find("TemperatureIcon");
                if (tIcon != null) SetAnchor(tIcon, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(18f, -128f), new Vector2(22f, 22f));
                var tLbl = worldInfoT.Find("TemperatureLabel");
                if (tLbl != null) SetAnchor(tLbl, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(54f, -128f), new Vector2(110f, 22f));
                var tVal = worldInfoT.Find("TemperatureValue");
                if (tVal != null) SetAnchor(tVal, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-18f, -128f), new Vector2(65f, 22f));

                // Moisture Row
                var mIcon = worldInfoT.Find("MoistureIcon");
                if (mIcon != null) { SetAnchor(mIcon, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(18f, -182f), new Vector2(24f, 24f)); var mImg = mIcon.GetComponent<Image>(); if (mImg != null) mImg.preserveAspect = true; }
                var mLbl = worldInfoT.Find("MoistureLabel");
                if (mLbl != null) SetAnchor(mLbl, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(54f, -182f), new Vector2(110f, 22f));
                var mVal = worldInfoT.Find("MoistureValue");
                if (mVal != null) SetAnchor(mVal, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-18f, -182f), new Vector2(65f, 22f));

                // Moisture Bar
                var mBar = worldInfoT.Find("MoistureBar");
                if (mBar != null)
                {
                    SetAnchor(mBar, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -208f), new Vector2(280f, 14f));
                    var mbImg = mBar.GetComponent<Image>();
                    if (mbImg != null) { mbImg.sprite = sBlueMoistureBar; mbImg.type = Image.Type.Filled; mbImg.fillMethod = Image.FillMethod.Horizontal; mbImg.preserveAspect = false; }
                }
            }

            var dayTxt = FindComponent<TMP_Text>(root, "DayLabel");
            var peopleTxt = FindComponent<TMP_Text>(root, "PeopleValue");
            var peopleTrendTxt = FindComponent<TMP_Text>(root, "PeopleTrend");
            var tempTxt = FindComponent<TMP_Text>(root, "TemperatureValue");
            var moistTxt = FindComponent<TMP_Text>(root, "MoistureValue");
            var moistBar = FindComponent<Image>(root, "MoistureBar");
            var moistSlider = EnsureSlider(root, "MoistureBar", moistBar);

            SetProperty(so, "dayText", dayTxt);
            SetProperty(so, "peopleText", peopleTxt);
            SetProperty(so, "peopleTrendText", peopleTrendTxt);
            SetProperty(so, "temperatureText", tempTxt);
            SetProperty(so, "soilMoistureText", moistTxt);
            SetProperty(so, "soilMoistureSlider", moistSlider);

            // ==========================================
            // 4. BOTTOM CENTER: ACTION PROMPT BANNER
            // ==========================================
            var actionBannerT = root.Find("ActionBanner");
            if (actionBannerT != null)
            {
                var rt = actionBannerT.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0f);
                rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 222f);
                rt.sizeDelta = new Vector2(580f, 42f);

                var img = actionBannerT.GetComponent<Image>();
                if (img != null) { img.sprite = sDarkActionBtn; img.type = Image.Type.Sliced; img.preserveAspect = false; img.raycastTarget = false; }

                var instructTxt = FindComponent<TMP_Text>(actionBannerT, "Instruction");
                if (instructTxt != null)
                {
                    var irt = instructTxt.GetComponent<RectTransform>();
                    irt.anchorMin = Vector2.zero;
                    irt.anchorMax = Vector2.one;
                    irt.offsetMin = new Vector2(16f, 0f);
                    irt.offsetMax = new Vector2(-16f, 0f);
                    irt.pivot = new Vector2(0.5f, 0.5f);
                    instructTxt.fontSize = 14f;
                    instructTxt.alignment = TextAlignmentOptions.Center;
                    instructTxt.fontStyle = FontStyles.Bold;
                    instructTxt.color = new Color(0.94f, 0.92f, 0.88f);
                    instructTxt.text = "Select a divine power, then click on the island to apply.";
                    SetProperty(so, "actionPromptText", instructTxt);
                }
            }

            // ==========================================
            // 5. BOTTOM CENTER: DIVINE POWERS DOCK (Un-stretched, square buttons!)
            // ==========================================
            var bottomPowersT = root.Find("Bottom_DivinePowers");
            if (bottomPowersT != null)
            {
                var rt = bottomPowersT.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0f);
                rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 16f);
                rt.sizeDelta = new Vector2(860f, 190f);

                var bgImg = bottomPowersT.GetComponent<Image>();
                if (bgImg != null)
                {
                    bgImg.sprite = sSmallPanel; // Clean panel without baked divider line!
                    bgImg.type = Image.Type.Sliced;
                    bgImg.preserveAspect = false;
                    bgImg.color = Color.white;
                    bgImg.raycastTarget = false;
                }

                // Header Labels & Icons
                var bIcon = bottomPowersT.Find("BlessingsIcon");
                if (bIcon != null) { SetAnchor(bIcon, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(85f, -20f), new Vector2(22f, 22f)); var img = bIcon.GetComponent<Image>(); if (img != null) img.preserveAspect = true; }
                var bTitle = bottomPowersT.Find("BlessingsTitle");
                if (bTitle != null) { SetAnchor(bTitle, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(115f, -20f), new Vector2(140f, 22f)); var txt = bTitle.GetComponent<TMP_Text>(); if (txt != null) { txt.fontSize = 13f; txt.fontStyle = FontStyles.Bold; txt.color = new Color(1f, 0.87f, 0.47f); } }

                var dIcon = bottomPowersT.Find("DisastersIcon");
                if (dIcon != null) { SetAnchor(dIcon, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(475f, -20f), new Vector2(22f, 22f)); var img = dIcon.GetComponent<Image>(); if (img != null) img.preserveAspect = true; }
                var dTitle = bottomPowersT.Find("DisastersTitle");
                if (dTitle != null) { SetAnchor(dTitle, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(505f, -20f), new Vector2(140f, 22f)); var txt = dTitle.GetComponent<TMP_Text>(); if (txt != null) { txt.fontSize = 13f; txt.fontStyle = FontStyles.Bold; txt.color = new Color(1f, 0.87f, 0.47f); } }

                var divider = bottomPowersT.Find("SectionDivider");
                if (divider != null)
                {
                    SetAnchor(divider, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(308f, -115f), new Vector2(2f, 120f));
                    var dImg = divider.GetComponent<Image>();
                    if (dImg != null) { dImg.color = new Color(0.85f, 0.72f, 0.32f, 0.7f); dImg.raycastTarget = false; }
                }

                // 6 Power Slots
                string[] powerNames = new string[] { "SUNNY", "RAIN", "HOT", "LIGHTNING", "WIND", "COLD" };
                float[] slotXPositions = new float[] { 100f, 226f, 380f, 506f, 632f, 758f };
                string[] spriteNames = new string[] { "power_sunny.png", "power_rain.png", "power_heat.png", "power_lightning.png", "power_wind.png", "power_cold.png" };
                DivinePowerType[] powerTypes = new DivinePowerType[] {
                    DivinePowerType.Sunny, DivinePowerType.Rainy, DivinePowerType.Hot,
                    DivinePowerType.Lightning, DivinePowerType.Wind, DivinePowerType.Cold
                };

                var powerSlotsProp = so.FindProperty("powerSlots");
                powerSlotsProp.ClearArray();

                for (int i = 0; i < powerNames.Length; i++)
                {
                    string pName = "Power_" + powerNames[i];
                    var powerT = bottomPowersT.Find(pName);
                    if (powerT == null) continue;

                    // Set Slot RectTransform (Square 116x116!)
                    SetAnchor(powerT, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(slotXPositions[i], -115f), new Vector2(116f, 116f));

                    var btn = powerT.GetComponent<Button>();
                    if (btn == null) btn = powerT.gameObject.AddComponent<Button>();

                    // Main Slot Image (preserveAspect = true ensures zero distortion!)
                    var iconImg = powerT.GetComponent<Image>();
                    if (iconImg != null)
                    {
                        var sCard = LoadSprite(spriteNames[i]);
                        if (sCard != null) iconImg.sprite = sCard;
                        iconImg.preserveAspect = true;
                        iconImg.raycastTarget = true;
                        btn.targetGraphic = iconImg;
                    }

                    // Button feedback colors
                    var colors = btn.colors;
                    colors.normalColor = Color.white;
                    colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
                    colors.pressedColor = new Color(0.72f, 0.72f, 0.72f, 1f);
                    colors.selectedColor = Color.white;
                    btn.colors = colors;

                    var nav = btn.navigation;
                    nav.mode = Navigation.Mode.None;
                    btn.navigation = nav;

                    // Selected Glow Outline (Square matching card!)
                    var glowT = powerT.Find("SelectedGlow");
                    if (glowT == null)
                    {
                        var glowGO = new GameObject("SelectedGlow");
                        glowGO.transform.SetParent(powerT, false);
                        glowT = glowGO.transform;
                    }
                    var gImg = glowT.GetComponent<Image>();
                    if (gImg == null) gImg = glowT.gameObject.AddComponent<Image>();
                    if (sSelectedGlow != null) gImg.sprite = sSelectedGlow;
                    gImg.type = Image.Type.Simple;
                    gImg.preserveAspect = true;
                    gImg.color = new Color(1f, 0.88f, 0.25f, 0.95f);
                    gImg.raycastTarget = false;
                    var glowRT = glowT.GetComponent<RectTransform>();
                    glowRT.anchorMin = new Vector2(0.5f, 0.5f);
                    glowRT.anchorMax = new Vector2(0.5f, 0.5f);
                    glowRT.pivot = new Vector2(0.5f, 0.5f);
                    glowRT.anchoredPosition = Vector2.zero;
                    glowRT.sizeDelta = new Vector2(122f, 122f);
                    glowT.gameObject.SetActive(i == 0); // Sunny selected by default

                    // Hotkey Badge in Top-Left
                    var badgeT = powerT.Find("HotkeyBadge");
                    if (badgeT != null)
                    {
                        SetAnchor(badgeT, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -4f), new Vector2(24f, 24f));
                        var bImg = badgeT.GetComponent<Image>();
                        if (bImg != null) { bImg.sprite = sSquareBtn; bImg.preserveAspect = true; bImg.raycastTarget = false; }
                        var bTxt = badgeT.GetComponentInChildren<TMP_Text>();
                        if (bTxt != null)
                        {
                            var brt = bTxt.GetComponent<RectTransform>();
                            brt.anchorMin = Vector2.zero;
                            brt.anchorMax = Vector2.one;
                            brt.offsetMin = Vector2.zero;
                            brt.offsetMax = Vector2.zero;
                            bTxt.fontSize = 12f;
                            bTxt.fontStyle = FontStyles.Bold;
                            bTxt.alignment = TextAlignmentOptions.Center;
                            bTxt.color = Color.white;
                            bTxt.raycastTarget = false;
                        }
                    }

                    // Bottom Name text
                    var nameTxt = FindComponent<TMP_Text>(powerT, "Name");
                    if (nameTxt != null)
                    {
                        var nrt = nameTxt.GetComponent<RectTransform>();
                        nrt.anchorMin = new Vector2(0.5f, 0f);
                        nrt.anchorMax = new Vector2(0.5f, 0f);
                        nrt.pivot = new Vector2(0.5f, 0f);
                        nrt.anchoredPosition = new Vector2(0f, 9f);
                        nrt.sizeDelta = new Vector2(100f, 18f);
                        nameTxt.fontSize = 12f;
                        nameTxt.fontStyle = FontStyles.Bold;
                        nameTxt.alignment = TextAlignmentOptions.Center;
                        nameTxt.color = new Color(1f, 0.91f, 0.64f);
                        nameTxt.raycastTarget = false;
                    }

                    // Cooldown ring & timer
                    var cdRingImg = FindComponent<Image>(powerT, "CooldownRing");
                    if (cdRingImg != null)
                    {
                        SetAnchor(cdRingImg.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-4f, -4f), new Vector2(32f, 32f));
                        cdRingImg.sprite = sCdRing;
                        cdRingImg.preserveAspect = true;
                        cdRingImg.raycastTarget = false;
                        cdRingImg.type = Image.Type.Filled;
                        cdRingImg.fillMethod = Image.FillMethod.Radial360;
                        cdRingImg.fillOrigin = (int)Image.Origin360.Top;
                        cdRingImg.fillClockwise = false;
                        cdRingImg.fillAmount = 0f;
                    }
                    var cdTxt = FindComponent<TMP_Text>(powerT, "Cooldown");
                    if (cdTxt != null)
                    {
                        SetAnchor(cdTxt.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-4f, -4f), new Vector2(32f, 32f));
                        cdTxt.fontSize = 11f;
                        cdTxt.fontStyle = FontStyles.Bold;
                        cdTxt.alignment = TextAlignmentOptions.Center;
                        cdTxt.color = Color.white;
                        cdTxt.raycastTarget = false;
                        cdTxt.gameObject.SetActive(false);
                    }

                    // Persistent OnClick listener with EditorAndRuntime
                    int powerIndex = i;
                    while (btn.onClick.GetPersistentEventCount() > 0)
                    {
                        UnityEventTools.RemovePersistentListener(btn.onClick, 0);
                    }
                    UnityEventTools.AddIntPersistentListener(btn.onClick, hud.OnPowerButtonClicked, powerIndex);
                    var btnSo = new SerializedObject(btn);
                    var callsProp = btnSo.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
                    if (callsProp.arraySize > 0)
                    {
                        callsProp.GetArrayElementAtIndex(0).FindPropertyRelative("m_CallState").enumValueIndex = 1; // EditorAndRuntime
                        btnSo.ApplyModifiedProperties();
                    }

                    // Register in SerializedProperty
                    powerSlotsProp.InsertArrayElementAtIndex(i);
                    var elem = powerSlotsProp.GetArrayElementAtIndex(i);
                    elem.FindPropertyRelative("powerType").enumValueIndex = (int)powerTypes[i];
                    elem.FindPropertyRelative("button").objectReferenceValue = btn;
                    elem.FindPropertyRelative("iconImage").objectReferenceValue = iconImg;
                    elem.FindPropertyRelative("selectedGlow").objectReferenceValue = glowT.gameObject;
                    elem.FindPropertyRelative("cooldownRadial").objectReferenceValue = cdRingImg;
                    elem.FindPropertyRelative("cooldownTimerText").objectReferenceValue = cdTxt;
                    elem.FindPropertyRelative("nameText").objectReferenceValue = nameTxt;
                    elem.FindPropertyRelative("hotkeyBadgeText").objectReferenceValue = badgeT != null ? badgeT.GetComponentInChildren<TMP_Text>() : null;
                }
            }

            // ==========================================
            // 6. MODALS: PAUSE & SETTINGS
            // ==========================================
            var pauseModalT = FindTransform(root, "Static_PauseMenu");
            var settingsModalT = FindTransform(root, "Static_Settings");

            if (pauseModalT != null)
            {
                SetProperty(so, "pauseMenuModal", pauseModalT.gameObject);
                var resBtn = EnsureButton(pauseModalT, "Button_Resume");
                var restBtn = EnsureButton(pauseModalT, "Button_Restart World");
                var setModalBtn = EnsureButton(pauseModalT, "Button_Settings");
                var quitBtn = EnsureButton(pauseModalT, "Button_Main Menu");
                var closePBtn = EnsureButton(pauseModalT, "Close");

                SetProperty(so, "resumeButton", resBtn);
                SetProperty(so, "restartButton", restBtn);
                SetProperty(so, "settingsModalButton", setModalBtn);
                SetProperty(so, "quitButton", quitBtn);
                SetProperty(so, "pauseCloseButton", closePBtn);

                pauseModalT.gameObject.SetActive(false);
            }

            if (settingsModalT != null)
            {
                SetProperty(so, "settingsModal", settingsModalT.gameObject);
                var closeSBtn = EnsureButton(settingsModalT, "Close");
                SetProperty(so, "settingsCloseButton", closeSBtn);

                WireVolumeSlider(settingsModalT, "Track0", "Knob0", "Value0", 0.8f, "%");
                WireVolumeSlider(settingsModalT, "Track1", "Knob1", "Value1", 0.7f, "%");
                WireVolumeSlider(settingsModalT, "Track2", "Knob2", "Value2", 0.9f, "%");
                WireVolumeSlider(settingsModalT, "Track3", "Knob3", "Value3", 1.25f, "x", 0.5f, 2.5f);

                EnsureButton(settingsModalT, "FullscreenToggle", () => {
                    Screen.fullScreen = !Screen.fullScreen;
                });

                settingsModalT.gameObject.SetActive(false);
            }

            so.ApplyModifiedProperties();

            // Save Prefab
            PrefabUtility.SaveAsPrefabAssetAndConnect(canvasGO, prefabPath, InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(uiScene, uiScenePath);
            Debug.Log($"[WireUpHUDLayout] Successfully wired full HUD layout and saved prefab to {prefabPath}!");

            // 7. Also ensure GameWorld.unity has the updated GameHUD prefab instantiated!
            if (System.IO.File.Exists(worldScenePath))
            {
                var worldScene = EditorSceneManager.OpenScene(worldScenePath, OpenSceneMode.Single);

                var oldCanvas = GameObject.Find("GameHUD_Canvas");
                if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

                if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
                {
                    var esGO = new GameObject("EventSystem");
                    esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
                    esGO.AddComponent<InputSystemUIInputModule>();
                }

                var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (hudPrefab != null)
                {
                    var hudInstance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
                    hudInstance.name = "GameHUD_Canvas";

                    var hudComp = hudInstance.GetComponent<HUDController>();
                    var dpc = Object.FindFirstObjectByType<TheGodAbove.Weather.DivinePowerCaster>();
                    if (dpc != null)
                    {
                        var soDpc = new SerializedObject(dpc);
                        var prop = soDpc.FindProperty("hudController");
                        if (prop != null) prop.objectReferenceValue = hudComp;
                        soDpc.ApplyModifiedProperties();
                    }

                    var gm = Object.FindFirstObjectByType<TheGodAbove.Core.GameManager>();
                    if (gm != null)
                    {
                        var soGm = new SerializedObject(gm);
                        var prop = soGm.FindProperty("hudController");
                        if (prop != null) prop.objectReferenceValue = hudComp;
                        soGm.ApplyModifiedProperties();
                    }
                }

                EditorSceneManager.SaveScene(worldScene);
                Debug.Log("[WireUpHUDLayout] Instantiated updated functional HUD in GameWorld.unity!");
            }
        }

        private static void AlignSquareButton(Transform parent, string name, float posX, Sprite sprite)
        {
            var t = parent.Find(name);
            if (t == null) return;
            SetAnchor(t, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(posX, 0f), new Vector2(52f, 52f));
            var img = t.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = sprite;
                img.preserveAspect = true;
                img.raycastTarget = true;
            }
        }

        private static void AlignStatRow(Transform parent, string iconName, string labelName, string valName, float posY, Sprite iconSprite, string label, string defaultVal)
        {
            var iconT = parent.Find(iconName);
            if (iconT != null)
            {
                SetAnchor(iconT, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(24f, posY), new Vector2(22f, 22f));
                var img = iconT.GetComponent<Image>();
                if (img != null) { img.sprite = iconSprite; img.preserveAspect = true; img.raycastTarget = false; }
            }

            var lblT = parent.Find(labelName);
            if (lblT != null)
            {
                SetAnchor(lblT, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(56f, posY), new Vector2(140f, 22f));
                var txt = lblT.GetComponent<TMP_Text>();
                if (txt != null) { txt.fontSize = 13f; txt.color = new Color(0.78f, 0.85f, 0.92f); txt.text = label; }
            }

            var valT = parent.Find(valName);
            if (valT != null)
            {
                SetAnchor(valT, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-24f, posY), new Vector2(65f, 22f));
                var txt = valT.GetComponent<TMP_Text>();
                if (txt != null) { txt.fontSize = 14f; txt.fontStyle = FontStyles.Bold; txt.color = new Color(0.31f, 1f, 0.63f); txt.alignment = TextAlignmentOptions.Right; txt.text = defaultVal; }
            }
        }

        private static void SetAnchor(Transform t, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var rt = t.GetComponent<RectTransform>();
            if (rt == null) return;
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private static Sprite LoadSprite(string filename)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(UIAssetPath + filename);
        }

        private static void WireVolumeSlider(Transform root, string trackName, string knobName, string valueTxtName, float defaultVal, string unit, float min = 0f, float max = 1f)
        {
            var track = FindTransform(root, trackName);
            var valTxt = FindComponent<TMP_Text>(root, valueTxtName);
            if (track == null) return;

            var tImg = track.GetComponent<Image>();
            if (tImg != null) tImg.raycastTarget = true;

            var slider = track.GetComponent<Slider>();
            if (slider == null) slider = track.gameObject.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = defaultVal;

            slider.onValueChanged.RemoveAllListeners();
            slider.onValueChanged.AddListener((v) => {
                if (valTxt != null)
                {
                    if (unit == "%") valTxt.text = $"{(int)(v * 100)}%";
                    else valTxt.text = $"{v:F2}{unit}";
                }
            });
        }

        private static Button EnsureButton(Transform root, string name, System.Action onClick = null)
        {
            var t = FindTransform(root, name);
            if (t == null) return null;
            var btn = t.GetComponent<Button>();
            if (btn == null) btn = t.gameObject.AddComponent<Button>();

            var img = t.GetComponent<Image>();
            if (img != null)
            {
                img.raycastTarget = true;
                btn.targetGraphic = img;
            }
            var txt = t.GetComponent<TMP_Text>();
            if (txt != null)
            {
                txt.raycastTarget = true;
                if (btn.targetGraphic == null) btn.targetGraphic = txt;
            }

            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            colors.selectedColor = Color.white;
            btn.colors = colors;

            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;

            if (onClick != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => onClick());
            }
            return btn;
        }

        private static Slider EnsureSlider(Transform root, string name, Image fillImg)
        {
            var t = FindTransform(root, name);
            if (t == null) return null;
            var slider = t.GetComponent<Slider>();
            if (slider == null) slider = t.gameObject.AddComponent<Slider>();
            if (fillImg != null)
            {
                fillImg.raycastTarget = false;
                fillImg.type = Image.Type.Filled;
                fillImg.fillMethod = Image.FillMethod.Horizontal;
                slider.targetGraphic = fillImg;
            }
            return slider;
        }

        private static Transform FindTransform(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform child in root)
            {
                var result = FindTransform(child, name);
                if (result != null) return result;
            }
            return null;
        }

        private static T FindComponent<T>(Transform root, string name) where T : Component
        {
            var t = FindTransform(root, name);
            return t != null ? t.GetComponent<T>() : null;
        }

        private static void SetProperty(SerializedObject so, string propName, Object value)
        {
            var prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
            }
        }
    }
}

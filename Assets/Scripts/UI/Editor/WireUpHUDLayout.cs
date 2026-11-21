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

            // Ensure GraphicRaycaster
            var raycaster = canvasGO.GetComponent<GraphicRaycaster>();
            if (raycaster == null) raycaster = canvasGO.AddComponent<GraphicRaycaster>();
            raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;
            raycaster.ignoreReversedGraphics = true;

            // Ensure HUDController
            var hud = canvasGO.GetComponent<HUDController>();
            if (hud == null)
            {
                hud = canvasGO.AddComponent<HUDController>();
            }

            var so = new SerializedObject(hud);

            // Find all UI elements
            Transform root = canvasGO.transform.Find("StaticReferenceLayout");
            if (root == null) root = canvasGO.transform;

            // --- Currencies ---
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

            // --- Top-Right Menu & World Card ---
            var pauseBtn = EnsureButton(root, "Pause");
            var settingsBtn = EnsureButton(root, "Settings");
            var helpBtn = EnsureButton(root, "Help");
            SetProperty(so, "pauseButton", pauseBtn);
            SetProperty(so, "settingsButton", settingsBtn);
            SetProperty(so, "helpButton", helpBtn);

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

            // --- Left Panel God Progression ---
            var godLvlTxt = FindComponent<TMP_Text>(root, "GodLevelNumber");
            var upgBtn = EnsureButton(root, "UpgradeButton");
            var upgCostTxt = FindComponent<TMP_Text>(root, "UpgradeCost");
            var statCoolTxt = FindComponent<TMP_Text>(root, "StatValue0");
            var statProdTxt = FindComponent<TMP_Text>(root, "StatValue1");
            var happyPctTxt = FindComponent<TMP_Text>(root, "HappinessPercent");
            var happyStateTxt = FindComponent<TMP_Text>(root, "HappyState");
            var happyBar = FindComponent<Image>(root, "HappinessBar");
            var happySlider = EnsureSlider(root, "HappinessBar", happyBar);

            SetProperty(so, "godLevelText", godLvlTxt);
            SetProperty(so, "upgradeButton", upgBtn);
            SetProperty(so, "upgradeCostText", upgCostTxt);
            SetProperty(so, "cooldownStatText", statCoolTxt);
            SetProperty(so, "productionStatText", statProdTxt);
            SetProperty(so, "happinessPercentText", happyPctTxt);
            SetProperty(so, "happinessStateText", happyStateTxt);
            SetProperty(so, "happinessSlider", happySlider);

            // --- Action Prompt Banner ---
            var instructTxt = FindComponent<TMP_Text>(root, "Instruction");
            SetProperty(so, "actionPromptText", instructTxt);

            // --- Divine Power Slots (1 - 6) ---
            var powerSlotsProp = so.FindProperty("powerSlots");
            powerSlotsProp.ClearArray();

            string[] powerNames = new string[] { "SUNNY", "RAIN", "HOT", "LIGHTNING", "WIND", "COLD" };
            DivinePowerType[] powerTypes = new DivinePowerType[] {
                DivinePowerType.Sunny,
                DivinePowerType.Rainy,
                DivinePowerType.Hot,
                DivinePowerType.Lightning,
                DivinePowerType.Wind,
                DivinePowerType.Cold
            };

            // Background container should not block children
            var bottomPowersT = root.Find("Bottom_DivinePowers");
            if (bottomPowersT != null)
            {
                var bgImg = bottomPowersT.GetComponent<Image>();
                if (bgImg != null) bgImg.raycastTarget = false;
            }

            for (int i = 0; i < powerNames.Length; i++)
            {
                string pName = "Power_" + powerNames[i];
                var powerT = FindTransform(root, pName);
                if (powerT == null) continue;

                var btn = powerT.GetComponent<Button>();
                if (btn == null) btn = powerT.gameObject.AddComponent<Button>();

                // 1. Explicitly enable raycastTarget on the button image so mouse clicks register!
                var iconImg = powerT.GetComponent<Image>();
                if (iconImg != null)
                {
                    iconImg.raycastTarget = true;
                    btn.targetGraphic = iconImg;
                }

                // 2. Button visual feedback
                var colors = btn.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
                colors.pressedColor = new Color(0.72f, 0.72f, 0.72f, 1f);
                colors.selectedColor = Color.white;
                btn.colors = colors;

                var nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;

                // 3. Selection glow outline
                var glowT = powerT.Find("SelectedGlow");
                if (glowT == null)
                {
                    var glowGO = new GameObject("SelectedGlow");
                    glowGO.transform.SetParent(powerT, false);
                    var glowImg = glowGO.AddComponent<Image>();
                    var sGlow = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/the_god_above_ui_assets/selected_glow_button.png");
                    if (sGlow != null) glowImg.sprite = sGlow;
                    glowImg.color = new Color(1f, 0.85f, 0.2f, 0.8f);
                    glowImg.rectTransform.anchorMin = Vector2.zero;
                    glowImg.rectTransform.anchorMax = Vector2.one;
                    glowImg.rectTransform.sizeDelta = new Vector2(12f, 12f);
                    glowT = glowGO.transform;
                }
                var gImg = glowT.GetComponent<Image>();
                if (gImg != null) gImg.raycastTarget = false;
                glowT.gameObject.SetActive(i == 0); // Sunny selected by default

                // 4. Cooldown ring image & text
                var cdRingImg = FindComponent<Image>(powerT, "CooldownRing");
                if (cdRingImg != null)
                {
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
                    cdTxt.raycastTarget = false;
                    cdTxt.gameObject.SetActive(false);
                }

                // 5. Child label texts and badges should not block the button
                var nameTxt = FindComponent<TMP_Text>(powerT, "Name");
                if (nameTxt != null) nameTxt.raycastTarget = false;

                var badgeT = powerT.Find("HotkeyBadge");
                if (badgeT != null)
                {
                    var bImg = badgeT.GetComponent<Image>();
                    if (bImg != null) bImg.raycastTarget = false;
                    var bTxt = badgeT.GetComponentInChildren<TMP_Text>();
                    if (bTxt != null) bTxt.raycastTarget = false;
                }
                var badgeTxt = FindComponent<TMP_Text>(powerT, "Key");
                if (badgeTxt != null) badgeTxt.raycastTarget = false;

                // 6. Add persistent OnClick event in Inspector with EditorAndRuntime state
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

                // 7. Register in SerializedProperty
                powerSlotsProp.InsertArrayElementAtIndex(i);
                var elem = powerSlotsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("powerType").enumValueIndex = (int)powerTypes[i];
                elem.FindPropertyRelative("button").objectReferenceValue = btn;
                elem.FindPropertyRelative("iconImage").objectReferenceValue = iconImg;
                elem.FindPropertyRelative("selectedGlow").objectReferenceValue = glowT.gameObject;
                elem.FindPropertyRelative("cooldownRadial").objectReferenceValue = cdRingImg;
                elem.FindPropertyRelative("cooldownTimerText").objectReferenceValue = cdTxt;
                elem.FindPropertyRelative("nameText").objectReferenceValue = nameTxt;
                elem.FindPropertyRelative("hotkeyBadgeText").objectReferenceValue = badgeTxt;
            }

            // --- Modals: Pause Menu & Settings ---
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

                // Hide by default in game!
                pauseModalT.gameObject.SetActive(false);
            }

            if (settingsModalT != null)
            {
                SetProperty(so, "settingsModal", settingsModalT.gameObject);
                var closeSBtn = EnsureButton(settingsModalT, "Close");
                SetProperty(so, "settingsCloseButton", closeSBtn);

                // Add functional volume sliders
                WireVolumeSlider(settingsModalT, "Track0", "Knob0", "Value0", 0.8f, "%");
                WireVolumeSlider(settingsModalT, "Track1", "Knob1", "Value1", 0.7f, "%");
                WireVolumeSlider(settingsModalT, "Track2", "Knob2", "Value2", 0.9f, "%");
                WireVolumeSlider(settingsModalT, "Track3", "Knob3", "Value3", 1.25f, "x", 0.5f, 2.5f);

                // Fullscreen toggle button
                EnsureButton(settingsModalT, "FullscreenToggle", () => {
                    Screen.fullScreen = !Screen.fullScreen;
                });

                // Hide by default in game!
                settingsModalT.gameObject.SetActive(false);
            }

            so.ApplyModifiedProperties();

            // Save Prefab
            PrefabUtility.SaveAsPrefabAssetAndConnect(canvasGO, prefabPath, InteractionMode.AutomatedAction);
            EditorSceneManager.SaveScene(uiScene, uiScenePath);
            Debug.Log($"[WireUpHUDLayout] Successfully wired full HUD layout and saved prefab to {prefabPath}!");

            // 2. Also ensure GameWorld.unity has the working GameHUD prefab instantiated!
            if (System.IO.File.Exists(worldScenePath))
            {
                var worldScene = EditorSceneManager.OpenScene(worldScenePath, OpenSceneMode.Single);

                // Remove old canvas if exists
                var oldCanvas = GameObject.Find("GameHUD_Canvas");
                if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

                // Ensure EventSystem
                if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
                {
                    var esGO = new GameObject("EventSystem");
                    esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
                    esGO.AddComponent<InputSystemUIInputModule>();
                }

                // Instantiate new HUD Prefab
                var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (hudPrefab != null)
                {
                    var hudInstance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
                    hudInstance.name = "GameHUD_Canvas";

                    // Bind to managers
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
                Debug.Log("[WireUpHUDLayout] Instantiated functional HUD in GameWorld.unity!");
            }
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

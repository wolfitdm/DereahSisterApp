using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Generator.MetadataAccess;
using Il2CppInterop.Generator.Runners;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;
using System;
using BepInEx.Configuration;
using Input = UnityEngine.Input;
using KeyCode = UnityEngine.KeyCode;
using MethodInfo = System.Reflection.MethodInfo;
using System.Runtime.Serialization;

namespace DereahSisterAppBepInEx_IL2CPP
{
    [BepInPlugin("com.wolfitdm.DereahSisterAppBepInEx_IL2CPP", "DereahSisterAppBepInEx Plugin_IL2CPP", "1.0.0.0")]
    public class DereahSisterAppBepInEx_IL2CPP : BasePlugin
    {
        internal static new ManualLogSource Log;
        internal static new ManualLogSource Logger;

        private static KeyCode KeyCodeResetTouchStatus = KeyCode.P;
        private static KeyCode KeyCodeResetTouchStatus2 = KeyCode.Q;
        private static ConfigEntry<KeyCode> configKeyCodeResetTouchStatus;
        private static ConfigEntry<KeyCode> configKeyCodeResetTouchStatus2;
        private static ConfigEntry<bool> configResetTouchStatus;
        private static ConfigEntry<bool> configResetTouchStatus2;

        private void initConfig()
        {
            configKeyCodeResetTouchStatus = Config.Bind("General",
                       "KeyCodeResetTouchStatus",
                        KeyCode.P,
                       "KeyCode to reset touch status, default P");

            configKeyCodeResetTouchStatus2 = Config.Bind("General",
                       "KeyCodeResetTouchStatus2",
                        KeyCode.Q,
                       "KeyCode to reset touch status 2, default Q");

            configResetTouchStatus = Config.Bind("General",
                       "ResetTouchStatus",
                       false,
                       "Reset Touch Status, default false");

            configResetTouchStatus2 = Config.Bind("General",
                       "ResetTouchStatus2",
                       false,
                       "Reset Touch Status2, default false");

            KeyCodeResetTouchStatus = configKeyCodeResetTouchStatus.Value;
            KeyCodeResetTouchStatus2 = configKeyCodeResetTouchStatus2.Value;
            resetTouchStatus = configResetTouchStatus.Value;
            resetTouchStatus2 = configResetTouchStatus2.Value;
        }

        public DereahSisterAppBepInEx_IL2CPP()
        {
        }

        public static Type MyGetType(string originalClassName)
        {
            return Type.GetType(originalClassName + ",Assembly-CSharp");
        }

        public static IntPtr MyGetTypeIL2CPP(string originalClassName)
        {
            return IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", originalClassName);
        }


        public static Type oldMyGetType(string originalClassName)
        {
            Type originalClass = null;

            try
            {
                switch (originalClassName)
                {
                    /*case "ActionManager":
                        {
                            originalClass = typeof(ActionManager);
                        }
                        break;
                    */

                    default:
                        {
                            originalClass = MyGetType(originalClassName);
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                originalClass = null;
            }


            if (originalClass == null)
            {
                Logger.LogInfo($"GetType {originalClassName} == null");
                return null;
            }

            return originalClass;
        }
		
        public static void PatchHarmonyMethod(Type originalClass, string originalMethodName, string patchedMethodName, bool usePrefix, bool usePostfix, Type[] parameters = null)
        {
            // Create a new Harmony instance with a unique ID
            var harmony = new Harmony("com.wolfitdm.SlutPhoneBepInEx");

            string originalClassName = "";

            if (originalClass == null)
            {
                Log.LogInfo($"GetType {originalClassName} == null");
                return;
            }

            // Or apply patches manually
            MethodInfo original = null;

            if (parameters == null)
            {
                original = AccessTools.Method(originalClass, originalMethodName);
            }
            else
            {
                original = AccessTools.Method(originalClass, originalMethodName, parameters);
            }

            if (original == null)
            {
                Log.LogInfo($"AccessTool.Method original {originalClassName} == null");
                return;
            }

            MethodInfo patched = AccessTools.Method(typeof(DereahSisterAppBepInEx_IL2CPP), patchedMethodName);

            if (patched == null)
            {
                Log.LogInfo($"AccessTool.Method patched {patchedMethodName} == null");
                return;

            }

            HarmonyMethod patchedMethod = new HarmonyMethod(patched);
            var prefixMethod = usePrefix ? patchedMethod : null;
            var postfixMethod = usePostfix ? patchedMethod : null;

            harmony.Patch(original,
                prefix: prefixMethod, 
                postfix: postfixMethod);
        }

        public static void patchHarmonyMethods()
        {
            try
            {
                PatchHarmonyMethod(typeof(ExpressionController), "Start", "ExpressionController_Start", false, true, new Type[] {});
            }
            catch (Exception e)
            {
            }

            try
            {
                PatchHarmonyMethod(typeof(CharacterTouchController), "Start", "CharacterTouchController_Start", false, true, new Type[] { });
            }
            catch (Exception e)
            {
            }

            try
            {
                PatchHarmonyMethod(typeof(CharacterEcstasyState), "Start", "CharacterEcstasyState_Start", false, true, new Type[] { });
            }
            catch (Exception e)
            {
            }

            try
            {
                PatchHarmonyMethod(typeof(ExpressionController), "Update", "ExpressionController_Update", true, false, new Type[] { });
            }
            catch (Exception e)
            {
            }
        }

        private static ExpressionController expressionControllerInstance = null;
        private static CharacterTouchController characterTouchControllerInstance = null;
        private static CharacterEcstasyState characterEcstasyStateInstance = null;
        public static void ExpressionController_Start(ExpressionController __instance)
        {
            if (expressionControllerInstance != null)
            {
                return;
            }
            expressionControllerInstance = __instance;
            return;
        }

        public static void CharacterTouchController_Start(CharacterTouchController __instance)
        {
            if (characterTouchControllerInstance != null)
            { 
                return; 
            }
            characterTouchControllerInstance= __instance;
        }

        public static void CharacterEcstasyState_Start(CharacterEcstasyState __instance)
        {
            if (characterEcstasyStateInstance != null)
            {
                return;
            }
            characterEcstasyStateInstance = __instance;
        }

        public static bool resetTouchStatus = false;
        public static bool resetTouchStatus2 = false;
        public static bool ExpressionController_Update()
        {
            if (expressionControllerInstance == null)
            {
                return true; 
            }

            if (characterTouchControllerInstance == null)
            {
                return true;
            }

            if (characterEcstasyStateInstance == null)
            {
                return true;
            }

            if (Input.GetKeyUp(KeyCodeResetTouchStatus))
            {
                resetTouchStatus = !resetTouchStatus;
                configResetTouchStatus.Value = resetTouchStatus;

                if (resetTouchStatus)
                {
                    Logger.LogInfo("ResetTouchStatus: on");
                } else
                {
                    Logger.LogInfo("ResetTouchStatus: off");
                }
            }

            if (Input.GetKeyUp(KeyCodeResetTouchStatus2))
            {
                resetTouchStatus2 = !resetTouchStatus2;
                configResetTouchStatus2.Value = resetTouchStatus2;

                if (resetTouchStatus2)
                {
                    Logger.LogInfo("ResetTouchStatus2: on");
                }
                else
                {
                    Logger.LogInfo("ResetTouchStatus2: off");
                }
            }

            if (resetTouchStatus)
            {
                characterTouchControllerInstance.resetTouchStatus();
            }

            if (resetTouchStatus2)
            {
                characterTouchControllerInstance.posture_change_and_exhaustion_plus_time = 0;
                characterTouchControllerInstance.TouchStatusEcstasy = 0;
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.decreaseEcstasy();
                characterEcstasyStateInstance.setUI_EcstasyValue();
                characterEcstasyStateInstance.getPeekDamage(-100, TouchController.TouchPart.mouth);
                characterEcstasyStateInstance.EXHAUSTION = 0;
                characterEcstasyStateInstance.EXHAUSTION_b = 0;
                characterTouchControllerInstance.GAME_MAIN_CONTROLLER.SAVE_CONTROLLER.GAME_DATA.exp += 100000;
            }

            return true;
        }
        public override void Load()
        {
            Logger = base.Log;
            Log = base.Log;
            initConfig();
            patchHarmonyMethods();


            if (resetTouchStatus)
            {
                Logger.LogInfo("ResetTouchStatus: on");
            }
            else
            {
                Logger.LogInfo("ResetTouchStatus: off");
            }

            if (resetTouchStatus2)
            {
                Logger.LogInfo("ResetTouchStatus2: on");
            }
            else
            {
                Logger.LogInfo("ResetTouchStatus2: off");
            }
        }     
    }
}
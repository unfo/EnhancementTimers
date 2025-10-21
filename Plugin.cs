using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

using BepInEx;
using BepInEx.Logging;

using HarmonyLib;
using HarmonyLib.Tools;
using UnityEngine.UIElements;

using Gameplay.Enhancements;
using CG.Ship.Modules;
using Gameplay.Atmosphere;

using Newtonsoft.Json;
using Gameplay.Enhancements.AuxiliaryPowerManagement;
using Gameplay.Helm;
using UnityEngine;
using Gameplay.Chat;
using Gameplay.CompositeWeapons;
using UI.Chat;
using UI.PilotHUD;

namespace EnhancementTimers
{

    [BepInPlugin("fi.jw.voidcrew.timers", "Enhancement Timers", "1.0.0.0")]
    [BepInProcess("Void Crew.exe")]
    public class EnhancementTimers : BaseUnityPlugin
    {
        const string pluginGUID = "fi.jw.voidcrew.timers";
        const string pluginName = "Enhancement Timers";
        const string pluginVersion = "1.0.0.0";
        private Harmony HarmonyInstance = null;
        public static ManualLogSource logger = BepInEx.Logging.Logger.CreateLogSource(pluginName);

        private void Awake()
        {
            // Plugin startup logic
            //Logger = base.Logger;
            EnhancementTimers.logger.LogInfo($"Enhancement timers !");
            try
            {
                HarmonyInstance = new Harmony(pluginGUID);
                Assembly assembly = Assembly.GetExecutingAssembly();
                HarmonyInstance.PatchAll(assembly);
                EnhancementTimers.logger.LogInfo($"Plugin {pluginName} version {pluginVersion} loaded.");
                ModdingUtils.RegisterLocalMod();
            }
            catch (Exception e)
            {
                EnhancementTimers.logger.LogError($"Could not load plugin {pluginName}: {e}");
            }
            //EnhancementCrypticAnimator eca = new EnhancementCrypticAnimator();
        }
    }



    [Harmony]
    public static class EnhancementActivations
    {
        static TextChatVE textchat = null;
        static WeaponPivot tykki = null;
        static float HelmDirection = 0f;
        static float TurretDirection = 0f;
        static int PilotHUD_Patch_Counter = 0;


        [HarmonyPostfix]
        [HarmonyPatch(typeof(EnhancementSwitchActivator), "Awake")]
        public static void Enhancement_StateChanged_Post(EnhancementSwitchActivator __instance)
        {
            EnhancementTimers.logger.LogInfo("4 HarmonyPrefix for EnhancementSwitchActivator Awake");
            var runtime = __instance?.GetType(); // subclass at runtime
            EnhancementTimers.logger.LogInfo($"runtime={runtime?.FullName}");

            var trv = Traverse.Create(__instance);
            var info = new Dictionary<string, object>();
            trv.Fields().ForEach(name => info[name] = trv.Field(name).GetValue());
            var trv_json = JsonConvert.SerializeObject(info, Formatting.Indented,
                new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

            EnhancementTimers.logger.LogInfo($"<traverse-json>{trv_json}</traverse-json>");
            var json = JsonConvert.SerializeObject(__instance, Formatting.Indented,
                new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

            EnhancementTimers.logger.LogInfo($"<JSON>{json}</JSON>");

        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(AuxiliaryPowerController), MethodType.Constructor)]
        static void AuxiliaryPowerController_Constructor_Prefix(AuxiliaryPowerController __instance)
        {
            EnhancementTimers.logger.LogWarning("HarmonyPrefix for AuxiliaryPowerController constructor");

        }
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Gameplay.Helm.ShipExternalCamera), "RotateCamera")]
        static void CameraRotation_Patch(Gameplay.Helm.ShipExternalCamera __instance, UnityEngine.Vector2 mouseDelta)
        {
            UnityEngine.Vector2 euler = __instance.EulerRotation;
            HelmDirection = euler.x;

            //EnhancementTimers.logger.LogWarning($"RotateCamera :: {mouseDelta} :: euler :: {euler}");
            if (tykki != null)
            {
                UnityEngine.Vector3 weapEuler = tykki.SharedData.WorldRotation.eulerAngles;
                //EnhancementTimers.logger.LogInfo($"    WEAPON PIVOT still at euler :: {weapEuler}");
                TurretDirection = weapEuler.x;
            }

        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(WeaponPivot), "Rotate")]
        static void WeaponPivot_Tracker(WeaponPivot __instance, UnityEngine.Vector2 rotation)
        {
            if (tykki == null)
            {
                tykki = __instance;
            }
            UnityEngine.Vector3 euler = __instance.SharedData.WorldRotation.eulerAngles;
            //EnhancementTimers.logger.LogInfo($"WEAPON PIVOT :: {rotation} :: euler :: {euler}");
            TurretDirection = euler.x;

        }

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(TurretChair), "SendInput")]
        //static void Turre_Tracker(TurretChair __instance, WeaponActionType type, object data)
        //{
        //    EnhancementTimers.logger.LogInfo($"Turre! :: {type} :: data :: {data}");

        //}

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(WeaponEventPropagator), "ApplyEvent")]
        //static void Turre_Tracker(WeaponEventPropagator __instance, WeaponEvent weaponEvent)
        //{
        //    WeaponEventType wet = weaponEvent.Type;
        //    WeaponEventData wed = weaponEvent.Data;
        //    if (wet == WeaponEventType.Steer || wet == WeaponEventType.Aim)
        //    {
        //        EnhancementTimers.logger.LogInfo($"WET steering or aiming {wet} with data: {wed}");
        //        try
        //        {
        //            WESteerData wsd = (WESteerData)wed;
        //            Vector2 delta = wsd.Delta;
        //            EnhancementTimers.logger.LogInfo($"WESteerData.Delta = {delta}");
        //        }
        //        catch (Exception e)
        //        {
        //            EnhancementTimers.logger.LogError($"O-ou: {e}");

        //        }
        //    }

        //}

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(ShipExternalCamera), "OnEnable")]
        //static void ExtCamera_Enable_Patch(ShipExternalCamera __instance)
        //{
        //    UnityEngine.Vector2 euler = __instance.EulerRotation;
        //    EnhancementTimers.logger.LogWarning($"External Camera OnEnable() :: euler :: {euler}");

        //}

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CentralShipComputerModule), "EnterStateOn")]
        static void Homonculus_Has_Entered_The_Chat(CentralShipComputerModule __instance)
        {
            EnhancementTimers.logger.LogWarning($"Homonculus has been turned on by you!");
            if (textchat != null)
            {
                EnhancementTimers.logger.LogWarning($">> Adding Homonculus activation message to chat log.");
                textchat.AddLog(new Log {  Sender = "<color=#FF7800>jw</color>", Message = "<b>Homonculus</b> activated. Good boy!" });  
                EnhancementTimers.logger.LogWarning($">> did it come through?");
                //textchat.AddLog(new Log { "Voice of METEM", "<color=#FFD700><b>Homonculus</b></color> liked <i>that</i>." });
            } else
            {
                EnhancementTimers.logger.LogWarning($">> but textchat is null.");
            }
        }

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(ChatLogVE), MethodType.Constructor)]
        //static void Homonculus_Has_Entered_The_Chat(ChatLogVE __instance)
        //{
        //    chat = __instance;
        //}
        [HarmonyPostfix]
        [HarmonyPatch(typeof(TextChatVE), "SetMessage")]
        static void Homonculus_Has_Entered_The_Chat(TextChatVE __instance, string message)
        {
            //if (textchat == null)
            //{
            //    textchat = __instance;
            //}
            EnhancementTimers.logger.LogWarning($"TextChatVE SetMessage(): {message}");
        }
        [HarmonyPostfix]
        [HarmonyPatch(typeof(TextChatVE), "AddLog")]
        static void AddLog_Patch(TextChatVE __instance, Log l)
        {
            if (textchat == null)
            {
                textchat = __instance;
                EnhancementTimers.logger.LogWarning($"AddLog() :: TextChatVE instance assigned.");
            }
            string sender = l.Sender;
            string message = l.Message;
            EnhancementTimers.logger.LogWarning($"AddLog() :: [{sender}] [{message}]");
            //l.Log("System", "Enhancement Timers mod is active.");
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PilotHUD), "Update")]
        static void PilotHUD_Patch(PilotHUD __instance)
        {
            if (__instance == null) return;
            var trv = Traverse.Create(__instance);
            if (trv == null) return;

            if (PilotHUD_Patch_Counter < 10) {
                string compassInfo = $" | H:{HelmDirection:0.0} T:{TurretDirection:0.0}";
                EnhancementTimers.logger.LogWarning($"PilotHUD_Patch {PilotHUD_Patch_Counter} before try-catch: compassInfo={compassInfo}");
                try
                {
                    Label lbl = trv.Field("speedIndicator").GetValue<Label>();
                    lbl.text += compassInfo;
                }
                catch (Exception e)
                {
                    PilotHUD_Patch_Counter++;
                    EnhancementTimers.logger.LogError($"PilotHUD_Patch: {e}");
                }
            }
        }
        /*
         * New platform: PlayerShip (Gameplay.SpacePlatforms.MovingSpacePlatform)
         * InsertCarryable 'Place <color=#FFD700><b>Homunculus</b></color> in the <color=#FFD700><b>Central Computer Cradle</b></color>', Phase: Completed
         * Mission 3 'Generic_PowerOnShip' ended with result Completed
         */


    }

}
/*
[Info   : Unity Log] SteamAchievementsAPI.SetStatProgress stat: Metric_ActivateEnhancementLocal, progress: 1837
[Info   : Unity Log] SteamAchievementsAPI.SetStatProgress stat: Metric_ActivateEnhancementLocal, progress: 1837
[Info   : Unity Log] EnhancementCrypticAnimator:Activated

[Info   : Unity Log] EnhancementCrypticAnimator:FailedActivation
[Info   : Unity Log] SteamAchievementsAPI.SetStatProgress stat: Metric_ActivateEnhancementLocal, progress: 1838
[Info   : Unity Log] SteamAchievementsAPI.SetStatProgress stat: Metric_ActivateEnhancementLocal, progress: 1838
[Info   : Unity Log] EnhancementCrypticAnimator:Activated


[Info   : Unity Log] Mission 110100 'Salvage_Main' ended with result Completed
[Info   : Unity Log] Classifier Objective_Salvage_OnMainMissionCompleted_GEN is true. Invoking 1 actions: SetObjectiveState
[Info   : Unity Log] Setting objective Objective_Salvage (CG.Game.Scenarios.ObjectiveData) state Started -> Completed
[Info   : Unity Log] Objective Objective_Salvage (CG.Game.Scenarios.ObjectiveData) is using Sectors: Or-A
[Info   : Unity Log] SteamAchievementsAPI.SetStatProgress stat: Metric_CompleteObjective_Normal, progress: 205
[Info   : Unity Log] SteamAchievementsAPI.SetStatProgress stat: Metric_CompleteObjective_Normal, progress: 205
[Info   : Unity Log] Classifier OnAnyObjectiveCompleted_GEN is true. Invoking 1 actions: Timer
[Info   : Unity Log] Classifier Objective_Salvage_OnCompleted_GEN is true. Invoking 1 actions: ChangeSectorInfo
[Info   : Unity Log] Deactivating classifier Objective_Salvage_OnCompleted_GEN (graceful=True)
[Info   : Unity Log] [Objective] Salvage Adding reward
[Info   : Unity Log] [REWARDS] Adding Reward(b33975d94c0a3a44588d676f7d926e5a): 1
[Info   : Unity Log] Writing: Rewards [{"Quantity":5,"Source":"00000000000000000000000000000000","Guid":"6682fc147640b2c41826c1df336103e2"},{"Quantity":36,"Source":"00000000000000000000000000000000","Guid":"b33975d94c0a3a44588d676f7d926e5a"},{"Quantity":6,"Source":"00000000000000000000000000000000","Guid":"7095d180d35fdbc4a815b55d8d25e9f8"},{"Quantity":1,"Source":"00000000000000000000000000000000","Guid":"a6e81282502b60c45817dfac34e37589"}]
[Info   : Unity Log] [Objective] Salvage Adding reward
[Info   : Unity Log] [REWARDS] Adding Reward(5e2a1ca7c1a184d4f87cdd83acd04dbe): 500
[Info   : Unity Log] Writing: Rewards [{"Quantity":5,"Source":"00000000000000000000000000000000","Guid":"6682fc147640b2c41826c1df336103e2"},{"Quantity":36,"Source":"00000000000000000000000000000000","Guid":"b33975d94c0a3a44588d676f7d926e5a"},{"Quantity":6,"Source":"00000000000000000000000000000000","Guid":"7095d180d35fdbc4a815b55d8d25e9f8"},{"Quantity":1,"Source":"00000000000000000000000000000000","Guid":"a6e81282502b60c45817dfac34e37589"},{"Quantity":500,"Source":"00000000000000000000000000000000","Guid":"5e2a1ca7c1a184d4f87cdd83acd04dbe"}]
[Info   : Unity Log] [REWARDS] Adding Reward(5e2a1ca7c1a184d4f87cdd83acd04dbe): 0
[Info   : Unity Log] Writing: Rewards [{"Quantity":5,"Source":"00000000000000000000000000000000","Guid":"6682fc147640b2c41826c1df336103e2"},{"Quantity":36,"Source":"00000000000000000000000000000000","Guid":"b33975d94c0a3a44588d676f7d926e5a"},{"Quantity":6,"Source":"00000000000000000000000000000000","Guid":"7095d180d35fdbc4a815b55d8d25e9f8"},{"Quantity":1,"Source":"00000000000000000000000000000000","Guid":"a6e81282502b60c45817dfac34e37589"},{"Quantity":500,"Source":"00000000000000000000000000000000","Guid":"5e2a1ca7c1a184d4f87cdd83acd04dbe"}]
[Info   : Unity Log] Deactivating classifier Objective_Salvage_OnAvailable_GEN (graceful=False)
[Info   : Unity Log] Deactivating classifier Objective_Salvage_OnMainMissionCompleted_GEN (graceful=False)
[Info   : Unity Log] Deactivating classifier Objective_Salvage_OnMainMissionFailed_GEN (graceful=False)
[Info   : Unity Log] Deactivating classifier Objective_Salvage_OnLeftObjectiveSectors_GEN (graceful=False)
[Info   : Unity Log] Classifier Salvage_02_Completed is true. Invoking 1 actions: Timer Salvage_02_Completed
[Info   : Unity Log] Deactivating classifier Salvage_02_Completed (graceful=True)
[Info   : Unity Log] Write complete: Rewards [{"Quantity":5,"Source":"00000000000000000000000000000000","Guid":"6682fc147640b2c41826c1df336103e2"},{"Quantity":36,"Source":"00000000000000000000000000000000","Guid":"b33975d94c0a3a44588d676f7d926e5a"},{"Quantity":6,"Source":"00000000000000000000000000000000","Guid":"7095d180d35fdbc4a815b55d8d25e9f8"},{"Quantity":1,"Source":"00000000000000000000000000000000","Guid":"a6e81282502b60c45817dfac34e37589"},{"Quantity":500,"Source":"00000000000000000000000000000000","Guid":"5e2a1ca7c1a184d4f87cdd83acd04dbe"}]
[Info   : Unity Log] Spawner Tag_Spawner_Hollow_Patrols spawning a unit entry
[Info   : Unity Log] Mission 1 'Standard' set to Accepted from
[Info   : Unity Log] Starting mission with id 1
[Info   : Unity Log] Mission 1 'Standard' started


[Info   : Unity Log] Automechanic: Boosting Thruster: No available units

[Info   : Unity Log] Automechanic: Adjusting Trim

[Warning: Unity Log] OutlineObject missing on BuildBox_PowerGenerator_01 (Client.Ship.Actor.BuildBoxActor).


    */


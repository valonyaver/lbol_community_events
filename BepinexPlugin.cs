using BepInEx;
using HarmonyLib;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.EntityLib.Adventures;
using LBoL.EntityLib.Adventures.Shared23;
using LBoL.EntityLib.Stages;
using LBoL.EntityLib.Stages.NormalStages;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using LBoLEntitySideloader;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.Resource;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using lbol_community_events.Source.Adventures;
using lbol_community_events.Source.Patching;
using UnityEngine;


namespace lbol_community_events
{
    [BepInPlugin(lbol_community_events.PInfo.GUID, lbol_community_events.PInfo.Name, lbol_community_events.PInfo.version)]
    [BepInDependency(LBoLEntitySideloader.PluginInfo.GUID, BepInDependency.DependencyFlags.HardDependency)]
    [BepInProcess("LBoL.exe")]
    public class BepinexPlugin : BaseUnityPlugin
    {

        private static readonly Harmony harmony = lbol_community_events.PInfo.harmony;

        internal static BepInEx.Logging.ManualLogSource log;

        internal static IResourceSource embeddedSource = new EmbeddedSource(Assembly.GetExecutingAssembly());
        internal static DirectorySource directorySource = new DirectorySource(lbol_community_events.PInfo.GUID, "");


        private void Awake()
        {
            log = Logger; 

            // very important. Without this the entry point MonoBehaviour gets destroyed
            DontDestroyOnLoad(gameObject);
            gameObject.hideFlags = HideFlags.HideAndDontSave;

            EntityManager.RegisterSelf();

            harmony.PatchAll();

            StageTemplate.ModifyStage(nameof(BambooForest), stage =>
            {
                stage.AdventurePool.Add(typeof(YuukaGarden), 1.2f); // (AdventureType, Weight)
                stage.AdventurePool.Add(typeof(ReimuSteal), 1.2f); // (AdventureType, Weight)

                return stage;
            }); 
        }

        private void OnDestroy()
        {
            if (harmony != null)
                harmony.UnpatchSelf();
        }
    }
}

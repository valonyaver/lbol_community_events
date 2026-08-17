using LBoLEntitySideloader;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.Resource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using YamlDotNet.RepresentationModel;

namespace CommunityEventsMod.Source.Adventures
{
    public sealed class CommunityEventsModLocalization
    {
        public static string Adventure = "Adventure";
        public static string EnemiesUnit = "EnemyUnit";
        // public static string UnitModel = "UnitModel";

        public static BatchLocalization AdventuresBatchLoc = new BatchLocalization(BepinexPlugin.directorySource, typeof(AdventureTemplate), Adventure);
        public static BatchLocalization EnemiesUnitBatchLoc = new BatchLocalization(BepinexPlugin.directorySource, typeof(EnemyUnitTemplate), EnemiesUnit)
        {
            IsUnitNameSource = true
        };

        // public static BatchLocalization UnitModelBatchLoc = new BatchLocalization(BepinexPlugin.directorySource, typeof(UnitModelTemplate), UnitModel);

        public static void Init()
        {
            AdventuresBatchLoc.DiscoverAndLoadLocFiles(Adventure);
            EnemiesUnitBatchLoc.DiscoverAndLoadLocFiles(EnemiesUnit);
            // UnitModelBatchLoc.DiscoverAndLoadLocFiles(UnitModel);
        }
    }
}

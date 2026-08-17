using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.EntityLib.Adventures.FirstPlace;
using LBoL.EntityLib.Adventures.Shared12;
using LBoL.EntityLib.Cards.Character.Cirno;
using LBoL.Presentation.UI.Panels;
using LBoLEntitySideloader;
using LBoLEntitySideloader.Attributes;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.Resource;
using System;
using System.Collections.Generic;
using System.Text;
using Yarn;

namespace lbol_community_events.Source.Adventures
{
    public sealed class YuukaGardenDef : AdventureTemplate
    {
        public override IdContainer GetId()
        {
            return nameof(YuukaGarden);
        }
        public override LocalizationOption LoadLocalization()
        {
            return lbol_community_eventsLocalization.AdventuresBatchLoc.AddEntity(this);
        }

        public override AdventureImages LoadAdventureImages()
        {
            var imgs = new AdventureImages();
            // Automatically loads YuukaGarden.png from directorySource (or embeddedSource)
            imgs.AutoLoad(this, BepinexPlugin.directorySource, extraSuffixes: "_angry");
            return imgs;
        }
        public override YarnData LoadYarnData()
        {
            var yarnData = new YarnData();
            // Auto loads YuukaGarden.yarnc from embeddedSource 
            // and YuukaGardenEn.yaml from directorySource
            yarnData.AutoLoad(this, BepinexPlugin.embeddedSource, BepinexPlugin.directorySource);
            return yarnData;
        }

        public override AdventureConfig MakeConfig()
        {
            var config = DefaultConfig();

            config.Id = GetId();
            config.HostId = "Yuuka";
            return config;
        }
    }

    [EntityLogic(typeof(YuukaGardenDef))]
    public sealed class YuukaGarden : Adventure
    {
        protected override void InitVariables(IVariableStorage storage)
        {
            // pre-pick the card reward for option 1
            Card cardReward = LBoL.Core.Library.CreateCard<SummerFlower>(); // replace with your card
            storage.SetValue("$cardReward", cardReward.Id);

            // pre-pick a random exhibit for option 2
            Exhibit exhibitReward = base.Stage.GetEliteEnemyExhibit();
            storage.SetValue("$exhibitReward", exhibitReward.Config.Id);

            // fixed power loss
            storage.SetValue("$powerLoss", 20f); // Yarn uses floats for numbers

            // damage taken
            storage.SetValue("$hpLoss", 12f); // Yarn uses floats for numbers
        }
    }
}

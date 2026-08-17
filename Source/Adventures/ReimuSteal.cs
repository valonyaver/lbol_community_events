using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.EntityLib.Adventures.FirstPlace;
using LBoL.EntityLib.Adventures.Shared12;
using LBoL.EntityLib.Adventures.Stage2;
using LBoL.EntityLib.Cards.Character.Cirno;
using LBoL.EntityLib.PlayerUnits;
using LBoL.Presentation.UI.Panels;
using LBoLEntitySideloader;
using LBoLEntitySideloader.Attributes;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.Resource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Yarn;

namespace lbol_community_events.Source.Adventures
{
    public sealed class ReimuStealDef : AdventureTemplate
    {
        public override IdContainer GetId()
        {
            return nameof(ReimuSteal);
        }

        public override LocalizationOption LoadLocalization()
        {
            return lbol_community_eventsLocalization.AdventuresBatchLoc.AddEntity(this);
        }

        public override AdventureConfig MakeConfig()
        {
            var config = DefaultConfig();
            config.HostId = "Reimu";
            return config;
        }

        public override AdventureImages LoadAdventureImages()
        {
            var imgs = new AdventureImages();
            imgs.AutoLoad(this, BepinexPlugin.directorySource);
            return imgs;
        }

        public override YarnData LoadYarnData()
        {
            var yarnData = new YarnData();
            yarnData.AutoLoad(this, BepinexPlugin.embeddedSource, BepinexPlugin.directorySource);
            return yarnData;
        }
    }

    [AdventureInfo(WeighterType = typeof(ReimuStealWeighter))]
    [EntityLogic(typeof(ReimuStealDef))]
    public sealed class ReimuSteal : Adventure
    {
        public class ReimuStealWeighter : IAdventureWeighter
        {
            public float WeightFor(Type type, GameRunController gameRun)
            {
                if (gameRun.Player is Reimu) return 0;
                if (gameRun.Money < 50) return 5;
                
                return 1;
            }
        }
        protected override void InitVariables(IVariableStorage storage)
        {
            storage.SetValue("$goldGain", 200f);
            storage.SetValue("$reimuOpponent", "Reimu");
        }
    }

}

using LBoL.Base;
using LBoL.ConfigData;
using LBoLEntitySideloader;
using LBoLEntitySideloader.Entities;
using LBoLEntitySideloader.Resource;
using lbol_community_events;
using System;
using System.Collections.Generic;
using lbol_community_events.Source.Adventures;
using lbol_community_events.Config;


namespace lbol_community_events.Enemies.Template
{
    public class LoreEnemyUnitTemplate : EnemyUnitTemplate
    {
        public override IdContainer GetId()
        {
            return lbol_community_eventsDefaultConfig.DefaultID(this);
        }

        public override EnemyUnitConfig MakeConfig()
        {
            return GetEnemyUnitDefaultConfig();
        }

        public override LocalizationOption LoadLocalization()
        {
            return lbol_community_eventsLocalization.EnemiesUnitBatchLoc.AddEntity(this);
        }

        public override Type TemplateType()
        {
            return typeof(EnemyUnitTemplate);
        }

        public EnemyUnitConfig GetEnemyUnitDefaultConfig()
        {
            return new EnemyUnitConfig(
                Id: "",
                RealName: true,
                OnlyLore: true,
                BaseManaColor: new ManaColor[] {},
                Order: 10,
                ModleName: "",
                NarrativeColor: null,
                Type: EnemyType.Normal,
                IsPreludeOpponent: false,
                HpLength: null,
                MaxHpAdd: null,
                MaxHp: 20,
                Damage1: null,
                Damage2: null,
                Damage3: null,
                Damage4: null,
                Power: null,
                Defend: null,
                Count1: null,
                Count2: null,
                MaxHpHard: null,
                Damage1Hard: null,
                Damage2Hard: null,
                Damage3Hard: null,
                Damage4Hard: null,
                PowerHard: null,
                DefendHard: null,
                Count1Hard: null,
                Count2Hard: null,
                MaxHpLunatic: null,
                Damage1Lunatic: null,
                Damage2Lunatic: null,
                Damage3Lunatic: null,
                Damage4Lunatic: null,
                PowerLunatic: null,
                DefendLunatic: null,
                Count1Lunatic: null,
                Count2Lunatic: null,
                PowerLoot: new MinMax(0, 0),
                BluePointLoot: new MinMax(0, 0),
                Gun1: new List<string> { "Simple1" },
                Gun2: new List<string> { "Simple1" },
                Gun3: new List<string> { "Simple1" },
                Gun4: new List<string> { "Simple1" }
            );
        }
    }
}
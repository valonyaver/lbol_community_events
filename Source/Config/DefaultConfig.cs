using System.Collections.Generic;
using LBoL.Base;
using LBoL.ConfigData;
using LBoLEntitySideloader.Entities;
using lbol_community_events;
using UnityEngine;
using static LBoLEntitySideloader.Entities.EnemyGroupTemplate;

namespace lbol_community_events.Config
{
    public sealed class lbol_community_eventsDefaultConfig
    {
        /// <summary>
        /// Removes the Def at the end of the entity (class name) to get the ID. 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static string DefaultID(EntityDefinition entity)
        {
            string IDdef = entity.GetType().Name;
            //string ID = IDdef.Replace(@"Def", "");
            string ID = IDdef.Remove(IDdef.Length - 3);
            return ID;
        }

        public static StatusEffectConfig DefaultStatusEffectConfig()
        {
            return new StatusEffectConfig(
                Id: "",
                ImageId: null,
                Index: 0,
                Order: 10,
                Type: StatusEffectType.Positive,
                IsVerbose: false,
                IsStackable: true,
                StackActionTriggerLevel: null,
                HasLevel: true,
                LevelStackType: StackType.Add,
                HasDuration: false,
                DurationStackType: StackType.Add,
                DurationDecreaseTiming: DurationDecreaseTiming.Custom,
                HasCount: false,
                CountStackType: StackType.Keep,
                LimitStackType: StackType.Keep,
                ShowPlusByLimit: false,
                Keywords: Keyword.None,
                RelativeEffects: new List<string>() {},
                VFX: "Default",
                VFXloop: "Default",
                SFX: "Default"
            );
        }

        public static UltimateSkillConfig DefaultUltConfig()
        {
            return new UltimateSkillConfig(
                Id: "",
                Order: 10,
                PowerCost: 100,
                PowerPerLevel: 100,
                MaxPowerLevel: 2,
                RepeatableType: UsRepeatableType.OncePerTurn,
                Damage: 1,
                Value1: 0,
                Value2: 0,
                Keywords: Keyword.Accuracy,
                RelativeEffects: new List<string>() { },
                RelativeCards: new List<string>() { }
            );
        }

        public static EnemyUnitConfig EnemyUnitDefaultConfig()
        {
            return new EnemyUnitConfig(
                Id: "",
                RealName: false,
                OnlyLore: false,
                BaseManaColor: new List<LBoL.Base.ManaColor>() { ManaColor.Colorless },
                Order: 10,
                ModleName: "",
                NarrativeColor: "#ffff",
                Type: EnemyType.Normal,
                IsPreludeOpponent: false,
                HpLength: null,
                MaxHpAdd: null,
                MaxHp: 250,
                Damage1: 10,
                Damage2: 10,
                Damage3: 10,
                Damage4: 10,
                Power: 1,
                Defend: 15,
                Count1: 1,
                Count2: 2,
                MaxHpHard: 250,
                Damage1Hard: 10,
                Damage2Hard: 10,
                Damage3Hard: 10,
                Damage4Hard: 10,
                PowerHard: 1,
                DefendHard: 15,
                Count1Hard: 1,
                Count2Hard: 2,
                MaxHpLunatic: 250,
                Damage1Lunatic: 10,
                Damage2Lunatic: 10,
                Damage3Lunatic: 10,
                Damage4Lunatic: 10,
                PowerLunatic: 1,
                DefendLunatic: 15,
                Count1Lunatic: 1,
                Count2Lunatic: 2,
                PowerLoot: new MinMax(100, 100),
                BluePointLoot: new MinMax(100, 100),
                Gun1: new List<string> { "Simple1" },
                Gun2: new List<string> { "Simple1" },
                Gun3: new List<string> { "Simple1" },
                Gun4: new List<string> { "Simple1" }
            );
        }

        public static EnemyGroupConfig EnemyGroupDefaultConfig()
        {
            return new EnemyGroupConfig(
                Id: "",
                Hidden: false,
                Environment: null,
                IsSub: false,
                Subs: new List<string>() { },
                Name: "",
                FormationName: VanillaFormations.Single,
                Enemies: new List<string>() { },
                EnemyType: EnemyType.Boss,
                DebutTime: 1f,
                RollBossExhibit: true,
                PlayerRoot: new Vector2(-4f, 0.5f),
                PreBattleDialogName: "",
                PostBattleDialogName: ""
            );
        }
    }
}
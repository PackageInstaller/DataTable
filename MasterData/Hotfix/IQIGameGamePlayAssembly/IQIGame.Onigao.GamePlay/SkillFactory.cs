using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public static class SkillFactory
{
	private static readonly Dictionary<int, SkillConfig> _skillConfig = new Dictionary<int, SkillConfig>();

	private static readonly Dictionary<string, SkillConfig> _configCache = new Dictionary<string, SkillConfig>();

	private static readonly Dictionary<string, SkillEffective_Package_ConfigData> _prefabCache = new Dictionary<string, SkillEffective_Package_ConfigData>();

	private static long _prefabGUID = 2048L;

	private static SkillEffective[] _skillEffective;

	public static Func<string, ByteBuf> load { get; private set; }

	public static void SetLoadFunc(Func<string, ByteBuf> func)
	{
		load = func;
	}

	private static void InitializeConfig()
	{
		_skillEffective = new SkillEffective[38];
		_skillEffective[0] = new SkillEffective_Damage();
		_skillEffective[1] = new SkillEffective_Buff();
		_skillEffective[2] = new SkillEffective_InsertSkill();
		_skillEffective[3] = new SkillEffective_HpToShield();
		_skillEffective[4] = new SkillEffective_Cure();
		_skillEffective[5] = new SkillEffective_CureToShield();
		_skillEffective[6] = new SkillEffective_ExtraDamage();
		_skillEffective[7] = new SkillEffective_CustomPropertyInt();
		_skillEffective[9] = new SkillEffective_Relive();
		_skillEffective[11] = new Skilleffective_ReplaceBuffMaker();
		_skillEffective[12] = new SkillEffective_Package();
		_skillEffective[13] = new SkillEffective_ExtendBuffDuration();
		_skillEffective[14] = new SkillEffective_ReplaceBuffDotType();
		_skillEffective[15] = new SkillEffective_ExtraTurn();
		_skillEffective[16] = new SkillEffective_DamageTempModify();
		_skillEffective[17] = new SkillEffective_ReplaceTargetSelect();
		_skillEffective[18] = new SkillEffective_ReplaceSkillType();
		_skillEffective[19] = new SkillEffective_WeaknessHit();
		_skillEffective[20] = new SkillEffective_Summon();
		_skillEffective[21] = new SkillEffective_Prefab();
		_skillEffective[22] = new SkillEffective_Charge();
		_skillEffective[23] = new SkillEffective_Impact();
		_skillEffective[24] = new SkillEffective_Totem();
		_skillEffective[25] = new SkillEffective_PackageActionCondition();
		_skillEffective[26] = new SkillEffective_Catapult();
		_skillEffective[27] = new SkillEffective_ExtraSkillCd();
		_skillEffective[28] = new SkillEffective_RemoveHp();
		_skillEffective[29] = new SkillEffective_RecoverSp();
		_skillEffective[30] = new SkillEffective_Pull();
		_skillEffective[31] = new SkillEffective_DamageRedirection();
		_skillEffective[32] = new SkillEffective_RecoverWeakness();
		_skillEffective[33] = new SkillEffective_FakeDead();
		_skillEffective[34] = new SkillEffective_RemoveBuff();
		_skillEffective[35] = new SkillEffective_Empty();
		_skillEffective[36] = new SkillEffective_RotateHalo();
		_skillEffective[37] = new SkillEffective_PlayEffect();
	}

	public static SkillConfig GetConfig(int skillID)
	{
		if (_skillConfig.TryGetValue(skillID, out var value))
		{
			return value;
		}
		CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
		if (cfgSkill == null)
		{
			return null;
		}
		string skillConfigPath = PathConstant.GetSkillConfigPath(cfgSkill.ResName);
		if (_configCache.TryGetValue(skillConfigPath, out value))
		{
			return value;
		}
		ByteBuf byteBuf = load(skillConfigPath);
		if (byteBuf != null && byteBuf.Bytes.Length != 0)
		{
			value = new SkillConfig();
			value.DeSerialize(byteBuf);
			_configCache.TryAdd(skillConfigPath, value);
			_skillConfig.TryAdd(skillID, value);
			return value;
		}
		return null;
	}

	public static Skill CreateSkill(int skillId, int lv, Unit executor)
	{
		return CreateSkill(skillId, GetConfig(skillId), lv, executor);
	}

	public static Skill CreateSkill(int skillId, SkillConfig config, int lv, Unit executor)
	{
		CfgSkill cfgSkill = TableCenter.skill.Get(skillId);
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(skillId, lv);
		Skill skill = new Skill
		{
			skillID = skillId,
			parts = new SkillPart[config.parts.Count],
			triggers = new SkillTrigger[config.triggers.Count],
			executor = executor,
			config = cfgSkill,
			skillType = (ESkillType)(1 << cfgSkill.SkillType),
			cost = cfgSkill.SPCost,
			aiTargetGroup = cfgSkill.AISelectGroup,
			aiTargetSort = cfgSkill.AISelectByGroup,
			lv = lv,
			initCd = cfgSkill.InitialCoolDown,
			norCd = cfgSkill.GetSkillCd(lv),
			canIgnoreExecuteAspect = config.canIgnoreExecuteAspect
		};
		for (int i = 0; i < cfg.SkillVar.Count; i++)
		{
			skill.lvParam.Add(cfg.SkillVar.get_Item(i));
		}
		skill.curCd = skill.initCd;
		for (int j = 0; j < config.parts.Count; j++)
		{
			SkillPart part = CreateSkillPart(skill, config.parts.get_Item(j));
			skill.AddPart(j, part);
		}
		for (int k = 0; k < config.triggers.Count; k++)
		{
			SkillTrigger skillTrigger = CreateSkillTrigger(skill, config.triggers.get_Item(k));
			skill.triggers[k] = skillTrigger;
		}
		for (int l = 0; l < skill.parts.Length; l++)
		{
			SkillPart skillPart = skill.parts[l];
			SkillPartConfig rPartConfig = config.parts.get_Item(l);
			if (skillPart.partType == ESkillPartType.Main)
			{
				skill.mainPart = skillPart;
			}
			else if (skillPart.partType == ESkillPartType.Enable)
			{
				skill.enablePart = skillPart;
			}
			else if (skillPart.partType == ESkillPartType.Disable)
			{
				skill.disablePart = skillPart;
			}
			if (rPartConfig.nextGUID != 0L)
			{
				skillPart.next = skill.parts.FirstOrDefault((SkillPart x) => x.guid == rPartConfig.nextGUID);
			}
			else if (rPartConfig.condition != null)
			{
				SkillConditionConfig condition = rPartConfig.condition;
				SkillCondition skillCondition = ClassPool.Get<SkillCondition>();
				skillCondition.Initialize(skill, condition);
				skillCondition.CheckFormula = rPartConfig.condition.formulaID;
				skillPart.condition = skillCondition;
			}
		}
		return skill;
	}

	private static SkillPart CreateSkillPart(Skill skill, SkillPartConfig config)
	{
		try
		{
			SkillPart skillPart = ClassPool.Get<SkillPart>();
			skillPart.skill = skill;
			skillPart.name = config.name;
			skillPart.partType = (ESkillPartType)config.partType;
			skillPart.timeline = config.timeline;
			skillPart.effectives = ListPool<SkillEffectiveData>.Get();
			skillPart.guid = config.guid;
			skillPart.aiMoveType = config.aiMoveType;
			skillPart.triggerCombo = config.triggerCombo;
			for (int i = 0; i < config.effectives.Count; i++)
			{
				SkillEffectiveConfig skillEffectiveConfig = config.effectives.get_Item(i);
				ESkillEffectiveType type = (ESkillEffectiveType)skillEffectiveConfig.type;
				SkillEffectiveData skillEffectiveData = new SkillEffectiveData
				{
					effective = GetEffective(type),
					skill = skill,
					select = TargetSelectFactory.CreateTargetSelectBySkill(skill, skillEffectiveConfig.target),
					effectiveConfig = skillEffectiveConfig
				};
				skillEffectiveData.effective.OnInitialize(skillEffectiveData);
				skillPart.effectives.Add(skillEffectiveData);
			}
			return skillPart;
		}
		catch
		{
			LogGame.LogError($"创建技能{skill.skillID}失败");
			throw;
		}
	}

	public static SkillCustomConfig CreateEffectiveConfig(int effectiveType, ByteBuf buf)
	{
		SkillCustomConfig rObject = ((ESkillEffectiveType)effectiveType) switch
		{
			ESkillEffectiveType.Damage => new SkillEffective_Damage_ConfigData(), 
			ESkillEffectiveType.Buff => new SkillEffective_Buff_ConfigData(), 
			ESkillEffectiveType.InsertSkill => new SkillEffective_InsertSkill_ConfigData(), 
			ESkillEffectiveType.HpToShield => new SkillEffective_HpToShield_ConfigData(), 
			ESkillEffectiveType.Cure => new SkillEffective_Cure_ConfigData(), 
			ESkillEffectiveType.CureToShield => new SkillEffective_CureToShield_ConfigData(), 
			ESkillEffectiveType.ExtraDamage => new SkillEffective_ExtraDamage_ConfigData(), 
			ESkillEffectiveType.CustomPropertyInt => new SkillEffective_CustomProperty_ConfigData(), 
			ESkillEffectiveType.Relive => new SkillEffective_Relive_ConfigData(), 
			ESkillEffectiveType.Package => new SkillEffective_Package_ConfigData(), 
			ESkillEffectiveType.ExtendBuffDuration => new SkillEffective_ExtendBuffDuration_ConfigData(), 
			ESkillEffectiveType.ReplaceBuffDotType => new SkillEffective_RepalceBuffDotType_ConfigData(), 
			ESkillEffectiveType.ExtraTurn => new SkillEffective_ExtraTurn_ConfigData(), 
			ESkillEffectiveType.DamageTempModify => new SkillEffective_DamageTempModify_ConfigData(), 
			ESkillEffectiveType.ReplaceTargetSelect => new SkillEffective_ReplaceTargetSelect_ConfigData(), 
			ESkillEffectiveType.ReplaceSkillType => new SkillEffective_RepalceSkillType_ConfigData(), 
			ESkillEffectiveType.Summon => new SkillEffective_Summon_ConfigData(), 
			ESkillEffectiveType.Prefab => new SkillEffective_Prefab_ConfigData(), 
			ESkillEffectiveType.Charge => new SkillEffective_Charge_ConfigData(), 
			ESkillEffectiveType.Impact => new SkillEffective_Impact_ConfigData(), 
			ESkillEffectiveType.Totem => new SkillEffective_Totem_ConfigData(), 
			ESkillEffectiveType.Catapult => new SkillEffective_Catapult_ConfigData(), 
			ESkillEffectiveType.ExtraSkillCd => new SkillEffective_ExtraSkillCd_ConfigData(), 
			ESkillEffectiveType.RemoveHp => new SkillEffective_RemoveHp_ConfigData(), 
			ESkillEffectiveType.RecoverSp => new SkillEffective_RecoverSp_ConfigData(), 
			ESkillEffectiveType.Pull => new SkillEffective_Pull_ConfigData(), 
			ESkillEffectiveType.DamageRedirection => new SkillEffective_DamageRedirection_ConfigData(), 
			ESkillEffectiveType.RecoverWeakness => new SkillEffective_RecoverWeakness_ConfigData(), 
			ESkillEffectiveType.RemoveBuff => new SkillEffective_RemoveBuff_ConfigData(), 
			ESkillEffectiveType.Empty => new SkillEffective_Empty_ConfigData(), 
			ESkillEffectiveType.RotateHalo => new SkillEffective_RotateHalo_ConfigData(), 
			ESkillEffectiveType.PlayEffect => new SkillEffective_PlayEffect_ConfigData(), 
			_ => new SkillCustomConfig(), 
		};
		buf.DeSerializeObject(ref rObject);
		SkillEffective_Prefab_ConfigData prefab = rObject as SkillEffective_Prefab_ConfigData;
		if (prefab != null)
		{
			GetPrefabConfig(ref prefab);
		}
		return rObject;
	}

	public static SkillCustomConfig CreateActionConfig(int effectiveType, ByteBuf buf)
	{
		SkillCustomConfig rObject = ((ESkillEffectiveType)effectiveType) switch
		{
			ESkillEffectiveType.Damage => new SkillEffectiveAction_Damage_ConfigData(), 
			ESkillEffectiveType.Buff => new SkillEffectiveAction_Buff_ConfigData(), 
			ESkillEffectiveType.Cure => new SkillEffectiveAction_Cure_ConfigData(), 
			ESkillEffectiveType.CustomPropertyInt => new SkillEffectiveAction_CustomProperty_ConfigData(), 
			ESkillEffectiveType.ExtendBuffDuration => new SkillEffectiveAction_ExtendBuffDuration_ConfigData(), 
			ESkillEffectiveType.ReplaceBuffDotType => new SkillEffectiveAction_RepalceBuffDotType_ConfigData(), 
			ESkillEffectiveType.DamageTempModify => new SkillEffectiveAction_DamageTempModify_ConfigData(), 
			ESkillEffectiveType.Summon => new SkillEffective_Summon_ConfigData(), 
			ESkillEffectiveType.Charge => new SkillEffective_Charge_ConfigData(), 
			ESkillEffectiveType.Totem => new SkillEffective_Totem_ConfigData(), 
			ESkillEffectiveType.PackageActionCondition => new SkillEffectiveAction_PackageActionCondition_ConfigData(), 
			ESkillEffectiveType.WeaknessHit => new SkillEffectiveAction_WeaknessHit_ConfigData(), 
			ESkillEffectiveType.ExtraSkillCd => new SkillEffectiveAction_ExtraSkillCd_ConfigData(), 
			ESkillEffectiveType.RemoveHp => new SkillEffectiveAction_RemoveHp_ConfigData(), 
			ESkillEffectiveType.RecoverSp => new SkillEffectiveAction_RecoverSp_ConfigData(), 
			ESkillEffectiveType.RecoverWeakness => new SkillEffectiveAction_RecoverWeakness_ConfigData(), 
			ESkillEffectiveType.RemoveBuff => new SkillEffectiveAction_RemoveBuff_ConfigData(), 
			ESkillEffectiveType.RotateHalo => new SkillEffectiveAction_RotateHalo_ConfigData(), 
			_ => new SkillCustomConfig(), 
		};
		buf.DeSerializeObject(ref rObject);
		return rObject;
	}

	public static SkillCustomConfig CreateTriggerConfig(int triggerType, ByteBuf buf)
	{
		SkillCustomConfig rObject = ((ESkillTriggerType)triggerType) switch
		{
			ESkillTriggerType.SelfAttacked => (SkillCustomConfig)new SkillTrigger_SelfAttacked_ConfigData(), 
			ESkillTriggerType.SelfAttackOther => new SkillTrigger_SelfAttackOther_ConfigData(), 
			ESkillTriggerType.SelfAddBuff => new SkillTrigger_SelfAddBuff_ConfigData(), 
			ESkillTriggerType.SelfCustomProperty => new SkillTrigger_SelfCustomProperty_ConfigData(), 
			ESkillTriggerType.AddBuff => new SkillTrigger_AddBuff_ConfigData(), 
			ESkillTriggerType.ExecuteSkill => new SkillTrigger_ExecuteSkill_ConfigData(), 
			ESkillTriggerType.SkillDamageBefore => new SkillTrigger_SkillDamageBefore_ConfigData(), 
			ESkillTriggerType.Attacked => new SkillTrigger_Attacked_ConfigData(), 
			ESkillTriggerType.CustomProperty => new SkillTrigger_CustomProperty_ConfigData(), 
			ESkillTriggerType.UnitDie => new SkillTrigger_UnitDie_ConfigData(), 
			ESkillTriggerType.UnitDying => new SkillTrigger_UnitDying_ConfigData(), 
			ESkillTriggerType.Kill => new SkillTrigger_Kill_ConfigData(), 
			ESkillTriggerType.Cure => new SkillTrigger_Cure_ConfigData(), 
			ESkillTriggerType.TurnStart => new SkillTrigger_Turn_ConfigData(), 
			ESkillTriggerType.TurnEnd => new SkillTrigger_Turn_ConfigData(), 
			ESkillTriggerType.BeforeDamage => new SkillTrigger_BeforeDamage_ConfigData(), 
			ESkillTriggerType.WeaknessBreak => new SkillTrigger_WeaknessBreak_ConfigData(), 
			ESkillTriggerType.RemoveBuff => new SkillTrigger_RemoveBuff_ConfigData(), 
			ESkillTriggerType.ExecuteSkillComplete => new SkillTrigger_ExecuteSkillComplete_ConfigData(), 
			ESkillTriggerType.SkillDamageAfter => new SkillTrigger_SkillDamageAfter_ConfigData(), 
			ESkillTriggerType.SkillFirstEffectiveTargetSelected => new SkillTrigger_SkillFirstEffectiveTargetSelected_ConfigData(), 
			ESkillTriggerType.AddBuffAfter => new SkillTrigger_AddBuffAfter_ConfigData(), 
			_ => null, 
		};
		buf.DeSerializeObject(ref rObject);
		return rObject;
	}

	private static void GetPrefabConfig(ref SkillEffective_Prefab_ConfigData prefab)
	{
		if (_prefabCache.Count <= 0)
		{
			List<SkillEffective_PrefabSource_ConfigData> list = (load?.Invoke(PathConstant.GetSkillPrefabPath())).DeSerializeList<SkillEffective_PrefabSource_ConfigData>();
			for (int i = 0; i < list.Count; i++)
			{
				_prefabCache.TryAdd(list.get_Item(i).key, list.get_Item(i).prefab);
			}
		}
		_prefabCache.TryGetValue(prefab.prefab, out var value);
		prefab.package = value;
		prefab.guid = _prefabGUID++;
	}

	private static SkillTrigger CreateSkillTrigger(Skill skill, TriggerConfig config)
	{
		ESkillTriggerType type = (ESkillTriggerType)config.type;
		SkillTrigger skillTrigger = type switch
		{
			ESkillTriggerType.SelfAttacked => (SkillTrigger)ClassPool.Get<SkillTrigger_SelfAttacked>(), 
			ESkillTriggerType.SelfAttackOther => ClassPool.Get<SkillTrigger_SelfAttackOther>(), 
			ESkillTriggerType.SelfBattleStart => ClassPool.Get<SkillTrigger_SelfStartBattle>(), 
			ESkillTriggerType.SelfAddBuff => ClassPool.Get<SkillTrigger_SelfAddBuff>(), 
			ESkillTriggerType.SelfCustomProperty => ClassPool.Get<SkillTrigger_SelfCustomProperty>(), 
			ESkillTriggerType.AddBuff => ClassPool.Get<SkillTrigger_AddBuff>(), 
			ESkillTriggerType.ExecuteSkill => ClassPool.Get<SkillTrigger_ExecuteSkill>(), 
			ESkillTriggerType.SkillDamageBefore => ClassPool.Get<SkillTrigger_SkillDamageBefore>(), 
			ESkillTriggerType.Attacked => ClassPool.Get<SkillTrigger_Attacked>(), 
			ESkillTriggerType.RoundEnd => ClassPool.Get<SkillTrigger_RoundEnd>(), 
			ESkillTriggerType.CustomProperty => ClassPool.Get<SkillTrigger_CustomProperty>(), 
			ESkillTriggerType.BattleStart => ClassPool.Get<SkillTrigger_BattleStart>(), 
			ESkillTriggerType.RoundStart => ClassPool.Get<SkillTrigger_RoundStart>(), 
			ESkillTriggerType.UnitDie => ClassPool.Get<SkillTrigger_UnitDie>(), 
			ESkillTriggerType.TriggerCombo => ClassPool.Get<SkillTrigger_TriggerCombo>(), 
			ESkillTriggerType.UnitDying => ClassPool.Get<SkillTrigger_UnitDying>(), 
			ESkillTriggerType.Kill => ClassPool.Get<SkillTrigger_Kill>(), 
			ESkillTriggerType.Cure => ClassPool.Get<SkillTrigger_Cure>(), 
			ESkillTriggerType.TurnStart => ClassPool.Get<SkillTrigger_TurnStart>(), 
			ESkillTriggerType.TurnEnd => ClassPool.Get<SkillTrigger_TurnEnd>(), 
			ESkillTriggerType.BeforeDamage => ClassPool.Get<SkillTrigger_BeforeDamage>(), 
			ESkillTriggerType.WeaknessBreak => ClassPool.Get<SkillTrigger_WeaknessBreak>(), 
			ESkillTriggerType.RemoveBuff => ClassPool.Get<SkillTrigger_RemoveBuff>(), 
			ESkillTriggerType.ExecuteSkillComplete => ClassPool.Get<SkillTrigger_ExecuteSkillComplete>(), 
			ESkillTriggerType.SkillDamageAfter => ClassPool.Get<SkillTrigger_SkillDamageAfter>(), 
			ESkillTriggerType.SkillFirstEffectiveTargetSelected => ClassPool.Get<SkillTrigger_SkillFirstEffectiveTargetSelected>(), 
			ESkillTriggerType.AddBuffAfter => ClassPool.Get<SkillTrigger_AddBuffAfter>(), 
			_ => throw new Exception($"未实现{type}的触发器初始化"), 
		};
		if (skillTrigger != null)
		{
			skillTrigger.Initialize(skill, config);
			return skillTrigger;
		}
		return skillTrigger;
	}

	public static SkillEffective GetEffective(ESkillEffectiveType type)
	{
		if (_skillEffective == null || _skillEffective.Length == 0)
		{
			InitializeConfig();
		}
		return _skillEffective[(int)type];
	}

	private static void AddPart(this Skill skill, int index, SkillPart part)
	{
		skill.parts[index] = part;
		skill.partsDict.TryAdd(part.guid, part);
	}

	public static void ClearConfigCache()
	{
		_skillConfig.Clear();
		_configCache.Clear();
	}
}

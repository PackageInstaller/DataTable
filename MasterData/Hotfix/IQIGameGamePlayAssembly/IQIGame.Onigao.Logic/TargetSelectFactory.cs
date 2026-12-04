using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public static class TargetSelectFactory
{
	public static TargetSelect CreateTargetSelectBySkill(Skill rSkill, TargetSelectConfig rSelectConfig)
	{
		if (rSelectConfig == null)
		{
			LogicLog.LogError($"技能[{rSkill.skillID}] 未找到目标选择配置");
			return null;
		}
		TargetSelect targetSelect = CreateTargetSelect((ETargetSelectType)rSelectConfig.type);
		targetSelect.Initialize(rSkill.executor, rSelectConfig);
		return targetSelect;
	}

	public static TargetSelect CreateTargetSelect(IUnit rSelf, ETargetSelectType rType, TargetSelectConfig config, SkillCustomConfig customConfig)
	{
		TargetSelect targetSelect = CreateTargetSelect(rType);
		targetSelect.Initialize(rSelf, config, customConfig);
		return targetSelect;
	}

	public static SkillCustomConfig CreateTargetSelectConfig(int nType)
	{
		SkillCustomConfig skillCustomConfig = null;
		return ((ETargetSelectType)nType) switch
		{
			ETargetSelectType.Circle => new TargetSelect_Circle_ConfigData(), 
			ETargetSelectType.Fan => new TargetSelect_Fan_ConfigData(), 
			ETargetSelectType.FanRing => new TargetSelect_FanRing_ConfigData(), 
			ETargetSelectType.Cub => new TargetSelect_Cub_ConfigData(), 
			ETargetSelectType.InputUnit => new TargetSelect_InputUnit_ConfigData(), 
			ETargetSelectType.RandomUnit => new TargetSelect_RandomUnit_ConfigData(), 
			ETargetSelectType.Attribute => new TargetSelect_Attribute_ConfigData(), 
			ETargetSelectType.And => new TargetSelect_And_ConfigData(), 
			ETargetSelectType.Or => new TargetSelect_Or_ConfigData(), 
			ETargetSelectType.BuffTag => new TargetSelect_BuffTag_ConfigData(), 
			ETargetSelectType.SelfCircle => new TargetSelect_SelfCircle_ConfigData(), 
			_ => new SkillCustomConfig(), 
		};
	}

	private static TargetSelect CreateTargetSelect(ETargetSelectType rType)
	{
		return rType switch
		{
			ETargetSelectType.InputUnit => (TargetSelect)ClassPool.Get<TargetSelect_InputUnit>(), 
			ETargetSelectType.RandomUnit => ClassPool.Get<TargetSelect_RandomUnit>(), 
			ETargetSelectType.Circle => ClassPool.Get<TargetSelect_Circle>(), 
			ETargetSelectType.Self => ClassPool.Get<TargetSelect_Self>(), 
			ETargetSelectType.Fan => ClassPool.Get<TargetSelect_Fan>(), 
			ETargetSelectType.FanRing => ClassPool.Get<TargetSelect_FanRing>(), 
			ETargetSelectType.Cub => ClassPool.Get<TargetSelect_Cub>(), 
			ETargetSelectType.LastHitSelf => ClassPool.Get<TargetSelect_LastHitSelf>(), 
			ETargetSelectType.All => ClassPool.Get<TargetSelect_All>(), 
			ETargetSelectType.Combo => ClassPool.Get<TargetSelect_Combo>(), 
			ETargetSelectType.Attribute => ClassPool.Get<TargetSelect_Attribute>(), 
			ETargetSelectType.And => ClassPool.Get<TargetSelect_And>(), 
			ETargetSelectType.Or => ClassPool.Get<TargetSelect_Or>(), 
			ETargetSelectType.BuffTag => ClassPool.Get<TargetSelect_BuffTag>(), 
			ETargetSelectType.SelfCircle => ClassPool.Get<TargetSelect_SelfCircle>(), 
			_ => throw new Exception($"必须指定目标选择类型 : {rType}"), 
		};
	}
}

using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ChangePropertyConditionData
{
	public enum ConditionType
	{
		[Description("无条件")]
		None,
		[Description("元素属性")]
		EntityElementType,
		[Description("正在使用的技能ID")]
		CurSkillId,
		[Description("持有的元素tag")]
		HasElementTag,
		[Description("持有的元素ID")]
		HasElementId,
		[Description("正在使用技能的tag")]
		CurSkillTag,
		[Description("目标类型")]
		TargetType,
		[Description("目标怪物类型")]
		TargetMonsterType
	}

	public enum ETargetType
	{
		[Description("自身")]
		Self,
		[Description("目标")]
		Target
	}

	public enum ECheckType
	{
		[Description("注入时检测条件是否满足")]
		Inject,
		[Description("持续检测条件是否满足")]
		Away,
		[Description("计算伤害时")]
		OnCalculateDamage
	}

	public enum SubConditionType_Element
	{
		[Description("元素层数")]
		ElementLayerCount,
		[Description("元素数量")]
		ElementCount
	}

	public ConditionType conditionType;

	public EEntityElementalType entityElementalType = EEntityElementalType.All;

	public SubConditionType_Element subConditionType_Element;

	public int skillId;

	public EElementTag elementTag;

	public ETargetType targetType;

	public int maxChangeCount = 5;

	public int elementId;

	public ESkillTagType skillTag;

	public long targetEntityTypeFilter;

	public int targetMonsterTypeMask;
}

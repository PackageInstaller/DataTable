using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementNormalFixedConditionType
{
	[Description("目标主体拥有元素类型")]
	HasElementType,
	[Description("目标主体拥有元素ID")]
	HasElementId,
	[Description("Self元素ID")]
	CheckSelfElementId,
	[Description("Self单位类型")]
	SelfEntityType,
	[Description("Self单位ID")]
	SelfEntityId,
	[Description("Target元素ID")]
	CheckTargetElementId,
	[Description("Target单位类型")]
	TargetEntityType,
	[Description("Target单位ID")]
	TargetEntityId,
	[Description("驻场类型")]
	SelfStayType,
	[Description("Self怪物类型")]
	CheckSelfMonsterType,
	[Description("Self属性类型")]
	CheckSelfElementalType,
	[Description("坐骑海陆空运动状态")]
	CheckMountMoveType,
	[Description("逻辑状态是")]
	CheckFsmState,
	[Description("逻辑状态不是")]
	CheckFsmStateNot
}

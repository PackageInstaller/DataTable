using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EAccumulatedConsumeConditionType
{
	[Description("Self拥有元素ID")]
	CheckSelfElementId,
	[Description("Self单位ID")]
	SelfEntityId,
	[Description("当前控制英雄拥有元素ID")]
	CheckControlElementId,
	[Description("当前控制英雄单位ID")]
	ControlEntityId
}

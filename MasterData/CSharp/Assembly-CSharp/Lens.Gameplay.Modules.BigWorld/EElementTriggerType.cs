using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementTriggerType
{
	[Description("时间触发")]
	TimeEvent,
	[Description("事件触发")]
	TriggerEvent,
	None
}

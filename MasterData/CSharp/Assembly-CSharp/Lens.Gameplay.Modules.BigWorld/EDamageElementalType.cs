using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EDamageElementalType
{
	[Description("无")]
	None,
	[Description("火")]
	Fire,
	[Description("风")]
	Wind,
	[Description("地")]
	Earth,
	[Description("木")]
	Wood,
	[Description("冰")]
	Ice,
	[Description("水")]
	Aqua,
	[Description("雷")]
	Thunder,
	[Description("光")]
	Lumiere,
	[Description("暗")]
	Dark,
	All
}

using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EEntityElementalType
{
	[Description("无")]
	None = 1,
	[Description("火")]
	Fire = 2,
	[Description("风")]
	Wind = 4,
	[Description("地")]
	Earth = 8,
	[Description("木")]
	Wood = 16,
	[Description("冰")]
	Ice = 32,
	[Description("水")]
	Aqua = 64,
	[Description("雷")]
	Thunder = 128,
	[Description("光")]
	Lumiere = 256,
	[Description("暗")]
	Dark = 512,
	All = 1023
}

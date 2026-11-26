using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESearchTargetType
{
	[Description("奇数蛋")]
	OddEgg = 1,
	[Description("异色奇波")]
	EvenPet = 2,
	[Description("闪光奇波")]
	FlashKiBo = 3,
	[Description("所有")]
	All = 1024
}

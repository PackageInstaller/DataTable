using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueShopType
{
	None,
	[Description("圣物商店")]
	Carp,
	[Description("圣器商店")]
	Dragon
}

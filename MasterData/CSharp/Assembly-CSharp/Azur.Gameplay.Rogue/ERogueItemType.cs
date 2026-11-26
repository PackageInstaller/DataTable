using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueItemType
{
	[Description("编队")]
	FormationItem,
	[Description("圣物")]
	CarpItem,
	[Description("圣器")]
	DragonItem,
	[Description("货币")]
	CurrencyItem
}

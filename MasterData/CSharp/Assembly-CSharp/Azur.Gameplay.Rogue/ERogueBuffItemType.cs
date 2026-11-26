using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueBuffItemType
{
	None,
	[Description("初始buff")]
	Buff,
	[Description("初始圣器")]
	Dragon
}

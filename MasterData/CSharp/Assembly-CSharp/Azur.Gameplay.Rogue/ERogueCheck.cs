using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueCheck
{
	[Description("圣器界面")]
	DragonView,
	[Description("圣器专属界面")]
	DragonExclusiveView,
	[Description("通用圣纹界面")]
	CarpUniversalView,
	[Description("属性界面")]
	PropertyPanel
}

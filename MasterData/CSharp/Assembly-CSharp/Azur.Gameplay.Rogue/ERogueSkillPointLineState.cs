using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueSkillPointLineState
{
	[Description("两端技能皆为激活状态")]
	AllActive,
	[Description("其中有一个端点是可解锁状态")]
	SideCanActive,
	[Description("其他")]
	Other
}

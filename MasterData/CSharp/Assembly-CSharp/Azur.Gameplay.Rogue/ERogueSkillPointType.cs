using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueSkillPointType
{
	[Description("装饰点")]
	Decorate,
	[Description("小技能点")]
	SmallPoint,
	[Description("大技能点")]
	BigPoint
}

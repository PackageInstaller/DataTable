using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueBattleType
{
	[Description("小怪战斗")]
	Monster = 1,
	[Description("精英战斗")]
	Elite,
	[Description("BOSS战斗")]
	Boss,
	[Description("宝箱挑战")]
	Chest
}

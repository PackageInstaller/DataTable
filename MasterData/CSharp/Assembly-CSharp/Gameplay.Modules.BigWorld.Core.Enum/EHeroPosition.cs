using System.ComponentModel;

namespace Gameplay.Modules.BigWorld.Core.Enum;

public enum EHeroPosition
{
	[Description("无")]
	None,
	[Description("爆发")]
	Breakout,
	[Description("破坏")]
	Breaker,
	[Description("猛攻")]
	Attacker,
	[Description("增幅")]
	Amplifier,
	[Description("赋予")]
	Giver
}

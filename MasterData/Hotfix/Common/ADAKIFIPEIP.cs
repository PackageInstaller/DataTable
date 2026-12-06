using System;
using System.ComponentModel;

[Flags]
internal enum ADAKIFIPEIP : uint
{
	[Description("无")]
	None = 0u,
	[Description("全体player1 人型")]
	Player1Gun = 1u,
	[Description("全体player1 召唤物实体")]
	Player1Summon = 2u,
	[Description("全体player1 非实体召唤物")]
	Player1NotEntitySummon = 4u,
	[Description("player1 god")]
	Player1God = 8u,
	[Description("支援小队")]
	Player1SupportTeam = 0x10u
}

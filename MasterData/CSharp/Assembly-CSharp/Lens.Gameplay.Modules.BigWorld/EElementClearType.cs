using System;
using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EElementClearType
{
	[Description("释放者死亡时清除")]
	[InspectorName("释放者死亡时清除")]
	sourceDeadClear = 2,
	[Description("携带者下坐骑时清除")]
	[InspectorName("携带者下坐骑时清除")]
	sourceExitRiderClear = 4,
	[Description("释放者下场时清除")]
	[InspectorName("释放者下场时清除")]
	sourceExitBattleFieldClear = 8,
	[Description("携带者下场时清除")]
	[InspectorName("携带者下场时清除")]
	executorExitBattleFieldClear = 0x10,
	[Description("进入战斗时清除")]
	[InspectorName("进入战斗时清除")]
	EnterBattleClear = 0x20,
	[Description("离开战斗时清除")]
	[InspectorName("离开战斗时清除")]
	ExitBattleClear = 0x40,
	[Description("Break时清除")]
	[InspectorName("Break时清除")]
	BreakClear = 0x80,
	[Description("Hit时清除")]
	[InspectorName("Hit时清除")]
	HitClear = 0x100,
	[Description("被控时清除")]
	[InspectorName("被控时清除")]
	ControlClear = 0x200,
	[Description("奇波上场后清理")]
	[InspectorName("奇波上场后清理")]
	executorToBattleClear = 0x400
}

using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public enum ElementBoardCastEventType
{
	None,
	[Description("玩法击中目标通知")]
	[InspectorName("玩法击中目标通知")]
	CastHitTarget
}

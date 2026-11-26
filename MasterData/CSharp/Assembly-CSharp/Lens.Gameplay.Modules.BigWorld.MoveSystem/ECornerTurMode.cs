using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public enum ECornerTurMode
{
	[InspectorName("无")]
	None,
	[InspectorName("减速转向")]
	SpeedDown,
	[InspectorName("原地转向")]
	StayAndTurn
}

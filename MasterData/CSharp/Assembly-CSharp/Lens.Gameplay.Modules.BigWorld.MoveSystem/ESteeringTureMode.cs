using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public enum ESteeringTureMode
{
	[InspectorName("瞬时转向")]
	Immediately,
	[InspectorName("速度模型分离转向(灵活，和战斗一致)")]
	ModVelSeparated,
	[InspectorName("速度模型一致(真实)")]
	ModVelAligned
}

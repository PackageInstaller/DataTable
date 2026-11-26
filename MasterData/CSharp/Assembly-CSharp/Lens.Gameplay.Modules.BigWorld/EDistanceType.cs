using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EDistanceType
{
	[InspectorName("绝对距离")]
	AbsDistance,
	[InspectorName("命中距离")]
	HitDistance,
	[InspectorName("碰撞距离")]
	CollisionDistance
}

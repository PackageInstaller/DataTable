using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EPlayableSubObjectTag
{
	[InspectorName("开始物件")]
	PlayableStart = 1,
	[InspectorName("结束物件")]
	PlayableEnd,
	[InspectorName("领奖物件")]
	PlayableReward,
	[InspectorName("传送目标")]
	PlayableTeleportTarget
}

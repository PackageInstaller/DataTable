using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotateLight;

public enum EBallState
{
	[InspectorName("未放置")]
	OutBase,
	[InspectorName("已放置")]
	InBase,
	[InspectorName("持有中")]
	Hold
}

using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EWorldItemRotationType
{
	[InspectorName("无限旋转")]
	Infinite,
	[InspectorName("相对角度旋转")]
	RelativeAngle,
	[InspectorName("绝对角度旋转")]
	AbsoluteAngle,
	[InspectorName("固定时间")]
	FixedTime
}

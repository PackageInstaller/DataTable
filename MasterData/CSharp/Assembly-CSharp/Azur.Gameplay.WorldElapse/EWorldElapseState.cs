using UnityEngine;

namespace Azur.Gameplay.WorldElapse;

public enum EWorldElapseState
{
	[InspectorName("无效状态(None)")]
	None = 0,
	[InspectorName("运行状态(Running)")]
	Running = 10,
	[InspectorName("暂停状态(Pause)")]
	Pause = 20,
	[InspectorName("缩放状态(Scale)")]
	Scale = 30
}

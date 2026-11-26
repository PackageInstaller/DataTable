using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EWorldCameraShakeType
{
	[InspectorName("随机震动")]
	Random,
	[InspectorName("噪声震动")]
	Noise,
	[InspectorName("正弦震动")]
	Sine
}

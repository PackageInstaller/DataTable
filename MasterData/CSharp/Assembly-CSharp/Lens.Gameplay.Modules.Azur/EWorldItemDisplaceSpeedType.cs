using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EWorldItemDisplaceSpeedType
{
	[InspectorName("线性")]
	Linear,
	[InspectorName("渐入")]
	EaseIn,
	[InspectorName("渐出")]
	EaseOut,
	[InspectorName("渐入渐出")]
	EaseInOut
}

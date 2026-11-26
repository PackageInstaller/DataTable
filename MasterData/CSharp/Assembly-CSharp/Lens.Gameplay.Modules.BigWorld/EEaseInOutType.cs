using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EEaseInOutType
{
	[InspectorName("瞬切")]
	CutIn,
	[InspectorName("线性")]
	Linear,
	[InspectorName("淡入")]
	EaseIn,
	[InspectorName("淡出")]
	EaseOut,
	[InspectorName("淡入淡出")]
	EaseInOut
}

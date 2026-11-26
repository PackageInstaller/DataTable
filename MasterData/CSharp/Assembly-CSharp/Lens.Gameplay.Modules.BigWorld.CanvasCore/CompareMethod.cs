using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore;

public enum CompareMethod
{
	[InspectorName("等于")]
	EqualTo,
	[InspectorName("大于")]
	GreaterThan,
	[InspectorName("小于")]
	LessThan,
	[InspectorName("大于等于")]
	GreaterOrEqualTo,
	[InspectorName("小于等于")]
	LessOrEqualTo
}

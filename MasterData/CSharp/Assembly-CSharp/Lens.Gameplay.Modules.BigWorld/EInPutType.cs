using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EInPutType
{
	[InspectorName("整数型")]
	Int32,
	[InspectorName("长整数型")]
	Int64,
	[InspectorName("双精度浮点型")]
	Double,
	[InspectorName("单精度浮点型")]
	Float
}

using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EOutPutType
{
	[InspectorName("整数型")]
	Int32,
	[InspectorName("长整数型")]
	Int64,
	[InspectorName("双精度浮点型")]
	Double,
	[InspectorName("单精度浮点型")]
	Float,
	[InspectorName("字符串类型")]
	String,
	[InspectorName("字符型")]
	Char,
	[InspectorName("整数列表型")]
	ListInt
}

using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public enum ECheckListContainsType
{
	[InspectorName("列表A包含一个元素B")]
	ContainsOne,
	[InspectorName("列表A包含列表B内所有元素")]
	ContainsList,
	[InspectorName("列表A包含列表B内任意元素")]
	IntersectList
}

using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

public enum EPosRefer
{
	[InspectorName("出生位置")]
	Born,
	[InspectorName("当前位置")]
	Current,
	[InspectorName("指定点")]
	CustomPos
}

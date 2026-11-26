using UnityEngine;

namespace Azur.Gameplay.Task;

[SerializeField]
public enum WorldMapObjStateType
{
	[InspectorName("未完成")]
	NotCompleted,
	[InspectorName("已完成")]
	Completed
}

using UnityEngine;

namespace Azur.Gameplay.Task;

[SerializeField]
public enum WorldMapObjType
{
	[InspectorName("解谜物件对象")]
	PuzzleObj,
	[InspectorName("机关物件对象")]
	OrganObj,
	[InspectorName("可修复物件对象")]
	RepairObj,
	[InspectorName("玩法对象")]
	PlayableObj
}

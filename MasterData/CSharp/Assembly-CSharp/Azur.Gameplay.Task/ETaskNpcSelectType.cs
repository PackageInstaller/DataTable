using UnityEngine;

namespace Azur.Gameplay.Task;

public enum ETaskNpcSelectType
{
	[InspectorName("选择场景内的 NPC")]
	SelectNpc,
	[InspectorName("选择创建后的 NPC")]
	SelectCreateNpc
}

using UnityEngine;

namespace Azur.Gameplay.Task;

public enum ETaskPlayAnimTargetType
{
	[InspectorName("当前主控角色")]
	CurrentPlayer,
	[InspectorName("指定NPC")]
	Npc
}

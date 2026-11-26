using UnityEngine;

namespace Azur.Gameplay.Task;

public enum ETaskPlayerRotateMode
{
	[InspectorName("转到指定角度")]
	Angle,
	[InspectorName("朝向指定坐标")]
	Position,
	[InspectorName("朝向指定NPC")]
	Npc
}

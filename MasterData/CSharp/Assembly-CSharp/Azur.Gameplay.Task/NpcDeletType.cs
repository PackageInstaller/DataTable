using UnityEngine;

namespace Azur.Gameplay.Task;

[SerializeField]
public enum NpcDeletType
{
	[InspectorName("禁用NPC")]
	DeactivNPC,
	[InspectorName("消融消失")]
	Dissolve,
	[InspectorName("黑幕消失")]
	BlackMaskDeactive,
	[InspectorName("渐隐消失")]
	FadeOut
}

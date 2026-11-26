using UnityEngine;

namespace Azur.Gameplay.Task;

[SerializeField]
public enum NpcCreateType
{
	[InspectorName("直接创建")]
	DirectCreate,
	[InspectorName("渐现创建")]
	FadeInCreate
}

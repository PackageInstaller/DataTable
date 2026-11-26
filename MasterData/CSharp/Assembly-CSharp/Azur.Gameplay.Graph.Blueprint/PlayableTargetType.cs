using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public enum PlayableTargetType
{
	[InspectorName("当前模块")]
	PlayableCurrent,
	[InspectorName("主模块")]
	PlayableUnit,
	[InspectorName("子模块")]
	PlayableObject
}

using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemConditionFollowConfig : WorldItemPerformanceBase
{
	public Vector3 relativeOffset = Vector3.zero;

	public float checkInterval = 1f;

	public float returnDuration = 0.5f;

	public float minMoveDistance = 0.001f;

	public float shadowForceUpdateDistance = 20f;

	public Vector3 followScale = Vector3.one;
}

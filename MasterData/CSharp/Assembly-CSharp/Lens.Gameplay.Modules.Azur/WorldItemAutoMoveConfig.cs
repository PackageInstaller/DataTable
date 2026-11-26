using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemAutoMoveConfig : WorldItemPerformanceBase
{
	public bool isOn = true;

	public bool isRelative = true;

	public Vector3 originPos = Vector3.zero;

	public float moveDuration = 1f;

	public float stayDuration;

	public bool isLoop = true;

	public Vector3 moveRangeMin = Vector3.zero;

	public Vector3 moveRangeMax = Vector3.forward;
}

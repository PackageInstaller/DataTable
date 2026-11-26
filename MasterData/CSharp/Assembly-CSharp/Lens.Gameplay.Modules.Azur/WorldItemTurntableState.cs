using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemTurntableState : WorldItemPerformanceBase
{
	public EWorldItemRotationType rotateType;

	public float speed = 45f;

	public Vector3 rotateAxis = Vector3.up;

	public float rotateAngle;

	public float rotateTime;

	public bool useLocalSpace = true;
}

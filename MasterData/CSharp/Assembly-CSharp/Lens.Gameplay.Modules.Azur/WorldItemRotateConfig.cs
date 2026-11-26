using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemRotateConfig : WorldItemPerformanceBase
{
	public EWorldItemRotationType rotateType;

	public float speed;

	public Vector3 rotateAxis = Vector3.up;

	public float rotateAngle;

	public float rotateTime;
}

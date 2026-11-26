using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemBezierMoveState : WorldItemPerformanceBase
{
	public EWorldItemBezierMoveTarget Target;

	public List<Vector3> PointList;

	public float Duration;
}

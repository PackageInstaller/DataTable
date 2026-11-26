using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class SphereRangeInitData : RangeItemInitDataBase
{
	public Vector3 center;

	public float radius;

	public override ERangeType rangeType => ERangeType.Sphere;

	public override void OnReset()
	{
		base.OnReset();
		center = Vector3.zero;
		radius = 0f;
	}
}

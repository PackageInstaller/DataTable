using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class CapsuleRangeInitData : RangeItemInitDataBase
{
	public Vector3 center;

	public float radius;

	public float height;

	public int direction;

	public override ERangeType rangeType => ERangeType.Capsule;

	public override void OnReset()
	{
		base.OnReset();
		center = Vector3.zero;
		radius = 0f;
		height = 0f;
		direction = 0;
	}
}

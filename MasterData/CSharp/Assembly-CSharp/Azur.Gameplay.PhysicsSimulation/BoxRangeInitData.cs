using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class BoxRangeInitData : RangeItemInitDataBase
{
	public Vector3 extents;

	public Vector3 center;

	public Vector3 size
	{
		get
		{
			return extents * 2f;
		}
		set
		{
			extents = value * 0.5f;
		}
	}

	public override ERangeType rangeType => ERangeType.Box;

	public override void OnReset()
	{
		base.OnReset();
		extents = Vector3.zero;
		center = Vector3.zero;
	}
}

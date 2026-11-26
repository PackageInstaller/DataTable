using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class SphereRange : RangeItemBase
{
	public override string typeName => "SphereRange";

	public Vector3 center { get; private set; }

	public float radius { get; private set; }

	public override ERangeType rangeType => ERangeType.Capsule;

	public new EDetectorType availableDetectors { get; }

	public override float gridSize => radius;

	public override void OnReset()
	{
		radius = 0f;
		center = Vector3.zero;
		base.OnReset();
	}

	protected override bool OnInit(RangeItemInitDataBase data)
	{
		if (!(data is SphereRangeInitData sphereRangeInitData))
		{
			return false;
		}
		center = sphereRangeInitData.center;
		radius = sphereRangeInitData.radius;
		return true;
	}

	public override bool CheckInRange(Vector3 point, float checkRadius)
	{
		float num = radius * transform.transform.lossyScale.x + checkRadius;
		Vector3 vector = transform.transform.TransformPoint(center);
		return (point - vector).sqrMagnitude <= num * num;
	}
}

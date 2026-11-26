using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class BoxRange : RangeItemBase
{
	public override string typeName => "BoxRange";

	public Vector3 center { get; private set; }

	public Vector3 size => extents * 2f;

	public override float gridSize
	{
		get
		{
			Vector3 vector = Vector3.Scale(extents, transform.transform.lossyScale);
			return Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		}
	}

	public Vector3 extents { get; private set; }

	public override ERangeType rangeType => ERangeType.Box;

	public override void OnReset()
	{
		center = Vector3.zero;
		extents = Vector3.zero;
		base.OnReset();
	}

	protected override bool OnInit(RangeItemInitDataBase data)
	{
		if (!(data is BoxRangeInitData boxRangeInitData))
		{
			return false;
		}
		extents = boxRangeInitData.extents;
		center = boxRangeInitData.center;
		return true;
	}

	public override bool CheckInRange(Vector3 point, float checkRadius)
	{
		Vector3 vector = transform.transform.InverseTransformPoint(point);
		Vector3 vector2 = center - extents;
		Vector3 vector3 = center + extents;
		if (checkRadius == 0f)
		{
			if (vector.x >= vector2.x && vector.x <= vector3.x && vector.y >= vector2.y && vector.y <= vector3.y && vector.z >= vector2.z)
			{
				return vector.z <= vector3.z;
			}
			return false;
		}
		Vector3 vector4 = new Vector3(Mathf.Clamp(vector.x, vector2.x, vector3.x), Mathf.Clamp(vector.y, vector2.y, vector3.y), Mathf.Clamp(vector.z, vector2.z, vector3.z));
		float num = checkRadius / transform.transform.lossyScale.x;
		return (vector - vector4).sqrMagnitude <= num * num;
	}
}

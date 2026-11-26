using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class CapsuleRange : RangeItemBase
{
	private float m_rawHeight;

	public override string typeName => "CapsuleRange";

	public Vector3 center { get; private set; }

	public float radius { get; private set; }

	public float height
	{
		get
		{
			return m_rawHeight + 2f * radius;
		}
		private set
		{
			m_rawHeight = Mathf.Max(0f, value - 2f * radius);
		}
	}

	public int direction { get; private set; }

	public override ERangeType rangeType => ERangeType.Capsule;

	public override float gridSize => radius;

	public override void OnReset()
	{
		center = Vector3.zero;
		radius = 0f;
		m_rawHeight = 0f;
		direction = 0;
		base.OnReset();
	}

	protected override bool OnInit(RangeItemInitDataBase data)
	{
		if (!(data is CapsuleRangeInitData capsuleRangeInitData))
		{
			return false;
		}
		center = capsuleRangeInitData.center;
		radius = capsuleRangeInitData.radius;
		height = capsuleRangeInitData.height;
		direction = capsuleRangeInitData.direction;
		return true;
	}

	public override bool CheckInRange(Vector3 point, float checkRadius)
	{
		Vector3 vector = direction switch
		{
			0 => Vector3.right, 
			1 => Vector3.up, 
			2 => Vector3.forward, 
			_ => Vector3.up, 
		};
		Vector3 vector2 = transform.transform.TransformPoint(center);
		if (m_rawHeight > 0f)
		{
			float num = m_rawHeight * 0.5f;
			Vector3 vector3 = transform.transform.TransformDirection(vector);
			Vector3 vector4 = vector2 + vector3 * num;
			Vector3 vector5 = vector2 - vector3 * num - vector4;
			float value = Vector3.Dot(point - vector4, vector5) / Vector3.Dot(vector5, vector5);
			value = Mathf.Clamp01(value);
			vector2 = vector4 + value * vector5;
		}
		float sqrMagnitude = (point - vector2).sqrMagnitude;
		float num2 = radius + checkRadius;
		return sqrMagnitude <= num2 * num2;
	}
}

using System;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class CatmullProjectile : ProjectileBase
{
	private Vector3 m_vRatio;

	private static readonly int msiCount = 3;

	private readonly Vector3[] m_vVecs = new Vector3[msiCount];

	private Vector3 m_prevPosition;

	public override void Start(bool p1)
	{
		m_vRatio = new Vector3(m_projectileInfo.TrajectoryParams.get_Item(0), m_projectileInfo.TrajectoryParams.get_Item(1), m_projectileInfo.TrajectoryParams.get_Item(2));
		Vector3 position = m_projectileTrans.position;
		Vector3 position2 = m_targetTransform.position;
		m_vVecs[0] = position;
		m_vVecs[1] = GetLerpVector3(position, position2, m_vRatio);
		m_vVecs[msiCount - 1] = position2;
		m_prevPosition = position;
		Vector3 vector = CatmullRom._0024tQb(m_vVecs, Time.deltaTime / LifeTime) - m_prevPosition;
		m_projectileTrans.forward = ((vector == Vector3.zero) ? Vector3.forward : vector.normalized);
		base.Start(p1);
	}

	protected override bool Trace(float p1)
	{
		m_duration += p1;
		float b = m_duration / LifeTime;
		b = Mathf.Min(1f, b);
		m_prevPosition = m_projectileTrans.position;
		Vector3 vector = CatmullRom._0024tQb(m_vVecs, b);
		m_projectileTrans.position = vector;
		m_projectileTrans.forward = (vector - m_prevPosition).normalized;
		return m_duration >= LifeTime;
	}

	public static Vector3 GetLerpVector3(Vector3 p1, Vector3 p2, Vector3 p3)
	{
		Vector3 vector = p2 - p1;
		Vector3 lhs = Vector3.Cross(vector, Vector3.up);
		Vector3 vector2 = Vector3.Cross(lhs, vector);
		float magnitude = vector.magnitude;
		float num = magnitude * p3.z * 0.01f * Mathf.Tan(p3.x * ((float)Math.PI / 180f));
		float num2 = magnitude * p3.z * 0.01f * Mathf.Tan(p3.y * ((float)Math.PI / 180f));
		return Vector3.Lerp(p1, p2, p3.z * 0.01f) + num * -lhs.normalized + num2 * vector2.normalized;
	}
}

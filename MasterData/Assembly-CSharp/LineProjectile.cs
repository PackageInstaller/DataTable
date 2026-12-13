using BlackJack.ProjectU.Battle;
using UnityEngine;

public class LineProjectile : ProjectileBase
{
	private Vector3 m_mStartPos;

	public override void Start(bool _1)
	{
		Vector3 position = m_projectileTrans.position;
		Vector3 vector = m_targetTransform.position - position;
		m_mStartPos = position;
		m_projectileTrans.forward = ((vector == Vector3.zero) ? Vector3.forward : vector.normalized);
		base.Start(_1);
	}

	protected override bool Trace(float _1)
	{
		m_duration += _1;
		float b = m_duration / LifeTime;
		b = Mathf.Min(1f, b);
		m_projectileTrans.position = Vector3.Lerp(m_mStartPos, m_targetTransform.position, b);
		return m_duration >= LifeTime;
	}
}

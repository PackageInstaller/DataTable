using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletParabolaMove : BulletBaseMove
{
	private Vector3 m_target;

	private float m_moveTargetTime;

	private Vector3 m_midPos;

	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletData)
	{
		base.Init(bulletMove, bulletData);
		m_bulletMoveAgent.SetPosition(bulletData.bornPosition);
		m_bulletMoveAgent.SetRotation(bulletData.bornRotation);
		if (bulletData.curBulletTargetType == EBulletTargetType.SkillTarget || bulletData.curBulletTargetType == EBulletTargetType.SkillTargetPosition || bulletData.curBulletTargetType == EBulletTargetType.Custom)
		{
			if (!bulletMove.GetTarget(out m_target))
			{
				m_target = bulletData.bornPosition + bulletData.bornDir.normalized.toXZ() * bulletData.lockRange;
			}
			m_moveTargetTime = Vector3.Distance(m_target, bulletData.bornPosition) / bulletData.curSpeed(m_bulletMoveData.curMoveLifeTime);
			m_midPos = (m_target - bulletData.bornPosition) / 2f;
			m_midPos.y = 0f;
			m_midPos += bulletData.bornPosition;
			float num = Mathf.Max(m_target.y, bulletData.bornPosition.y);
			Vector3 target = m_target;
			target.y = bulletData.bornPosition.y;
			float t = Vector3.Distance(target, bulletData.bornPosition) / bulletData.lockRange;
			m_midPos.y = num + Mathf.Lerp(bulletData.minParabolaHeight, bulletData.parabolaHeight, t);
		}
		else
		{
			m_target = Vector3.zero;
		}
	}

	private Vector3 CalculateBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t)
	{
		float num = 1f - t;
		float num2 = t * t;
		return num * num * p0 + 2f * num * t * p1 + num2 * p2;
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		Vector3 pos = GetPos(deltaTime);
		Vector3 vector = m_bulletMoveData.curDir;
		if (m_bulletMoveData.curMoveLifeTime - deltaTime > 0f)
		{
			vector = (pos - m_bulletMoveData.curPos).normalized;
		}
		moveResult = new BulletMoveResult
		{
			toTarget = pos,
			toDir = vector,
			rotation = Quaternion.LookRotation(vector)
		};
	}

	protected Vector3 GetPos(float deltaTime)
	{
		if (m_target.Equals(Vector3.zero))
		{
			Vector3 vector = m_bulletMoveData.bornDir * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime));
			Vector3 zero = Vector3.zero;
			float num = m_bulletMoveData.curMoveLifeTime * m_bulletMoveData.curG;
			zero = deltaTime * num * Vector3.down;
			return m_bulletMoveData.curPos + zero + vector;
		}
		return CalculateBezierPoint(m_bulletMoveData.bornPosition, m_midPos, m_target, m_bulletMoveData.curMoveLifeTime / m_moveTargetTime);
	}
}

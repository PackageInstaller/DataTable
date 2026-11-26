using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTransferMove : BulletBaseMove
{
	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		Move(0f, out var moveResult);
		Apply(moveResult);
	}

	public override void Update(float deltaTime)
	{
	}

	public override void Apply(BulletMoveResult bulletMoveResult)
	{
		m_bulletMoveAgent?.SetRotation(bulletMoveResult.rotation);
		m_bulletMoveAgent?.SetPosition(bulletMoveResult.toTarget);
		m_bulletMoveAgent?.SetMoveDistance(0f);
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		Vector3 _targetPos = m_bulletMoveData.bornPosition;
		Vector3 curDir = m_bulletMoveData.curDir;
		Matrix4x4 _targetMatrix4x;
		switch (m_bulletMoveData.bulletTransformTargetType)
		{
		case BulletConfig.EBulletTransformTargetType.SkillTarget:
			if (m_bulletMoveAgent.GetTargetMatrix4x4(out _targetMatrix4x, checkNearstSurface: true))
			{
				_targetPos = _targetMatrix4x.MultiplyPoint3x4(m_bulletMoveData.targetOffset);
				if (m_bulletMoveData.maxTransferdistance > 0f && Vector3.Distance(m_bulletMoveData.bornPosition, _targetPos) > m_bulletMoveData.maxTransferdistance)
				{
					Vector3 normalized = (_targetPos - m_bulletMoveData.bornPosition).normalized;
					_targetPos = m_bulletMoveData.bornPosition + normalized * m_bulletMoveData.decoyTargetDistance;
				}
			}
			else
			{
				_targetPos = m_bulletMoveData.bornPosition + curDir.normalized * m_bulletMoveData.decoyTargetDistance;
			}
			break;
		case BulletConfig.EBulletTransformTargetType.ScenePos:
			_targetPos = m_bulletMoveData.targetOffset;
			break;
		case BulletConfig.EBulletTransformTargetType.BulletTarget:
			m_bulletMoveAgent.GetTarget(out _targetPos);
			break;
		}
		curDir = m_bulletMoveData.bulletRotateTargetType switch
		{
			BulletConfig.EBulletRotateTargetType.SkillTarget => (!m_bulletMoveAgent.GetTargetMatrix4x4(out _targetMatrix4x, checkNearstSurface: true)) ? m_bulletMoveData.curDir : (_targetMatrix4x.rotation * Quaternion.Euler(m_bulletMoveData.targetEur) * Vector3.forward), 
			BulletConfig.EBulletRotateTargetType.ShootDir => Quaternion.Euler(m_bulletMoveData.targetEur) * m_bulletMoveData.curDir, 
			BulletConfig.EBulletRotateTargetType.ConnectDir => Quaternion.Euler(m_bulletMoveData.targetEur) * (_targetPos - m_bulletMoveData.bornPosition), 
			_ => Quaternion.Euler(m_bulletMoveData.targetEur) * m_bulletMoveData.curDir, 
		};
		moveResult = new BulletMoveResult
		{
			toDir = curDir,
			toTarget = _targetPos,
			rotation = Quaternion.LookRotation(curDir)
		};
	}
}

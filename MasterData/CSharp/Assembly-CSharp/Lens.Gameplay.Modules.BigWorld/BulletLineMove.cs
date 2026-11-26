using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletLineMove : BulletBaseMove
{
	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		m_bulletMoveAgent.SetPosition(bulletMoveData.bornPosition);
		m_bulletMoveAgent.SetRotation(bulletMoveData.bornRotation);
		m_bulletMoveAgent.SetCurDir(bulletMoveData.bornDir);
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		Vector3 toTarget = m_bulletMoveData.curPos + m_bulletMoveData.curDir * (deltaTime * m_bulletMoveData.curSpeed(m_bulletMoveData.curMoveLifeTime));
		moveResult = new BulletMoveResult
		{
			toTarget = toTarget,
			toDir = m_bulletMoveData.curDir
		};
	}

	public override void Apply(BulletMoveResult moveResult)
	{
		curDistance += Vector3.Distance(m_bulletMoveData.curPos, moveResult.toTarget);
		m_bulletMoveAgent?.SetPosition(moveResult.toTarget);
		m_bulletMoveAgent?.SetCurDir(moveResult.toDir.normalized);
		m_bulletMoveAgent?.SetMoveDistance(curDistance);
	}
}

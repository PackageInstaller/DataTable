namespace Lens.Gameplay.Modules.BigWorld;

public class BulletStableMove : BulletBaseMove
{
	public override void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletMoveData)
	{
		base.Init(bulletMove, bulletMoveData);
		m_bulletMoveAgent.SetPosition(bulletMoveData.bornPosition);
		m_bulletMoveAgent.SetRotation(bulletMoveData.bornRotation);
	}

	public override void Move(float deltaTime, out BulletMoveResult moveResult)
	{
		moveResult = new BulletMoveResult
		{
			toTarget = m_bulletMoveData.bornPosition,
			toDir = m_bulletMoveData.bornDir.normalized
		};
	}

	public override void Apply(BulletMoveResult moveResult)
	{
		curDistance = 0f;
		m_bulletMoveAgent?.SetPosition(moveResult.toTarget);
		m_bulletMoveAgent?.SetCurDir(moveResult.toDir.normalized);
		m_bulletMoveAgent?.SetMoveDistance(curDistance);
	}
}

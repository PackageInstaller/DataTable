using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionMoveDistance : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			return false;
		}
		switch (m_bulletConditionConfig.moveValueType)
		{
		case BulletConditionObject.EValueConditionType.Normal:
			return bulletData.curMoveDistance >= m_bulletConditionConfig.moveDistance;
		case BulletConditionObject.EValueConditionType.Range:
			if (bulletData.curMoveDistance >= m_bulletConditionConfig.moveInfo.minDistance)
			{
				return bulletData.curMoveDistance <= m_bulletConditionConfig.moveInfo.maxDistance;
			}
			return false;
		default:
			return false;
		}
	}
}

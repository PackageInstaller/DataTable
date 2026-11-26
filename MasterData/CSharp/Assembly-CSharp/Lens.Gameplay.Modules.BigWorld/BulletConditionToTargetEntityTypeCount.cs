using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletConditionToTargetEntityTypeCount : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		if ((m_bulletConditionInfo.collisionEntityType & 1) != 0L && m_bulletConditionInfo.GetCollisionEntityTypeCount(ETargetEntityType.BattleType) > m_bulletConditionConfig.collisionEntityTypeCount)
		{
			return true;
		}
		if ((m_bulletConditionInfo.collisionEntityType & 2) != 0L && m_bulletConditionInfo.GetCollisionEntityTypeCount(ETargetEntityType.KiBoTower) > m_bulletConditionConfig.collisionEntityTypeCount)
		{
			return true;
		}
		if ((m_bulletConditionInfo.collisionEntityType & 4) != 0L && m_bulletConditionInfo.GetCollisionEntityTypeCount(ETargetEntityType.WorldItem) > m_bulletConditionConfig.collisionEntityTypeCount)
		{
			return true;
		}
		if ((m_bulletConditionInfo.collisionEntityType & 8) != 0L && m_bulletConditionInfo.GetCollisionEntityTypeCount(ETargetEntityType.WorldObstacle) > m_bulletConditionConfig.collisionEntityTypeCount)
		{
			return true;
		}
		if ((m_bulletConditionInfo.collisionEntityType & 0x10) != 0L && m_bulletConditionInfo.GetCollisionEntityTypeCount(ETargetEntityType.AirWall) > m_bulletConditionConfig.collisionEntityTypeCount)
		{
			return true;
		}
		return false;
	}
}

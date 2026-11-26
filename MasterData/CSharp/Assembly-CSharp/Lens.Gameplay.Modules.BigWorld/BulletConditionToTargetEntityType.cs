namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletConditionToTargetEntityType : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		if (m_bulletConditionInfo.collisionTarget)
		{
			if ((m_bulletConditionConfig.collisionEntityType & 0x20) != 0)
			{
				foreach (CollisionInfo collisionInfo in m_bulletConditionInfo.collisionInfos)
				{
					if (collisionInfo.entity == m_bulletConditionInfo.bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data.detectTarget)
					{
						return true;
					}
				}
			}
			if ((m_bulletConditionConfig.collisionEntityType & 1) != 0 && (m_bulletConditionInfo.collisionEntityType & 0x21044846) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 2) != 0 && (m_bulletConditionInfo.collisionEntityType & 0xC000000) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 0x40) != 0 && (m_bulletConditionInfo.collisionEntityType & 0x4000) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 0x80) != 0 && (m_bulletConditionInfo.collisionEntityType & -30064787457L) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 4) != 0 && (m_bulletConditionInfo.collisionEntityType & 0x700000000L) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 8) != 0 && (m_bulletConditionInfo.collisionLayer & 0x3C1) != 0L)
			{
				return true;
			}
			if ((m_bulletConditionConfig.collisionEntityType & 0x10) != 0 && (m_bulletConditionInfo.collisionLayer & 0x301000) != 0L)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletConditionLifeTime : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData != null)
		{
			return bulletData.lifeTime * 1000f > (float)m_bulletConditionConfig.lifeTime;
		}
		return false;
	}
}

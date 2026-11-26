namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletConditionCurLifeTime : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		BulletData bulletData = (m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData != null)
		{
			return bulletData.curMoveLifeTime * 1000f >= (float)m_bulletConditionConfig.lifeTime;
		}
		return false;
	}
}

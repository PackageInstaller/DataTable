using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletConditionSkillBoardCast : BulletConditionBase
{
	private bool m_eventIsCast;

	private int m_skillId;

	public override void Init(BulletConditionHitInfo bulletConditionInfo, ConfigBulletConditionObject _bulletConditionObject)
	{
		m_eventIsCast = false;
		base.Init(bulletConditionInfo, _bulletConditionObject);
		BulletEntity bulletEntity = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
		if (bulletEntity != null)
		{
			m_skillId = bulletEntity.data.ownSkillId;
			(bulletEntity.data.owner?.GetEntity<AliveEntity>())?.handler.skillEventHandler.RegisterBulletBoardCastHandler(OnBulletBoardCastHandler);
		}
	}

	private void OnBulletBoardCastHandler(int skillId, int bulletCastType)
	{
		if (skillId == m_skillId && bulletCastType == m_bulletConditionConfig.skillBoardType)
		{
			m_eventIsCast = true;
		}
	}

	public override bool MeetTheCondition()
	{
		return m_eventIsCast;
	}

	public override void OnReset()
	{
		m_eventIsCast = false;
		m_skillId = 0;
		BulletEntity bulletEntity = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
		if (bulletEntity != null)
		{
			(bulletEntity.data.owner?.GetEntity<AliveEntity>())?.handler.skillEventHandler.RemoveBulletBoardCastHandle(OnBulletBoardCastHandler);
		}
		base.OnReset();
	}
}

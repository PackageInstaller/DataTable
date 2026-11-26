using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletConditionOwnerSkillStop : BulletConditionBase
{
	private bool m_skillIsStop;

	private int m_ownerSkillId;

	public override void Init(BulletConditionHitInfo bulletConditionInfo, ConfigBulletConditionObject _bulletConditionObject)
	{
		m_skillIsStop = false;
		base.Init(bulletConditionInfo, _bulletConditionObject);
		BulletEntity bulletEntity = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
		if (bulletEntity == null)
		{
			return;
		}
		AliveEntity aliveEntity = bulletEntity.data.owner?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			m_ownerSkillId = bulletEntity.data.ownSkillId;
			if (aliveEntity.data.skillSyncInfo.curSkillId != m_ownerSkillId)
			{
				m_skillIsStop = true;
			}
			else
			{
				aliveEntity.handler.skillEventHandler.RegisterSkillStopHandler(OnSkillStopHandler);
			}
		}
	}

	private void OnSkillStopHandler(SkillStopInfo obj)
	{
		if (obj.skillId == m_ownerSkillId)
		{
			m_skillIsStop = true;
		}
	}

	public override void OnReset()
	{
		BulletEntity bulletEntity = m_bulletConditionInfo.bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>();
		if (bulletEntity != null)
		{
			(bulletEntity.data.owner?.GetEntity<AliveEntity>())?.handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopHandler);
		}
		m_ownerSkillId = 0;
		m_skillIsStop = false;
		base.OnReset();
	}

	public override bool MeetTheCondition()
	{
		return m_skillIsStop;
	}
}

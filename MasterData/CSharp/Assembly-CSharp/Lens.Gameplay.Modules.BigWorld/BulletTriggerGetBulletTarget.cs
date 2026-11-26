using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletTriggerGetBulletTarget : BulletTriggerBase
{
	private List<EntityHandle> targets = new List<EntityHandle>();

	public override EBulletActionTriggerPriority eBulletActionPriority => EBulletActionTriggerPriority.HighPriority;

	public override void Init(ConfigBulletActionObject _bulletActionObject, IBulletLogicAgent bulletLogicAgent)
	{
		base.Init(_bulletActionObject, bulletLogicAgent);
		EntityHandle lockTarget = bulletData.lockTarget;
		if (lockTarget != null)
		{
			targets.Add(lockTarget);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		targets.Clear();
	}

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletEntity entity = bullet.GetEntity<BulletEntity>();
		EntityHandle targetInAttackRange = BulletUtility.GetTargetInAttackRange(bulletData, m_bulletLogicAgent.GetTargetCampType(), m_bulletActionConfig.actionGetBulletParameter.radius, targets);
		m_bulletLogicAgent.GetTargetCampType();
		EntityHandle lockTarget = bulletData.lockTarget;
		if (targetInAttackRange != null)
		{
			targets.Add(targetInAttackRange);
		}
		else
		{
			targets.Clear();
			targets.Add(lockTarget);
			targetInAttackRange = BulletUtility.GetTargetInAttackRange(bulletData, m_bulletLogicAgent.GetTargetCampType(), m_bulletActionConfig.actionGetBulletParameter.radius, targets);
			if (targetInAttackRange != null)
			{
				targets.Add(targetInAttackRange);
			}
		}
		m_bulletLogicAgent.ClearTargetTime(targetInAttackRange);
		bulletData.SetLockTarget(targetInAttackRange);
		entity?.Transmit(ETransmitType.BulletChangeTarget, null);
		if (targetInAttackRange != null && entity != null)
		{
			AliveEntity entity2 = targetInAttackRange.GetEntity<AliveEntity>();
			if (entity2 != null)
			{
				ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, bulletData.UUID, 2, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, entity2.data.UUID);
			}
		}
	}
}

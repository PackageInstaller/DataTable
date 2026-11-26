using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletTriggerRemove : BulletTriggerBase
{
	public override EBulletActionTriggerPriority eBulletActionPriority => EBulletActionTriggerPriority.LowPriority;

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		RemoveBullet(m_bulletActionConfig.actionRemoveBulletParameter);
	}

	public void RemoveBullet(ConfigActionRemoveBulletParameter actionRemoveBulletParameter)
	{
		BulletEntity entity = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>();
		if (entity != null && !entity.data.IsDead())
		{
			if (actionRemoveBulletParameter != null)
			{
				bulletData.SetDelayDestroyTime(actionRemoveBulletParameter.delay);
				bulletData.SetDisableDeadEffect(actionRemoveBulletParameter.disableDeadEffect);
			}
			bulletData.StopRunning();
			ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, bulletData.UUID, 3, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, 0uL);
		}
	}
}

using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class RemoteBulletTriggerRemove : BulletTriggerBase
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
		}
	}
}

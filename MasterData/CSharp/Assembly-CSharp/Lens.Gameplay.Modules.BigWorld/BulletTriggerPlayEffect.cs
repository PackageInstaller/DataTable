using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletTriggerPlayEffect : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		ConfigActionPlayEffect actionPlayEffect = m_bulletActionConfig.actionPlayEffect;
		BulletEntity entity = bullet.GetEntity<BulletEntity>();
		if (entity != null)
		{
			ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, bulletData.UUID, 1, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, 0uL);
		}
		BulletUtility.PlayEffect(m_bulletLogicAgent.GetEntity(), actionPlayEffect);
	}
}

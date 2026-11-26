using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class BulletTriggerSetCustomTarget : BulletTriggerBase
{
	public override EBulletActionTriggerPriority eBulletActionPriority => EBulletActionTriggerPriority.HighPriority;

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletEntity entity = bullet.GetEntity<BulletEntity>();
		if (entity == null)
		{
			return;
		}
		ConfigActionSetCustomTargetParameter actionSetCustomTargetParameter = m_bulletActionConfig.actionSetCustomTargetParameter;
		using BulletSetCustomTargetTransmitArgs bulletSetCustomTargetTransmitArgs = ClassManager.Get<BulletSetCustomTargetTransmitArgs>();
		bulletSetCustomTargetTransmitArgs.bulletCustomTargetInfo = actionSetCustomTargetParameter;
		entity.Transmit(ETransmitType.BulletChangeCustomTarget, bulletSetCustomTargetTransmitArgs);
		ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, entity.data.UUID, 6, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, 0uL);
	}
}

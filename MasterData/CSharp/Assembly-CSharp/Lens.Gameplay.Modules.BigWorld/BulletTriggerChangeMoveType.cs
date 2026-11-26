using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletTriggerChangeMoveType : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletEntity entity = bullet.GetEntity<BulletEntity>();
		if (entity == null)
		{
			return;
		}
		ConfigActionChangeMoveParameter actionChangeMoveParameter = m_bulletActionConfig.actionChangeMoveParameter;
		using BulletChangeMoveTypeTransmitArgs bulletChangeMoveTypeTransmitArgs = ClassManager.Get<BulletChangeMoveTypeTransmitArgs>();
		bulletChangeMoveTypeTransmitArgs.bulletMoveInfo = actionChangeMoveParameter;
		entity.Transmit(ETransmitType.BulletChangeMoveType, bulletChangeMoveTypeTransmitArgs);
		ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, entity.data.UUID, 0, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, 0uL);
	}
}

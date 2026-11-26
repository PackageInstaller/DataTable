using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTriggerModifyPreCollision : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletConditionHitInfo bulletConditionInfo = m_bulletLogicAgent.GetEntity().GetData<BulletData>().bulletConditionInfo;
		ConfigActionModifyPreCollider actionModifyPreCollider = m_bulletActionConfig.actionModifyPreCollider;
		if (actionModifyPreCollider != null)
		{
			if (actionModifyPreCollider.preCollider)
			{
				bulletConditionInfo.MarkPreCollisionModified();
			}
			bulletConditionInfo.preBulletHitParameter.SetCollision(actionModifyPreCollider.preCollider);
			if (!actionModifyPreCollider.preCollider)
			{
				bulletConditionInfo.ClearPreCollision();
			}
			if (actionModifyPreCollider.modifyPreColliderInfo && actionModifyPreCollider.preCollider)
			{
				bulletConditionInfo.preBulletHitParameter.SetBulletCollisionState(actionModifyPreCollider.preBulletCollisionState);
				bulletConditionInfo.preBulletHitParameter.SetBulletCollisionInfos(actionModifyPreCollider.preKeyBulletCollisionInfos);
				bulletConditionInfo.preBulletHitParameter.SetRadius(actionModifyPreCollider.preRadius);
				bulletConditionInfo.preBulletHitParameter.SetColliderOffset(actionModifyPreCollider.preColliderOffset);
				bulletConditionInfo.preBulletHitParameter.SetCollisionType(actionModifyPreCollider.preCollisionType);
				bulletConditionInfo.preBulletHitParameter.SetCollisionSize(actionModifyPreCollider.preCollisionSize);
				bulletConditionInfo.preBulletHitParameter.SetColliderDir(actionModifyPreCollider.preColliderDir);
				bulletConditionInfo.preBulletHitParameter.SetFreezeColliderRotX(actionModifyPreCollider.preFreezeColliderRotX);
				bulletConditionInfo.preBulletHitParameter.SetFreezeColliderRotY(actionModifyPreCollider.preFreezeColliderRotY);
				bulletConditionInfo.preBulletHitParameter.SetFreezeColliderRotZ(actionModifyPreCollider.preFreezeColliderRotZ);
				bulletConditionInfo.preBulletHitParameter.InitFreezeRotation();
				bulletConditionInfo.preBulletHitParameter.SetHeight(actionModifyPreCollider.preHeight);
				bulletConditionInfo.preBulletHitParameter.SetAngle(actionModifyPreCollider.preAngle);
				bulletConditionInfo.preBulletHitParameter.SetInnerRadius(actionModifyPreCollider.preInnerRadius);
			}
			BulletEntity entity = bullet.GetEntity<BulletEntity>();
			if (entity != null)
			{
				ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, entity.data.UUID, 5, entity.data.curPos, entity.data.curDir, bulletData.verifyInfo, triggerActionIndex, 0uL);
			}
		}
	}
}

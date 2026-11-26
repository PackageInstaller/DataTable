using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTriggerModifyCollision : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletConditionHitInfo bulletConditionInfo = m_bulletLogicAgent.GetEntity().GetData<BulletData>().bulletConditionInfo;
		ConfigActionModifyCollider actionModifyCollider = m_bulletActionConfig.actionModifyCollider;
		if (actionModifyCollider != null)
		{
			bulletConditionInfo.bulletHitParameter.SetCollision(actionModifyCollider.collider);
			if (!actionModifyCollider.collider)
			{
				bulletConditionInfo.ClearCollision();
			}
			if (actionModifyCollider.collider && actionModifyCollider.modifyColliderInfo)
			{
				bulletConditionInfo.bulletHitParameter.SetBulletCollisionState(actionModifyCollider.bulletCollisionState);
				bulletConditionInfo.bulletHitParameter.SetBulletCollisionInfos(actionModifyCollider.keyBulletCollisionInfos);
				bulletConditionInfo.bulletHitParameter.SetRadius(actionModifyCollider.radius);
				bulletConditionInfo.bulletHitParameter.SetColliderOffset(actionModifyCollider.colliderOffset);
				bulletConditionInfo.bulletHitParameter.SetCollisionSize(actionModifyCollider.collisionSize);
				bulletConditionInfo.bulletHitParameter.SetCollisionType(actionModifyCollider.collisionType);
				bulletConditionInfo.SetRepeatTime(actionModifyCollider.repeatTime);
				bulletConditionInfo.SetCollisionEntityMaxCount(actionModifyCollider.repeatCount);
				bulletConditionInfo.bulletHitParameter.SetColliderDir(actionModifyCollider.colliderDir);
				bulletConditionInfo.bulletHitParameter.SetFreezeColliderRotX(actionModifyCollider.freezeColliderRotX);
				bulletConditionInfo.bulletHitParameter.SetFreezeColliderRotY(actionModifyCollider.freezeColliderRotY);
				bulletConditionInfo.bulletHitParameter.SetFreezeColliderRotZ(actionModifyCollider.freezeColliderRotZ);
				bulletConditionInfo.bulletHitParameter.InitFreezeRotation();
				bulletConditionInfo.bulletHitParameter.SetHeight(actionModifyCollider.height);
				bulletConditionInfo.bulletHitParameter.SetAngle(actionModifyCollider.angle);
				bulletConditionInfo.bulletHitParameter.SetInnerRadius(actionModifyCollider.innerRadius);
			}
		}
	}
}

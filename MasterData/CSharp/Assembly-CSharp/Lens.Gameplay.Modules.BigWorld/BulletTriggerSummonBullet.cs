using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletTriggerSummonBullet : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		if (m_bulletActionConfig.actionSummonBulletParameter != null)
		{
			SummonBulletShoot(m_bulletActionConfig.actionSummonBulletParameter.bulletShootDataConfigs, bulletActionActuator);
		}
	}

	private void SummonBulletShoot(ConfigArray<ConfigBulletShootDataConfig> bulletShootDataConfigs, BulletActionActuator bulletActionActuator)
	{
		if (!bulletData.owner.IsValid() || !(bulletShootDataConfigs != null) || bulletShootDataConfigs.Count <= 0)
		{
			return;
		}
		int count = bulletShootDataConfigs.Count;
		for (int i = 0; i < count; i++)
		{
			BulletShootOwner bulletShootOwner = ClassManager.Get<BulletShootOwner>();
			bulletShootOwner.skillId = bulletData.ownSkillId;
			bulletShootOwner.skillTargetPosition = bulletData.skillTargetPosition;
			bulletShootOwner.skillTargetRotation = bulletData.skillTargetRotation;
			bulletShootOwner.damageEffectId = m_bulletActionConfig.actionSummonBulletParameter.damageEffectId;
			bulletShootOwner.Init(bulletShootDataConfigs[i], bulletData.owner, bullet);
			BulletHitResult bulletHitResult = bulletActionActuator.bulletHitResult;
			if (bulletHitResult.customCheckTargetHandle.Count > 0)
			{
				for (int j = 0; j < bulletHitResult.customCheckTargetHandle.Count; j++)
				{
					BulletShootManager.CreateBulletShot(bulletShootOwner, bulletShootDataConfigs[i], new BulletShootManager.BulletSourceInfo
					{
						relatedIndex = bulletData.verifyInfo.battleIndex,
						sourceId = triggerActionIndex
					}, bulletHitResult.customCheckTargetHandle.get_Item(j).entity.data.entityId, bulletData.detectTarget);
				}
			}
			else
			{
				BulletShootManager.CreateBulletShot(bulletShootOwner, bulletShootDataConfigs[i], new BulletShootManager.BulletSourceInfo
				{
					relatedIndex = bulletData.verifyInfo.battleIndex,
					sourceId = triggerActionIndex
				}, 0, bulletData.detectTarget);
			}
		}
	}
}

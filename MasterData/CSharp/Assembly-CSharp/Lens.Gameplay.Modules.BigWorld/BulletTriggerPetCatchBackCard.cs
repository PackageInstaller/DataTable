using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletTriggerPetCatchBackCard : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletData bulletData = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>()?.data;
		if (bulletData.isSendCatch)
		{
			return;
		}
		AzurWorld.PetCatchManagerMgr.SendBackCatchCard(bulletData.catchItemType, bulletData.catchKey);
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(bulletData.catchItemType);
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(petCatchitem.catchBulletEffectBackMediaPackName);
		int effectId = EffectManager.GetEffectId();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = effectId;
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Bullet);
		effectTransmitArgs.offset = Vector3.zero;
		effectTransmitArgs.euler = Vector3.zero;
		effectTransmitArgs.bindType = EEffectBindType.Local;
		effectTransmitArgs.duration = mediaPack.vfxTime;
		effectTransmitArgs.mediaPackName = petCatchitem.catchBulletEffectBackMediaPackName;
		effectTransmitArgs.audioPackName = petCatchitem.catchBulletEffectBackMediaPackName;
		effectTransmitArgs.freezeRotX = false;
		effectTransmitArgs.freezeRotY = false;
		effectTransmitArgs.freezeRotZ = false;
		effectTransmitArgs.scale = Vector3.one;
		effectTransmitArgs.noRemoveWithEntity = false;
		TDMediaPack mediaPack2 = TDMediaPackTable.GetMediaPack(effectTransmitArgs.mediaPackName);
		if (!string.IsNullOrEmpty(mediaPack2.GetVfxPrefab(0)))
		{
			effectTransmitArgs.path = mediaPack2.GetVfxPrefab(0);
			effectTransmitArgs.resourceId = effectTransmitArgs.path.GetHashCode();
		}
		if (bulletData.owner != null)
		{
			EntityManager.ControllingHeroEntity.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		}
	}
}

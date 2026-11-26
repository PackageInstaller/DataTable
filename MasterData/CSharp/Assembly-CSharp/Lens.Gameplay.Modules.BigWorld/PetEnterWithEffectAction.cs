using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetEnterWithEffectAction : EntityAction
{
	public bool isNotShowEnterEffect;

	private float m_time;

	public bool isSvrSync;

	public Vector3 enterPosition { get; set; }

	public Vector3 enterPosOffest { get; set; }

	public Quaternion rotation { get; set; }

	public float enterEffectPlayTime { get; set; }

	public override void OnEnter()
	{
		PetEntity petEntity = m_entity.entity as PetEntity;
		if (petEntity == null)
		{
			return;
		}
		m_time = TimeManager.globalTime;
		base.OnEnter();
		if (!isSvrSync)
		{
			if (petEntity.data.IsFloatGun())
			{
				petEntity.SafeSetPosition(petEntity.data.heroEntity.entity.data.transform.position);
				petEntity.SetRotation(rotation);
				PetEntity.CalculateEnterPosAndMoveType(petEntity, enterPosition, enterPosOffest);
				ShowPetIfHidden(petEntity, dontSync: false);
			}
			else if (petEntity.data.controlProperty.CanAir)
			{
				PetEntity.CalculateEnterPosAndMoveType(petEntity, enterPosition, enterPosOffest, (Vector3 resultPos) =>
				{
					petEntity.SafeSetPosition(resultPos);
					petEntity.SetRotation(rotation);
					ShowPetIfHidden(petEntity, dontSync: false);
				}, () =>
				{
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("pet_space_check_failed", petEntity.data.config.name.value));
				});
			}
			else
			{
				PetEntity.CalculateEnterPosAndMoveType(petEntity, enterPosition, enterPosOffest);
				petEntity.SetRotation(rotation);
				ShowPetIfHidden(petEntity, dontSync: false);
			}
		}
		else
		{
			ShowPetIfHidden(petEntity, dontSync: true);
			petEntity.data.remoteSwitchInterrupted = false;
		}
		if (!isNotShowEnterEffect)
		{
			string mediaPackName = BattleConfigManager.Data.petSwitchEnterEffectName;
			if (BattleManager.IsInBattle(m_entity))
			{
				mediaPackName = BattleConfigManager.Data.petSwitchEnterEffectNameInBattle;
			}
			MediaPackUtility.MediaPackPlay(mediaPackName, m_entity, enterEffectPlayTime, EEffectBindType.Local, "HitPoint", Vector3.zero, EEffectBindTarget.Self, isUseWorldEffectScale: true);
		}
	}

	private static void ShowPetIfHidden(PetEntity petEntity, bool dontSync)
	{
		if (!petEntity.data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl))
		{
			petEntity.SetShow(dontSync);
		}
	}

	public override bool IsFinished()
	{
		if (TimeManager.globalTime - m_time > enterEffectPlayTime)
		{
			return true;
		}
		return false;
	}
}

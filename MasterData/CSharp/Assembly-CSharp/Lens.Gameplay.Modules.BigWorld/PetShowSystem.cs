using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetShowSystem : BaseManualUpdateSystem, ITransmit, IInactiveUpdate
{
	public EntityHandle petEntity;

	private bool isDisappear;

	private ControlProperty.EMoveType disappearType;

	private Action<Vector3> showSucc;

	private Action showFail;

	private float timeCounter;

	public override string className { get; set; } = "PetShowSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition { get; }

	public override bool staticLateUpdateCondition { get; }

	public override void OnReset()
	{
		petEntity = null;
		isDisappear = false;
		disappearType = ControlProperty.EMoveType.None;
		showSucc = null;
		showFail = null;
		timeCounter = 0f;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		petEntity = entity;
		showSucc = SetShowSucc;
		showFail = SetShowFail;
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		CheckCanShow(deltaTime);
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (petEntity != null)
		{
			return isDisappear;
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.PetDisappearByMoveType)
		{
			return;
		}
		if (petEntity.GetEntity<PetEntity>().GetPetHideShowIcon())
		{
			isDisappear = true;
			if (args is PetDisappearArgs petDisappearArgs)
			{
				disappearType = petDisappearArgs.disappearType;
			}
		}
		else
		{
			isDisappear = false;
		}
	}

	public void CheckCanShow(float detalTime)
	{
		if (!isDisappear)
		{
			return;
		}
		if (timeCounter > 0.1f)
		{
			timeCounter = 0f;
			if (disappearType == ControlProperty.EMoveType.WaterSurface)
			{
				PetEntity entity = petEntity.GetEntity<PetEntity>();
				if (entity.data.heroEntity != null)
				{
					HeroEntity entity2 = entity.data.heroEntity.GetEntity<HeroEntity>();
					if (entity2 != null && (!entity2.state.IsSwimming() || (entity2.data.mountPetEntity != null && !entity2.data.mountPetEntity.entity.state.IsMountSwimming())))
					{
						PetEntity.CalculateEnterPosAndMoveType(entity, entity2.transform.position, BattleConfigManager.Data.petEnterOffset, showSucc, showFail);
					}
				}
			}
			else
			{
				_ = disappearType;
				_ = 1;
			}
		}
		else
		{
			timeCounter += detalTime;
		}
	}

	public void SetShowSucc(Vector3 pos)
	{
		PetEntity entity = petEntity.GetEntity<PetEntity>();
		disappearType = ControlProperty.EMoveType.None;
		isDisappear = false;
		entity.SetPosition(pos, forceMovement: true);
		entity.SetRotation(entity.data.heroEntity.entity.transform.rotation);
		entity.SetShow();
		entity.data.SetIsStay(isStay: true);
		string mediaPackName = BattleConfigManager.Data.petSwitchEnterEffectName;
		if (BattleManager.IsInBattle(petEntity))
		{
			mediaPackName = BattleConfigManager.Data.petSwitchEnterEffectNameInBattle;
		}
		MediaPackUtility.MediaPackPlay(mediaPackName, petEntity, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.Local, "Spine", Vector3.zero, EEffectBindTarget.Self, isUseWorldEffectScale: true);
	}

	public void SetShowFail()
	{
	}
}

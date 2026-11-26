using Azur.Gameplay.Core.Pool;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetStaySystem : BaseManualUpdateSystem, ITransmit
{
	public EntityHandle petEntity;

	private bool starStayCoolDown;

	private float leftStayTime;

	private bool isWiatSkillFinishExit;

	public override string className { get; set; } = "PetStaySystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		petEntity = null;
		starStayCoolDown = false;
		leftStayTime = 0f;
		isWiatSkillFinishExit = false;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		petEntity = entity;
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		PetEntity entity = petEntity.GetEntity<PetEntity>();
		PetData data = petEntity.GetEntity<PetEntity>().data;
		if (leftStayTime > 0f)
		{
			if (data != null && data.fluentBehaviorType == EFluentBehaviorType.SwitchExit)
			{
				leftStayTime = 0f;
				starStayCoolDown = false;
			}
			else
			{
				leftStayTime -= Time.unscaledDeltaTime;
			}
		}
		else
		{
			leftStayTime = 0f;
			if (starStayCoolDown)
			{
				data.SetIsStay(isStay: false);
				if (entity.data.skillSyncInfo.curSkillId < 0)
				{
					starStayCoolDown = false;
					using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
					heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.UnStayExit;
					heroSwitchBehaviorArgs.direction = -entity.data.transform.forward;
					heroSwitchBehaviorArgs.isSvrSync = false;
					entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
				}
			}
		}
		if (isWiatSkillFinishExit && entity.data.skillSyncInfo.curSkillId < 0 && data != null && data.fluentBehaviorType == EFluentBehaviorType.None)
		{
			using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs2 = ClassManager.Get<HeroSwitchBehaviorArgs>();
			heroSwitchBehaviorArgs2.behaviorType = EFluentBehaviorType.UnStayExit;
			heroSwitchBehaviorArgs2.direction = -data.heroEntity.GetEntity<HeroEntity>().data.transform.forward;
			heroSwitchBehaviorArgs2.isSvrSync = false;
			heroSwitchBehaviorArgs2.isNotMove = true;
			entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs2);
			isWiatSkillFinishExit = false;
			data.hideShowIsDisable = false;
			data.hideShowCdTime = BattleConfigManager.Data.petHideShowCdTime;
			entity.SetPetHideShowIcon(show: false);
		}
		CalcHideShowCdTime();
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (petEntity != null)
		{
			return petEntity.GetEntity<PetEntity>() != null;
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (ETransmitType.PetUltimateFinish == type || ETransmitType.PetPuzzleFinish == type)
		{
			PetEntity entity = petEntity.GetEntity<PetEntity>();
			PetData data = petEntity.GetEntity<PetEntity>().data;
			if (data?.heroEntity?.GetEntity<HeroEntity>() == EntityManager.ControllingHeroEntity?.entity)
			{
				if (data.config.petStayType == 2)
				{
					starStayCoolDown = true;
					leftStayTime = data.config.stayTime;
				}
				else if (data.config.petStayType == 3)
				{
					starStayCoolDown = true;
					leftStayTime = 0f;
				}
				else
				{
					if (data.config.petStayType != 1 || (args as PetStayBehaviorArg).lastIsPresent)
					{
						return;
					}
					using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
					heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.UnStayExit;
					heroSwitchBehaviorArgs.direction = -entity.data.transform.forward;
					heroSwitchBehaviorArgs.isSvrSync = false;
					entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
					if (data.hideShowCdTime > 0f)
					{
						data.hideShowIsDisable = false;
					}
					else
					{
						data.hideShowIsDisable = true;
					}
				}
			}
			else if (!(args as PetStayBehaviorArg).lastIsPresent)
			{
				using (HeroSwitchBehaviorArgs heroSwitchBehaviorArgs2 = ClassManager.Get<HeroSwitchBehaviorArgs>())
				{
					heroSwitchBehaviorArgs2.behaviorType = EFluentBehaviorType.UnStayExit;
					heroSwitchBehaviorArgs2.direction = -entity.data.transform.forward;
					heroSwitchBehaviorArgs2.isSvrSync = false;
					entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs2);
				}
			}
		}
		else if (ETransmitType.PetHideShowClick == type)
		{
			PetEntity entity2 = petEntity.GetEntity<PetEntity>();
			PetData data2 = petEntity.GetEntity<PetEntity>().data;
			if (data2.hideShowIsDisable)
			{
				return;
			}
			if (entity2.GetPetHideShowIcon())
			{
				if (entity2.data.skillSyncInfo.curSkillId > 0)
				{
					isWiatSkillFinishExit = true;
					data2.hideShowIsDisable = true;
					return;
				}
				AliveData aliveData = data2;
				if (data2.heroEntity != null)
				{
					aliveData = data2.heroEntity.GetEntity<AliveEntity>().data;
					(aliveData as HeroData).hidePet = true;
				}
				using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs3 = ClassManager.Get<HeroSwitchBehaviorArgs>();
				heroSwitchBehaviorArgs3.behaviorType = EFluentBehaviorType.UnStayExit;
				heroSwitchBehaviorArgs3.direction = -aliveData.transform.forward;
				heroSwitchBehaviorArgs3.isSvrSync = false;
				heroSwitchBehaviorArgs3.isNotMove = true;
				entity2.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs3);
				data2.hideShowCdTime = BattleConfigManager.Data.petHideShowCdTime;
				entity2.SetPetHideShowIcon(show: false);
				PetDisappearArgs petDisappearArgs = PoolManager.Instance.FastGet<PetDisappearArgs>();
				petDisappearArgs.disappearType = ControlProperty.EMoveType.None;
				entity2.Transmit(ETransmitType.PetDisappearByMoveType, petDisappearArgs);
				petDisappearArgs.Free();
				return;
			}
			HeroData heroData = data2.heroEntity.GetEntity<HeroEntity>()?.data;
			Vector3 vector = heroData?.transform.position ?? data2.transform.position;
			Vector3 direction = (heroData?.transform.rotation ?? data2.transform.rotation) * BattleConfigManager.Data.heroSwitchDirection;
			Vector3 vector2 = BattleConfigManager.Data.petEnterOffset;
			if (data2.IsFloatGun())
			{
				Vector3 position = vector + data2.heroEntity.entity.data.transform.rotation * vector2;
				if (CameraManager.mainCamera.WorldToViewportPoint(position).x > 0.5f)
				{
					vector2.x = 0f - vector2.x;
				}
			}
			if (EntityManager.CheckCreatePetSpace(petEntity, data2.configId, vector, vector2))
			{
				if (heroData != null)
				{
					heroData.hidePet = false;
				}
				entity2.SetPetHideShowIcon(show: true);
				using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs4 = ClassManager.Get<HeroSwitchBehaviorArgs>();
				heroSwitchBehaviorArgs4.lastHero = data2.heroEntity;
				heroSwitchBehaviorArgs4.behaviorType = EFluentBehaviorType.SwitchEnter;
				heroSwitchBehaviorArgs4.position = vector;
				heroSwitchBehaviorArgs4.direction = direction;
				heroSwitchBehaviorArgs4.isSwitcHerohEnter = false;
				heroSwitchBehaviorArgs4.isSvrSync = false;
				entity2.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs4);
				data2.hideShowCdTime = BattleConfigManager.Data.petHideShowCdTime;
			}
		}
		else
		{
			if (ETransmitType.PetJointStrikeFinish != type)
			{
				return;
			}
			PetEntity entity3 = petEntity.GetEntity<PetEntity>();
			PetData data3 = petEntity.GetEntity<PetEntity>().data;
			if (data3.config.petStayType != 1 || (args as PetStayBehaviorArg).lastIsPresent)
			{
				return;
			}
			using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs5 = ClassManager.Get<HeroSwitchBehaviorArgs>();
			heroSwitchBehaviorArgs5.behaviorType = EFluentBehaviorType.UnStayExit;
			heroSwitchBehaviorArgs5.direction = -entity3.data.transform.forward;
			heroSwitchBehaviorArgs5.isSvrSync = false;
			entity3.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs5);
			if (data3.hideShowCdTime > 0f)
			{
				data3.hideShowIsDisable = false;
			}
			else
			{
				data3.hideShowIsDisable = true;
			}
		}
	}

	private void CalcHideShowCdTime()
	{
		PetData data = petEntity.GetEntity<PetEntity>().data;
		if (data.config.petStayType == 1)
		{
			if (data.fluentBehaviorType == EFluentBehaviorType.SwitchEnter || data.fluentBehaviorType == EFluentBehaviorType.Reborn)
			{
				data.hideShowCdTime = 0f;
				data.hideShowIsDisable = true;
			}
			else if (data.fluentBehaviorType == EFluentBehaviorType.PetUltimate || data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill || data.fluentBehaviorType == EFluentBehaviorType.SwitchExit || data.petState == 1 || data.petState == 3)
			{
				data.hideShowIsDisable = true;
			}
			else if (data.fluentBehaviorType == EFluentBehaviorType.None && !isWiatSkillFinishExit)
			{
				data.hideShowIsDisable = false;
			}
			if (data.hideShowCdTime > 0f)
			{
				data.hideShowCdTime -= Time.deltaTime;
			}
			data.hideShowCdTime = Mathf.Max(0f, data.hideShowCdTime);
		}
	}
}

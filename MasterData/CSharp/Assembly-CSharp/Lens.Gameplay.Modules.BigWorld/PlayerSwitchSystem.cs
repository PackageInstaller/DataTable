using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerSwitchSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_playerEntity;

	private Vector3 _enterPos;

	private Quaternion _enterAngle;

	private bool _isLastOnRide;

	private EntityHandle _lastSwitchHero;

	private EntityHandle _curSwitchHero;

	private Vector3 targetPoint;

	private ESwitchSource _currentSwitchSource;

	public override string className { get; set; } = "PlayerSwitchSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		m_playerEntity = null;
		_lastSwitchHero = null;
		_curSwitchHero = null;
		_currentSwitchSource = ESwitchSource.Normal;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		PlayerEntity entity2 = m_playerEntity.GetEntity<PlayerEntity>();
		entity2.data.SetMaxSwitchEnergyPoint(BattleConfigManager.Data.maximumSwitchEnergy);
		entity2.data.SetLastEnergyPointRecoverTime(0);
		entity2.data.SetSwitchEnergyRecoverTime(BattleConfigManager.Data.switchEnergyRecoverTime);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
		if (entity == null)
		{
			return;
		}
		switch (type)
		{
		case ETransmitType.SwitchHero:
		case ETransmitType.ForceSwitchHero:
		{
			SwitchHeroTransmitArgs switchHeroTransmitArgs = args as SwitchHeroTransmitArgs;
			entity.data.SetRemovePlayerSkillInputAxis(entity.data.playerMoveAxis);
			HeroEntity heroEntity2 = entity.GetAliveEntityByID(switchHeroTransmitArgs.lastId)?.GetEntity<HeroEntity>();
			HeroEntity heroEntity3 = entity.GetAliveEntityByID(switchHeroTransmitArgs.switchHeroId)?.GetEntity<HeroEntity>();
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			tactics?.ResetAllBehavior();
			if (!CameraManager.IsCurrentCamera(ECameraType.LookAt))
			{
				if (tactics != null)
				{
					CameraManager.GetTactics(ECameraType.NewWorld).cineMachineCamera.ForceCameraPosition(tactics.cineMachineCamera.transform.position, tactics.cineMachineCamera.transform.rotation);
				}
				CameraManager.GetTactics(ECameraType.BattleCommon)?.SetEnabled(isEnable: false);
			}
			CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
			e.int1Arg = heroEntity2?.data.entityId ?? 0;
			e.int2Arg = heroEntity3?.data.entityId ?? 0;
			EventManager.Dispatch(EEventType.SwitchHeroEntityStart, e);
			ClassManager.Free(e);
			heroEntity2?.data.SetIsInSwitch(value: true);
			heroEntity3?.data.SetIsInSwitch(value: true);
			_lastSwitchHero = heroEntity2?.BindHandle;
			_curSwitchHero = heroEntity3?.BindHandle;
			heroEntity2?.handler.BoardHeroExitHandler(heroEntity2.BindHandle);
			_currentSwitchSource = switchHeroTransmitArgs.switchSource;
			switch (type)
			{
			case ETransmitType.SwitchHero:
				m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
				SwitchHero(heroEntity2?.BindHandle, heroEntity3?.BindHandle, switchHeroTransmitArgs.freezeEnterSkill, switchHeroTransmitArgs.freezeLeaveSkill);
				break;
			case ETransmitType.ForceSwitchHero:
				ForceSwitchHero(heroEntity2?.BindHandle, heroEntity3?.BindHandle);
				break;
			}
			break;
		}
		case ETransmitType.SvrSyncSwitchHero:
			OnSvrSyncCallback(args as HeroSwitchTransmitArgs);
			break;
		case ETransmitType.FightStart:
			entity.data.SetSwitchEnergyPoint(BattleConfigManager.Data.defaultSwitchEnergy);
			entity.data.SetLastEnergyPointRecoverTime(0);
			entity.data.SetIsInSwitchStateCD(isInCD: false);
			break;
		case ETransmitType.FightExit:
			entity.data.SetLastEnergyPointRecoverTime(0);
			entity.data.SetIsInSwitchStateCD(isInCD: false);
			break;
		case ETransmitType.UltimateCamera:
		{
			HeroEntity entity3 = EntityManager.ControllingEntity.GetEntity<HeroEntity>();
			if (entity3 != null)
			{
				MediaPackUtility.MediaPackRemoveImmediately(EntityManager.ControllingEntity, entity3.data.SwitchEffectId);
				entity3.data.SetSwitchEffectId(0);
			}
			break;
		}
		case ETransmitType.CreateSwitchPlayerEffect:
			if (args is CreateSwitchPlayerEffectArgs createSwitchPlayerEffectArgs)
			{
				HeroEntity heroEntity = EntityManager.GetHero(createSwitchPlayerEffectArgs.entityId)?.GetEntity<HeroEntity>();
				if (heroEntity != null)
				{
					MediaPackUtility.MediaPackRemoveImmediately(heroEntity.BindHandle, heroEntity.data.SwitchEffectId);
					int switchEffectId = MediaPackUtility.MediaPackPlay(createSwitchPlayerEffectArgs.effectName, heroEntity.BindHandle, createSwitchPlayerEffectArgs.effectTime * 0.001f, EEffectBindType.Local, "Hips", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.Self, freezeRot: true);
					heroEntity.data.SetSwitchEffectId(switchEffectId);
					GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
					graduallyFadeArgs.duration = 0.4f;
					graduallyFadeArgs.resetProgress = true;
					graduallyFadeArgs.visible = true;
					heroEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
					ClassManager.Free(graduallyFadeArgs);
				}
			}
			break;
		case ETransmitType.ForceSwitchExit:
			if (args is CommonValueTransmitArgs commonValueTransmitArgs)
			{
				EntityHandle entity2 = EntityManager.GetEntity(commonValueTransmitArgs.GetInt());
				ForceSwitchExit(entity2);
			}
			break;
		}
	}

	private bool IsMounting(EntityHandle eHandle)
	{
		return eHandle.entity.state.GetCurrentStateType() == EFsmStateType.Ride;
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
		AliveEntity aliveEntity = entity?.data.controllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			if (!aliveEntity.data.controlProperty.canMove)
			{
				entity.data.SetIsInBattleState(_isInBattleState: true);
				entity.data.SetLastEnterBattleTime(TimeManager.globalTime);
			}
			if (entity.IsInBattleSwitchState() && TimeManager.globalTime - entity.data.lastEnterBattleTime >= BattleConfigManager.Data.battleStateDuration)
			{
				entity.data.SetIsInBattleState(_isInBattleState: false);
			}
			OnUpdateSwitchEnergy();
			OnUpdateSwitchCD();
			OnUpdateSwitchState();
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		return m_playerEntity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	private void OnUpdateSwitchEnergy()
	{
		PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
		if (entity == null)
		{
			return;
		}
		if (entity.data.switchEnergyPoint >= entity.data.maxSwitchEnergyPoint)
		{
			entity.data.SetLastEnergyPointRecoverTime(0);
			return;
		}
		BattleFieldEntity battleFieldEntity = BattleManager.battleFieldEntity?.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity == null || !battleFieldEntity.data.enterTimelinePlaying)
		{
			float num = entity.data.lastEnergyPointRecoverTime + TimeManager.globalDeltaTime;
			if (num >= entity.data.switchEnergyRecoverTime)
			{
				num -= entity.data.switchEnergyRecoverTime;
				entity.data.ModifySwitchEnergyPoint(1);
			}
			entity.data.SetLastEnergyPointRecoverTime(num);
		}
	}

	private void OnUpdateSwitchCD()
	{
		PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
		if (entity != null && entity.data.isInSwitchCD)
		{
			float switchCDRemainTime = entity.data.switchCDRemainTime;
			switchCDRemainTime -= TimeManager.globalDeltaTime;
			if (switchCDRemainTime <= 0f)
			{
				entity.data.SetIsInSwitchStateCD(isInCD: false);
			}
			entity.data.SetSwitchCDRemainTime(switchCDRemainTime);
		}
	}

	private void OnUpdateSwitchState()
	{
		HeroEntity heroEntity = _lastSwitchHero?.GetEntity<HeroEntity>();
		HeroEntity heroEntity2 = _curSwitchHero?.GetEntity<HeroEntity>();
		if (heroEntity != null || heroEntity2 != null)
		{
			if (heroEntity != null && heroEntity.IsValid() && !heroEntity.data.IsInSwitch)
			{
				_lastSwitchHero = null;
			}
			if (heroEntity2 != null && heroEntity2.IsValid() && !heroEntity2.data.IsInSwitch)
			{
				_curSwitchHero = null;
			}
		}
	}

	private void OnMountSwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		MountEntity mountEntity = EntityManager.ControllingEntity?.GetEntity<MountEntity>();
		if (mountEntity == null)
		{
			ClearSwitchHero();
			return;
		}
		AliveEntity entity = lastHandle.GetEntity<AliveEntity>();
		AliveEntity entity2 = nextHandle.GetEntity<AliveEntity>();
		HeroEntity entity3 = nextHandle.GetEntity<HeroEntity>();
		if (entity3 != null)
		{
			MediaPackUtility.MediaPackRemoveImmediately(nextHandle, entity3.data.SwitchEffectId);
			int switchEffectId = MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.switchEffectName, nextHandle, BattleConfigManager.Data.switchEffectRemainTime * 0.001f, EEffectBindType.Local, "Hips", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.Self, freezeRot: true);
			entity3.data.SetSwitchEffectId(switchEffectId);
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.duration = 0.4f;
			graduallyFadeArgs.resetProgress = true;
			graduallyFadeArgs.visible = true;
			entity3.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			ClassManager.Free(graduallyFadeArgs);
		}
		Vector3 position = mountEntity.data.GetPosition();
		Quaternion rotation = mountEntity.data.GetRotation();
		entity2.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity2.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
		SafeSetSwitchPosition(entity2, position);
		entity2.SetRotation(rotation);
		entity2.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		entity2.state.ChangeState(entity.state.GetCurrentStateType());
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = entity.data.animator.GetCurrentAnimatorStateInfo(0);
		entity2.data.animator.Play(currentAnimatorStateInfo.name, -1, (float)currentAnimatorStateInfo.normalizedTime);
		mountEntity.RideOffSetRider();
		mountEntity.SetHeroEntity(nextHandle);
		mountEntity.EnterRideSetRider();
		mountEntity.AttachSaddle();
		if (mountEntity.data.mountType == EMountType.Vehicle)
		{
			mountEntity.PlaySwitchMountEffect(show: true);
		}
		(mountEntity.model as ICollider)?.GetAllCollider((Collider p, int colliderIndex) =>
		{
			CollisionManager.SetEntityForCollider(p, nextHandle);
		});
		entity.state.lockState = false;
		entity.state.ChangeState(EFsmStateType.Leave);
		entity.state.lockState = true;
		entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		if (DeviceGradeHelper.IsLowMemoryDevice())
		{
			entity.ClearAllAnimClip();
			UnpreloadComponent.UnloadEffect(entity.data.entityId);
			UnpreloadComponent.UnloadTimeline(entity.data.entityId);
		}
		SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
		switchHeroFinishArgs.isInBattle = false;
		switchHeroFinishArgs.isEnter = false;
		entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		switchHeroFinishArgs.isEnter = true;
		entity2.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		switchHeroFinishArgs.Free();
		mountEntity.Transmit(ETransmitType.SwitchHeroFinish, null);
		ClearSwitchHero();
		m_playerEntity.GetEntity<PlayerEntity>().handler?.onControllingEntitySwitch.Invoke(lastHandle, nextHandle);
		if (FormationUtil.ShouldPlaySwitchVoice(_currentSwitchSource))
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceHeroSwitch);
		}
		(entity as HeroEntity)?.ClearInheritElement();
		m_playerEntity.GetEntity<PlayerEntity>().data.SetIsInSwitchStateCD(isInCD: true);
	}

	private void OnMountSwitch(EntityHandle heroHandle, bool isEnter)
	{
		PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
		AliveEntity entity2 = heroHandle.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return;
		}
		if (isEnter)
		{
			EntityHandle mountHandle = entity?.data.mountEntity;
			MountEntity mountEntity = mountHandle?.GetEntity<MountEntity>();
			if (mountEntity != null)
			{
				if (!entity2.data.controlProperty.show)
				{
					entity2.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
				}
				if (!entity2.data.controlProperty.colliderActive)
				{
					entity2.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
				}
				SafeSetSwitchPosition(entity2, _enterPos);
				entity2.SetRotation(_enterAngle);
				entity2.data.SetFluentBehaviorType(EFluentBehaviorType.None);
				entity2.state.ChangeState(EFsmStateType.Ride);
				entity2.data.animator.Play("RideIdle", -1, 0f);
				mountEntity.RideOffSetRider();
				mountEntity.SetHeroEntity(heroHandle);
				mountEntity.EnterRideSetRider();
				mountEntity.AttachSaddle();
				(mountEntity.model as ICollider)?.GetAllCollider((Collider p, int colliderIndex) =>
				{
					CollisionManager.SetEntityForCollider(p, mountHandle);
				});
				SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
				switchHeroFinishArgs.isInBattle = false;
				switchHeroFinishArgs.isEnter = true;
				entity2.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
				switchHeroFinishArgs.Free();
				_curSwitchHero?.GetEntity<HeroEntity>().data.SetIsInSwitch(value: false);
				_curSwitchHero = null;
				if (FormationUtil.ShouldPlaySwitchVoice(_currentSwitchSource))
				{
					EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceHeroSwitch);
				}
			}
		}
		else
		{
			HeroData heroData = entity2.data as HeroData;
			_isLastOnRide = true;
			entity?.data.SetMountEntity(heroData?.mountPetEntity);
			entity2.state.lockState = false;
			entity2.state.ChangeState(EFsmStateType.Leave);
			entity2.state.lockState = true;
			if (entity2.data.controlProperty.show)
			{
				entity2.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			if (entity2.data.controlProperty.colliderActive)
			{
				entity2.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			SwitchHeroFinishArgs switchHeroFinishArgs2 = ClassManager.Get<SwitchHeroFinishArgs>();
			switchHeroFinishArgs2.isInBattle = false;
			switchHeroFinishArgs2.isEnter = false;
			entity2.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs2);
			switchHeroFinishArgs2.Free();
			(entity2 as HeroEntity)?.ClearInheritElement();
			AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.EPlayerSwitchHeroFinish, VarList.Get() < entity2.data.entityId);
			entity?.data.SetIsInSwitchStateCD(isInCD: true);
			_lastSwitchHero?.GetEntity<HeroEntity>().data.SetIsInSwitch(value: false);
			_lastSwitchHero = null;
		}
	}

	private void OnSvrSyncCallback(HeroSwitchTransmitArgs args)
	{
		_currentSwitchSource = args.switchSource;
		if (args.isEnter)
		{
			_enterPos = args.position;
			_enterAngle = Quaternion.Euler(0f, args.angle, 0f);
		}
		EntityHandle heroByUUID = EntityManager.GetHeroByUUID(args.uuid);
		HeroEntity heroEntity = heroByUUID?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			ClearSvrSyncInfo();
			return;
		}
		heroEntity.data.SetIsInSwitch(value: true);
		if (args.isEnter)
		{
			_curSwitchHero = heroByUUID;
		}
		else
		{
			_lastSwitchHero = heroByUUID;
		}
		switch (args.type)
		{
		case 57:
			SwitchHero(heroByUUID, args.isEnter);
			break;
		case 58:
			ForceSwitchHero(heroByUUID, args.isEnter);
			break;
		}
	}

	private void SwitchHero(EntityHandle lastHandle, EntityHandle nextHandle, bool freezeEnterSkill = false, bool freezeLeaveSkill = false)
	{
		HeroEntity entity = lastHandle.GetEntity<HeroEntity>();
		HeroEntity entity2 = nextHandle.GetEntity<HeroEntity>();
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		if (!entity2.IsDataNull() && entity2.data.characterControlProperty.groundIk != null)
		{
			entity2.data.characterControlProperty.groundIk.ResetPosition();
		}
		if (entity2.data.fluentBehaviorType == EFluentBehaviorType.SwitchExit && SkillUtility.IsLeaveSkillInterruptable(nextHandle))
		{
			entity2.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity2.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity2.Transmit(ETransmitType.SkillStop, null);
			entity2.Transmit(ETransmitType.ClearFluentBehavior, null);
		}
		if (entity.data.IsInWitchTimeArea)
		{
			SkillUtility.SwitchEnterWitchTime(nextHandle, lastHandle);
		}
		bool flag = m_playerEntity.GetEntity<PlayerEntity>().IsInBattleSwitchState();
		SwitchHeroStartArgs switchHeroStartArgs = ClassManager.Get<SwitchHeroStartArgs>();
		switchHeroStartArgs.isEnter = false;
		entity.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
		switchHeroStartArgs.isEnter = true;
		entity2.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
		switchHeroStartArgs.Free();
		entity2.FreshInheritElement(lastHandle);
		entity2.Resume();
		MediaPackUtility.MediaPackRemoveImmediately(nextHandle, entity2.data.SwitchEffectId);
		int switchEffectId = MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.switchEffectName, nextHandle, BattleConfigManager.Data.switchEffectRemainTime * 0.001f, EEffectBindType.Local, "Hips", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.Self, freezeRot: true);
		entity2.data.SetSwitchEffectId(switchEffectId);
		GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.duration = 0.4f;
		graduallyFadeArgs.resetProgress = true;
		graduallyFadeArgs.visible = true;
		entity2.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
		ClassManager.Free(graduallyFadeArgs);
		if (IsMounting(lastHandle))
		{
			OnMountSwitch(lastHandle, nextHandle);
		}
		else if (entity.state.currentFsmStateType == EFsmStateType.Dead)
		{
			NormalSwitch(lastHandle, nextHandle, force: true);
		}
		else if (flag)
		{
			ForceSwitch(lastHandle, nextHandle, freezeEnterSkill, freezeLeaveSkill);
		}
		else
		{
			NormalSwitch(lastHandle, nextHandle, force: false);
		}
		SwitchPet(lastHandle, nextHandle);
		entity.Transmit(ETransmitType.SwitchHeroComplete, null);
		entity2.Transmit(ETransmitType.SwitchHeroComplete, null);
		entity2.data.SetHasAppeared(value: true);
		TriggerSwitchEnter(nextHandle);
		TriggerSwitchExit(lastHandle);
		CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
		e.int1Arg = entity.data.entityId;
		e.int2Arg = entity2.data.entityId;
		EventManager.Dispatch(EEventType.SwitchHeroEntityEnd, e);
		ClassManager.Free(e);
		entity.data.characterControlProperty.swim = false;
	}

	private void SwitchHero(EntityHandle heroHandle, bool isEnter)
	{
		HeroEntity entity = heroHandle.GetEntity<HeroEntity>();
		PlayerEntity entity2 = m_playerEntity.GetEntity<PlayerEntity>();
		if (isEnter && !entity.IsDataNull() && entity.data.characterControlProperty.groundIk != null)
		{
			entity.data.characterControlProperty.groundIk.ResetPosition();
		}
		bool flag = entity2.IsInBattleSwitchState();
		if (isEnter && SkillUtility.IsLeaveSkillInterruptable(heroHandle) && entity.data.fluentBehaviorType == EFluentBehaviorType.SwitchExit)
		{
			entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.Transmit(ETransmitType.SkillStop, null);
			entity.Transmit(ETransmitType.ClearFluentBehavior, null);
		}
		SwitchHeroStartArgs switchHeroStartArgs = ClassManager.Get<SwitchHeroStartArgs>();
		switchHeroStartArgs.isEnter = isEnter;
		entity.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
		switchHeroStartArgs.Free();
		EntityHandle entityHandle = (isEnter ? entity2.data.controllingEntity : heroHandle);
		if (isEnter)
		{
			entity.Resume();
			entity.FreshInheritElement(entityHandle);
			entity.moveNetwork.ClearRemoteMoveCache();
		}
		if (IsMounting(entityHandle) || _isLastOnRide)
		{
			OnMountSwitch(heroHandle, isEnter);
		}
		else if (entityHandle.entity.state.currentFsmStateType == EFsmStateType.Dead)
		{
			NormalSwitch(heroHandle, isEnter, force: true);
		}
		else if (flag && !entityHandle.entity.state.IsSwimming())
		{
			ForceSwitch(heroHandle, isEnter);
		}
		else
		{
			NormalSwitch(heroHandle, isEnter, force: false);
		}
		if (isEnter)
		{
			_isLastOnRide = false;
		}
		ClearSvrSyncInfo();
		entity.Transmit(ETransmitType.SwitchHeroComplete, null);
		if (isEnter)
		{
			entity.data.SetHasAppeared(value: true);
			TriggerSwitchEnter(heroHandle);
			CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
			e.int1Arg = entityHandle.entity.data.entityId;
			e.int2Arg = entity.data.entityId;
			EventManager.Dispatch(EEventType.SwitchHeroEntityEnd, e);
			ClassManager.Free(e);
		}
		else
		{
			TriggerSwitchExit(heroHandle);
		}
	}

	private void NormalSwitch(EntityHandle lastHandle, EntityHandle nextHandle, bool force)
	{
		AliveEntity entity = lastHandle.GetEntity<AliveEntity>();
		AliveEntity entity2 = nextHandle.GetEntity<AliveEntity>();
		Vector3 position = entity.data.transform.position;
		Quaternion rotation = entity.data.transform.rotation;
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = entity2.data.animator;
		if (!entity2.data.controlProperty.show)
		{
			entity2.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity2.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
		if (entity.data is HeroData { isPhotoHero: not false })
		{
			position = entity2.data.transform.position;
			rotation = entity2.data.transform.rotation;
		}
		SetSwitchPosition(entity2, position);
		entity2.SetRotation(rotation);
		entity2.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		m_playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(nextHandle);
		entity2.data.moveProperty.movementInput = entity.data.moveProperty.movementInput;
		entity.data.moveProperty.movementInput = Vector2.zero;
		bool flag = entity.state.globalData.fastRunSpeedRate > 0.5f;
		if ((entity.state.GetCurrentStateType() == EFsmStateType.FastRun && !force) & flag)
		{
			entity2.state.ChangeState(EFsmStateType.FastRun);
			animator.SetBool(AnimParamHash.OnGround, value: true);
			animator.Play("FastRun");
			animator.SetBool(AnimParamHash.Running, value: true);
			animator.SetBool(AnimParamHash.FastRunning, value: true);
		}
		else if (entity.state.GetCurrentStateType() == EFsmStateType.Run)
		{
			entity2.state.ChangeState(EFsmStateType.Run);
			animator.SetBool(AnimParamHash.OnGround, value: true);
			if (entity.data.onWalk)
			{
				animator.Play("Walk");
			}
			else
			{
				animator.Play("Run");
			}
			animator.SetBool(AnimParamHash.Running, value: true);
			animator.SetBool(AnimParamHash.FastRunning, value: false);
		}
		else if (entity.state.IsSwimming())
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator2 = entity.data.animator;
			animator.SetBool(AnimParamHash.OnGround, animator2.GetBool(AnimParamHash.OnGround));
			animator.SetBool(AnimParamHash.Running, animator2.GetBool(AnimParamHash.Running));
			animator.SetBool(AnimParamHash.FastRunning, animator2.GetBool(AnimParamHash.FastRunning));
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = animator2.GetCurrentAnimatorStateInfo(0);
			animator.Play(currentAnimatorStateInfo.name, -1, (float)currentAnimatorStateInfo.normalizedTime);
			entity2.state.SetBool(entity2.state.globalData.Swim, v: true);
			animator.SetBool(AnimParamHash.Swim, value: true);
			entity2.data.characterControlProperty.swim = true;
			entity2.state.SetBool(entity2.state.globalData.FastRun, entity.state.GetBool(entity.state.globalData.FastRun));
			entity2.characterMovement.velocity = entity.characterMovement.velocity;
			entity2.state.ChangeState(entity.state.GetCurrentStateType());
			position.y = entity.data.characterControlProperty.waterLevel - entity2.data.characterControlProperty.underWaterRatio * entity2.characterMovement.height;
			SetSwitchPosition(entity2, position);
			entity2.characterMovement.Move(entity2.data.deltaTime);
		}
		else if (!entity.data.characterControlProperty.IsGrounded())
		{
			entity2.state.ChangeState(EFsmStateType.Idle);
			animator.SetBool(AnimParamHash.OnGround, value: true);
			animator.Play("Idle");
			animator.SetBool(AnimParamHash.Running, value: false);
			animator.SetBool(AnimParamHash.FastRunning, value: false);
		}
		else
		{
			entity2.state.ChangeState(EFsmStateType.Entry);
			animator.SetBool(AnimParamHash.OnGround, value: true);
			animator.Play("Idle");
			animator.SetBool(AnimParamHash.Running, value: false);
			animator.SetBool(AnimParamHash.FastRunning, value: false);
		}
		entity2.data.characterControlProperty.CheckPositionHeight(nextHandle, entity2.data.transform.position, force: true);
		entity2.UpdateSwimParameter(entity2.data.transform.position);
		entity.state.lockState = false;
		entity.state.ChangeState(EFsmStateType.Leave);
		entity.state.lockState = true;
		entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		if (DeviceGradeHelper.IsLowMemoryDevice())
		{
			entity.ClearAllAnimClip();
			UnpreloadComponent.UnloadEffect(entity.data.entityId);
			UnpreloadComponent.UnloadTimeline(entity.data.entityId);
		}
		SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
		switchHeroFinishArgs.isInBattle = false;
		switchHeroFinishArgs.isEnter = false;
		entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		AzurWorld.playerMgr.OnPlayerSwitchHeroFinish(entity.data.UUID);
		switchHeroFinishArgs.isEnter = true;
		entity2.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		switchHeroFinishArgs.Free();
		ClearSwitchHero();
		if (FormationUtil.ShouldPlaySwitchVoice(_currentSwitchSource))
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceHeroSwitch);
		}
		(entity as HeroEntity)?.ClearInheritElement();
	}

	private void NormalSwitch(EntityHandle heroHandle, bool isEnter, bool force)
	{
		AliveEntity entity = heroHandle.GetEntity<AliveEntity>();
		if (isEnter)
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = entity.data.animator;
			AliveEntity aliveEntity = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity as AliveEntity;
			if (!entity.data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
			{
				entity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			if (!entity.data.controlProperty.CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
			{
				entity.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			SafeSetSwitchPosition(entity, _enterPos);
			entity.SetRotation(_enterAngle);
			entity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
			m_playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(heroHandle);
			entity.data.moveProperty.movementInput = aliveEntity.data.moveProperty.movementInput;
			if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.FastRun && !force)
			{
				entity.state.ChangeState(EFsmStateType.FastRun);
				animator.SetBool(AnimParamHash.OnGround, value: true);
				animator.Play("FastRun");
				animator.SetBool(AnimParamHash.Running, value: true);
				animator.SetBool(AnimParamHash.FastRunning, value: true);
			}
			else if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.Run)
			{
				entity.state.ChangeState(EFsmStateType.Run);
				animator.SetBool(AnimParamHash.OnGround, value: true);
				if (aliveEntity.data.onWalk)
				{
					animator.Play("Walk");
				}
				else
				{
					animator.Play("Run");
				}
				animator.SetBool(AnimParamHash.Running, value: true);
				animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
			else if (aliveEntity.state.IsSwimming())
			{
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator2 = aliveEntity.data.animator;
				animator.SetBool(AnimParamHash.OnGround, animator2.GetBool(AnimParamHash.OnGround));
				animator.SetBool(AnimParamHash.Running, animator2.GetBool(AnimParamHash.Running));
				animator.SetBool(AnimParamHash.FastRunning, animator2.GetBool(AnimParamHash.FastRunning));
				Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = animator2.GetCurrentAnimatorStateInfo(0);
				animator.Play(currentAnimatorStateInfo.name, -1, (float)currentAnimatorStateInfo.normalizedTime);
				entity.state.SetBool(entity.state.globalData.Swim, v: true);
				animator.SetBool(AnimParamHash.Swim, value: true);
				entity.state.SetBool(entity.state.globalData.FastRun, aliveEntity.state.GetBool(aliveEntity.state.globalData.FastRun));
				entity.characterMovement.velocity = aliveEntity.characterMovement.velocity;
				entity.state.ChangeState(aliveEntity.state.GetCurrentStateType());
				_enterPos.y = aliveEntity.data.characterControlProperty.waterLevel - entity.data.characterControlProperty.underWaterRatio * entity.characterMovement.height;
				SetSwitchPosition(entity, _enterPos);
				if (entity.data.isMainControl)
				{
					entity.characterMovement.Move(entity.data.deltaTime);
				}
			}
			else if (!aliveEntity.data.characterControlProperty.IsGrounded())
			{
				entity.state.ChangeState(EFsmStateType.Idle);
				animator.SetBool(AnimParamHash.OnGround, value: true);
				animator.Play("Idle");
				animator.SetBool(AnimParamHash.Running, value: false);
				animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
			else
			{
				entity.state.ChangeState(EFsmStateType.Entry);
				animator.SetBool(AnimParamHash.OnGround, value: true);
				animator.Play("Idle");
				animator.SetBool(AnimParamHash.Running, value: false);
				animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
			SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
			switchHeroFinishArgs.isInBattle = false;
			switchHeroFinishArgs.isEnter = true;
			entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
			switchHeroFinishArgs.Free();
			_curSwitchHero?.GetEntity<HeroEntity>().data.SetIsInSwitch(value: false);
			_curSwitchHero = null;
			if (m_playerEntity?.GetEntity<PlayerEntity>()?.data.isMainControl == true && FormationUtil.ShouldPlaySwitchVoice(_currentSwitchSource))
			{
				EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceHeroSwitch);
			}
		}
		else
		{
			entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			if (entity.data.controlProperty.show)
			{
				entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			if (entity.data.controlProperty.colliderActive)
			{
				entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
		}
	}

	private void ForceSwitchHero(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		HeroEntity entity = lastHandle.GetEntity<HeroEntity>();
		HeroEntity entity2 = nextHandle.GetEntity<HeroEntity>();
		if (!entity2.IsDataNull() && entity2.data.characterControlProperty.groundIk != null)
		{
			entity2.data.characterControlProperty.groundIk.ResetPosition();
		}
		if (entity.data.IsInWitchTimeArea)
		{
			SkillUtility.SwitchEnterWitchTime(nextHandle, lastHandle);
		}
		entity2.Resume();
		entity.Transmit(ETransmitType.SkillStop, null);
		entity.data.petEntity?.entity?.Transmit(ETransmitType.SkillStop, null);
		entity2.Transmit(ETransmitType.ClearFluentBehavior, null);
		entity.Transmit(ETransmitType.ClearFluentBehavior, null);
		FreezeManager.OnSwitchPlayer();
		TimeScaleManager.ResetGlobalTimeScale();
		TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, entity.data.entityId);
		SwitchHeroStartArgs switchHeroStartArgs = ClassManager.Get<SwitchHeroStartArgs>();
		switchHeroStartArgs.isEnter = false;
		entity.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
		switchHeroStartArgs.isEnter = true;
		entity2.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
		switchHeroStartArgs.Free();
		entity2.FreshInheritElement(lastHandle);
		entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity2.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity2.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity2.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		entity2.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		if (IsMounting(lastHandle))
		{
			OnMountSwitch(lastHandle, nextHandle);
		}
		else
		{
			NormalSwitch(lastHandle, nextHandle, force: true);
			using ChangeEntityFadeArgs changeEntityFadeArgs = ClassManager.Get<ChangeEntityFadeArgs>();
			changeEntityFadeArgs.fadeValue = 1f;
			nextHandle.GetEntity<AliveEntity>().Transmit(ETransmitType.ChangeEntityFade, changeEntityFadeArgs);
		}
		SwitchPet(lastHandle, nextHandle);
		entity.Transmit(ETransmitType.SwitchHeroComplete, null);
		entity2.Transmit(ETransmitType.SwitchHeroComplete, null);
		entity2.data.SetHasAppeared(value: true);
		TriggerSwitchEnter(nextHandle);
		TriggerSwitchExit(lastHandle);
		CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
		e.int1Arg = entity.data.entityId;
		e.int2Arg = entity2.data.entityId;
		EventManager.Dispatch(EEventType.SwitchHeroEntityEnd, e);
		ClassManager.Free(e);
	}

	private void ForceSwitchHero(EntityHandle heroHandle, bool isEnter)
	{
		HeroEntity entity = heroHandle.GetEntity<HeroEntity>();
		if (isEnter && !entity.IsDataNull() && entity.data.characterControlProperty.groundIk != null)
		{
			entity.data.characterControlProperty.groundIk.ResetPosition();
		}
		if (!isEnter)
		{
			entity.Transmit(ETransmitType.SkillStop, null);
			entity.data.petEntity?.entity.Transmit(ETransmitType.SkillStop, null);
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, entity.data.entityId);
		}
		else
		{
			entity.Resume();
			entity.moveNetwork.ClearRemoteMoveCache();
		}
		SwitchHeroStartArgs switchHeroStartArgs = ClassManager.Get<SwitchHeroStartArgs>();
		switchHeroStartArgs.isEnter = isEnter;
		entity.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
		switchHeroStartArgs.Free();
		EntityHandle entityHandle = ((!isEnter) ? heroHandle : m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity);
		if (isEnter)
		{
			entity.FreshInheritElement(entityHandle);
			entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			if (entity.data.controlProperty.show)
			{
				entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			if (entity.data.controlProperty.colliderActive)
			{
				entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
		}
		else
		{
			entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
		if (IsMounting(entityHandle))
		{
			OnMountSwitch(heroHandle, isEnter);
		}
		else
		{
			NormalSwitch(heroHandle, isEnter, force: true);
		}
		if (isEnter)
		{
			_isLastOnRide = false;
		}
		ClearSvrSyncInfo();
		entity.Transmit(ETransmitType.SwitchHeroComplete, null);
		if (isEnter)
		{
			entity.data.SetHasAppeared(value: true);
			TriggerSwitchEnter(heroHandle);
			CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
			e.int1Arg = entityHandle.entity.data.entityId;
			e.int2Arg = entity.data.entityId;
			EventManager.Dispatch(EEventType.SwitchHeroEntityEnd, e);
			ClassManager.Free(e);
		}
		else
		{
			TriggerSwitchExit(heroHandle);
		}
	}

	private void ForceSwitch(EntityHandle lastHandle, EntityHandle nextHandle, bool freezeEnterSkill = false, bool freezeLeaveSkill = false)
	{
		AliveEntity entity = lastHandle.GetEntity<AliveEntity>();
		AliveEntity entity2 = nextHandle.GetEntity<AliveEntity>();
		if (!CameraManager.switchFovTimelineFinalIgnore && !AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			TimeScaleManager.SetGlobalTimeScaleCurve(BattleConfigManager.Data.switchTimescaleCurve, BattleConfigManager.Data.switchTimescaleRemain * 0.001f, TimeScalePriority.PlayerSwitch);
		}
		Vector3 vector = entity.data.transform.position;
		targetPoint = entity.data.transform.position;
		Quaternion quaternion = entity.data.transform.rotation;
		MyVector3 heroSwitchOffset = BattleConfigManager.Data.heroSwitchOffset;
		Vector3 vector2 = quaternion * heroSwitchOffset;
		SkillProperty.Skill skillBySlot = entity2.data.skillProperty.GetSkillBySlot(203);
		bool flag = false;
		AliveEntity aliveEntity = entity.data.lockTarget?.GetEntity<AliveEntity>();
		if (skillBySlot != null && skillBySlot.Ready())
		{
			if (aliveEntity == null || Vector3.SqrMagnitude((aliveEntity.transform.position - vector).toXZ()) > skillBySlot.config.lockRange * skillBySlot.config.lockRange)
			{
				aliveEntity = LockUtility.GetInRangeTarget(entity.data, (ETargetType)skillBySlot.config.targetType, ELockSelectTargetType.NearestTarget, skillBySlot.config.lockRange, Vector3.zero)?.GetEntity<AliveEntity>();
			}
			if (aliveEntity != null)
			{
				flag = true;
				targetPoint = aliveEntity.data.transform.position;
				quaternion = Quaternion.LookRotation((entity.data.transform.position - targetPoint).normalized.toXZ());
				float num = 0.5f;
				if (aliveEntity.data.unitConfig != null)
				{
					num = aliveEntity.data.unitConfig.beHitSpace;
				}
				vector2 = quaternion * new Vector3(0f, 0f, num + (entity2.data as HeroData).heroConfig.enterSkillOffset);
			}
		}
		if (!flag)
		{
			MyVector2 playerMoveAxis = m_playerEntity.GetEntity<PlayerEntity>().data.playerMoveAxis;
			float num2 = Mathf.Atan2(playerMoveAxis.x, playerMoveAxis.y) * 57.29578f;
			if (num2 <= -30f && num2 >= -150f)
			{
				heroSwitchOffset.x = -heroSwitchOffset.x;
				vector2 = quaternion * heroSwitchOffset;
			}
		}
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(vector, targetPoint + vector2, entity2.characterMovement.collider as CapsuleCollider, entity2.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)entity2.data.collisionType, 0.1f, (!flag) ? 1 : BattleConfigManager.Data.switchEnterAngles.Count);
		param.SetCheckGroundInfo(10f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, entity.characterMovement.height * 0.8f);
		param.SetCheckConnectivityInfo(vector, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall | EColliderDefinitionType.SoftAirWall);
		if (flag)
		{
			param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		}
		Vector3 vector3 = vector;
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			vector = findPointResult.point;
			if (flag)
			{
				quaternion = Quaternion.LookRotation((targetPoint - vector).normalized.toXZ());
			}
		}
		Vector3 vector4 = quaternion * BattleConfigManager.Data.heroSwitchDirection;
		if (entity.data.characterControlProperty.IsGrounded() && vector3.y - vector.y >= 2f)
		{
			Vector3 origin = vector3;
			origin.y = vector3.y + entity.characterMovement.height * 0.8f;
			if (entity.characterMovement.Raycast(origin, Vector3.down, entity.characterMovement.height, 1 << LayerMask.NameToLayer("Water"), out var hitResult))
			{
				Debug.LogError($"[{Time.frameCount}]Fix result point. hit = {hitResult.point} result = {findPointResult.point}");
				vector.y = hitResult.point.y;
			}
		}
		SafeSetSwitchPosition(entity2, vector, forceMovement: true);
		entity2.SetRotation(Quaternion.LookRotation(vector4));
		HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
		heroSwitchBehaviorArgs.lastHero = entity.BindHandle;
		heroSwitchBehaviorArgs.nextHero = entity2.BindHandle;
		entity2.data.moveProperty.movementInput = entity.data.moveProperty.movementInput;
		heroSwitchBehaviorArgs.offset = vector2;
		heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
		heroSwitchBehaviorArgs.position = vector;
		heroSwitchBehaviorArgs.direction = vector4;
		heroSwitchBehaviorArgs.isGrounded = entity.data.characterControlProperty.IsGrounded();
		heroSwitchBehaviorArgs.isSvrSync = false;
		heroSwitchBehaviorArgs.hasTarget = flag;
		heroSwitchBehaviorArgs.freezeEnterSkill = freezeEnterSkill;
		entity2.state.ChangeState(EFsmStateType.Idle);
		entity2.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
		m_playerEntity.GetEntity<PlayerEntity>()?.SetControllingEntity(nextHandle);
		entity2.data.SetLockTarget(aliveEntity?.BindHandle);
		entity.data.moveProperty.movementInput = Vector2.zero;
		heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
		heroSwitchBehaviorArgs.direction = -entity.data.transform.forward;
		entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
		heroSwitchBehaviorArgs.Free();
		m_playerEntity.GetEntity<PlayerEntity>().data.SetIsInSwitchStateCD(isInCD: true);
	}

	private void ForceSwitch(EntityHandle heroHandle, bool isEnter)
	{
		AliveEntity entity = heroHandle.GetEntity<AliveEntity>();
		if (isEnter)
		{
			AliveEntity aliveEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.GetEntity<AliveEntity>();
			Vector3 eulerAngles = _enterAngle.eulerAngles;
			Vector3 enterPos = _enterPos;
			Vector3 offset = _enterAngle * BattleConfigManager.Data.heroSwitchOffset;
			HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
			heroSwitchBehaviorArgs.lastHero = aliveEntity.BindHandle;
			heroSwitchBehaviorArgs.nextHero = entity.BindHandle;
			entity.data.moveProperty.movementInput = aliveEntity.data.moveProperty.movementInput;
			heroSwitchBehaviorArgs.offset = offset;
			heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
			heroSwitchBehaviorArgs.position = enterPos;
			heroSwitchBehaviorArgs.direction = eulerAngles;
			heroSwitchBehaviorArgs.isGrounded = aliveEntity.data.characterControlProperty.IsGrounded();
			heroSwitchBehaviorArgs.isSvrSync = true;
			entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			heroSwitchBehaviorArgs.Free();
			m_playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(heroHandle);
			m_playerEntity.GetEntity<PlayerEntity>().data.SetIsInSwitchStateCD(isInCD: true);
		}
	}

	private void SwitchPet(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		HeroEntity entity = lastHandle.GetEntity<HeroEntity>();
		HeroEntity entity2 = nextHandle.GetEntity<HeroEntity>();
		if (entity == null || entity2 == null)
		{
			return;
		}
		Vector3 position = (IsMounting(nextHandle) ? entity2.data.mountPetEntity.entity.data.transform.position : entity.data.transform.position);
		Vector3 direction = (IsMounting(nextHandle) ? (entity2.data.mountPetEntity.entity.data.transform.rotation * BattleConfigManager.Data.heroSwitchDirection) : (entity2.data.transform.rotation * BattleConfigManager.Data.heroSwitchDirection));
		HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
		heroSwitchBehaviorArgs.lastHero = lastHandle;
		heroSwitchBehaviorArgs.nextHero = nextHandle;
		if (entity2 != null)
		{
			HeroEntity heroEntity = entity2;
			EntityHandle petEntity = heroEntity.data.petEntity;
			if (petEntity != null)
			{
				heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
				heroSwitchBehaviorArgs.position = position;
				heroSwitchBehaviorArgs.direction = direction;
				heroSwitchBehaviorArgs.isSwitcHerohEnter = true;
				heroSwitchBehaviorArgs.isSvrSync = false;
				petEntity.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			}
		}
		if (entity != null)
		{
			HeroEntity heroEntity2 = entity;
			EntityHandle petEntity2 = heroEntity2.data.petEntity;
			if (petEntity2 != null)
			{
				heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
				heroSwitchBehaviorArgs.direction = -heroEntity2.data.transform.forward;
				heroSwitchBehaviorArgs.isSvrSync = false;
				petEntity2.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			}
		}
		heroSwitchBehaviorArgs.Free();
	}

	private void TriggerSwitchEnter(EntityHandle aliveEntity)
	{
		SkillUtility.InvokeTriggerElementHandle(aliveEntity, aliveEntity, null, EElementTriggerEventType.SwitchEnter);
		if (aliveEntity.entity is HeroEntity heroEntity && heroEntity.data.petEntity != null)
		{
			SkillUtility.InvokeTriggerElementHandle(heroEntity.data.petEntity, heroEntity.data.petEntity, null, EElementTriggerEventType.SwitchEnter);
		}
	}

	private void TriggerSwitchExit(EntityHandle aliveEntity)
	{
		SkillUtility.InvokeTriggerElementHandle(aliveEntity, aliveEntity, null, EElementTriggerEventType.SwitchExit);
		if (aliveEntity.entity is HeroEntity heroEntity && heroEntity.data.petEntity != null)
		{
			SkillUtility.InvokeTriggerElementHandle(heroEntity.data.petEntity, heroEntity.data.petEntity, null, EElementTriggerEventType.SwitchExit);
		}
	}

	private void ClearSvrSyncInfo()
	{
		_enterPos = Vector3.zero;
		_enterAngle = Quaternion.identity;
	}

	private void ClearSwitchHero()
	{
		_lastSwitchHero?.GetEntity<HeroEntity>().data.SetIsInSwitch(value: false);
		_curSwitchHero?.GetEntity<HeroEntity>().data.SetIsInSwitch(value: false);
		_lastSwitchHero = null;
		_curSwitchHero = null;
	}

	public bool CheckIsInSwitch()
	{
		if (_lastSwitchHero == null)
		{
			return _curSwitchHero != null;
		}
		return true;
	}

	public Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		Vector3 vector = (param.placePoint - targetPoint).toXZ();
		return Quaternion.Euler(0f, BattleConfigManager.Data.switchEnterAngles.get_Item(iterationCount), 0f) * vector + targetPoint;
	}

	private void ForceSwitchExit(EntityHandle aliveEntity)
	{
		if (aliveEntity != null)
		{
			_currentSwitchSource = ESwitchSource.Playable;
			HeroEntity entity = aliveEntity.GetEntity<HeroEntity>();
			entity.Transmit(ETransmitType.SkillStop, null);
			entity.data.petEntity?.entity?.Transmit(ETransmitType.SkillStop, null);
			entity.Transmit(ETransmitType.ClearFluentBehavior, null);
			FreezeManager.OnSwitchPlayer();
			TimeScaleManager.ResetGlobalTimeScale();
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, entity.data.entityId);
			SwitchHeroStartArgs switchHeroStartArgs = ClassManager.Get<SwitchHeroStartArgs>();
			switchHeroStartArgs.isEnter = false;
			entity.Transmit(ETransmitType.SwitchHeroStart, switchHeroStartArgs);
			ClassManager.Free(switchHeroStartArgs);
			entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.data.moveProperty.movementInput = Vector2.zero;
			entity.state.lockState = false;
			entity.state.ChangeState(EFsmStateType.Leave);
			entity.state.lockState = true;
			entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			if (DeviceGradeHelper.IsLowMemoryDevice())
			{
				entity.ClearAllAnimClip();
				UnpreloadComponent.UnloadEffect(entity.data.entityId);
				UnpreloadComponent.UnloadTimeline(entity.data.entityId);
			}
			SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
			switchHeroFinishArgs.isInBattle = false;
			switchHeroFinishArgs.isEnter = false;
			entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
			ClassManager.Free(switchHeroFinishArgs);
			AzurWorld.playerMgr.OnPlayerSwitchHeroFinish(entity.data.UUID);
			entity.ClearInheritElement();
			HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
			heroSwitchBehaviorArgs.lastHero = entity.BindHandle;
			heroSwitchBehaviorArgs.nextHero = EntityManager.ControllingHeroEntity;
			EntityHandle petEntity = entity.data.petEntity;
			if (petEntity != null)
			{
				heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
				heroSwitchBehaviorArgs.direction = -entity.data.transform.forward;
				heroSwitchBehaviorArgs.isSvrSync = false;
				petEntity.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			}
			entity.Transmit(ETransmitType.SwitchHeroComplete, null);
			TriggerSwitchExit(entity.BindHandle);
		}
	}

	private static void SetSwitchPosition(AliveEntity entity, Vector3 position, bool forceMovement = false)
	{
		ApplySwitchPosition(entity, position, safeSet: false, forceMovement);
	}

	private static bool SafeSetSwitchPosition(AliveEntity entity, Vector3 position, bool forceMovement = false)
	{
		return ApplySwitchPosition(entity, position, safeSet: true, forceMovement);
	}

	private static bool ApplySwitchPosition(AliveEntity entity, Vector3 position, bool safeSet, bool forceMovement)
	{
		Quaternion rotation = entity.data.GetRotation();
		AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, position, rotation);
		if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, EPosLedgerUsage.PlayerApply, out var snapshot))
		{
			position = snapshot.position;
			rotation = snapshot.rotation;
		}
		bool result = !safeSet || entity.SafeSetPosition(position, forceMovement);
		if (!safeSet)
		{
			entity.SetPosition(position, forceMovement);
		}
		AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, position, rotation);
		return result;
	}
}

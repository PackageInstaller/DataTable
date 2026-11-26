using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountStrategy : IMountStrategy, IClass
{
	protected MountEntity m_entity;

	protected bool m_isMainContralRide;

	private int m_ablateVfxId;

	protected int m_resetBornPosEffId;

	public virtual Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator => m_entity.data.animator;

	public virtual Fsm state => m_entity.state;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Initialize(MountEntity entity)
	{
		m_entity = entity;
	}

	public virtual void InitCom()
	{
		BaseMountProperty mountProperty = m_entity.data.mountProperty;
		for (int i = 0; i < mountProperty.moveType.Count; i++)
		{
			m_entity.data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)mountProperty.moveType.get_Item(i));
		}
		ControlProperty.EMoveType defaultMoveType = (ControlProperty.EMoveType)mountProperty.defaultMoveType;
		if (m_entity.data.controlProperty.CanAir)
		{
			defaultMoveType = ControlProperty.EMoveType.Air;
		}
		m_entity.data.controlProperty.SetDefaultMoveType(defaultMoveType);
		m_entity.data.controlProperty.currentMoveType = m_entity.data.controlProperty.defaultMoveType;
	}

	public virtual async UniTask InitSystem(CancellationToken? token = null)
	{
	}

	public virtual void SetHeroEntity(EntityHandle heroEntityHandle)
	{
		ApplyPetVisibleToHero(heroEntityHandle, m_entity.data.rider);
		ClearHeroVisible(m_entity.data.rider);
		m_entity.data.SetHeroEntity(heroEntityHandle);
	}

	public virtual void FlyChangeSet()
	{
		ChangeControlConfigArgs changeControlConfigArgs = ClassManager.Get<ChangeControlConfigArgs>();
		changeControlConfigArgs.configType = ChangeControlConfigArgs.ControlConfigType.MountFly;
		m_entity.Transmit(ETransmitType.ChangeControlConfig, changeControlConfigArgs);
		ClassManager.Free(changeControlConfigArgs);
		m_entity.state.SetBool(m_entity.state.globalData.Flying, v: true);
	}

	public virtual void ChangeMountStatus(WorldMapPlayerMountStatusType mountStatus, bool force = false)
	{
		if ((m_entity.data.mountStatus != mountStatus) | force)
		{
			SkillUtility.InvokeTriggerElement_MountMoveType(m_entity.MountEntityHandle, m_entity.MountEntityHandle, null, EElementTriggerEventType.ChangeMountMoveType, (int)m_entity.data.mountStatus, (int)mountStatus);
			m_entity.data.controlProperty.currentMoveType = TranslateMoveType(mountStatus);
			MountStateChangeEventArgs e = ClassManager.Get<MountStateChangeEventArgs>();
			e.state = mountStatus;
			PlayerStateChangeEvent(EExternalEventType.MountStateChange, e);
			ClassManager.Free(e);
			m_entity.data.mountStatus = mountStatus;
		}
	}

	public virtual void DismountCheck()
	{
		if (m_entity.transform != null && !(m_entity.transform.GetRawTransform() == null))
		{
			if (m_ablateVfxId > 0)
			{
				MediaPackUtility.MediaPackExit(m_entity.BindHandle, m_ablateVfxId);
			}
			LeaveRide();
		}
	}

	public virtual void PlaySolveEffectEx(float solveTime, float delaySolveTime, bool show)
	{
		if (show)
		{
			m_entity.BaseSetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PetEntitySolveEffectEx);
			m_entity.InvokePlaySolveEffect(solveTime, delaySolveTime, show: true, PlayStartDissolve);
		}
		else
		{
			m_entity.InvokePlaySolveEffect(solveTime, delaySolveTime, show: false, PlayDissolveStartMediaEffect);
		}
	}

	public virtual void EnterRide()
	{
		EnterRideSetRider();
		if (m_entity.data.readyCallback != null)
		{
			m_entity.data.readyCallback();
			m_entity.data.readyCallback = null;
		}
		if (m_entity.data.isMainControl)
		{
			m_isMainContralRide = true;
			using EnterExitRiderTriggerParams enterExitRiderTriggerParams = ClassManager.Get<EnterExitRiderTriggerParams>();
			enterExitRiderTriggerParams.entity = m_entity.data.rider;
			enterExitRiderTriggerParams.enter = true;
			SmartTriggerManager.Trigger(ETriggerType.EnterExitRider, enterExitRiderTriggerParams);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		}
		m_entity.Transmit(ETransmitType.EnterRide, null);
	}

	public virtual void AttachSaddle()
	{
	}

	public virtual void RestoreMountScale()
	{
	}

	public virtual void EnterRideSetRider()
	{
		AliveEntity aliveEntity = m_entity.data.rider?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			MJLog.LogError("[坐骑] EnterRideSetRider rider is null", ELogModule.PlayerUnit);
			return;
		}
		Transform transform = m_entity.data.mountPoint;
		if (transform == null)
		{
			transform = m_entity.transform.GetRawTransform();
			MJLog.LogError("[坐骑] EnterRideSetRider mountPoint is null", ELogModule.PlayerUnit);
		}
		if (m_entity.data.isMainControl)
		{
			aliveEntity.GetPlayer().GetEntity<PlayerEntity>().SetControllingEntity(m_entity.MountEntityHandle);
		}
		m_entity.MountEntityHandle.GetEntity<AliveEntity>().avatarBehaviour.shadowBev.BindChild(aliveEntity.avatarBehaviour.shadowBev);
		aliveEntity.data.transform.SetParent(transform);
		aliveEntity.data.transform.localPosition = Vector3.zero;
		aliveEntity.data.transform.localRotation = Quaternion.identity;
		SetRiderAnimatorStateModel();
	}

	protected virtual void SetRiderAnimatorStateModel()
	{
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		List<int> moveType = m_entity.data.mountProperty.moveType;
		for (int i = 0; i < moveType.Count; i++)
		{
			switch ((ControlProperty.EMoveType)moveType.get_Item(i))
			{
			case ControlProperty.EMoveType.Ground:
				if (m_entity.data.mountControlConfig.landRiderOverrideIndex == 0)
				{
					stateModeTypeMask |= StateModeTypeMask.HeroRide3CGround;
				}
				break;
			case ControlProperty.EMoveType.Air:
				if (m_entity.data.mountControlConfig.flyRiderOverrideIndex == 0)
				{
					stateModeTypeMask |= StateModeTypeMask.HeroRide3CAir;
				}
				break;
			case ControlProperty.EMoveType.WaterSurface:
				if (m_entity.data.mountControlConfig.WaterRiderOverrideIndex == 0)
				{
					stateModeTypeMask |= StateModeTypeMask.HeroRide3CWaterSurface;
				}
				break;
			case ControlProperty.EMoveType.Glide:
				if (m_entity.data.mountControlConfig.GlideRiderOverrideIndex == 0)
				{
					stateModeTypeMask |= StateModeTypeMask.HeroRide3CGlide;
				}
				break;
			case ControlProperty.EMoveType.HookAir:
				stateModeTypeMask |= StateModeTypeMask.HeroRide3CGlide;
				break;
			}
		}
		AnimatorControllerManager.SetPriority(m_entity.data.rider.entity.data.controllerHash, m_entity.data.rider.entity.data.entityId, stateModeTypeMask);
		AnimatorTimelineAddStateMode(stateModeTypeMask);
	}

	protected virtual void UnSetRiderAnimatorStateModel()
	{
		Entity entity = m_entity.data.rider.entity;
		AnimatorControllerManager.UnsetPriority(entity.data.controllerHash, entity.data.entityId, StateModeTypeMask.HeroRide3CWaterSurface | StateModeTypeMask.HeroRide3CGround | StateModeTypeMask.HeroRide3CAir | StateModeTypeMask.HeroRide3CGlide | StateModeTypeMask.HeroRide3CHookAir);
	}

	public virtual void RideOffSetRider()
	{
		AliveEntity aliveEntity = m_entity.data.rider?.GetEntity<AliveEntity>();
		if (aliveEntity?.data != null)
		{
			m_entity.MountEntityHandle.GetEntity<AliveEntity>().avatarBehaviour.shadowBev.UnBindChild(aliveEntity.avatarBehaviour.shadowBev);
			RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
			if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
			{
				realTimePetCatchInstance.Exit(isForceExit: true);
			}
			aliveEntity.data.animator.SetFloat(AnimParamHash.OnMount, 0f);
			aliveEntity.transform.GetRawTransform().SetParent(m_entity.data.transform.parent, worldPositionStays: true);
			Quaternion rotation = m_entity.data.transform.GetRawTransform().rotation;
			aliveEntity.transform.rotation = Quaternion.Euler(new Vector3(0f, rotation.eulerAngles.y, 0f));
			aliveEntity.data.transform.localScale = Vector3.one;
			aliveEntity.data.SetOnMount(onMount: false);
			UnSetRiderAnimatorStateModel();
			aliveEntity.data.characterControlProperty.groundIk?.ResetPosition();
		}
	}

	public virtual void RideOff()
	{
		AliveEntity aliveEntity = m_entity.data.rider?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.data.OnMount)
		{
			return;
		}
		RideOffSetRider();
		if (m_entity.data.isMainControl)
		{
			aliveEntity.GetPlayer().GetEntity<PlayerEntity>().SetControllingEntity(m_entity.data.rider);
			using EnterExitRiderTriggerParams enterExitRiderTriggerParams = ClassManager.Get<EnterExitRiderTriggerParams>();
			enterExitRiderTriggerParams.entity = m_entity.data.rider;
			enterExitRiderTriggerParams.enter = false;
			SmartTriggerManager.Trigger(ETriggerType.EnterExitRider, enterExitRiderTriggerParams);
			aliveEntity.data.SetLockTarget(null);
		}
		SetHeroEntity(null);
		m_entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PreloadMount);
	}

	public virtual void LeaveRide()
	{
		m_entity.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PreloadMount);
		m_entity.data.characterControlProperty.C2LGetOffMountReset();
		state.SetBool(state.globalData.Swim, v: false);
		m_entity.data.animator.SetBool(AnimParamHash.Swim, value: false);
		m_entity.data.characterControlProperty.swim = false;
		if (m_entity.data.isMainControl)
		{
			if (m_isMainContralRide)
			{
				RiderCameraTacticsManager.RideCameraReset(force: false);
			}
			m_isMainContralRide = false;
		}
		m_entity.Transmit(ETransmitType.LeaveRide, null);
		if (m_entity.data.outCallback != null)
		{
			m_entity.data.outCallback();
			if (m_entity.data != null)
			{
				m_entity.data.outCallback = null;
			}
		}
		SetSelfColliderActive(active: false);
		RefreshFlashParam(flashParam: false);
	}

	public virtual void ReplaceLeaveMount(MountEntity next, WorldMapPlayerMountStatusType mountStatusType)
	{
		m_isMainContralRide = false;
		Vector3 cameraOffset = GetCameraOffset(m_entity, m_entity.state.GetCurrentStateType());
		EFsmStateType stateType = EFsmStateType.Idle;
		switch (mountStatusType)
		{
		case WorldMapPlayerMountStatusType.WmpmstWaterSurface:
			stateType = EFsmStateType.IdleWater;
			break;
		case WorldMapPlayerMountStatusType.WmpmstFly:
			stateType = EFsmStateType.FlyIdle;
			break;
		case WorldMapPlayerMountStatusType.WmpmstHookfly:
			stateType = EFsmStateType.HookFlyIdle;
			break;
		}
		float b = Mathf.Abs(GetCameraOffset(next, stateType).magnitude - cameraOffset.magnitude) * (float)BattleConfigManager.Data.replaceRideCameraFactor + (float)BattleConfigManager.Data.replaceRideCameraMin;
		b = Mathf.Min(BattleConfigManager.Data.replaceRideCameraMax, b);
		RiderCameraTacticsManager.SetSwitchPlayOffsetTime(stateType, next.data.mountControlConfig, b * 0.001f);
	}

	public virtual void ForceEnterRide()
	{
		if (m_entity.data.rider == null || m_entity.data.rider.GetEntity<HeroEntity>().data.animator == null)
		{
			return;
		}
		m_entity.characterMovement.velocity = Vector3.zero;
		if (!m_entity.data.controlProperty.CanGround && m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstWaterSurface)
		{
			m_entity.data.characterControlProperty.CheckPositionHeight(m_entity.BindHandle, m_entity.data.transform.position, force: true);
			if (!m_entity.data.characterControlProperty.PreCheckSwimming())
			{
				ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstFly);
			}
		}
		if (m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstGround || m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstDefault)
		{
			m_entity.Play("Idle_Mount", -1, float.NegativeInfinity, checkSameState: false);
			m_entity.state.SetBool(m_entity.state.globalData.Flying, v: false);
			m_entity.data.animator.SetBool(AnimParamHash.Flying, value: false);
			m_entity.state.ForceChangeState(EFsmStateType.Idle);
		}
		else if (m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstFly)
		{
			m_entity.Play("FlyIdle", -1, float.NegativeInfinity, checkSameState: false);
			m_entity.state.SetBool(m_entity.state.globalData.Flying, v: true);
			m_entity.data.animator.SetBool(AnimParamHash.Flying, value: true);
			m_entity.state.ForceChangeState(EFsmStateType.FlyIdle);
		}
		else if (m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstWaterSurface)
		{
			m_entity.Play("Idle_Mount_W", -1, float.NegativeInfinity, checkSameState: false);
			m_entity.state.SetBool(m_entity.state.globalData.Flying, v: false);
			m_entity.data.animator.SetBool(AnimParamHash.Flying, value: false);
			m_entity.state.ForceChangeState(EFsmStateType.IdleWater);
		}
		else if (m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstGlide)
		{
			m_entity.Play("FlyIdle_P", -1, float.NegativeInfinity, checkSameState: false);
			m_entity.state.SetBool(m_entity.state.globalData.Glide, v: true);
			m_entity.state.ForceChangeState(EFsmStateType.GlideIdle);
		}
		else if (m_entity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstHookfly)
		{
			m_entity.Play("FlyIdle_H", -1, float.NegativeInfinity, checkSameState: false);
			m_entity.state.SetBool(m_entity.state.globalData.HookFly, v: true);
			m_entity.state.ForceChangeState(EFsmStateType.HookFlyIdle);
		}
		m_entity.data.animator.OnUpdate(0f);
		EnterRide();
		AttachSaddle();
		m_entity.Transmit(ETransmitType.ChangeModelActiveState, null);
	}

	public virtual void SetSelfColliderActive(bool active)
	{
		m_entity.SetColliderActive(active, EntityVisibleData.EEntityVisibleSourceType.PreloadMount);
	}

	public virtual void PlayerStateChangeEvent(EExternalEventType eventType, MountStateChangeEventArgs args = null)
	{
		if (m_entity.data.isMainControl)
		{
			ExternalManager.DispatchEvent(eventType, args);
		}
	}

	public virtual void OnReset()
	{
		RefreshFlashParam(flashParam: false);
		if (m_isMainContralRide)
		{
			m_isMainContralRide = false;
			if (m_entity.data.isMainControl && CameraManager.IsCurrentCamera(ECameraType.Rider))
			{
				RiderCameraTacticsManager.RideCameraReset(force: true);
			}
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.RefreshForbidFlyArea, OnFlyForbid);
		m_entity = null;
	}

	public virtual void RefreshFlashParam(bool flashParam)
	{
	}

	public virtual void OnFlyForbid(EWorldEvent id, VarList args)
	{
		m_entity.data.characterControlProperty.flyForbid = WorldHelper.IsInFlyForbidArea();
	}

	public virtual void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer != 0 || type != StateNotifyType.Enter)
		{
			return;
		}
		AliveData aliveData = m_entity.data.rider?.GetEntity<AliveEntity>()?.data;
		if (aliveData == null)
		{
			return;
		}
		for (int i = 0; i < BattleConfigManager.GetCharacterCommonControlConfig().mountActionStateList.Count; i++)
		{
			MountActionState mountActionState = BattleConfigManager.GetCharacterCommonControlConfig().mountActionStateList.get_Item(i);
			if (mountActionState.mountAnimatorStateName == name)
			{
				if (aliveData.animator.GetCurrentAnimatorStateInfo(0).name != mountActionState.riderAnimatorStateName)
				{
					aliveData.animator.CrossFadeInFixedTime(mountActionState.riderAnimatorStateName, mountActionState.transitionTime);
				}
				break;
			}
		}
	}

	public virtual void HandleDispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
		switch (type)
		{
		case EL2CType.GetOnMount:
			if (args is MountElementArgs mountElementArgs)
			{
				GetOnMainControlMount(mountElementArgs);
			}
			break;
		case EL2CType.GetOffMount:
			if (args is OutMountArgs outMountArgs)
			{
				GetOffMainControlMount(outMountArgs);
			}
			break;
		case EL2CType.GetMountFly:
			if (args is MountFlyElementArgs flyArgs2)
			{
				GetMainControlMountFly(flyArgs2);
			}
			break;
		case EL2CType.GetMountGlide:
			if (args is MountFlyElementArgs flyArgs)
			{
				GetMainControlMountGlide(flyArgs);
			}
			break;
		}
	}

	public virtual void OnPlayRiderSync(string stateName, int layerIndex, float normalizedTime)
	{
		if (m_entity.data.rider == null)
		{
			return;
		}
		List<MountActionState> mountActionStateList = BattleConfigManager.GetCharacterCommonControlConfig().mountActionStateList;
		for (int i = 0; i < mountActionStateList.Count; i++)
		{
			MountActionState mountActionState = mountActionStateList.get_Item(i);
			if (mountActionState.mountAnimatorStateName == stateName)
			{
				m_entity.data.rider.GetEntity<AliveEntity>().data.animator.Play(mountActionState.riderAnimatorStateName, layerIndex, normalizedTime);
				break;
			}
		}
	}

	public virtual void HandleSetMovementControlType(EMovementDirectionType type)
	{
		m_entity.data.controlProperty.SetMovementDirectionType(type);
		m_entity.state.UpdateMovementDirectionType();
	}

	public void UpdateRemoteControlled()
	{
		m_entity.data.inputVector = m_entity.state.globalData.movementDirection.ToVector2XZ();
		if (!m_entity.data.controlProperty.canMove)
		{
			m_entity.state.globalData.movementDirection = Vector3.zero;
		}
		m_entity.data.characterControlProperty.SetMovementDirection(m_entity.state.globalData.movementDirection);
		m_entity.data.moveProperty.SetMoveDirection(m_entity.state.globalData.movementDirection);
		if (!(m_entity.characterMovement == null))
		{
			float magnitude = m_entity.data.characterControlProperty.GetMovementDirection().magnitude;
			m_entity.state.globalData.speedRate = Mathf.Lerp(m_entity.state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - m_entity.state.globalData.forwardAxisSharpness) * Time.deltaTime));
			m_entity.data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(m_entity.state.globalData.speedRate));
			if (m_entity.data.characterControlProperty.GetMovementDirection() == Vector3.zero)
			{
				m_entity.state.SetBool(m_entity.state.globalData.Run, v: false);
				m_entity.data.animator.SetBool(AnimParamHash.Running, value: false);
			}
			else
			{
				m_entity.state.SetBool(m_entity.state.globalData.Run, v: true);
				m_entity.data.animator.SetBool(AnimParamHash.Running, value: true);
			}
			m_entity.data.moveProperty.OnAnyGround = m_entity.data.characterControlProperty.IsGrounded();
			m_entity.data.animator.SetFloat(AnimParamHash.LastUpVelocity, m_entity.state.globalData.lastVelocitySpeed);
		}
	}

	public void UpdateLocalControlled()
	{
		if (m_entity.data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled)
		{
			return;
		}
		if (m_entity.data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || m_entity.data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent || m_entity.data.controlProperty.movementDirectionType == EMovementDirectionType.LocalControlled)
		{
			if (m_entity.characterMovement == null)
			{
				return;
			}
			float magnitude = m_entity.data.characterControlProperty.GetMovementDirection().magnitude;
			m_entity.state.globalData.speedRate = Mathf.Lerp(m_entity.state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - m_entity.state.globalData.forwardAxisSharpness) * Time.deltaTime));
			m_entity.data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(m_entity.state.globalData.speedRate));
			if (m_entity.data.characterControlProperty.GetMovementDirection() == Vector3.zero)
			{
				m_entity.state.SetBool(m_entity.state.globalData.Run, v: false);
				m_entity.data.animator.SetBool(AnimParamHash.Running, value: false);
			}
			else
			{
				m_entity.state.SetBool(m_entity.state.globalData.Run, v: true);
				m_entity.data.animator.SetBool(AnimParamHash.Running, value: true);
			}
			m_entity.data.moveProperty.OnAnyGround = m_entity.data.characterControlProperty.IsGrounded();
			m_entity.state.SetFloat(m_entity.state.globalData.LastUpVelocity, m_entity.state.globalData.lastVelocitySpeed);
			m_entity.data.animator.SetFloat(AnimParamHash.LastUpVelocity, m_entity.state.globalData.lastVelocitySpeed);
		}
		else if (m_entity.data.controlProperty.movementDirectionType == EMovementDirectionType.Rail)
		{
			m_entity.data.moveProperty.OnAnyGround = m_entity.data.characterControlProperty.IsGrounded();
		}
		if (!m_entity.data.controlProperty.CanGround)
		{
			m_entity.state.SetBool(m_entity.state.globalData.OnGround, v: false);
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, value: false);
		}
		else
		{
			m_entity.state.SetBool(m_entity.state.globalData.OnGround, m_entity.data.characterControlProperty.IsGrounded());
			if (!m_entity.data.characterControlProperty.IsGrounded())
			{
				m_entity.data.characterControlProperty.isInCollisionArea = m_entity.IsInCollisionArea();
			}
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, m_entity.data.characterControlProperty.IsGrounded());
		}
		m_entity.state.SetBool(m_entity.state.globalData.CanMove, m_entity.data.controlProperty.canMove);
	}

	private void ClearHeroVisible(EntityHandle heroEntityHandle)
	{
		if (heroEntityHandle != null)
		{
			AliveEntity entity = heroEntityHandle.GetEntity<AliveEntity>();
			if (entity != null)
			{
				entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetControlHero, EEffectHiddenType.PetControlHidden);
				entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetControlHero);
				entity.ClearLogicSourceType(EntityVisibleData.EEntityVisibleSourceType.PetControlHero);
			}
		}
	}

	private void ApplyPetVisibleToHero(EntityHandle heroEntityHandle, EntityHandle lastHeroHandle)
	{
		if (heroEntityHandle == null || lastHeroHandle == null || heroEntityHandle == lastHeroHandle)
		{
			return;
		}
		AliveEntity entity = heroEntityHandle.GetEntity<AliveEntity>();
		AliveEntity entity2 = lastHeroHandle.GetEntity<AliveEntity>();
		if (entity == null || entity2 == null)
		{
			return;
		}
		List<EntityVisibleData.EntityVisibleStruct> entityVisibleStructs = entity2.data.controlProperty.m_entityShowActiveData.entityVisibleStructs;
		if (entityVisibleStructs.Count > 0)
		{
			foreach (EntityVisibleData.EntityVisibleStruct item in entityVisibleStructs)
			{
				if (item.sourceType == EntityVisibleData.EEntityVisibleSourceType.PetControlHero)
				{
					entity.SetObjActive(item.flag, EntityVisibleData.EEntityVisibleSourceType.PetControlHero, EEffectHiddenType.PetControlHidden, item.priority, item.count);
				}
			}
		}
		List<EntityVisibleData.EntityVisibleStruct> entityVisibleStructs2 = entity2.data.controlProperty.m_entityColldierActiveData.entityVisibleStructs;
		if (entityVisibleStructs2.Count > 0)
		{
			foreach (EntityVisibleData.EntityVisibleStruct item2 in entityVisibleStructs2)
			{
				if (item2.sourceType == EntityVisibleData.EEntityVisibleSourceType.PetControlHero)
				{
					entity.SetColliderActive(item2.flag, EntityVisibleData.EEntityVisibleSourceType.PetControlHero, item2.priority, item2.count);
				}
			}
		}
		List<EntityVisibleData.EntityVisibleStruct> entityVisibleStructs3 = entity2.data.controlProperty.m_entityLogicActiveData.entityVisibleStructs;
		if (entityVisibleStructs3.Count <= 0)
		{
			return;
		}
		foreach (EntityVisibleData.EntityVisibleStruct item3 in entityVisibleStructs3)
		{
			if (item3.sourceType == EntityVisibleData.EEntityVisibleSourceType.PetControlHero)
			{
				entity.SetLogicActive(item3.flag, EntityVisibleData.EEntityVisibleSourceType.PetControlHero, item3.priority, item3.count);
			}
		}
	}

	protected ControlProperty.EMoveType TranslateMoveType(WorldMapPlayerMountStatusType mountStatus)
	{
		return mountStatus switch
		{
			WorldMapPlayerMountStatusType.WmpmstFly => ControlProperty.EMoveType.Air, 
			WorldMapPlayerMountStatusType.WmpmstWaterSurface => ControlProperty.EMoveType.WaterSurface, 
			WorldMapPlayerMountStatusType.WmpmstGround => ControlProperty.EMoveType.Ground, 
			WorldMapPlayerMountStatusType.WmpmstGlide => ControlProperty.EMoveType.Glide, 
			WorldMapPlayerMountStatusType.WmpmstHookfly => ControlProperty.EMoveType.HookAir, 
			_ => ControlProperty.EMoveType.Ground, 
		};
	}

	protected void AnimatorTimelineAddStateMode(StateModeTypeMask mask)
	{
		if (AzurAssets.CheckLocationValid(m_entity.data.animatorTimelinePreloadPath))
		{
			AnimatorTimelineManager.AddStateMode(m_entity.data.animatorTimelinePreloadPath, m_entity.data.entityId, mask);
		}
	}

	private void PlayStartDissolve()
	{
		if (m_entity.transform != null && !(m_entity.transform.GetRawTransform() == null))
		{
			m_entity.BaseSetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PetEntitySolveEffectEx);
		}
	}

	private void PlayDissolveStartMediaEffect()
	{
		if (m_entity.transform != null && !(m_entity.transform.GetRawTransform() == null))
		{
			EntityHandle mountEntityHandle = m_entity.MountEntityHandle;
			float dissolveTime = m_entity.data.mountControlConfig.dissolveTime;
			string dissolveEffectPoint = m_entity.data.mountControlConfig.dissolveEffectPoint;
			Vector3? customScale = m_entity.data.mountControlConfig.dissolveEffectScale * Vector3.one;
			m_ablateVfxId = MediaPackUtility.MediaPackPlay("pre_rideoff_g_diss", mountEntityHandle, dissolveTime, EEffectBindType.Local, dissolveEffectPoint, default, EEffectBindTarget.Self, isUseWorldEffectScale: true, default, customScale, null, ignoreEntityFade: true);
		}
	}

	private Vector3 GetCameraOffset(MountEntity pet, EFsmStateType stateType)
	{
		StateBakeAnimationConfig bakeAnimationConfig = pet.data.characterControlProperty.bakeAnimationConfig;
		if (bakeAnimationConfig != null)
		{
			return bakeAnimationConfig.GetStateBakeAnimationInfo(stateType)?.averageHipsOffset ?? Vector3.zero;
		}
		return Vector3.zero;
	}

	protected virtual void GetOffMainControlMount(OutMountArgs outMountArgs)
	{
	}

	protected virtual void GetOnMainControlMount(MountElementArgs mountElementArgs)
	{
	}

	protected virtual void ReplaceMount(MountElementArgs mountElementArgs)
	{
		if (!mountElementArgs.replacedMountData.replaced)
		{
			return;
		}
		m_entity.characterMovement.velocity = Vector3.zero;
		m_entity.state.globalData.gravityvelocity = Vector3.zero;
		m_entity.state.globalData.lastStateVelocity = Vector3.zero;
		BaseMountProperty mountProperty = m_entity.data.mountProperty;
		ReplacedMountData replacedMountData = mountElementArgs.replacedMountData;
		m_entity.data.characterControlProperty.swim = replacedMountData.swim;
		if (m_entity.data.controlProperty.currentMoveType == replacedMountData.moveType)
		{
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, replacedMountData.onGround);
			m_entity.data.animator.SetBool(AnimParamHash.Running, replacedMountData.run);
			m_entity.data.animator.SetBool(AnimParamHash.Swim, replacedMountData.swim);
			m_entity.Play(replacedMountData.animationName, -1, (float)replacedMountData.normalizedTime);
			m_entity.state.SetBool(m_entity.state.globalData.Run, replacedMountData.run);
			m_entity.state.SetBool(m_entity.state.globalData.Swim, replacedMountData.swim);
			m_entity.state.SetBool(m_entity.state.globalData.OnGround, replacedMountData.onGround);
			m_entity.state.ChangeState(replacedMountData.stateType);
		}
		else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, value: false);
			m_entity.data.animator.SetBool(AnimParamHash.Running, replacedMountData.run);
			m_entity.state.SetBool(m_entity.state.globalData.Run, replacedMountData.run);
			m_entity.state.ChangeState(replacedMountData.run ? EFsmStateType.Fly : EFsmStateType.FlyIdle);
			m_entity.Play(replacedMountData.run ? "FlyMove" : "FlyIdle");
			if (replacedMountData.moveType == ControlProperty.EMoveType.WaterSurface)
			{
				Vector3 position = m_entity.transform.position;
				position.y += mountProperty.changeFlyOffset;
				m_entity.SetPosition(position);
			}
		}
		else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Glide)
		{
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, value: false);
			m_entity.data.animator.SetBool(AnimParamHash.Running, replacedMountData.run);
			m_entity.state.SetBool(m_entity.state.globalData.Run, replacedMountData.run);
			m_entity.state.ChangeState(replacedMountData.run ? EFsmStateType.GlideMove : EFsmStateType.GlideIdle);
			m_entity.Play(replacedMountData.run ? "FlyMove_P" : "FlyIdle_P");
			if (replacedMountData.moveType == ControlProperty.EMoveType.WaterSurface)
			{
				Vector3 position2 = m_entity.transform.position;
				position2.y += mountProperty.changeFlyOffset;
				m_entity.SetPosition(position2);
			}
		}
		else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, replacedMountData.onGround);
			m_entity.data.animator.SetBool(AnimParamHash.Running, replacedMountData.run);
			m_entity.state.SetBool(m_entity.state.globalData.Run, replacedMountData.run);
			if (replacedMountData.onGround)
			{
				m_entity.state.ChangeState(replacedMountData.run ? EFsmStateType.Run : EFsmStateType.Idle);
				m_entity.Play(replacedMountData.run ? "Run_Mount" : "Idle_Mount");
			}
			else
			{
				m_entity.state.ChangeState(EFsmStateType.JumpLoop);
				m_entity.Play("Jump_Loop");
			}
		}
		else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
		{
			m_entity.data.animator.SetBool(AnimParamHash.Running, replacedMountData.run);
			m_entity.data.animator.SetBool(AnimParamHash.Swim, replacedMountData.swim);
			m_entity.state.SetBool(m_entity.state.globalData.Run, replacedMountData.run);
			m_entity.state.SetBool(m_entity.state.globalData.Swim, replacedMountData.swim);
			if (replacedMountData.swim)
			{
				m_entity.state.ChangeState(replacedMountData.run ? EFsmStateType.RunWater : EFsmStateType.IdleWater);
				m_entity.Play(replacedMountData.run ? "Run_Mount_W" : "Idle_Mount_W");
			}
			else
			{
				m_entity.state.ChangeState(EFsmStateType.JumpLoopW);
				m_entity.Play("Jump_Loop_W");
			}
		}
		else if (m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.HookAir)
		{
			m_entity.data.animator.SetBool(AnimParamHash.OnGround, value: false);
			m_entity.data.animator.SetBool(AnimParamHash.Running, replacedMountData.run);
			m_entity.state.SetBool(m_entity.state.globalData.Run, replacedMountData.run);
			m_entity.state.ChangeState(replacedMountData.run ? EFsmStateType.HookFly : EFsmStateType.HookFlyIdle);
			m_entity.Play(replacedMountData.run ? "FlyMove_H" : "FlyIdle_H");
			if (replacedMountData.moveType == ControlProperty.EMoveType.WaterSurface)
			{
				Vector3 position3 = m_entity.transform.position;
				position3.y += mountProperty.changeFlyOffset;
				m_entity.SetPosition(position3);
			}
		}
		ChangeMountStatus(m_entity.data.mountStatus, force: true);
		RiderCameraTacticsManager.SetSwitchPlayOffsetTime();
	}

	public void PlaySwitchMountEffect(bool show = true)
	{
		if (m_resetBornPosEffId != 0)
		{
			MediaPackUtility.MediaPackRemove(m_entity.BindHandle, m_resetBornPosEffId);
			m_resetBornPosEffId = 0;
		}
		m_entity.InvokeGraduallyFade(show, 0.6f);
		(m_entity.data.rider?.GetEntity<AliveEntity>())?.GraduallyFade(show, 0.6f);
		string petSwitchEnterEffectNameInBattle = BattleConfigManager.Data.petSwitchEnterEffectNameInBattle;
		m_resetBornPosEffId = MediaPackUtility.MediaPackPlay(petSwitchEnterEffectNameInBattle, m_entity.BindHandle, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.Local, "Hips", Vector3.zero, EEffectBindTarget.Self, isUseWorldEffectScale: true);
	}

	private void GetMainControlMountFly(MountFlyElementArgs flyArgs)
	{
		FlyChangeSet();
		SkillUtility.InvokeTriggerElement_MountMoveType(m_entity.MountEntityHandle, m_entity.MountEntityHandle, null, EElementTriggerEventType.ChangeMountMoveType, (int)m_entity.data.mountStatus, 2);
		m_entity.data.mountStatus = WorldMapPlayerMountStatusType.WmpmstFly;
		m_entity.data.controlProperty.currentMoveType = TranslateMoveType(WorldMapPlayerMountStatusType.WmpmstFly);
		if (flyArgs.isForce)
		{
			m_entity.Play("FlyIdle");
			m_entity.state.ForceChangeState(EFsmStateType.FlyIdle);
		}
		else
		{
			m_entity.state.SetTrigger(m_entity.state.globalData.TakeOff);
		}
	}

	private void GetMainControlMountGlide(MountFlyElementArgs flyArgs)
	{
		SkillUtility.InvokeTriggerElement_MountMoveType(m_entity.MountEntityHandle, m_entity.MountEntityHandle, null, EElementTriggerEventType.ChangeMountMoveType, (int)m_entity.data.mountStatus, 5);
		m_entity.data.mountStatus = WorldMapPlayerMountStatusType.WmpmstGlide;
		m_entity.data.controlProperty.currentMoveType = TranslateMoveType(WorldMapPlayerMountStatusType.WmpmstGlide);
		if (flyArgs.isForce)
		{
			m_entity.Play("FlyIdle_P");
			m_entity.state.SetBool(m_entity.state.globalData.Glide, v: true);
			m_entity.state.ForceChangeState(EFsmStateType.GlideIdle);
		}
	}
}

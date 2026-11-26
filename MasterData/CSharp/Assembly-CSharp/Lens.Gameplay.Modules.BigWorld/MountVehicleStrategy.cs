using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountVehicleStrategy : MountStrategy
{
	private Vector3 m_originVehicleScale = Vector3.one;

	private bool m_vehicleScaleApplied;

	public override void Initialize(MountEntity entity)
	{
		base.Initialize(entity);
	}

	public override void InitCom()
	{
		base.InitCom();
	}

	public override async UniTask InitSystem(CancellationToken? token = null)
	{
		base.InitSystem(token);
		await m_entity.AddSystem(ClassManager.Get<MountVehicleRenderSystem>(), token);
		await m_entity.AddSystem(ClassManager.Get<KiboCatchAimSystem_Vehicles>(), token);
	}

	protected override void GetOnMainControlMount(MountElementArgs mountElementArgs)
	{
		m_entity.InitMoveType();
		GlideParagliderStaminaInit();
		m_entity.data.readyCallback = mountElementArgs.readyCallback;
		m_entity.data.rideForce = mountElementArgs.isForce;
		m_entity.state.globalData.flyVerticalDir = 0;
		WorldMapPlayerMountStatusType worldMapPlayerMountStatusType = (WorldMapPlayerMountStatusType)mountElementArgs.mountStatus;
		if (Macro.IsBattleSimulator && m_entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Glide)
		{
			worldMapPlayerMountStatusType = WorldMapPlayerMountStatusType.WmpmstGlide;
		}
		if (m_entity.data.mountPoint == null)
		{
			string rideOnPoint = m_entity.data.mountControlConfig.rideOnPoint;
			m_entity.data.mountPoint = m_entity.model.GetTransform(rideOnPoint);
		}
		m_entity.data.controlProperty.currentMoveType = TranslateMoveType(worldMapPlayerMountStatusType);
		if (!m_entity.data.controlProperty.IsValidMoveType(m_entity.data.controlProperty.currentMoveType))
		{
			MJLog.LogError("[坐骑] configName:{0} InValidMountStatus:{1}", m_entity.data.configName, worldMapPlayerMountStatusType, ELogModule.PlayerUnit);
		}
		m_entity.data.mountStatus = worldMapPlayerMountStatusType;
		HeroEntity entity = m_entity.data.rider.GetEntity<HeroEntity>();
		entity.data.SetMountPetEntity(m_entity.BindHandle);
		SetSelfColliderActive(active: true);
		(m_entity.model as ICollider)?.GetAllCollider((Collider p, int colliderIndex) =>
		{
			CollisionManager.SetEntityForCollider(p, m_entity.data.rider);
		});
		if (m_entity.data.isMainControl)
		{
			entity.state.ChangeState(EFsmStateType.Ride);
			ForceEnterRide();
		}
		PlaySwitchMountEffect();
		ReplaceMount(mountElementArgs);
	}

	private void GlideParagliderStaminaInit()
	{
		VehicleData vehicleData = StoreManager.GetStore<MountStore>().GetVehicleData(m_entity.data.UUID);
		if (vehicleData != null && vehicleData.paragliderDismountTime > 0.0)
		{
			BaseMountProperty mountProperty = m_entity.data.mountProperty;
			float a = (float)((double)TimeManager.globalTime - vehicleData.paragliderDismountTime);
			float a2 = vehicleData.paragliderDismountStamina + mountProperty.paragliderStaminaRecover * Mathf.Max(a, 0f);
			a2 = Mathf.Min(a2, mountProperty.paragliderMaxStamina);
			m_entity.data.SetParagliderStamina(a2);
			vehicleData.paragliderDismountTime = 0.0;
		}
	}

	public override void AttachSaddle()
	{
		AliveEntity aliveEntity = m_entity.data.rider?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			MountVehicleProperty mountVehicleProperty = m_entity.data.mountProperty as MountVehicleProperty;
			aliveEntity.data.transform.localPosition = EntityManager.GetMountOffset(mountVehicleProperty.config.saddleOffsetbyRiderE);
			aliveEntity.data.transform.localRotation = Quaternion.identity;
			aliveEntity.characterMovement.rootTransform.localPosition = Vector3.zero;
		}
	}

	public override void LeaveRide()
	{
		base.LeaveRide();
	}

	public override void OnReset()
	{
		RestoreMountScale();
		base.OnReset();
	}

	protected override void GetOffMainControlMount(OutMountArgs outMountArgs)
	{
		m_entity.data.outCallback = outMountArgs.outCallback;
		m_entity.data.mountStatus = WorldMapPlayerMountStatusType.WmpmstDefault;
		if (outMountArgs.isForce)
		{
			DisVehicle();
			LeaveRide();
			return;
		}
		Entity entity = m_entity.data.rider?.entity;
		if (entity == null)
		{
			MJLog.LogError("[坐骑] GetOffMainControlMount rider is null", ELogModule.PlayerUnit);
			DisVehicle();
			LeaveRide();
			return;
		}
		CreateSwitchPlayerEffectArgs createSwitchPlayerEffectArgs = ClassManager.Get<CreateSwitchPlayerEffectArgs>();
		createSwitchPlayerEffectArgs.effectName = BattleConfigManager.Data.enterSkillSwitchEffectName;
		createSwitchPlayerEffectArgs.entityId = entity.data.entityId;
		createSwitchPlayerEffectArgs.effectTime = BattleConfigManager.Data.enterSkillSwitchEffectRemainTime;
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.CreateSwitchPlayerEffect, createSwitchPlayerEffectArgs);
		ClassManager.Free(createSwitchPlayerEffectArgs);
		float num = 0.6f;
		m_entity.PlaySolveEffectEx(num, 0f, show: false);
		DisVehicle();
		if (m_entity.data.isMainControl)
		{
			if (m_isMainContralRide)
			{
				RiderCameraTacticsManager.RideCameraReset(force: false);
			}
			m_isMainContralRide = false;
		}
		TimerMgr.instance.Once((float d) =>
		{
			LeaveRide();
		}, num);
	}

	private void DisVehicle()
	{
		HeroEntity heroEntity = m_entity.data.rider?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			heroEntity.SetPosition(m_entity.data.transform.position);
			RideOff();
			heroEntity.MarkAllManualUpdateSystemsDirty();
			m_entity.state.ForceChangeState(EFsmStateType.Leave);
			heroEntity.data.animator.Play("Idle");
			heroEntity.state.lockState = false;
			heroEntity.state.SetTrigger(heroEntity.state.globalData.Idle);
			heroEntity.state.lockState = true;
			heroEntity.data.SetMountPetEntity(null);
		}
	}

	public override void EnterRideSetRider()
	{
		ApplyVehicleScaleByRider();
		base.EnterRideSetRider();
	}

	private void ApplyVehicleScaleByRider()
	{
		RestoreMountScale();
		if (m_entity.data.rider?.GetEntity<AliveEntity>() != null)
		{
			Transform rawTransform = m_entity.data.transform.GetRawTransform();
			if (!(rawTransform == null))
			{
				MountVehicleProperty mountVehicleProperty = m_entity.data.mountProperty as MountVehicleProperty;
				m_originVehicleScale = rawTransform.localScale;
				m_vehicleScaleApplied = SetVehicleScale(Vector3.Scale(m_originVehicleScale, EntityManager.GetMountScale(mountVehicleProperty.config.scalebyRiderE)));
			}
		}
	}

	public override void RestoreMountScale()
	{
		if (m_vehicleScaleApplied)
		{
			SetVehicleScale(m_originVehicleScale);
		}
		m_originVehicleScale = Vector3.one;
		m_vehicleScaleApplied = false;
	}

	private bool SetVehicleScale(Vector3 scale)
	{
		Transform transform = m_entity?.data?.transform?.GetRawTransform();
		if (transform == null)
		{
			return false;
		}
		Transform transform2 = m_entity.data.rider?.GetEntity<AliveEntity>()?.data?.transform?.GetRawTransform();
		if (transform2 == null || !transform2.IsChildOf(transform))
		{
			m_entity.SetScale(scale);
			return true;
		}
		Transform parent = transform2.parent;
		transform2.SetParent(null, worldPositionStays: true);
		m_entity.SetScale(scale);
		transform2.SetParent(parent, worldPositionStays: true);
		return true;
	}

	public override void RideOffSetRider()
	{
		base.RideOffSetRider();
	}

	public override void ForceEnterRide()
	{
		base.ForceEnterRide();
	}

	protected override void ReplaceMount(MountElementArgs mountElementArgs)
	{
		base.ReplaceMount(mountElementArgs);
	}

	public override void OnPlayRiderSync(string stateName, int layerIndex, float normalizedTime)
	{
		if (m_entity.data.rider == null)
		{
			return;
		}
		List<MountActionState> mountActionStateList = m_entity.data.mountControlConfig.mountActionStateList;
		if (mountActionStateList == null || mountActionStateList.Count == 0)
		{
			mountActionStateList = BattleConfigManager.GetCharacterCommonControlConfig().mountActionStateList;
		}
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

	public override void OnStateChange(int layer, StateNotifyType type, string name)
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
		List<MountActionState> mountActionStateList = m_entity.data.mountControlConfig.mountActionStateList;
		if (mountActionStateList == null || mountActionStateList.Count == 0)
		{
			mountActionStateList = BattleConfigManager.GetCharacterCommonControlConfig().mountActionStateList;
		}
		for (int i = 0; i < mountActionStateList.Count; i++)
		{
			MountActionState mountActionState = mountActionStateList.get_Item(i);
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

	protected override void SetRiderAnimatorStateModel()
	{
		StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
		MountVehicleProperty mountVehicleProperty = m_entity.data.mountProperty as MountVehicleProperty;
		Dictionary<int, int> riderAnimatorModeType = mountVehicleProperty.config.riderAnimatorModeType;
		for (int i = 0; i < mountVehicleProperty.moveType.Count; i++)
		{
			int num = riderAnimatorModeType.get_Item(mountVehicleProperty.moveType.get_Item(i));
			stateModeTypeMask = (StateModeTypeMask)((ulong)stateModeTypeMask | (ulong)(1L << num));
		}
		AnimatorControllerManager.SetPriority(m_entity.data.rider.entity.data.controllerHash, m_entity.data.rider.entity.data.entityId, stateModeTypeMask);
		AnimatorTimelineAddStateMode(stateModeTypeMask);
	}

	protected override void UnSetRiderAnimatorStateModel()
	{
		Entity entity = m_entity.data.rider.entity;
		AnimatorControllerManager.UnsetPriority(entity.data.controllerHash, entity.data.entityId, StateModeTypeMask.HeroChairSitting | StateModeTypeMask.HeroVehicleHook | StateModeTypeMask.HeroFlatSeat);
	}
}

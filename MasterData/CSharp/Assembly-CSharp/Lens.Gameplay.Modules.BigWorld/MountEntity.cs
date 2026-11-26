using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountEntity : AliveEntity
{
	public new MountData data;

	public new MountHandler handler;

	private bool isShow = true;

	private EntityHandle m_mountEntity;

	private MountStrategy m_strategy;

	public override string className => "MountEntity";

	public EffectPool.EffectHandleRef m_outLineEffect { get; set; }

	public EntityHandle MountEntityHandle => m_mountEntity;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as MountData;
		InitStrategy();
		this.handler = (MountHandler)handler;
		base.Ctor(data, handler);
	}

	private void InitStrategy()
	{
		if (data.createMountData.mountType == EMountType.Kibo)
		{
			m_strategy = ClassManager.Get<MountPetStrategy>();
		}
		else if (data.createMountData.mountType == EMountType.Vehicle)
		{
			m_strategy = ClassManager.Get<MountVehicleStrategy>();
		}
		m_strategy.Initialize(this);
	}

	public override void OnReset()
	{
		if (data != null && data.entityType == EEntityType.Mount && data.outCallback != null)
		{
			DismountCheck();
		}
		ClassManager.Free(m_strategy);
		ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
		if (m_outLineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_outLineEffect, -1);
			m_outLineEffect = default;
		}
		isShow = true;
		(GetPlayer()?.GetEntity<PlayerEntity>())?.RemoveControllable(m_mountEntity);
		base.OnReset();
		data = null;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		m_mountEntity = bindHandle;
		InitMoveType();
		m_strategy.RefreshFlashParam(data.createMountData.flashParam);
		ServiceProxy.Instance.Get<AttributeService>().RegisterEntityWatchers(_bindHandle);
		if (data.entityType == EEntityType.Mount && data.isMainControl)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.RefreshForbidFlyArea, m_strategy.OnFlyForbid);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.GetModelPath().GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		await base.InitCom(_token);
		BiologyAvatar obj = model?.Get<BiologyAvatar>();
		int priority = (int)AssetLoadPriority.GetPriority(data.isMainControl ? "Battle_Mount_Model" : "Battle_OtherMount_Model");
		obj?.SetAssetLoadPriority(priority);
		InitRVOController();
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		m_strategy.InitCom();
	}

	public override void SetAnimatorInfo()
	{
		data.animator.cullingMode = AnimatorCullingMode.CullCompletely;
		data.animator.SetOverrideTypeId(0);
		data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		data.animator.useLod = false;
		handler.animatorStateChangeHandler.Add(m_strategy.OnStateChange);
	}

	public bool IsStayType(EHeroPetStayType entityStateType)
	{
		if (data.aliveProperty.hp <= 0f)
		{
			return false;
		}
		switch (entityStateType)
		{
		case EHeroPetStayType.Control:
		case EHeroPetStayType.Stay:
			return _bindHandle == EntityManager.ControllingHeroEntity;
		case EHeroPetStayType.NotControl:
		case EHeroPetStayType.NotStay:
			return _bindHandle != EntityManager.ControllingHeroEntity;
		default:
			return false;
		}
	}

	protected override EntityHandle GetCollierEntityHandle()
	{
		if (data.entityType != EEntityType.Mount)
		{
			return _bindHandle;
		}
		return data.rider;
	}

	protected override void InitCollider(ICollider modelCollider)
	{
		List<float> mountColliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(data.unitConfig.id).mountColliderList;
		if (mountColliderList != null && mountColliderList.Count == 4)
		{
			CapsuleCollider componentInChildren = model.gameObject.GetComponentInChildren<CapsuleCollider>();
			componentInChildren.radius = mountColliderList.get_Item(2);
			float num = (componentInChildren.height = Mathf.Max(mountColliderList.get_Item(3), componentInChildren.radius * 2f + 0.2f));
			Vector3 center = componentInChildren.center;
			center.z = mountColliderList.get_Item(1);
			center.y = num / 2f;
			componentInChildren.center = center;
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await InitMountSystem(_token);
		await AddSystem(ClassManager.Get<MountVoiceSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionProbeSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
	}

	private async UniTask InitMountSystem(CancellationToken? _token = null)
	{
		data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		await AddSystem(ClassManager.Get<MountDodgeSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<FXRandomSystem>(), _token);
		await AddSkillSystem(_token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<MountControlSystem>(), _token);
		await AddSystem(ClassManager.Get<WaterEffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<SwimSystem>(), _token);
		await AddSystem(ClassManager.Get<NormalIKSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<AirWallRepatriateSystem>(), _token);
		await m_strategy.InitSystem(_token);
	}

	public override void OnLateUpdate()
	{
		if (data.isMainControl || !data.controlProperty.background)
		{
			base.OnLateUpdate();
		}
	}

	public override void Execute(IElement element)
	{
		PrepareElementAttacker(element);
		if (handler.customElementExecuteRuleHandler != null)
		{
			if (!handler.customElementExecuteRuleHandler(element))
			{
				ClassManager.Free(element);
				return;
			}
		}
		else if (element.affectedEntityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(data.entityType, element.affectedEntityType))
		{
			ClassManager.Free(element);
			return;
		}
		DispatchExecuteToSystems(element);
	}

	public override void SetActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		data.rider?.GetEntity<AliveEntity>()?.SetActive(active, EntityVisibleData.EEntityVisibleSourceType.PetControlHero, EEffectHiddenType.PetControlHidden, priority, operaCount);
		base.SetActive(active, sourceType, hiddenType, priority, operaCount);
	}

	public override void SetObjActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		data.rider?.GetEntity<AliveEntity>()?.SetObjActive(active, EntityVisibleData.EEntityVisibleSourceType.PetControlHero, EEffectHiddenType.PetControlHidden, priority, operaCount);
		base.SetObjActive(active, sourceType, hiddenType, priority, operaCount);
	}

	public override void SetColliderActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType = EntityVisibleData.EEntityVisibleSourceType.None, int priority = 0, int operaCount = 1)
	{
		data.rider?.GetEntity<AliveEntity>()?.SetColliderActive(active, EntityVisibleData.EEntityVisibleSourceType.PetControlHero, priority, operaCount);
		base.SetColliderActive(active, sourceType, priority, operaCount);
	}

	public override void DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
		m_strategy.HandleDispatchEventL2C(type, args);
	}

	public Fsm GetFsm()
	{
		return m_strategy.state;
	}

	public Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator GetAnimator()
	{
		return m_strategy.animator;
	}

	public override void Play(string stateName, int layerIndex = -1, float normalizedTime = float.NegativeInfinity, bool checkSameState = true)
	{
		m_strategy.OnPlayRiderSync(stateName, layerIndex, normalizedTime);
		base.Play(stateName, layerIndex, normalizedTime, checkSameState);
	}

	public override void SetMovementControlType(EMovementDirectionType type)
	{
		m_strategy.HandleSetMovementControlType(type);
	}

	public override void UpdateStateParameter_RemoteControlled()
	{
		m_strategy.UpdateRemoteControlled();
	}

	public override void UpdateStateParameter_localControlled()
	{
		m_strategy.UpdateLocalControlled();
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType == ESyncServerDataType.EntityLevel)
		{
			SyncLevelData syncLevelData = serverData as SyncLevelData;
			data.SetLevel(syncLevelData.level);
			handler.onLevalChangeHandler.Invoke(syncLevelData.level);
		}
	}

	public void SetHeroEntity(EntityHandle heroEntityHandle)
	{
		m_strategy.SetHeroEntity(heroEntityHandle);
	}

	public void FlyChangeSet()
	{
		m_strategy.FlyChangeSet();
	}

	public void ChangeMountStatus(WorldMapPlayerMountStatusType mountStatus, bool force = false)
	{
		m_strategy.ChangeMountStatus(mountStatus, force);
	}

	public void DismountCheck()
	{
		m_strategy.DismountCheck();
	}

	public void PlaySolveEffectEx(float solveTime, float delaySolveTime, bool show)
	{
		m_strategy.PlaySolveEffectEx(solveTime, delaySolveTime, show);
	}

	public void EnterRide()
	{
		m_strategy.EnterRide();
	}

	public void AttachSaddle()
	{
		m_strategy.AttachSaddle();
	}

	public void RestoreMountScale()
	{
		m_strategy.RestoreMountScale();
	}

	public void PlaySwitchMountEffect(bool show)
	{
		m_strategy.PlaySwitchMountEffect(show);
	}

	public void EnterRideSetRider()
	{
		m_strategy.EnterRideSetRider();
	}

	public void RideOffSetRider()
	{
		m_strategy.RideOffSetRider();
	}

	public void RideOff()
	{
		m_strategy.RideOff();
	}

	public void LeaveRide()
	{
		m_strategy.LeaveRide();
	}

	public void ReplaceLeaveMount(MountEntity next, WorldMapPlayerMountStatusType mountStatusType)
	{
		m_strategy.ReplaceLeaveMount(next, mountStatusType);
	}

	public void ForceEnterRide()
	{
		m_strategy.ForceEnterRide();
	}

	public void SetSelfColliderActive(bool active)
	{
		m_strategy.SetSelfColliderActive(active);
	}

	public void PlayerStateChangeEvent(EExternalEventType eventType, MountStateChangeEventArgs args = null)
	{
		m_strategy.PlayerStateChangeEvent(eventType, args);
	}

	public void BaseSetObjActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		base.SetObjActive(active, sourceType, hiddenType, priority, operaCount);
	}

	public void InvokePlaySolveEffect(float solveTime, float delaySolveTime, bool show, Action callback)
	{
		PlaySolveEffect(solveTime, delaySolveTime, show, callback);
	}

	public void InvokeGraduallyFade(bool fadeIn, float duration)
	{
		GraduallyFade(fadeIn, duration);
	}
}

using System;
using System.Collections.Generic;
using CSnap.CPURaster;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using KinematicCharacterController;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using cfg.common;

namespace CSnap.Client;

public class InteractEntityActor4Client : TPSBaseEntityActorClient, IAudioHandler, IBeAttackAble, ICharacterControllerProxy, IColliderDetail, ICPURasterDynamicOccludee, IDepthTest, IInteractHandlerGetter, IMoverController, IStrongHold, IViewExtend, IGameObjectOperate
{
	[Flags]
	public enum eStrongHoldStat : short
	{
		Normal = 0,
		Active = 1,
		Complete = 2,
		ShutDown = 4
	}

	public AkGameObj AkGameObj;

	private IAttackableInteract _attackableInteractImplementation;

	private InteractExplodeBarrelHudLogicSocket m_hudLogicSocket;

	private bool _cpuRasterTestResult = true;

	private CombatActorInteract mCombatActor;

	public IInteractHandler InteractHandler;

	public PhysicsMover PhysicsMover;

	private eStrongHoldStat m_strongHoldStat;

	private GameObject mObj;

	private Transform mTrans;

	private PoolService mPoolService;

	private GameObject mCheckGameObject;

	private Animator mAnimator;

	private bool mPrefabSilence;

	private Action<GameObject, object> _afterLoadAssetFunc;

	private IRecycleObject _recycleObject;

	private MeshRenderer[] _meshRenderers;

	private bool _hasInitCheckGameObject;

	private string _assetPath;

	private string _waitToPlayAnim;

	private InteractExplodeBarrelHudLogicSocket m_HudLogicSocket
	{
		get
		{
			if (m_hudLogicSocket == null)
			{
				foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
				{
					if (actorLogicSocket is InteractExplodeBarrelHudLogicSocket hudLogicSocket)
					{
						m_hudLogicSocket = hudLogicSocket;
						break;
					}
				}
			}
			return m_hudLogicSocket;
		}
	}

	public Unity.Mathematics.float4x4 LocalToWorldMatrix
	{
		get
		{
			if (!_hasInitCheckGameObject)
			{
				return Unity.Mathematics.float4x4.identity;
			}
			return mCheckGameObject.transform.localToWorldMatrix;
		}
	}

	public string AssetPath => _assetPath;

	public int InstanceId => gameObject.GetInstanceID();

	public bool IsRegisterInCPURaster { get; set; }

	public int CullingMode => -1;

	public bool DepthTestResult
	{
		get
		{
			return _cpuRasterTestResult;
		}
		set
		{
			if (_cpuRasterTestResult != value)
			{
				_cpuRasterTestResult = value;
				SetVisibleStateDirty();
			}
		}
	}

	protected CombatActorInteract RealCombatActor => mCombatActor;

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		InitInteractHandler();
		InitCheckGameObject();
		InitPhysicsMover();
		InitStrongHold();
		InitComponentCallBacks();
		IMessageSystem messageSystem = world?.GetService<IMessageSystem>("MessageService");
		if (RealCombatActor.GetInstanceXls().ShowMap > 0)
		{
			messageSystem.DoBroadCast(6510u, ownerEntity.ID);
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.Portal))
		{
			messageSystem.DoBroadCast(6504u, ownerEntity.ID);
		}
		else if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.StrongHold))
		{
			messageSystem.DoBroadCast(7900u, ownerEntity.ID);
		}
		else if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.BigDragonArea) || RealCombatActor.CheckSubLogicType(EInteractTypeEnum.DragonArea))
		{
			messageSystem.DoBroadCast(7910u, ownerEntity.ID);
		}
	}

	private void InitComponentCallBacks()
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		component.OnRep_WaitInputList.AddOnRepListener(OnWaitInputListChange);
		component.OnRep_HandleStateId.AddOnRepListener(OnHandleStateChange);
		component.OnRep_FillItemList.AddOnRepListener(OnFillItemListChange);
		OwnerEntity.GetComponent<BoundaryListenerComponent, Game>().OnRep_InBoundaryList.AddOnRepListener(OnInBoundaryListChange);
		StrongHoldStateComponent component2 = OwnerEntity.GetComponent<StrongHoldStateComponent, Game>();
		if (component2 != null)
		{
			component2.OnRep_CurState.AddOnRepListener(OnStrongHoldStateChange);
			component2.OnRep_ShutDownTime.AddOnRepListener(OnShutDownCountChange);
		}
	}

	private void ClearComponentCallBacks()
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		component.OnRep_WaitInputList.RemoveOnRepListener(OnWaitInputListChange);
		component.OnRep_HandleStateId.RemoveOnRepListener(OnHandleStateChange);
		component.OnRep_FillItemList.RemoveOnRepListener(OnFillItemListChange);
		OwnerEntity.GetComponent<BoundaryListenerComponent, Game>().OnRep_InBoundaryList.RemoveOnRepListener(OnInBoundaryListChange);
		StrongHoldStateComponent component2 = OwnerEntity.GetComponent<StrongHoldStateComponent, Game>();
		if (component2 != null)
		{
			component2.OnRep_CurState.RemoveOnRepListener(OnStrongHoldStateChange);
			component2.OnRep_ShutDownTime.RemoveOnRepListener(OnShutDownCountChange);
		}
	}

	private void OnHandleStateChange(int oldvalue, int newvalue)
	{
		InteractHandleState interactHandleState = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractHandleState.Get(oldvalue);
		if (interactHandleState != null)
		{
			GetInteractHandler().OnHandleStateExit(interactHandleState, World.CommandFrameTime);
		}
		InteractHandleState interactHandleState2 = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractHandleState.Get(newvalue);
		if (interactHandleState2 != null)
		{
			GetInteractHandler().OnHandleStateEnter(interactHandleState2, World.CommandFrameTime, oldvalue);
		}
	}

	private void OnWaitInputListChange(VersionList<uint> oldvalue, VersionList<uint> newvalue)
	{
		uint localRoleEntityId = World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		SwitchHandleInputUI(newvalue.Contains(localRoleEntityId), _isHandling: true);
	}

	private void OnFillItemListChange(VersionList<int> oldvalue, VersionList<int> newvalue)
	{
		Signals.Get<InteractFillItemChangeSignal>().Dispatch(OwnerEntity.ID);
	}

	public void OnInBoundaryListChange(VersionList<uint> _oldvalue, VersionList<uint> _newvalue)
	{
		if (OwnerEntity == null)
		{
			return;
		}
		string eventName = OwnerEntity.GetComponent<InteractNetDataComponent>().EventName;
		Signals.Get<CheckDirectionCondition>().Dispatch(_newvalue, eventName);
		uint? num = World.GetSingletonComponent<FastToolComponent>(createNew: false)?.LocalRoleEntityId;
		BoundaryListenerComponent component = OwnerEntity.GetComponent<BoundaryListenerComponent>();
		bool flag = num.HasValue && component.StayEntitySet.Contains(num.Value);
		component.StayEntitySet.Clear();
		foreach (uint item in _newvalue)
		{
			component.StayEntitySet.Add(item);
		}
		bool flag2 = num.HasValue && component.StayEntitySet.Contains(num.Value);
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.StrongHold))
		{
			if (flag && !flag2)
			{
				OnLocalRoleExitStrongHold();
			}
			else if (!flag & flag2)
			{
				OnLocalRoleEnterStrongHold();
			}
		}
		else if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.DragonArea) || RealCombatActor.CheckSubLogicType(EInteractTypeEnum.BigDragonArea))
		{
			Signals.Get<DragonAreaBoundryChange>().Dispatch(OwnerEntity.ID);
		}
	}

	private void OnShutDownCountChange(float _oldValue, float _newValue)
	{
		if (_oldValue > 0f && _newValue < 0f)
		{
			CloseShutDown();
		}
		else if (_oldValue < 0f && _newValue > 0f)
		{
			OpenShutDown();
		}
	}

	private void OnStrongHoldStateChange(EStrongHoldStateEnum _oldState, EStrongHoldStateEnum _newState)
	{
		OnStrongHoldStateChange(_newState);
	}

	private void UnRegisterLifeCount()
	{
		if (LevelUtils.ChecKWorldValid(World))
		{
			World.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false)?.RemoveLifeCountData(OwnerEntity.ID);
		}
	}

	protected override void OnShutdown()
	{
		if (RealCombatActor == null)
		{
			return;
		}
		if (GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		ClearComponentCallBacks();
		UnRegisterLifeCount();
		if (LevelUtils.ChecKWorldValid(World))
		{
			IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
			if (RealCombatActor.GetInstanceXls().ShowMap > 0)
			{
				service?.DoBroadCast(6513u, OwnerEntity.ID);
			}
			if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.Portal))
			{
				service.DoBroadCast(6505u, OwnerEntity.ID);
			}
			else if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.StrongHold))
			{
				service.DoBroadCast(7901u, OwnerEntity.ID);
			}
			else if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.BigDragonArea) || RealCombatActor.CheckSubLogicType(EInteractTypeEnum.DragonArea))
			{
				service.DoBroadCast(7911u, OwnerEntity.ID);
			}
			Signals.Get<RemoveInteractWaitInputSignal>().Dispatch(OwnerEntity.ID);
			if (!RealCombatActor.CheckDeadExcuted())
			{
				GetInteractHandler().OnExcuteDeath(_forceDestroy: true, World.CommandFrameTime);
			}
		}
		GetInteractHandler().OnHandleStateExit(RealCombatActor.GetHandleStateXls(), World.CommandFrameTime);
		ShutDownStrongHold();
		ShutDownMoverController();
		ShutDownCheckGameObject();
		OnShutDown_Handler();
	}

	public GameObject GetAkGameObj()
	{
		return null;
	}

	public override void OnTakenDamageActor(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
		if (PawnUtil.IsAlive(OwnerEntity) && m_HudLogicSocket != null)
		{
			m_HudLogicSocket.OnTakenDamage();
		}
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		if (m_HudLogicSocket != null)
		{
			m_HudLogicSocket.OnKilled();
		}
	}

	public override void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo)
	{
	}

	public override void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo)
	{
	}

	public override bool SingleLineCheckDetails(World world, uint detailEntityID, CSnap.Math.float3 startTrace, CSnap.Math.float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		return false;
	}

	public override bool MultiLineCheckDetails(World world, uint detailEntityID, CSnap.Math.float3 startTrace, CSnap.Math.float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		return false;
	}

	public new void SetRotationEuler(CSnap.Math.float3 rotation)
	{
		SetRotation(rotation.ToQuaternion().ToQuaternion());
	}

	public override void SetPosition(CSnap.Math.float3 position)
	{
		TransformPositionComponent component = OwnerEntity.GetComponent<TransformPositionComponent, Game>();
		if (component != null)
		{
			component.LogicPosition = position;
			OwnerEntity.ModifyComponent<TransformPositionComponent>(1);
		}
		base.SetPosition(position);
	}

	public override void SetRotation(CSnap.Math.quaternion rotation)
	{
		TransformRotationComponent component = OwnerEntity.GetComponent<TransformRotationComponent, Game>();
		if (component != null)
		{
			component.LogicRotation = rotation.ToEular();
		}
		base.SetRotation(rotation);
	}

	public new void SetEnable(bool isEnable)
	{
	}

	public new CSnap.Math.float3 GetPosition()
	{
		return transform.position.ToFloat3();
	}

	public new CSnap.Math.float3 GetRotationEuler()
	{
		return transform.rotation.eulerAngles.ToFloat3();
	}

	public new CSnap.Math.quaternion GetRotation()
	{
		return transform.rotation.ToQuaternion();
	}

	public void SetCharacterKccEnable(bool isEnable, uint delayFrame = 0u)
	{
	}

	public virtual void ForceSetKccPosition(CSnap.Math.float3 _pos)
	{
	}

	public float GetHeight()
	{
		if (mCombatActor == null)
		{
			return 0f;
		}
		if (mCombatActor.GetInstanceXls() == null)
		{
			return 0f;
		}
		return mCombatActor.GetInstanceXls().Height;
	}

	public float GetRadius()
	{
		return 1f;
	}

	public void ResetCPURasterState()
	{
		_cpuRasterTestResult = true;
		SetAllRendererForceRenderingOff(!_cpuRasterTestResult);
	}

	public IInteractHandler GetInteractHandler()
	{
		return InteractHandler;
	}

	private void InitInteractHandler()
	{
		mCombatActor = PawnUtil.GetCombatActor<CombatActorInteract>(OwnerEntity);
		InteractHandler = new InteractEntityActor4Common();
		(InteractHandler as InteractEntityActor4Common).InitInteractHandler(World, RealCombatActor, OwnerEntity, this);
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<InteractCommonParam_HandleEvent>(31004u, OwnerEntity.ID, OnCommonInteractHandleEvent);
		service.AddListenerCB<InteractCommonParam_InteractUI>(31005u, OwnerEntity.ID, SwitchStateHandleSuccessCallBack);
		service.AddListenerCB<float>(31008u, OwnerEntity.ID, HandlingTeamUIData);
	}

	private void OnShutDown_Handler()
	{
		if (LevelUtils.ChecKWorldValid(World))
		{
			IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
			service.RemoveListenerCB<InteractCommonParam_InteractUI>(31005u, OwnerEntity.ID, SwitchStateHandleSuccessCallBack);
			service.RemoveListenerCB<InteractCommonParam_HandleEvent>(31004u, OwnerEntity.ID, OnCommonInteractHandleEvent);
			service.RemoveListenerCB<float>(31008u, OwnerEntity.ID, HandlingTeamUIData);
		}
		(InteractHandler as InteractEntityActor4Common).OnShutDown_Handler();
		InteractHandler = null;
	}

	private void OnCommonInteractHandleEvent(InteractCommonParam_HandleEvent _handleEventParam)
	{
		InteractHandleState handleStateXls = _handleEventParam.HandleStateXls;
		float startTime = _handleEventParam.StartTime;
		float handleTime = _handleEventParam.HandleTime;
		float speed = _handleEventParam.Speed;
		float currentProgress = _handleEventParam.CurrentProgress;
		switch (_handleEventParam.EventNotifyType)
		{
		case EInteractHanlingEventNotifyType.Triggered:
			if (handleTime > 0f)
			{
				SwitchHandlingUI(handleStateXls.HandleUIType, startTime, currentProgress, handleTime, speed, _isOpen: true);
				if (handleStateXls.HandleStopType.Contains(4))
				{
					SwitchHandleInputUI(_isOpen: false, _isHandling: false);
					SwitchHandleInputUI(_isOpen: true, _isHandling: false);
				}
			}
			break;
		case EInteractHanlingEventNotifyType.Interrupt:
			SwitchHandlingUI(handleStateXls.HandleUIType, startTime, currentProgress, handleTime, speed, _isOpen: false);
			if (handleStateXls.HandleStopType.Contains(4))
			{
				SwitchHandleInputUI(_isOpen: false, _isHandling: false);
				SwitchHandleInputUI(_isOpen: true, _isHandling: true);
			}
			break;
		case EInteractHanlingEventNotifyType.Succeed:
			if (handleTime > 0f)
			{
				SwitchHandlingUI(handleStateXls.HandleUIType, startTime, currentProgress, handleTime, speed, _isOpen: false);
				if (handleStateXls.HandleStopType.Contains(4))
				{
					SwitchHandleInputUI(_isOpen: false, _isHandling: false);
				}
			}
			if (handleStateXls.HandleSuccessT > 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(handleStateXls.HandleSuccessT);
			}
			break;
		}
	}

	protected void SwitchHandleInputUI(bool _isOpen, bool _isHandling)
	{
		if (_isOpen)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("InteractivePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("InteractivePanelController", "InGameWindowController");
			}
			Signals.Get<AddInteractWaitInputSignal>().Dispatch(OwnerEntity.ID, mCombatActor.GetHandleStateXls().Id, _isHandling);
		}
		else
		{
			Signals.Get<RemoveInteractWaitInputSignal>().Dispatch(OwnerEntity.ID);
		}
	}

	public void SwitchHandlingUI(int _id, float _startTime, float _currentProgress, float _totalTime, float _speed, bool _isOpen)
	{
		switch (_id)
		{
		case 2:
			if (_isOpen)
			{
				if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RescueInProgressPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("RescueInProgressPanelController");
				}
				Signals.Get<InteractRescueTimeSignal>().Dispatch(new InteractRescueTimeData
				{
					ownerEntityId = OwnerEntity.ID,
					startTime = _startTime,
					totalTime = _totalTime,
					speed = _speed
				});
			}
			else if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RescueInProgressPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("RescueInProgressPanelController");
			}
			break;
		case 4:
		case 5:
			if (_isOpen)
			{
				if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("WatchingRescuedPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("WatchingRescuedPanelController");
				}
				LocalizationManager.Instance.TryGetLanguage(19005uL, out var value);
				Signals.Get<InteractProgressSliderSignal>().Dispatch(new InteractProgressData
				{
					EntityId = OwnerEntity.ID,
					Text = value,
					TotalTime = _totalTime,
					StartTime = _startTime,
					CurrentProgress = _currentProgress,
					Speed = _speed,
					FillColor = new Color(1f, 0.96f, 0.37f, 1f),
					HandleType = EInteractHandleUIEnum.MultiHandleProgress
				});
			}
			else
			{
				Signals.Get<InteractProgressSliderHideSignal>().Dispatch();
			}
			break;
		case 6:
			if (_isOpen)
			{
				if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("WatchingRescuedPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("WatchingRescuedPanelController");
				}
				LocalizationManager.Instance.TryGetLanguage(19018uL, out var value2);
				Signals.Get<InteractProgressSliderSignal>().Dispatch(new InteractProgressData
				{
					EntityId = OwnerEntity.ID,
					Text = value2,
					TotalTime = _totalTime,
					StartTime = _startTime,
					CurrentProgress = _currentProgress,
					Speed = _speed,
					HandleType = EInteractHandleUIEnum.Teleport
				});
			}
			else
			{
				Signals.Get<InteractProgressSliderHideSignal>().Dispatch();
			}
			break;
		case 3:
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("InteractBtnHudPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractBtnHudPanelController");
			}
			if (_isOpen)
			{
				InteractBtnHudOpenParam oneObject = CommonObjectPool.Instance().GetOneObject<InteractBtnHudOpenParam>();
				oneObject.DataType = EInteractBtnHudDataType.TreasureBox;
				MonoSingleton<UIViewManager>.Instance.OpenScreen("InteractBtnHudPanelController", oneObject);
				Signals.Get<InteractFillItemChangeSignal>().Dispatch(OwnerEntity.ID);
			}
			break;
		case 1:
			break;
		}
	}

	public void SwitchStateHandleSuccessCallBack(InteractCommonParam_InteractUI _param)
	{
		switch (_param.UIId)
		{
		case 1:
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("InteractBtnHudPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractBtnHudPanelController");
			}
			InteractBtnHudOpenParam oneObject = CommonObjectPool.Instance().GetOneObject<InteractBtnHudOpenParam>();
			oneObject.DataType = EInteractBtnHudDataType.DriftPlatformCtrl;
			oneObject.EntityId = OwnerEntity.ID;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("InteractBtnHudPanelController", oneObject);
			break;
		}
		case 2:
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("InteractBtnHudPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractBtnHudPanelController");
			}
			InteractBtnHudOpenParam oneObject = CommonObjectPool.Instance().GetOneObject<InteractBtnHudOpenParam>();
			oneObject.DataType = EInteractBtnHudDataType.DriftPlatformCall;
			oneObject.EntityId = OwnerEntity.ID;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("InteractBtnHudPanelController", oneObject);
			break;
		}
		}
	}

	public void HandlingTeamUIData(float _speed)
	{
		Signals.Get<InteractProgressRefreshSpeedSignal>().Dispatch(OwnerEntity.ID, _speed);
	}

	public bool UICheckAttachHandleableRequired(Entity _handleCollector)
	{
		if (UICheckHandleItemEnough_Player(_handleCollector) && UICheckHandleItemEnough_Team(_handleCollector) && UICheckHandleTeamScoreEnough(_handleCollector))
		{
			return UICheckHandlePassiveEnough(_handleCollector);
		}
		return false;
	}

	public bool UICheckHandleItemEnough_Player(Entity _handleCollector)
	{
		if (RealCombatActor == null)
		{
			return false;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		bool flag = RealCombatActor.CheckHandleable_PlayerItemRequired(_handleCollector, list);
		if (!flag)
		{
			for (int i = 0; i < list.Count && i + 2 < list.Count; i += 3)
			{
				int num = list.get_Item(i + 2);
				if (num > 0 && LocalizationManager.Instance.TryGetLanguage((ulong)list.get_Item(i), out var value))
				{
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(num, value, list.get_Item(i + 1));
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		return flag;
	}

	public bool UICheckHandleItemEnough_Team(Entity _handleCollector)
	{
		if (RealCombatActor == null)
		{
			return false;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		bool flag = RealCombatActor.CheckHandleable_TeamItemRequired(_handleCollector, list);
		if (!flag)
		{
			for (int i = 0; i < list.Count && i + 2 < list.Count; i += 3)
			{
				int num = list.get_Item(i + 2);
				if (num > 0 && LocalizationManager.Instance.TryGetLanguage((ulong)list.get_Item(i), out var value))
				{
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(num, value, list.get_Item(i + 1));
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		return flag;
	}

	public bool UICheckHandleTeamScoreEnough(Entity _handleCollector)
	{
		if (RealCombatActor == null)
		{
			return false;
		}
		if (RealCombatActor.CheckHandleable_TeamScore(_handleCollector))
		{
			return true;
		}
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent>();
		MonoSingleton<UIViewManager>.Instance.ShowBroadCast(component.HandleTeamScoreTipsId, component.HandleTeamScoreRequired);
		return false;
	}

	public bool UICheckHandlePassiveEnough(Entity _handleCollector)
	{
		if (RealCombatActor == null)
		{
			return false;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		bool flag = RealCombatActor.CheckHandleable_PlayerPassiveSkill(_handleCollector, list);
		if (!flag)
		{
			for (int i = 0; i < list.Count && i + 1 < list.Count; i += 2)
			{
				int num = list.get_Item(i + 1);
				if (num > 0 && LocalizationManager.Instance.TryGetLanguage((ulong)list.get_Item(i), out var value))
				{
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(num, value);
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		return flag;
	}

	public bool CheckSubLogicType(EInteractTypeEnum type)
	{
		return RealCombatActor.CheckSubLogicType(type);
	}

	private void InitPhysicsMover()
	{
		if (null == PhysicsMover)
		{
			PhysicsMover = mCheckGameObject?.GetComponentInChildren<PhysicsMover>();
		}
		if (!(null == PhysicsMover))
		{
			PhysicsMover.MoverController = this;
			World.GetService<IMessageSystem>("MessageService").AddListenerCB<uint>(31006u, ClearMoverById);
		}
	}

	public void ClearMover()
	{
		if (!(null == PhysicsMover))
		{
			PhysicsMover.enabled = false;
			PhysicsMover.MoverController = null;
			if (LevelUtils.ChecKWorldValid(World))
			{
				World.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint>(31006u, ClearMoverById);
			}
		}
	}

	public void ClearMoverById(uint ownerEntityId)
	{
		if (ownerEntityId == OwnerEntity.ID)
		{
			ClearMover();
		}
	}

	public void ShutDownMoverController()
	{
		ClearMover();
	}

	public void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime)
	{
		goalPosition = Vector3.zero;
		goalRotation = Quaternion.identity;
		if (OwnerEntity.GetComponent<TransformPositionComponent, Game>() != null)
		{
			goalPosition = transform.position;
		}
		TransformRotationComponent component = OwnerEntity.GetComponent<TransformRotationComponent, Game>();
		if (component != null)
		{
			goalRotation = component.LogicRotation.ToQuaternion();
		}
	}

	private void InitStrongHold()
	{
		m_strongHoldStat = eStrongHoldStat.Normal;
	}

	private void ShutDownStrongHold()
	{
		m_strongHoldStat = eStrongHoldStat.Normal;
	}

	public void OnStrongHoldStateChange(EStrongHoldStateEnum _targetState)
	{
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.StrongHold))
		{
			switch (_targetState)
			{
			case EStrongHoldStateEnum.DeActive:
				OnDeActive();
				break;
			case EStrongHoldStateEnum.Active:
				OnActive();
				break;
			case EStrongHoldStateEnum.Clear:
				OnMissionClear();
				break;
			}
		}
	}

	public void OpenShutDown()
	{
		m_strongHoldStat |= eStrongHoldStat.ShutDown;
		NotifyStrongHoldRefresh();
	}

	public void CloseShutDown()
	{
		m_strongHoldStat &= ~eStrongHoldStat.ShutDown;
		NotifyStrongHoldRefresh();
	}

	private void OnDeActive()
	{
		m_strongHoldStat &= ~eStrongHoldStat.Active;
		NotifyStrongHoldRefresh();
	}

	private void OnActive()
	{
		m_strongHoldStat |= eStrongHoldStat.Active;
		NotifyStrongHoldRefresh();
	}

	private void OnMissionClear()
	{
		StrongHoldInstance strongHoldInstance = RealCombatActor.GetStrongHoldInstance();
		if (strongHoldInstance.MissionClearTip > 0)
		{
			BroadcastParamData data = new BroadcastParamData
			{
				tipsConfigId = strongHoldInstance.MissionClearTip,
				iParam1 = strongHoldInstance.Difficulty
			};
			if (!strongHoldInstance.Name.HasValue)
			{
				return;
			}
			MonoSingleton<UIViewManager>.Instance.ShowBroadCastIntFormat(data, strongHoldInstance.Name.Value);
		}
		m_strongHoldStat |= eStrongHoldStat.Complete;
		NotifyStrongHoldRefresh();
	}

	private void OnLocalRoleEnterStrongHold()
	{
		LevelMissionComponent singletonComponent = World.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.ClientDirty = true;
		}
		StrongHoldInstance strongHoldInstance = RealCombatActor.GetStrongHoldInstance();
		StrongHoldStateComponent component = OwnerEntity.GetComponent<StrongHoldStateComponent, Game>();
		if (component != null && component.CurState != EStrongHoldStateEnum.Clear && strongHoldInstance.PlayerEnterTip > 0)
		{
			BroadcastParamData data = new BroadcastParamData
			{
				tipsConfigId = strongHoldInstance.PlayerEnterTip,
				iParam1 = strongHoldInstance.Difficulty
			};
			if (!strongHoldInstance.Name.HasValue)
			{
				return;
			}
			MonoSingleton<UIViewManager>.Instance.ShowBroadCastIntFormat(data, strongHoldInstance.Name.Value);
		}
		if (strongHoldInstance.PlayerExitTip > 0)
		{
			MonoSingleton<UIViewManager>.Instance.CloseBroadCast(1400);
		}
	}

	private void OnLocalRoleExitStrongHold()
	{
		LevelMissionComponent singletonComponent = World.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.ClientDirty = true;
		}
		StrongHoldInstance strongHoldInstance = RealCombatActor.GetStrongHoldInstance();
		if (strongHoldInstance.PlayerEnterTip > 0)
		{
			MonoSingleton<UIViewManager>.Instance.CloseBroadCast(strongHoldInstance.PlayerEnterTip);
		}
	}

	private void NotifyStrongHoldRefresh()
	{
		(World?.GetService<IMessageSystem>("MessageService"))?.DoBroadCast(7902u, OwnerEntity.ID, (short)m_strongHoldStat, false);
	}

	protected InteractEntityActor4Client()
	{
		_afterLoadAssetFunc = AfterLoadAsset;
	}

	private void InitCheckGameObject()
	{
		mObj = gameObject;
		mTrans = transform;
		mPoolService = World.GetService<IService>("NewPoolService") as PoolService;
		mPrefabSilence = false;
		InitTransInfo();
		CreateCheckGameObject(GetResPath(mCombatActor.GetInstanceXls()));
		SetupBoundingSphere();
	}

	private void ShutDownCheckGameObject()
	{
		ReleaseCheckGameObject();
		mPrefabSilence = false;
		mPoolService = null;
	}

	private void InitTransInfo()
	{
		mTrans.position = mCombatActor.GetLogicPos().ToVector3();
		mTrans.rotation = Quaternion.Euler(mCombatActor.GetLogicEuler().ToVector3());
		mTrans.localScale = mCombatActor.GetLogicScale().ToVector3();
	}

	public void CreateCheckGameObject(string _resPath)
	{
		IRecycleObject recycleObject = _recycleObject;
		if (recycleObject == null || recycleObject.LoadingState != IRecycleObjectLoadingState.Loading || !(_assetPath == _resPath))
		{
			ReleaseCheckGameObject();
			if (!string.IsNullOrEmpty(_resPath))
			{
				_assetPath = _resPath;
				_recycleObject = mPoolService.GetDefault().SpawnAsync(_resPath, _afterLoadAssetFunc, _resPath, gameObject.transform);
			}
		}
	}

	private string GetResPath(InteractInstance _instanceXls)
	{
		if (string.IsNullOrEmpty(_instanceXls.ClientResPath))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(_instanceXls.ClientResPathEnemy))
		{
			return _instanceXls.ClientResPath;
		}
		if (TeamUtils.IsLocalTeamMate(World, OwnerEntity))
		{
			return _instanceXls.ClientResPath;
		}
		return _instanceXls.ClientResPathEnemy;
	}

	private void AfterLoadAsset(GameObject go, object param)
	{
		if (go == null)
		{
			_ = param is string;
			return;
		}
		mCheckGameObject = go;
		_hasInitCheckGameObject = true;
		Transform transform = mCheckGameObject.transform;
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		transform.localScale = Vector3.one;
		mAnimator = mCheckGameObject.GetComponentInChildren<Animator>();
		if (!string.IsNullOrEmpty(_waitToPlayAnim))
		{
			PlayAnim(_waitToPlayAnim, 0f);
		}
		mCheckGameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
		InteractClientCheck component = mCheckGameObject.GetComponent<InteractClientCheck>();
		if (null != component)
		{
			component.Init(OwnerEntity.ID);
		}
		if (GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.RegisterDynamicOccludee(this);
		}
		_meshRenderers = mCheckGameObject.GetComponentsInChildren<MeshRenderer>();
		if (_meshRenderers != null)
		{
			for (int i = 0; i < _meshRenderers.Length; i++)
			{
				Material[] sharedMaterials = _meshRenderers[i].sharedMaterials;
				if (sharedMaterials != null)
				{
					for (int j = 0; j < sharedMaterials.Length; j++)
					{
						if (null != sharedMaterials[j])
						{
							sharedMaterials[j].enableInstancing = true;
						}
					}
				}
				_meshRenderers[i].SetPropertyBlock(new MaterialPropertyBlock());
			}
		}
		mCheckGameObject.SetActive(!mPrefabSilence);
		SetVisibleStateDirty();
	}

	private void ReleaseCheckGameObject()
	{
		if (_recycleObject == null)
		{
			return;
		}
		if (mCheckGameObject != null)
		{
			ColliderActorBinder componentInChildren = mCheckGameObject.GetComponentInChildren<ColliderActorBinder>();
			if (null != componentInChildren)
			{
				componentInChildren.UnBindColliderToEntityActor();
			}
		}
		if (LevelUtils.ChecKWorldValid(World) && mPoolService != null && mPoolService.GetDefault() != null)
		{
			_recycleObject.Release();
		}
		else if (mCheckGameObject != null)
		{
			UnityEngine.Object.Destroy(mCheckGameObject);
		}
		_recycleObject = null;
		mCheckGameObject = null;
		mAnimator = null;
		_hasInitCheckGameObject = false;
		_assetPath = string.Empty;
		_waitToPlayAnim = string.Empty;
	}

	public void SetPrefabSilence(bool _silence)
	{
		if (_silence != mPrefabSilence && !(null == mCheckGameObject))
		{
			mPrefabSilence = _silence;
			mCheckGameObject.SetActive(!_silence);
		}
	}

	public GameObject GetByName(string name = "")
	{
		return transform.gameObject;
	}

	public GameObject GetLogicGameObject()
	{
		return GetByName("MainMesh");
	}

	public int GetGameObjectInstanceID()
	{
		return GetInstanceID();
	}

	public Transform GetTransformSocket(string socketName)
	{
		return transform;
	}

	public void PlayAnim(string _anim, float progress)
	{
		if (mAnimator == null)
		{
			_waitToPlayAnim = _anim;
			return;
		}
		mAnimator?.Play(_anim, -1, progress);
		_waitToPlayAnim = string.Empty;
	}

	public HashSet<uint> GetEnemyEntitiesInFrustum()
	{
		return null;
	}

	public void SetEnemyEntitiesInFrustum(HashSet<uint> entities)
	{
	}

	public void AddEnemyEntitiesInFrustum(uint entityId)
	{
		throw new NotImplementedException();
	}

	protected override bool OnUpdateVisibleState()
	{
		SetAllRendererForceRenderingOff(!_cpuRasterTestResult);
		return true;
	}

	private void SetAllRendererForceRenderingOff(bool value)
	{
		if (_meshRenderers == null)
		{
			return;
		}
		MeshRenderer[] meshRenderers = _meshRenderers;
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			if (!(meshRenderer == null))
			{
				meshRenderer.shadowCastingMode = ((!value) ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
			}
		}
	}

	public bool IsMeshLoadComplete()
	{
		IRecycleObject recycleObject = _recycleObject;
		if (recycleObject == null)
		{
			return false;
		}
		return recycleObject.LoadingState == IRecycleObjectLoadingState.Done;
	}
}

#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorInteract : CombatActor, IThreatValue, ITeamAgentGetter
{
	private Dictionary<int, List<InteractStateAttach>> mStateAttacheDic;

	private Action<uint, uint, int> StateAttachActionFunc;

	private EInteractAtkCtrlType mAtkCtrlType;

	private InteractHandleStateComponent mHandleStateCom;

	private Dictionary<int, int> mTmpItemCheckDic;

	private byte mForceHandleableMask;

	private Dictionary<EInteractLifeCtrlType, int> mLifeCtrlDic;

	private bool mDeadExcuted;

	private ECamp mCamp;

	private uint mGroupId;

	public CombatActorInteract(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}

	public void InitAuthority(World _world, Entity _entity, in InteractSpawnInfo _spawnInfo)
	{
		InitNetInfo(_world, _entity, in _spawnInfo);
		InitTransInfo(_world, _entity, in _spawnInfo);
		InitBoundaryListenerInfo(_world, _entity, in _spawnInfo);
		InitTeam(_world, _entity, in _spawnInfo);
	}

	public void InitStandalone(World _world, Entity _entity, in InteractSpawnInfo _spawnInfo)
	{
		InitBoundaryListenerInfo(_world, _entity, in _spawnInfo);
	}

	private void InitNetInfo(World _world, Entity _entity, in InteractSpawnInfo _spawnInfo)
	{
		InteractNetDataComponent component = _entity.GetComponent<InteractNetDataComponent>();
		component.InstanceId = _spawnInfo.InstanceId;
		component.position = _spawnInfo.SpawnPos;
		component.euler = _spawnInfo.SpawnRot;
		component.Scale = _spawnInfo.SpawnScale;
		component.EventName = _spawnInfo.EventName;
		component.IsDynamicNav = _spawnInfo.IsDynamicNav;
		component.EffectScaleRatio = _spawnInfo.EffectScaleRatio;
		component.SpawnerId = _spawnInfo.SpawnerId;
		component.SubInstanceId = _spawnInfo.SubInstanceId;
		component.AutoAirBoxId = _spawnInfo.AutoAirBoxId;
		component.Moveable = _spawnInfo.Moveable;
		component.TargetPos = _spawnInfo.TargetPos;
		component.TargetRot = _spawnInfo.TargetRot;
	}

	private void InitTransInfo(World _world, Entity _entity, in InteractSpawnInfo _spawnInfo)
	{
		if (_spawnInfo.Moveable)
		{
			TransformPositionComponent transformPositionComponent = _entity.GetComponent<TransformPositionComponent>();
			if (transformPositionComponent == null)
			{
				transformPositionComponent = _entity.AddComponent<TransformPositionComponent>(1);
			}
			transformPositionComponent.LogicPosition = _spawnInfo.SpawnPos;
			transformPositionComponent.EnableInterpolate = true;
			TransformRotationComponent transformRotationComponent = _entity.GetComponent<TransformRotationComponent>();
			if (transformRotationComponent == null)
			{
				transformRotationComponent = _entity.AddComponent<TransformRotationComponent>(1);
			}
			transformRotationComponent.LogicRotation = _spawnInfo.SpawnRot;
			transformRotationComponent.EnableInterpolate = true;
		}
	}

	private void InitBoundaryListenerInfo(World _world, Entity _entity, in InteractSpawnInfo _spawnInfo)
	{
		BoundaryListenerComponent component = _entity.GetComponent<BoundaryListenerComponent>();
		if (component != null)
		{
			component.BindCombatActor = this;
			component.CollisionTraceLayer = PhysicsLayerDefine.GetInteractCheckAllFlag();
			component.ListenerShape = _spawnInfo.TriggerBoxShape;
			component.Center = new float3(_spawnInfo.Center.x, _spawnInfo.Center.y, _spawnInfo.Center.z);
			component.Radius = _spawnInfo.Radius;
			component.RadiusSqr = _spawnInfo.Radius * _spawnInfo.Radius;
			component.HalfExtents = new float3(_spawnInfo.HalfExtents.x * 0.5f, _spawnInfo.HalfExtents.y * 0.5f, _spawnInfo.HalfExtents.z * 0.5f);
			component.IrregularPoints = _spawnInfo.IrregularPoints;
		}
	}

	private void InitTeam(World _world, Entity _entity, in InteractSpawnInfo _spawnInfo)
	{
		InteractNetDataComponent component = _entity.GetComponent<InteractNetDataComponent>();
		component.GroupId = _spawnInfo.TeamId;
		component.Camp = _spawnInfo.Camp;
	}

	public override void OnInitialize(params object[] args)
	{
		PreBaseInitialize();
		base.OnInitialize(args);
		AfterBaseInitialize();
	}

	private void PreBaseInitialize()
	{
		ClientInitTrans();
		InitModelData();
		InitTeamAgentGetter();
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			InitProperty_Server();
		}
		InitLifeCtrl();
		InitAttackAble();
		InitHandleableState();
		InitAttachedAction();
	}

	private void AfterBaseInitialize()
	{
		InitStrongHold();
	}

	public override void OnShutDown()
	{
		StateAttachActionFunc = null;
		LevelUtils.UnRegisterLogicLevelUnitBindInfo(AttachedWorld, AttachedEntity.ID);
		LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Interact>(AttachedWorld, EModuleCfgType.Interact)?.UnRegisterEntity(AttachedEntity);
		base.OnShutDown();
	}

	private void ClientInitTrans()
	{
		if (!AttachedWorld.IsRunningDedicatedServer() && !AttachedWorld.IsStandalone && AttachedEntity.GetComponent<InteractNetDataComponent>().Moveable)
		{
			TransformPositionComponent transformPositionComponent = AttachedEntity.GetComponent<TransformPositionComponent>();
			if (transformPositionComponent == null)
			{
				transformPositionComponent = AttachedEntity.AddComponent<TransformPositionComponent>(1);
			}
			transformPositionComponent.EnableInterpolate = true;
			TransformRotationComponent transformRotationComponent = AttachedEntity.GetComponent<TransformRotationComponent>();
			if (transformRotationComponent == null)
			{
				transformRotationComponent = AttachedEntity.AddComponent<TransformRotationComponent>(1);
			}
			transformRotationComponent.EnableInterpolate = true;
			if (AttachedEntity.GetComponent<SceneMoveCurveComponent>() == null)
			{
				AttachedEntity.AddComponent<SceneMoveCurveComponent>(1);
			}
		}
	}

	private void InitModelData()
	{
		InteractNetDataComponent component = AttachedEntity.GetComponent<InteractNetDataComponent>();
		AttachedEntity.GetComponent<InteractModelDataComponent>().Init(AttachedWorld, component.InstanceId, component.SubInstanceId);
		if (CheckSubLogicType(EInteractTypeEnum.ClientCheck))
		{
			AttachedEntity.AddTag(1020);
			AttachedEntity.AddComponent<ClientCheckBoundaryListenerComponent>(1);
		}
		if (CheckSubLogicType(EInteractTypeEnum.PayloadScoreEntity))
		{
			AttachedEntity.AddTag(53);
		}
		if (CheckSubLogicType(EInteractTypeEnum.OccupyTrigger))
		{
			AttachedEntity.AddTag(54);
		}
		if (CheckSubLogicType(EInteractTypeEnum.MonsterKillRaceControl))
		{
			AttachedEntity.AddTag(55);
		}
	}

	private void InitProperty_Server()
	{
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent>();
		InteractModelDataComponent component2 = AttachedEntity.GetComponent<InteractModelDataComponent>();
		if (component2 != null && component2.PropXls != null)
		{
			MonsterProperty propXls = component2.PropXls;
			PropertyUtils.RegisterProperty_Common(AttachedWorld, AttachedEntity);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxHealth, propXls.Health, bIsNeedRep: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.Health, propXls.Health, bIsNeedRep: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.Armor, propXls.Armor, bIsNeedRep: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxArmor, propXls.Armor, bIsNeedRep: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.MoveSpeedRate, 0f, bIsNeedRep: true);
		}
	}

	public InteractInstance GetInstanceXls()
	{
		if (AttachedEntity == null)
		{
			return null;
		}
		return AttachedEntity.GetComponent<InteractModelDataComponent>()?.InstanceXls;
	}

	public InteractHandleState GetHandleStateXls()
	{
		if (mHandleStateCom == null)
		{
			return null;
		}
		if (AttachedWorld == null)
		{
			return null;
		}
		return AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(mHandleStateCom.HandleStateId);
	}

	public StrongHoldInstance GetStrongHoldInstance()
	{
		if (AttachedEntity == null)
		{
			return null;
		}
		return AttachedEntity.GetComponent<InteractModelDataComponent>()?.StrongHoldInstanceXls;
	}

	public float GetHandleMaxTime(InteractHandleState _handleStateXls = null)
	{
		InteractHandleState interactHandleState = _handleStateXls ?? GetHandleStateXls();
		if (3 == interactHandleState.HandleUIType)
		{
			return float.MaxValue;
		}
		if (CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && interactHandleState.HandleTime > 0f)
		{
			return GameConfigManager.GetCurModeConfigData(AttachedWorld).SaveSeconds;
		}
		return interactHandleState.HandleTime;
	}

	public override float3 GetLogicPos()
	{
		return AttachedEntity.GetComponent<TransformPositionComponent>()?.LogicPosition ?? AttachedEntity.GetComponent<InteractNetDataComponent>().position;
	}

	public float3 GetLogicEuler()
	{
		return AttachedEntity.GetComponent<TransformRotationComponent>()?.LogicRotation ?? AttachedEntity.GetComponent<InteractNetDataComponent>().euler;
	}

	public override quaternion GetLogicRotation()
	{
		return GetLogicEuler().ToQuaternion().ToQuaternion();
	}

	public float3 GetLogicScale()
	{
		return AttachedEntity.GetComponent<InteractNetDataComponent>().Scale;
	}

	public float3 GetSpawnPosition()
	{
		return AttachedEntity.GetComponent<InteractNetDataComponent>().position;
	}

	public float3 GetSpawnEuler()
	{
		return AttachedEntity.GetComponent<InteractNetDataComponent>().euler;
	}

	public quaternion GetSpawnRotation()
	{
		return GetSpawnEuler().ToQuaternion().ToQuaternion();
	}

	public override float3 GetLogicForwardVector()
	{
		return math.mul(quaternion.Euler(math.radians(GetLogicEuler())), float3.forward);
	}

	public bool CheckSubLogicType(EInteractTypeEnum _checkType)
	{
		InteractInstance instanceXls = GetInstanceXls();
		if (instanceXls == null)
		{
			return false;
		}
		return _checkType == (EInteractTypeEnum)instanceXls.SubType;
	}

	private void InitAttachedAction()
	{
		mStateAttacheDic = new Dictionary<int, List<InteractStateAttach>>();
		TbInteractStateAttach tbInteractStateAttach = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractStateAttach;
		foreach (int stateAction in GetInstanceXls().StateActionList)
		{
			if (stateAction == 0)
			{
				continue;
			}
			InteractStateAttach interactStateAttach = tbInteractStateAttach.Get(stateAction);
			if (interactStateAttach == null)
			{
				Log.Error($"[交互物Log]交互物配置了一个错误的InteractStateAttach表ID！！！ InteractInstance表Id: {GetInstanceXls().Id} 配置的错误InteractStateAttach表ID ： {stateAction}");
				continue;
			}
			if (!mStateAttacheDic.TryGetValue(interactStateAttach.RelativeState, out List<InteractStateAttach> value))
			{
				value = new List<InteractStateAttach>();
				mStateAttacheDic.Add(interactStateAttach.RelativeState, value);
			}
			value.Add(interactStateAttach);
		}
	}

	public List<InteractStateAttach> GetCurStateAttachActionList()
	{
		if (mStateAttacheDic.TryGetValue(mHandleStateCom.HandleStateId, out List<InteractStateAttach> value))
		{
			return value;
		}
		return null;
	}

	public void RegisterStateAttachAction(Action<uint, uint, int> action)
	{
		StateAttachActionFunc = action;
	}

	public void StatisticalStateAttachAction(int stateAttachId, int instanceId, List<int> dropList)
	{
		InteractHandleStateComponent component = AttachedEntity.GetComponent<InteractHandleStateComponent>();
		InteractStateAttachEvent oneObject = CommonObjectPool.Instance().GetOneObject<InteractStateAttachEvent>();
		oneObject.CollectorEntityId = component.LastHandleSuccessEntityId;
		oneObject.InteractEntityId = AttachedEntity.ID;
		oneObject.StateAttachId = stateAttachId;
		oneObject.InstanceId = instanceId;
		oneObject.DropList = dropList;
		GameStatisEventUtil.AddEvent(AttachedWorld, oneObject);
	}

	public void ExecuteStateAttachAction()
	{
		InteractHandleStateComponent component = AttachedEntity.GetComponent<InteractHandleStateComponent>();
		StateAttachActionFunc?.Invoke(component.LastHandleSuccessEntityId, AttachedEntity.ID, mHandleStateCom.HandleStateId);
	}

	private void InitAttackAble()
	{
		int hitLogicType = GetInstanceXls().HitLogicType;
		if (hitLogicType < 0 || hitLogicType >= 4)
		{
			Log.Error($"[交互物Log]交互物受击反馈类型配置错误！！！instanceId : {GetInstanceXls().Id}");
			mAtkCtrlType = EInteractAtkCtrlType.CannotBeAttacked;
		}
		else
		{
			ChangeAtkCtrlType((EInteractAtkCtrlType)hitLogicType);
		}
	}

	private void ShutDownAttackAble()
	{
		mAtkCtrlType = EInteractAtkCtrlType.CannotBeAttacked;
	}

	public bool CheckAtkCtrlType(EInteractAtkCtrlType _checkType)
	{
		return _checkType == mAtkCtrlType;
	}

	public void ChangeAtkCtrlType(EInteractAtkCtrlType _targetType)
	{
		mAtkCtrlType = _targetType;
		switch (_targetType)
		{
		case EInteractAtkCtrlType.CannotBeAttacked:
			AttachedEntity.RemoveTag(36);
			break;
		case EInteractAtkCtrlType.AtkNoHurt:
			AttachedEntity.AddTag(36);
			break;
		case EInteractAtkCtrlType.AtkAndReduceCount:
			AttachedEntity.AddTag(36);
			break;
		case EInteractAtkCtrlType.AtkAndReduceHP:
			AttachedEntity.AddTag(36);
			break;
		}
	}

	public override bool CanTakeDamageNow(World _world, Entity _entity, ref DamageSettlementContext damageSettlementContext)
	{
		if (_world == null || _entity == null)
		{
			return false;
		}
		return !CheckAtkCtrlType(EInteractAtkCtrlType.CannotBeAttacked);
	}

	protected override void TakeDamage(ApplyDamageInfo _takeDamageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		if (CheckAtkCtrlType(EInteractAtkCtrlType.AtkAndReduceCount))
		{
			ChangeLifeCount(-1);
		}
		else if (CheckAtkCtrlType(EInteractAtkCtrlType.AtkAndReduceHP))
		{
			ChangeHp(_takeDamageInfo, ref damageSettlementContext);
		}
	}

	protected override bool CheckDeath(ApplyDamageInfo takeDamageInfo)
	{
		return false;
	}

	protected override void AfterCheckDeath(ApplyDamageInfo takeDamageInfo)
	{
		base.AfterCheckDeath(takeDamageInfo);
		if (!TryHealthChangeHandleState(takeDamageInfo.CasterEntityID))
		{
			TryHpChangeHandleState(takeDamageInfo.CasterEntityID);
		}
	}

	private void InitHandleableState()
	{
		mHandleStateCom = AttachedEntity.GetComponent<InteractHandleStateComponent>();
		mTmpItemCheckDic = new Dictionary<int, int>();
		mForceHandleableMask = 0;
	}

	private void ShutDownHandleableState()
	{
		mHandleStateCom = null;
		mTmpItemCheckDic.Clear();
	}

	public void TrigHandle(uint _handlingCollectorId, int _handleStateId, float _startTime)
	{
		if (AttachedWorld == null)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(_handlingCollectorId);
		if (entity == null)
		{
			return;
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsRunningSimlateDedicatedServer() || AttachedWorld.IsStandalone)
		{
			if (mHandleStateCom.HandleStateId != _handleStateId)
			{
				return;
			}
			InteractHandleState handleStateXls = GetHandleStateXls();
			if (!CheckHandleEntityTypeLegal(handleStateXls, entity) || !CheckHandleCampTypeLegal(handleStateXls, entity) || !CheckHandleTeamCountLegal(handleStateXls, entity))
			{
				return;
			}
			int maxHandlerNum = handleStateXls.MaxHandlerNum;
			if (maxHandlerNum > 0 && mHandleStateCom.CurHandlingCollectorSet.Count == maxHandlerNum)
			{
				return;
			}
		}
		(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnHandleTriggered(entity, _handleStateId, _startTime);
	}

	public void InterruptHandle(uint _handlingCollectorId, int _handleStateId, float _startTime, float _handlingStartTime)
	{
		if (AttachedWorld != null)
		{
			Entity entity = AttachedWorld.GetEntity(_handlingCollectorId);
			if (entity != null)
			{
				(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnHandleInterrupt(entity, _handleStateId, _startTime, _handlingStartTime);
			}
		}
	}

	public void HandleSucceed(uint _handlingCollectorId, int _handleStateId, float _startTime)
	{
		if (AttachedWorld != null)
		{
			Entity entity = AttachedWorld.GetEntity(_handlingCollectorId);
			if (entity != null && ((!AttachedWorld.IsRunningDedicatedServer() && !AttachedWorld.IsRunningSimlateDedicatedServer() && !AttachedWorld.IsStandalone) || mHandleStateCom.HandleStateId == _handleStateId))
			{
				(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnHandleSucceed(entity, _handleStateId, _startTime);
			}
		}
	}

	public void OnSetMultiHandleData(uint handlingCollectorId, VersionList<InteractMultiHandleData> data)
	{
		if (AttachedWorld != null)
		{
			Entity entity = AttachedWorld.GetEntity(handlingCollectorId);
			if (entity != null)
			{
				(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnSetMultiHandleData(handlingCollectorId, data);
			}
		}
	}

	public void OnSetMultiHandleInterrupt(uint handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime)
	{
		if (AttachedWorld != null)
		{
			Entity entity = AttachedWorld.GetEntity(handlingCollectorId);
			if (entity != null)
			{
				(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnSetMultiHandleInterrupt(handlingCollectorId, TeamId, CurrentProcess, CurrentHandleList, LastHandleTime);
			}
		}
	}

	public void OnSetMultiHandleTrigger(uint handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime)
	{
		if (AttachedWorld != null)
		{
			Entity entity = AttachedWorld.GetEntity(handlingCollectorId);
			if (entity != null)
			{
				(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnSetMultiHandleTrigger(handlingCollectorId, TeamId, CurrentProcess, CurrentHandleList, LastHandleTime);
			}
		}
	}

	public void ChangeHandleState(int _targetHandleStateId, float _startTime, bool _silently = false)
	{
		if (AttachedEntity == null || AttachedWorld == null || _targetHandleStateId == mHandleStateCom.HandleStateId)
		{
			return;
		}
		int handleStateId = mHandleStateCom.HandleStateId;
		InteractHandleState interactHandleState = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractHandleState.Get(_targetHandleStateId);
		if (interactHandleState == null)
		{
			Log.Error($"[交互物Log]切换交互状态失败，目标状态在表里找不着!!! 目标状态Id : {_targetHandleStateId}");
			return;
		}
		IInteractHandlerGetter interactHandlerGetter = AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter;
		InteractHandleState handleStateXls = GetHandleStateXls();
		if (handleStateXls != null)
		{
			interactHandlerGetter.GetInteractHandler().OnHandleStateExit(handleStateXls, _startTime);
		}
		interactHandlerGetter.GetInteractHandler().OnHandleStateEnter(interactHandleState, _startTime, handleStateId);
		if (!_silently)
		{
			AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(30001u, AttachedEntity.ID, mHandleStateCom.HandleStateId, false);
		}
	}

	public void SelectItemFrom(uint _handlingCollectorId, int _handleStateId, int _itemId, int _num)
	{
		if (AttachedWorld == null)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(_handlingCollectorId);
		if (entity == null || ((AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsRunningSimlateDedicatedServer() || AttachedWorld.IsStandalone) && mHandleStateCom.HandleStateId != _handleStateId) || !AttachedEntity.GetComponent<BoundaryListenerComponent>().CheckInBoundary(entity))
		{
			return;
		}
		int num = 0;
		VersionList<int> fillItemList = mHandleStateCom.FillItemList;
		for (int i = 0; i < fillItemList.Count; i += 2)
		{
			if (fillItemList.get_Item(i) == _itemId)
			{
				if (fillItemList.get_Item(i + 1) <= _num)
				{
					num = fillItemList.get_Item(i + 1);
					fillItemList.RemoveAt(i + 1);
					fillItemList.RemoveAt(i);
				}
				else
				{
					num = _num;
					fillItemList.get_Item(i + 1) -= _num;
				}
				break;
			}
		}
		if (num != 0)
		{
			DropItemConfig dropItemConfig = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(_itemId);
			if (dropItemConfig != null)
			{
				DropItemFuncLibrary.PickUpFunc[dropItemConfig.DropType](AttachedWorld, null, entity, dropItemConfig.TypeParamA, dropItemConfig.TypeParamB, dropItemConfig.TypeParamC, null);
				DropItemFuncLibrary.ExecuteExtraPickUpParam(AttachedWorld, entity, dropItemConfig.ExtraPickUpParam);
			}
		}
	}

	public void SetForceHandleableMask(EForceHandleableMaskType _mask, bool _bool)
	{
		if (_bool)
		{
			mForceHandleableMask |= (byte)_mask;
		}
		else
		{
			mForceHandleableMask &= (byte)(~(int)_mask);
		}
		Log.Error($"SetForceHandleableMask _bool : {_bool} mForceHandleableMask : {mForceHandleableMask}");
	}

	public bool CheckHandleable(uint handleCollectId)
	{
		if (CheckHandleable_ForceMask() && CheckHandleable_CurHandleState() && CheckHandleable_CurHandleCD())
		{
			return CheckHandleable_PublicHandleCD(handleCollectId);
		}
		return false;
	}

	public bool CheckHandleable_ForceMask()
	{
		return mForceHandleableMask == 0;
	}

	private bool CheckHandleable_CurHandleState()
	{
		if (AttachedWorld == null)
		{
			return false;
		}
		InteractHandleState handleStateXls = GetHandleStateXls();
		if (handleStateXls == null)
		{
			return false;
		}
		if (handleStateXls.HandleType == EInteractHandleType.CannotHandle)
		{
			return false;
		}
		return true;
	}

	private bool CheckHandleable_CurHandleCD()
	{
		if (AttachedWorld == null)
		{
			return false;
		}
		return AttachedWorld.ConstantCommandFrameInterval * (float)AttachedWorld.CommandFrame > mHandleStateCom.LastHandleOverTime + mHandleStateCom.CurHandleCd;
	}

	private bool CheckHandleable_PublicHandleCD(uint handleCollectId)
	{
		if (AttachedWorld == null)
		{
			return false;
		}
		if (handleCollectId == 0)
		{
			return false;
		}
		InteractNetDataComponent component = AttachedEntity.GetComponent<InteractNetDataComponent>();
		return LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Interact>(AttachedWorld, EModuleCfgType.Interact).CheckPublicCD(handleCollectId, component.EventName);
	}

	public bool CheckHandleable_PlayerItemRequired(Entity _handleCollector, List<int> _receiveList = null)
	{
		uint iD = _handleCollector.ID;
		List<int> handlePlayerItemRequiredList = mHandleStateCom.HandlePlayerItemRequiredList;
		int count = handlePlayerItemRequiredList.Count;
		if (count == 0)
		{
			return true;
		}
		_receiveList?.Clear();
		bool result = true;
		for (int i = 0; i < count; i += 3)
		{
			int num = handlePlayerItemRequiredList[i];
			int num2 = handlePlayerItemRequiredList[i + 1];
			int item = handlePlayerItemRequiredList[i + 2];
			int itemNum = BackPackUtils.GetItemNum(AttachedWorld, iD, num);
			if (itemNum < num2)
			{
				if (_receiveList == null)
				{
					return false;
				}
				_receiveList.Add(num);
				_receiveList.Add(num2 - itemNum);
				_receiveList.Add(item);
				result = false;
			}
		}
		return result;
	}

	public bool CheckHandleable_TeamItemRequired(Entity _handleCollector, List<int> _receiveList = null)
	{
		List<int> handleTeamItemRequiredList = mHandleStateCom.HandleTeamItemRequiredList;
		int count = handleTeamItemRequiredList.Count;
		if (count == 0)
		{
			return true;
		}
		mTmpItemCheckDic.Clear();
		IAllOfMatcher matcher = Matcher.AllOfTags(1001);
		Entity[] entities = AttachedWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (!TeamUtils.CheckFactionTeam(AttachedWorld, entity, _handleCollector))
			{
				continue;
			}
			uint iD = entity.ID;
			for (int j = 0; j < count; j += 3)
			{
				int num = handleTeamItemRequiredList[j];
				int num2 = BackPackUtils.GetItemNum(AttachedWorld, iD, num);
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (mTmpItemCheckDic.ContainsKey(num))
				{
					mTmpItemCheckDic[num] += num2;
				}
				else
				{
					mTmpItemCheckDic.Add(num, num2);
				}
			}
		}
		_receiveList?.Clear();
		bool result = true;
		for (int k = 0; k < count; k += 3)
		{
			int num = handleTeamItemRequiredList[k];
			int num3 = handleTeamItemRequiredList[k + 1];
			int item = handleTeamItemRequiredList[k + 2];
			int num2 = mTmpItemCheckDic[num];
			if (num2 < num3)
			{
				if (_receiveList == null)
				{
					return false;
				}
				_receiveList.Add(num);
				_receiveList.Add(num3 - num2);
				_receiveList.Add(item);
				result = false;
			}
		}
		return result;
	}

	public bool CheckHandleable_TeamScore(Entity _handlerCollector)
	{
		int handleTeamScoreRequired = mHandleStateCom.HandleTeamScoreRequired;
		if (handleTeamScoreRequired == 0)
		{
			return true;
		}
		GameStateComponent singletonComponent = AttachedWorld.GetSingletonComponent<GameStateComponent>();
		uint teamGroupId = TeamUtils.GetTeamGroupId(AttachedWorld, _handlerCollector.ID);
		if (teamGroupId == 0)
		{
			return true;
		}
		int index = (int)(teamGroupId - 1);
		return singletonComponent.TeamPointsList.get_Item(index) >= handleTeamScoreRequired;
	}

	public bool CheckHandleable_PlayerPassiveSkill(Entity _handleCollector, List<int> _receiveList = null)
	{
		List<int> handlePlayerPassiveRequiredList = mHandleStateCom.HandlePlayerPassiveRequiredList;
		if (handlePlayerPassiveRequiredList == null)
		{
			return true;
		}
		int count = handlePlayerPassiveRequiredList.Count;
		if (count == 0)
		{
			return true;
		}
		bool result = true;
		for (int i = 0; i < count && i != count - 1; i += 2)
		{
			int num = handlePlayerPassiveRequiredList[i];
			int item = handlePlayerPassiveRequiredList[i + 1];
			if (!PassiveSkillUtils.IsPassiveSkillExist(AttachedWorld, _handleCollector.ID, num))
			{
				result = false;
				if (_receiveList == null)
				{
					break;
				}
				_receiveList.Add(num);
				_receiveList.Add(item);
			}
		}
		return result;
	}

	public bool CheckHandleable_SpecialPropMask(Entity _handlingCollector)
	{
		if (_handlingCollector == null)
		{
			return false;
		}
		if (mHandleStateCom.SpecialPropMask == 0)
		{
			return true;
		}
		switch (mHandleStateCom.SpecialPropMask)
		{
		case 1:
			return PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.Health) < PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.MaxHealth);
		case 2:
			return PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.Armor) < PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.MaxArmor);
		case 3:
		{
			bool flag = BDUtils.ApproximatelyLess(PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.Health), PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.MaxHealth)) || BDUtils.ApproximatelyLess(PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.Armor), PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.MaxArmor));
			if (flag)
			{
				Log.Publish($"[Interact][Health]PropMask3 Entity : {_handlingCollector.ID} CurHealth : {PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.Health)} MaxHealth : {PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.MaxHealth)} CurArmor : {PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.Armor)} MaxArmor : {PropertyUtils.GetFinalPropertyValue(AttachedWorld, _handlingCollector.ID, EPropertyEnum.MaxArmor)}");
			}
			return flag;
		}
		default:
			return true;
		}
	}

	public bool CheckHandleEntityTypeLegal(InteractHandleState _handleStateXls, Entity _handlingCollector)
	{
		if (_handleStateXls == null)
		{
			return false;
		}
		if (_handlingCollector == null)
		{
			return false;
		}
		if (_handleStateXls.LegalEntityType.Count == 0)
		{
			return true;
		}
		int item;
		if (_handlingCollector.HasTag(1001))
		{
			item = 1;
		}
		else if (_handlingCollector.HasTag(1003))
		{
			item = 2;
		}
		else if (_handlingCollector.HasTag(1004))
		{
			item = 3;
		}
		else
		{
			if (!_handlingCollector.HasTag(1013))
			{
				return false;
			}
			item = 4;
		}
		return _handleStateXls.LegalEntityType.Contains(item);
	}

	public bool CheckHandleEntityTypeLegal(GameTagEnumExtend _entityTypeTag)
	{
		int item;
		switch (_entityTypeTag)
		{
		case GameTagEnumExtend.RolePawnTag:
			item = 1;
			break;
		case GameTagEnumExtend.MonsterTag:
			item = 2;
			break;
		case GameTagEnumExtend.SummonedTag:
			item = 3;
			break;
		case GameTagEnumExtend.DriftPlatform:
			item = 4;
			break;
		default:
			return false;
		}
		return GetHandleStateXls().LegalEntityType.Contains(item);
	}

	public bool CheckHandleCampTypeLegal(InteractHandleState _handleStateXls, Entity _handlingCollector)
	{
		if (_handleStateXls == null)
		{
			return false;
		}
		if (_handlingCollector == null)
		{
			return false;
		}
		if (_handleStateXls.LegalTeamType.Count == 0)
		{
			return true;
		}
		ITeamAgentGetter teamAgentGetter = PawnUtil.GetCombatActor(_handlingCollector) as ITeamAgentGetter;
		if (_handleStateXls.MatchTeamType && AttachedEntity.GetComponent<InteractNetDataComponent>().GroupId != teamAgentGetter.GetTeamGroupID())
		{
			return false;
		}
		if (teamAgentGetter == null)
		{
			return false;
		}
		int item = 3;
		if (teamAgentGetter.GetCampEnum() == ECamp.Player)
		{
			item = 1;
		}
		else if (teamAgentGetter.GetCampEnum() == ECamp.Monster)
		{
			item = 2;
		}
		return _handleStateXls.LegalTeamType.Contains(item);
	}

	public bool CheckHandleTeamCountLegal(InteractHandleState _handleStateXls, Entity _handlingCollector)
	{
		if (_handleStateXls == null)
		{
			return false;
		}
		if (_handlingCollector == null)
		{
			return false;
		}
		if (_handleStateXls.LegalTeamType.Count == 0)
		{
			return true;
		}
		if (_handleStateXls.MaxTeamNum <= 0)
		{
			return true;
		}
		if (!(PawnUtil.GetCombatActor(_handlingCollector) is ITeamAgentGetter teamAgentGetter))
		{
			return false;
		}
		uint teamGroupID = teamAgentGetter.GetTeamGroupID();
		if (_handleStateXls.MaxTeamNum > mHandleStateCom.HandlingTeamList.Count)
		{
			return true;
		}
		foreach (InteractMultiHandleData handlingTeam in mHandleStateCom.HandlingTeamList)
		{
			if (handlingTeam.TeamId == teamGroupID)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHandleType(EInteractHandleType _checkType)
	{
		InteractHandleState handleStateXls = GetHandleStateXls();
		if (handleStateXls == null)
		{
			return false;
		}
		return handleStateXls.HandleType == _checkType;
	}

	public bool TryHealthChangeHandleState(uint _atkerId)
	{
		if (!CheckHandleType(EInteractHandleType.HealthZero))
		{
			return false;
		}
		InteractLifeCountSingleComponent singletonComponent = AttachedWorld.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		if (!singletonComponent.CheckLifeCountCurValue(AttachedEntity.ID, 0))
		{
			return false;
		}
		InteractHandleStateComponent component = AttachedWorld.GetEntity(_atkerId).GetComponent<InteractHandleStateComponent>();
		if (component != null)
		{
			_atkerId = component.LastHandleSuccessEntityId;
		}
		TrigHandle(_atkerId, mHandleStateCom.HandleStateId, AttachedWorld.CommandFrameTime);
		return true;
	}

	public bool TryHpChangeHandleState(uint _atkerId)
	{
		if (!CheckHandleType(EInteractHandleType.HpZero))
		{
			return false;
		}
		if (AttachedEntity.GetComponent<PropertyComponent>().GetOriginValue(AttachedWorld, EPropertyEnum.Health) > 0f)
		{
			return false;
		}
		InteractHandleStateComponent component = AttachedWorld.GetEntity(_atkerId).GetComponent<InteractHandleStateComponent>();
		if (component != null)
		{
			_atkerId = component.LastHandleSuccessEntityId;
		}
		TrigHandle(_atkerId, mHandleStateCom.HandleStateId, AttachedWorld.CommandFrameTime);
		return true;
	}

	public float CalcTeamProgress(uint _handlingCollectorId)
	{
		if (AttachedWorld == null)
		{
			return 0f;
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(AttachedWorld, _handlingCollectorId);
		InteractHandleState handleStateXls = GetHandleStateXls();
		if (handleStateXls.HandleUIType != 4 && handleStateXls.HandleUIType != 5)
		{
			Log.Error("[CombatActorInteract] CalcTeamProgress Type is No Team Type.Please Use HandlingRecordData Calc");
			return 0f;
		}
		foreach (InteractMultiHandleData handlingTeam in mHandleStateCom.HandlingTeamList)
		{
			if (handlingTeam.TeamId == teamGroupId)
			{
				if (handlingTeam.CurrentHandleList.Count == 0)
				{
					return handlingTeam.CurrentProcess;
				}
				float num = CalcTeamProgressSpeed((uint)handlingTeam.CurrentHandleList.Count, handleStateXls.HandleUITypeParam);
				float num2 = AttachedWorld.CommandFrameTime - handlingTeam.LastHandleTime;
				return handlingTeam.CurrentProcess + num2 * num;
			}
		}
		return 0f;
	}

	public float CalcTeamProgressSpeed(uint currentHandleCount, List<float> handleUITypeParam)
	{
		float result = 0f;
		if (handleUITypeParam.Count < currentHandleCount)
		{
			result = handleUITypeParam.LastOrDefault();
		}
		else
		{
			uint num = currentHandleCount;
			foreach (float item in handleUITypeParam)
			{
				num--;
				if (num == 0)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	public float GetBaseThreatValue()
	{
		int propId = AttachedEntity.GetComponent<InteractModelDataComponent>().InstanceXls.PropId;
		if (AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterProperty.DataMap.TryGetValue(propId, out var value))
		{
			return value.BaseThreatValue;
		}
		return 0f;
	}

	private void InitLifeCtrl()
	{
		mLifeCtrlDic = new Dictionary<EInteractLifeCtrlType, int>(4);
		InteractInstance instanceXls = GetInstanceXls();
		InitLifeCount(instanceXls);
		SwitchLifeCtrlType(instanceXls.LifeCtrlTypeA, instanceXls.LifeCtrlParamA);
		SwitchLifeCtrlType(instanceXls.LifeCtrlTypeB, instanceXls.LifeCtrlParamB);
	}

	public void ClearLifeCtrl()
	{
		mLifeCtrlDic.Clear();
		mLifeCtrlDic = null;
		if (AttachedEntity.HasTag(14))
		{
			AttachedEntity.RemoveTag(14);
		}
	}

	private void InitLifeCount(InteractInstance _interactInstanceXls)
	{
		if ((!AttachedWorld.IsRunningClient() || AttachedWorld.IsStandalone) && (_interactInstanceXls.MinHealth != 0 || _interactInstanceXls.MaxHealth != 0 || _interactInstanceXls.InitHealth != 0))
		{
			AttachedWorld.GetSingletonComponent<InteractLifeCountSingleComponent>().ChangeLifeCountData(AttachedEntity.ID, _interactInstanceXls.MinHealth, _interactInstanceXls.MaxHealth, _interactInstanceXls.InitHealth, 0, 0f);
			AttachedWorld.GetSingletonEntity().ModifyComponent<InteractLifeCountSingleComponent>(1);
			InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ReliableMsgManager.Alloc(ReliableEventIndex<InteractChangeCurLifeCountS2CReliable>.Index) as InteractChangeCurLifeCountS2CReliable;
			interactChangeCurLifeCountS2CReliable.InteractId = AttachedEntity.ID;
			interactChangeCurLifeCountS2CReliable.MinValue = _interactInstanceXls.MinHealth;
			interactChangeCurLifeCountS2CReliable.MaxValue = _interactInstanceXls.MaxHealth;
			interactChangeCurLifeCountS2CReliable.CurValue = _interactInstanceXls.InitHealth;
			interactChangeCurLifeCountS2CReliable.ChangePerSec = 0;
			interactChangeCurLifeCountS2CReliable.LastChangeTime = 0f;
			ReliableEventUtil.ServerSendReliableEvent(AttachedWorld, interactChangeCurLifeCountS2CReliable);
		}
	}

	private void SwitchLifeCtrlType(int _lifeCtrlType, int _param)
	{
		switch (_lifeCtrlType)
		{
		case 2:
		{
			LifeTimingComponent lifeTimingComponent = AttachedEntity.AddComponent<LifeTimingComponent>(1);
			if (!AttachedWorld.IsRunningClient())
			{
				lifeTimingComponent.Init(AttachedWorld, _param);
				AttachedEntity.AddTag(14);
			}
			break;
		}
		case 3:
			mLifeCtrlDic.Add(EInteractLifeCtrlType.HandleState, _param);
			break;
		}
	}

	public void ChangeLifeCount(int _value)
	{
		if (_value == 0)
		{
			return;
		}
		InteractLifeCountSingleComponent singletonComponent = AttachedWorld.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null || !singletonComponent.TryGetLifeCountData(AttachedEntity.ID, out var _lifeCountData))
		{
			return;
		}
		int y = _lifeCountData.CurCount + _value;
		y = ((_value <= 0) ? math.max(_lifeCountData.MinCount, y) : math.min(_lifeCountData.MaxCount, y));
		float commandFrameTime = AttachedWorld.CommandFrameTime;
		singletonComponent.ChangeLifeCountData(AttachedEntity.ID, _lifeCountData.MinCount, _lifeCountData.MaxCount, y, _lifeCountData.ChangePerSec, commandFrameTime);
		AttachedWorld.GetSingletonEntity().ModifyComponent<InteractLifeCountSingleComponent>(1);
		if (y == _lifeCountData.CurCount)
		{
			return;
		}
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ReliableMsgManager.Alloc(ReliableEventIndex<InteractChangeCurLifeCountS2CReliable>.Index) as InteractChangeCurLifeCountS2CReliable;
		interactChangeCurLifeCountS2CReliable.InteractId = AttachedEntity.ID;
		interactChangeCurLifeCountS2CReliable.MinValue = _lifeCountData.MinCount;
		interactChangeCurLifeCountS2CReliable.MaxValue = _lifeCountData.MaxCount;
		interactChangeCurLifeCountS2CReliable.CurValue = y;
		interactChangeCurLifeCountS2CReliable.ChangePerSec = _lifeCountData.ChangePerSec;
		interactChangeCurLifeCountS2CReliable.LastChangeTime = commandFrameTime;
		ReliableEventUtil.ServerSendReliableEvent(AttachedWorld, interactChangeCurLifeCountS2CReliable);
		if (CheckNeedSendLifeCountMessage())
		{
			InteractNetDataComponent component = AttachedEntity.GetComponent<InteractNetDataComponent>();
			if (component != null)
			{
				InteractHealthChangeData arg = new InteractHealthChangeData
				{
					InteractId = AttachedEntity.ID,
					EventName = component.EventName,
					InstanceId = component.InstanceId,
					CurHealth = y,
					ChangeValue = y - _lifeCountData.CurCount
				};
				AttachedWorld?.GetService<IMessageSystem>("MessageService")?.DoBroadCast(30003u, arg);
			}
		}
	}

	public void ChangeHp(ApplyDamageInfo _takeDamageInfo, ref DamageSettlementContext damageSettlementContext)
	{
		base.TakeDamage(_takeDamageInfo, ref damageSettlementContext);
	}

	public void ChangeLifeCountAutoChangeValue(int _value)
	{
		InteractLifeCountSingleComponent singletonComponent = AttachedWorld.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.TryGetLifeCountData(AttachedEntity.ID, out var _lifeCountData) && _value != _lifeCountData.ChangePerSec)
		{
			singletonComponent.ChangeLifeCountData(AttachedEntity.ID, _lifeCountData.MinCount, _lifeCountData.MaxCount, _lifeCountData.CurCount, _value, AttachedWorld.CommandFrameTime);
			AttachedWorld.GetSingletonEntity().ModifyComponent<InteractLifeCountSingleComponent>(1);
			InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ReliableMsgManager.Alloc(ReliableEventIndex<InteractChangeCurLifeCountS2CReliable>.Index) as InteractChangeCurLifeCountS2CReliable;
			interactChangeCurLifeCountS2CReliable.InteractId = AttachedEntity.ID;
			interactChangeCurLifeCountS2CReliable.MinValue = _lifeCountData.MinCount;
			interactChangeCurLifeCountS2CReliable.MaxValue = _lifeCountData.MaxCount;
			interactChangeCurLifeCountS2CReliable.CurValue = _lifeCountData.CurCount;
			interactChangeCurLifeCountS2CReliable.ChangePerSec = _lifeCountData.ChangePerSec;
			interactChangeCurLifeCountS2CReliable.LastChangeTime = 0f;
			ReliableEventUtil.ServerSendReliableEvent(AttachedWorld, interactChangeCurLifeCountS2CReliable);
		}
	}

	public bool CheckHandleStateDead()
	{
		if (!mLifeCtrlDic.TryGetValue(EInteractLifeCtrlType.HandleState, out var value))
		{
			return false;
		}
		return mHandleStateCom.HandleStateId == value;
	}

	public void ExcuteDeath(bool _forceDestroy)
	{
		if (!mDeadExcuted)
		{
			(AttachedEntity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnExcuteDeath(_forceDestroy, AttachedWorld.CommandFrameTime);
			mDeadExcuted = true;
		}
	}

	public bool CheckDeadExcuted()
	{
		return mDeadExcuted;
	}

	private bool CheckNeedSendLifeCountMessage()
	{
		return true;
	}

	private void InitStrongHold()
	{
		if (CheckSubLogicType(EInteractTypeEnum.StrongHold))
		{
			AttachedEntity.AddComponent<StrongHoldStateComponent>(1);
			AttachedEntity.AddTag(1014);
		}
	}

	private void InitTeamAgentGetter()
	{
		Entity attachedEntity = AttachedEntity;
		InteractNetDataComponent interactNetDataComponent = ((attachedEntity != null) ? attachedEntity.GetComponent<InteractNetDataComponent>() : null);
		if (interactNetDataComponent != null)
		{
			mCamp = interactNetDataComponent.Camp;
			mGroupId = interactNetDataComponent.GroupId;
		}
	}

	public uint GetTeamGroupID()
	{
		return mGroupId;
	}

	public ECamp GetCampEnum()
	{
		return mCamp;
	}

	public void SetCampEnum(ECamp value)
	{
	}
}

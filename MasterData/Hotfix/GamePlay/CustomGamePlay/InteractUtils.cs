#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using GamePlay;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public static class InteractUtils
{
	public static InteractDataAnalysis InteractDataAnalysis;

	private static Stack<HandlingRecordData> mHandlingRecordDataPool = new Stack<HandlingRecordData>(32);

	public static void SpawnRescueInteract(World _world, Entity _deadEntity)
	{
		float radius = GameConfigManager.GetTables(_world).TbGameConst.Get(60006)?.FloatData ?? 1.8f;
		Entity carriedEntity = SpawnInteract(_world, PawnUtil.GetCombatActor(_deadEntity).GetLogicPos(), float3.zero, new float3(1f, 1f, 1f), "ReSpawnInteract", 300, EBoundaryListenerShape.Sphere, float3.zero, radius, new float3(1f, 1f, 1f), _dynamicNac: false, _deadEntity.ID, 0, _moveable: true);
		CarriedByComponent component = _deadEntity.GetComponent<CarriedByComponent>();
		if (component != null)
		{
			Entity entity = _world.GetEntity(component.CarrierEntityID);
			if (entity != null)
			{
				MoveUtil.TryAddCarryingEntity(_world, entity, carriedEntity);
			}
		}
	}

	public static Entity SpawnInteract(World _world, float3 _spawnPos, float3 _spawnRot, float3 _spawnScale, string _eventName, int _instanceId, int _triggerBoxShape, float3 _center, float _radius, float3 _halfExtents, bool _dynamicNac, uint _spawnerId = 0u, int _subInstanceId = 0, bool _moveable = false, ECamp _camp = ECamp.kNeutral, uint _teamId = 0u)
	{
		return SpawnInteract(_world, _spawnPos, _spawnRot, _spawnScale, _eventName, _instanceId, (EBoundaryListenerShape)_triggerBoxShape, _center, _radius, _halfExtents, _dynamicNac, _spawnerId, _subInstanceId, _moveable, _camp, _teamId);
	}

	public static Entity SpawnInteract(World _world, float3 _spawnPos, float3 _spawnRot, float3 _spawnScale, string _eventName, int _instanceId, EBoundaryListenerShape _triggerBoxShape, float3 _center, float _radius, float3 _halfExtents, bool _dynamicNac, uint _spawnerId = 0u, int _subInstanceId = 0, bool _moveable = false, ECamp _camp = ECamp.kNeutral, uint _teamId = 0u)
	{
		if (_world == null)
		{
			return null;
		}
		if (_world.IsRunningClient() && !_world.IsStandalone)
		{
			return null;
		}
		InteractInstance interactInstance = _world.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbInteractInstance?.Get(_instanceId);
		if (interactInstance == null)
		{
			return null;
		}
		InteractSpawnInfo interactSpawnInfo = new InteractSpawnInfo();
		interactSpawnInfo.EventName = _eventName;
		interactSpawnInfo.InstanceId = _instanceId;
		interactSpawnInfo.SpawnPos = _spawnPos;
		interactSpawnInfo.SpawnRot = _spawnRot;
		interactSpawnInfo.SpawnScale = _spawnScale;
		interactSpawnInfo.TriggerBoxShape = _triggerBoxShape;
		interactSpawnInfo.Center = _center;
		interactSpawnInfo.Radius = _radius;
		interactSpawnInfo.HalfExtents = _halfExtents * _spawnScale;
		interactSpawnInfo.IsDynamicNav = _dynamicNac;
		interactSpawnInfo.EffectScaleRatio = new float3(1f, 1f, 1f);
		interactSpawnInfo.SpawnerId = _spawnerId;
		interactSpawnInfo.SubInstanceId = _subInstanceId;
		interactSpawnInfo.Moveable = _moveable;
		interactSpawnInfo.Camp = _camp;
		interactSpawnInfo.TeamId = _teamId;
		InteractSpawnInfo spawnInfo = interactSpawnInfo;
		return InteractSpawnFinalStep(_world, spawnInfo);
	}

	public static Entity SpawnInteract(World _world, InteractSingalConfig _interactSingalConfig)
	{
		if (_world == null)
		{
			return null;
		}
		if (_world.IsRunningClient())
		{
			return null;
		}
		if (_interactSingalConfig.ClientOnly)
		{
			return null;
		}
		if (!(_interactSingalConfig.InteractSpawnInfor is Interact_NewConfig interact_NewConfig))
		{
			return null;
		}
		Tables tables = _world.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables();
		if (tables == null)
		{
			return null;
		}
		InteractInstance interactInstance = tables.TbInteractInstance.Get(interact_NewConfig.dynamicInitParamIndex.Value);
		if (interactInstance == null)
		{
			return null;
		}
		if (interactInstance.SubType == 10 && tables.TbStrongHoldInstance.Get(interact_NewConfig.SubInstanceId) == null)
		{
			return null;
		}
		EBoundaryListenerShape triggerBoxShape = ((interact_NewConfig.CheckBoxType == 1) ? EBoundaryListenerShape.Sphere : ((interact_NewConfig.CheckBoxType == 2) ? EBoundaryListenerShape.OBB : ((interact_NewConfig.CheckBoxType == 3) ? EBoundaryListenerShape.Irregular : EBoundaryListenerShape.None)));
		InteractSpawnInfo interactSpawnInfo = new InteractSpawnInfo();
		interactSpawnInfo.EventName = _interactSingalConfig.EventName;
		interactSpawnInfo.InstanceId = interact_NewConfig.dynamicInitParamIndex.Value;
		interactSpawnInfo.SpawnPos = _interactSingalConfig.InteractSpawnPoint.ToFloat3();
		interactSpawnInfo.SpawnRot = _interactSingalConfig.InteractSpawnRotation.ToFloat3();
		interactSpawnInfo.SpawnScale = _interactSingalConfig.InteractSpawnScale.ToFloat3();
		interactSpawnInfo.TriggerBoxShape = triggerBoxShape;
		interactSpawnInfo.Center = interact_NewConfig.Center.ToFloat3();
		interactSpawnInfo.Radius = interact_NewConfig.Radius;
		interactSpawnInfo.HalfExtents = interact_NewConfig.Size.ToFloat3() * _interactSingalConfig.InteractSpawnScale.ToFloat3();
		interactSpawnInfo.IsDynamicNav = interact_NewConfig.IsDynamicNav;
		interactSpawnInfo.EffectScaleRatio = interact_NewConfig.EffectScaleRatio.ToFloat3();
		interactSpawnInfo.SpawnerId = 0u;
		interactSpawnInfo.SubInstanceId = interact_NewConfig.SubInstanceId;
		interactSpawnInfo.AutoAirBoxId = interact_NewConfig.AutoAirBoxId;
		interactSpawnInfo.Moveable = _interactSingalConfig.Moveable || interactInstance.SubType == 15;
		interactSpawnInfo.Camp = _interactSingalConfig.Camp;
		interactSpawnInfo.TeamId = _interactSingalConfig.TeamId;
		interactSpawnInfo.TargetPos = interact_NewConfig.TargetPosition.ToFloat3();
		interactSpawnInfo.TargetRot = interact_NewConfig.TargetRotation.ToFloat3();
		InteractSpawnInfo spawnInfo = interactSpawnInfo;
		if (interact_NewConfig.IrregularPoints != null && interact_NewConfig.IrregularPoints.Count > 0)
		{
			List<Seliz_float2> irregularPoints = interact_NewConfig.IrregularPoints;
			spawnInfo.IrregularPoints = new List<float2>(irregularPoints.Count);
			for (int i = 0; i < irregularPoints.Count; i++)
			{
				spawnInfo.IrregularPoints.Add(irregularPoints[i].ToFloat2());
			}
			spawnInfo.Radius = interact_NewConfig.Size.y;
		}
		Entity entity = InteractSpawnFinalStep(_world, spawnInfo);
		if (entity == null)
		{
			return null;
		}
		if (_interactSingalConfig.LevelUnitBindInfo.Count > 0)
		{
			LevelUtils.RegisterLogicLevelUnitBindInfo(_world, _interactSingalConfig.LevelUnitBindInfo, entity.ID);
		}
		return entity;
	}

	public static Entity InteractSpawnFinalStep(World _world, InteractSpawnInfo spawnInfo, bool forceClient = false)
	{
		if (_world.IsStandalone | forceClient)
		{
			InteractStandaloneSpawnParameters interactStandaloneSpawnParameters = _world.AcquireEntitySpawnParameters<InteractStandaloneEntityFactory, InteractStandaloneSpawnParameters>(0u);
			interactStandaloneSpawnParameters.SpawnInfo = spawnInfo;
			return _world.CreateEntity<Game>(EEntityUsage.Replicated, interactStandaloneSpawnParameters);
		}
		InteractSpawnParameters interactSpawnParameters = _world.AcquireEntitySpawnParameters<InteractEntityFactory, InteractSpawnParameters>(0u);
		interactSpawnParameters.SpawnInfo = spawnInfo;
		return _world.CreateEntity<Game>(EEntityUsage.Replicated, interactSpawnParameters);
	}

	public static void StaticInteractSpawn(World world)
	{
		if (world.IsStandalone)
		{
			return;
		}
		OriginalSceneConfigRecord_Interact originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(world, EModuleCfgType.Interact);
		if (originalSceneConfig != null)
		{
			if (originalSceneConfig.EventToSpawnEditorCfgDic.Count <= 0)
			{
				Log.Publish("[Interact]StaticInteractSpawn Fail!!! Original Config Event Dic Length 0!!!");
			}
			else if (LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_Tower))
			{
				Log.Publish("[Interact]StaticInteractSpawn EGameMode.GM_PVE_Tower");
				PVETowerStageConfig pveStageConfig = GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_Tower) as PVETowerStageConfig;
				_DoStaticInteractSpawnInTowerMode(world, pveStageConfig);
			}
			else if (LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_LITE))
			{
				Log.Publish("[Interact]StaticInteractSpawn EGameMode.GM_PVE_LITE");
				PVEPOIStageConfig pveStageConfig2 = GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_LITE) as PVEPOIStageConfig;
				_DoStaticInteractSpawnInPOIMode(world, pveStageConfig2);
			}
			else if (LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_POI))
			{
				Log.Publish("[Interact]StaticInteractSpawn EGameMode.GM_PVE_POI");
				PVEPOIStageConfig pveStageConfig3 = GameConfigManager.GetCurSingleGameConfigData(world).GetPVEStageConfig(EGameMode.GM_PVE_POI) as PVEPOIStageConfig;
				_DoStaticInteractSpawnInPOIMode(world, pveStageConfig3);
			}
			else
			{
				Log.Publish("[Interact]StaticInteractSpawn EGameMode Other, Spawn All");
				SpawnAllStaticInteract(world);
			}
		}
	}

	private static void _DoStaticInteractSpawnInTowerMode(World world, PVETowerStageConfig pveStageConfig)
	{
		if (pveStageConfig == null)
		{
			Log.Publish("[Interact]StaticInteractSpawn PveStageConfig Is Null, Spawn All Static Interact!!!");
			SpawnAllStaticInteract(world);
			return;
		}
		List<Dictionary<int, int>> staticInteractConfig = pveStageConfig.StaticInteractConfig;
		if (staticInteractConfig.Count == 0)
		{
			Log.Publish("[Interact]StaticInteractSpawn pveStageConfig.StaticInteractConfig Is Length 0, Spawn All Static Interact!!!");
			SpawnAllStaticInteract(world);
		}
		else
		{
			Log.Publish($"[Interact]StaticInteractSpawn _allAreaConfig.Count : {staticInteractConfig.Count}!!!");
			SpawnStaticInteractWithAreaRatio(world, staticInteractConfig);
		}
	}

	private static void _DoStaticInteractSpawnInPOIMode(World world, PVEPOIStageConfig pveStageConfig)
	{
		if (pveStageConfig == null)
		{
			Log.Publish("[Interact]StaticInteractSpawn PveStageConfig Is Null, Spawn All Static Interact!!!");
			SpawnAllStaticInteract(world);
			return;
		}
		List<Dictionary<int, int>> staticInteractConfig = pveStageConfig.StaticInteractConfig;
		if (staticInteractConfig.Count == 0)
		{
			Log.Publish("[Interact]StaticInteractSpawn pveStageConfig.StaticInteractConfig Is Length 0, Spawn All Static Interact!!!");
			SpawnAllStaticInteract(world);
		}
		else
		{
			Log.Publish($"[Interact]StaticInteractSpawn _allAreaConfig.Count : {staticInteractConfig.Count}!!!");
			SpawnStaticInteractWithAreaRatio(world, staticInteractConfig);
		}
	}

	private static void SpawnStaticInteractWithAreaRatio(World _world, List<Dictionary<int, int>> _areaDropLimitList)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int i = 0; i < _areaDropLimitList.Count; i++)
		{
			list.Add(0);
			foreach (KeyValuePair<int, int> item in _areaDropLimitList[i])
			{
				if (-1 == item.Key)
				{
					list[i] = 1;
					break;
				}
			}
		}
		foreach (KeyValuePair<int, List<InteractSingalConfig>> item2 in GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(_world, EModuleCfgType.Interact).AreaToSpawnEditorCfgDic)
		{
			int key = item2.Key;
			List<InteractSingalConfig> value = item2.Value;
			if (key >= _areaDropLimitList.Count || list[key] > 0)
			{
				Log.Publish($"[Interact]SpawnStaticInteractWithAreaRatio AreaId: 【{key}】 Bigger than List Count In PVEStageConfig, All Static Interact In This Area Spawn!!!");
				SpawnInteractList(_world, value, _isDynamic: false);
				continue;
			}
			foreach (KeyValuePair<int, int> item3 in _areaDropLimitList[key])
			{
				int key2 = item3.Key;
				int value2 = item3.Value;
				int num = 0;
				foreach (InteractSingalConfig item4 in value)
				{
					if (value2 > 0 && num == value2)
					{
						break;
					}
					if (!item4.IsDynamicInteract && item4.InteractSpawnInfor.dynamicInitParamIndex == key2)
					{
						SpawnSingleInteract(_world, item4);
						num++;
					}
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private static void SpawnAllStaticInteract(World world)
	{
		OriginalSceneConfigRecord_Interact originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(world, EModuleCfgType.Interact);
		if (originalSceneConfig == null)
		{
			return;
		}
		foreach (List<InteractSingalConfig> value in originalSceneConfig.EventToSpawnEditorCfgDic.Values)
		{
			if (value != null)
			{
				SpawnInteractList(world, value, _isDynamic: false);
			}
		}
	}

	private static void SpawnInteractList(World _world, List<InteractSingalConfig> _list, bool _isDynamic)
	{
		foreach (InteractSingalConfig item in _list)
		{
			if (item.IsDynamicInteract == _isDynamic)
			{
				SpawnSingleInteract(_world, item);
			}
		}
	}

	public static void SpawnSingleInteract(World world, InteractSingalConfig _singalConfig)
	{
		if (!_singalConfig.ClientOnly && _singalConfig.InteractType == 13)
		{
			SpawnInteract_New(world, _singalConfig);
		}
	}

	private static void SpawnInteract_New(World _world, InteractSingalConfig _singalConfig)
	{
		if (_singalConfig.InteractSpawnInfor is Interact_NewConfig)
		{
			SpawnInteract(_world, _singalConfig);
		}
	}

	public static void DestroyInteract(World world, uint interactId, int delayFrame = 1)
	{
		world.GetSingletonComponent<InteractDestroyComponent>().AddInteractDestroyList(world.CommandFrame + (uint)delayFrame, interactId);
	}

	public static void HandlingTriggered(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
		if (_world == null)
		{
			return;
		}
		if (_world.IsRunningClient())
		{
			HandlingTriggered_Client(_world, _handlingCollectorId, _interactId, _handleState);
			if (!_world.IsStandalone)
			{
				return;
			}
		}
		HandlingTriggered_Server(_world, _handlingCollectorId, _interactId, _handleState);
	}

	private static void HandlingTriggered_Client(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
		if (_world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId == _handlingCollectorId)
		{
			InteractHandleState interactHandleState = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractHandleState.Get(_handleState);
			if (interactHandleState != null && interactHandleState.HandleType == EInteractHandleType.BoundaryInput && ReliableMsgManager.Alloc(ReliableEventIndex<InteractHandleReliableMsg>.Index) is InteractHandleReliableMsg interactHandleReliableMsg)
			{
				interactHandleReliableMsg.RequestFrame = _world.CommandFrame;
				interactHandleReliableMsg.HandlingCollectorId = _handlingCollectorId;
				interactHandleReliableMsg.InteractEntityId = _interactId;
				interactHandleReliableMsg.HandleStateId = _handleState;
				interactHandleReliableMsg.IsTrigger = true;
				ReliableEventUtil.ClientSendReliableEvent(_world, interactHandleReliableMsg);
			}
		}
	}

	private static void HandlingTriggered_Server(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
		Entity entity = _world.GetEntity(_interactId);
		if (entity != null)
		{
			PawnUtil.GetCombatActor<CombatActorInteract>(entity).TrigHandle(_handlingCollectorId, _handleState, _world.CommandFrameTime);
		}
	}

	public static void HandlingInterrupt(World _world, uint _handlingCollectorId, uint _interactId, int _handleState, float _handlingStartTime)
	{
		if (_world == null)
		{
			return;
		}
		if (_world.IsRunningClient())
		{
			HandlingInterrupt_Client(_world, _handlingCollectorId, _interactId, _handleState);
			if (!_world.IsStandalone)
			{
				return;
			}
		}
		HandlingInterrupt_Server(_world, _handlingCollectorId, _interactId, _handleState, _handlingStartTime);
	}

	public static void HandlingInterrupt_Client(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
		if (_world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId == _handlingCollectorId)
		{
			InteractHandleState interactHandleState = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractHandleState.Get(_handleState);
			if (interactHandleState != null && interactHandleState.HandleType == EInteractHandleType.BoundaryInput && ReliableMsgManager.Alloc(ReliableEventIndex<InteractHandleReliableMsg>.Index) is InteractHandleReliableMsg interactHandleReliableMsg)
			{
				interactHandleReliableMsg.RequestFrame = _world.CommandFrame;
				interactHandleReliableMsg.HandlingCollectorId = _handlingCollectorId;
				interactHandleReliableMsg.InteractEntityId = _interactId;
				interactHandleReliableMsg.HandleStateId = _handleState;
				interactHandleReliableMsg.IsTrigger = false;
				ReliableEventUtil.ClientSendReliableEvent(_world, interactHandleReliableMsg);
			}
		}
	}

	public static void HandlingInterrupt_Server(World _world, uint _handlingCollectorId, uint _interactId, int _handleState, float _handlingStartTime)
	{
		Entity entity = _world.GetEntity(_interactId);
		if (entity != null)
		{
			PawnUtil.GetCombatActor<CombatActorInteract>(entity).InterruptHandle(_handlingCollectorId, _handleState, _world.CommandFrameTime, _handlingStartTime);
		}
	}

	public static void HandlingSucceed(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
		if (_world == null)
		{
			return;
		}
		if (_world.IsRunningClient())
		{
			HandlingSucceed_Client(_world, _handlingCollectorId, _interactId, _handleState);
			if (!_world.IsStandalone)
			{
				return;
			}
		}
		HandlingSucceed_Server(_world, _handlingCollectorId, _interactId, _handleState);
	}

	public static void HandlingSucceed_Client(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
	}

	public static void HandlingSucceed_Server(World _world, uint _handlingCollectorId, uint _interactId, int _handleState)
	{
		Entity entity = _world.GetEntity(_interactId);
		if (entity != null)
		{
			PawnUtil.GetCombatActor<CombatActorInteract>(entity).HandleSucceed(_handlingCollectorId, _handleState, _world.CommandFrameTime);
		}
	}

	public static void SelectDropItem(World _world, uint _handlingCollectorId, uint _dropItemEntityId, List<int> _pickUpParam = null)
	{
		if (_world == null)
		{
			return;
		}
		if (_world.IsRunningClient())
		{
			SelectDropItem_Client(_world, _handlingCollectorId, _dropItemEntityId, _pickUpParam);
			if (!_world.IsStandalone)
			{
				return;
			}
		}
		SelectDropItem_Server(_world, _handlingCollectorId, _dropItemEntityId, _pickUpParam);
	}

	public static void SelectDropItem_Client(World _world, uint _handlingCollectorId, uint _dropItemEntityId, List<int> _pickUpParam)
	{
		if (_world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId != _handlingCollectorId || PawnUtil.IsDead(_world.GetEntity(_handlingCollectorId)))
		{
			return;
		}
		Entity entity = _world.GetEntity(_dropItemEntityId);
		if (entity == null)
		{
			return;
		}
		int visibleEntityId = entity.GetComponent<DropItemNetDataComponent>().VisibleEntityId;
		if (visibleEntityId != -1 && GamePlayStaticUtils.GetPlayerEntityByRoleId(_world, _handlingCollectorId).ID != visibleEntityId)
		{
			return;
		}
		List<int> list = new List<int>();
		if (_pickUpParam != null)
		{
			foreach (int item in _pickUpParam)
			{
				list.Add(item);
			}
		}
		if (ReliableMsgManager.Alloc(ReliableEventIndex<DropItemSelectReliableMsg>.Index) is DropItemSelectReliableMsg dropItemSelectReliableMsg)
		{
			dropItemSelectReliableMsg.RequestFrame = _world.CommandFrame;
			dropItemSelectReliableMsg.HandlingCollectorId = _handlingCollectorId;
			dropItemSelectReliableMsg.DropItemEntityId = _dropItemEntityId;
			dropItemSelectReliableMsg.PickUpParam = list;
			ReliableEventUtil.ClientSendReliableEvent(_world, dropItemSelectReliableMsg);
		}
	}

	public static void SelectDropItem_Server(World _world, uint _handlingCollectorId, uint _dropItemEntityId, List<int> _pickUpParam)
	{
		Entity entity = _world.GetEntity(_dropItemEntityId);
		if (entity == null)
		{
			return;
		}
		DropItemShowDataComponent component = entity.GetComponent<DropItemShowDataComponent>();
		if (component == null)
		{
			return;
		}
		if (component.FollowEntityID == 0)
		{
			component.FollowEntityID = _handlingCollectorId;
		}
		component.pickUpParam = new List<int>();
		foreach (int item in _pickUpParam)
		{
			component.pickUpParam.Add(item);
		}
	}

	public static void SelectItemFromTreasureBox(World _world, uint _handlingCollectorId, uint _interactId, int _handleState, int _itemId, int _itemNum)
	{
		if (_world == null)
		{
			return;
		}
		if (_world.IsRunningClient())
		{
			SelectItemFromTreasureBox_Client(_world, _handlingCollectorId, _interactId, _handleState, _itemId, _itemNum);
			if (!_world.IsStandalone)
			{
				return;
			}
		}
		SelectItemFromTreasureBox_Server(_world, _handlingCollectorId, _interactId, _handleState, _itemId, _itemNum);
	}

	public static void SelectItemFromTreasureBox_Client(World _world, uint _handlingCollectorId, uint _interactId, int _handleState, int _itemId, int _itemNum)
	{
		if (_world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId == _handlingCollectorId && ReliableMsgManager.Alloc(ReliableEventIndex<InteractSelectItemReliableMsg>.Index) is InteractSelectItemReliableMsg interactSelectItemReliableMsg)
		{
			interactSelectItemReliableMsg.RequestFrame = _world.CommandFrame;
			interactSelectItemReliableMsg.HandlingCollectorId = _handlingCollectorId;
			interactSelectItemReliableMsg.InteractEntityId = _interactId;
			interactSelectItemReliableMsg.HandleStateId = _handleState;
			interactSelectItemReliableMsg.ItemId = _itemId;
			interactSelectItemReliableMsg.Num = _itemNum;
			ReliableEventUtil.ClientSendReliableEvent(_world, interactSelectItemReliableMsg);
		}
	}

	public static void SelectItemFromTreasureBox_Server(World _world, uint _handlingCollectorId, uint _interactId, int _handleState, int _itemId, int _itemNum)
	{
		Entity entity = _world.GetEntity(_interactId);
		if (entity != null)
		{
			PawnUtil.GetCombatActor<CombatActorInteract>(entity).SelectItemFrom(_handlingCollectorId, _handleState, _itemId, _itemNum);
		}
	}

	public static bool CheckInPvpSafeArea(World _world, Entity _checkEntity)
	{
		if (_checkEntity == null)
		{
			return false;
		}
		if (!LevelUtils.ChecKWorldValid(_world))
		{
			return false;
		}
		if (!BotUtility.SearchForSpringArea(_world, _checkEntity, out var entityId, out var _))
		{
			return false;
		}
		return _checkEntity.GetComponent<HandlingInteractComponent, Game>()?.BoundaryInteractSet.Contains(entityId) ?? false;
	}

	public static HandlingRecordData PopHandlingRecordData()
	{
		if (!mHandlingRecordDataPool.TryPop(out HandlingRecordData result))
		{
			return new HandlingRecordData();
		}
		return result;
	}

	public static void PushHandlingRecordData(HandlingRecordData _data)
	{
		if (_data != null)
		{
			_data.Clear();
			mHandlingRecordDataPool.Push(_data);
		}
	}
}

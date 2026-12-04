using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class DriftPlatformUtil
{
	private static bool CheckWorld(World _world)
	{
		if (_world == null)
		{
			return false;
		}
		return true;
	}

	public static void SpawnAllStaticDriftPlatform(World _world, List<Entity> _receiveList = null)
	{
		if (!CheckWorld(_world))
		{
			return;
		}
		List<SingleDriftPlatformConfig> staticSingleConfigList = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_DriftPlatform>(_world, EModuleCfgType.DriftPlatform).StaticSingleConfigList;
		if (staticSingleConfigList.Count == 0)
		{
			return;
		}
		foreach (SingleDriftPlatformConfig item in staticSingleConfigList)
		{
			Entity entity = SpawnSingleDriftPlatform(_world, item);
			if (entity != null)
			{
				_receiveList?.Add(entity);
			}
		}
	}

	public static void SpawnDynamicDriftPlatformByEventName(World _world, string _eventName, List<Entity> _receiveList = null)
	{
		if (!CheckWorld(_world))
		{
			return;
		}
		List<SingleDriftPlatformConfig> originalConfigListByEventName = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_DriftPlatform>(_world, EModuleCfgType.DriftPlatform).GetOriginalConfigListByEventName(_eventName);
		if (originalConfigListByEventName.Count == 0)
		{
			return;
		}
		foreach (SingleDriftPlatformConfig item in originalConfigListByEventName)
		{
			if (item.IsDynamic)
			{
				Entity entity = SpawnSingleDriftPlatform(_world, item);
				if (entity != null)
				{
					_receiveList?.Add(entity);
				}
			}
		}
	}

	public static Entity SpawnSingleDynamicDriftPlatform(World _world, SingleDriftPlatformConfig _singleConfig)
	{
		if (!CheckWorld(_world))
		{
			return null;
		}
		if (!_singleConfig.IsDynamic)
		{
			return null;
		}
		return SpawnSingleDriftPlatform(_world, _singleConfig);
	}

	public static Entity SpawnSingleDriftPlatform(World _world, SingleDriftPlatformConfig _singleConfig)
	{
		if (_singleConfig == null)
		{
			return null;
		}
		DriftPlatformSpawnInfo driftPlatformSpawnInfo = new DriftPlatformSpawnInfo();
		driftPlatformSpawnInfo.EventName = _singleConfig.EventName;
		driftPlatformSpawnInfo.InstanceId = _singleConfig.InstanceId;
		driftPlatformSpawnInfo.IsDynamic = _singleConfig.IsDynamic;
		driftPlatformSpawnInfo.SpawnPos = _singleConfig.SpawnPoint.ToFloat3();
		driftPlatformSpawnInfo.SpawnRot = _singleConfig.SpawnEuler.ToFloat3();
		driftPlatformSpawnInfo.SpawnScale = _singleConfig.SpawnScale.ToFloat3();
		driftPlatformSpawnInfo.Center = _singleConfig.Center.ToFloat3();
		driftPlatformSpawnInfo.Radius = _singleConfig.Radius;
		driftPlatformSpawnInfo.HalfExtents = _singleConfig.Size.ToFloat3() * 0.5f;
		driftPlatformSpawnInfo.FirstDelayTime = _singleConfig.FirstDelayTime;
		driftPlatformSpawnInfo.MidwayDelayTime = _singleConfig.MidwayDelayTime;
		driftPlatformSpawnInfo.LastDelayTime = _singleConfig.LastDelayTime;
		driftPlatformSpawnInfo.TransCostTime = _singleConfig.TransCostTime;
		driftPlatformSpawnInfo.RoadMoveType = _singleConfig.RoadMoveType;
		driftPlatformSpawnInfo.DoorStateOfStart = _singleConfig.DoorStateOfStart;
		driftPlatformSpawnInfo.DoorStateOfStop = _singleConfig.DoorStateOfStop;
		DriftPlatformSpawnInfo spawnInfo = driftPlatformSpawnInfo;
		for (int i = 0; i < _singleConfig.RoadTargetList.Count; i++)
		{
			spawnInfo.RoadTargets.Add(_singleConfig.RoadTargetList[i].ToFloat3());
		}
		DriftPlatformSpawnParameters driftPlatformSpawnParameters = _world.AcquireEntitySpawnParameters<DriftPlatformEntityFactory, DriftPlatformSpawnParameters>(0u);
		driftPlatformSpawnParameters.SpawnInfo = spawnInfo;
		Entity entity = _world.CreateEntity<Game>(EEntityUsage.Replicated, driftPlatformSpawnParameters);
		if (entity == null)
		{
			return null;
		}
		SceneChildManageComponent component = entity.GetComponent<SceneChildManageComponent, Game>();
		component.InitOriginalChildConfigDic(_singleConfig.ChildConfigCollectorList);
		DriftPlatformNetDataComponent component2 = entity.GetComponent<DriftPlatformNetDataComponent, Game>();
		foreach (CompositeOrganChildConfig childConfigCollector in _singleConfig.ChildConfigCollectorList)
		{
			DynamicSpawnChild(_world, entity, component2, component, childConfigCollector);
		}
		return entity;
	}

	public static void DynamicSpawnChild(World _world, uint _driftPlatformId, int _childIndex)
	{
		if (CheckWorld(_world))
		{
			Entity entity = _world.GetEntity(_driftPlatformId);
			DynamicSpawnChild(_world, entity, _childIndex);
		}
	}

	public static void DynamicSpawnChild(World _world, Entity _entity, int _childIndex)
	{
		if (!CheckWorld(_world) || _entity == null)
		{
			return;
		}
		DriftPlatformNetDataComponent component = _entity.GetComponent<DriftPlatformNetDataComponent, Game>();
		if (component == null)
		{
			return;
		}
		SceneChildManageComponent component2 = _entity.GetComponent<SceneChildManageComponent, Game>();
		if (component2 != null)
		{
			CompositeOrganChildConfig originalChildConfig = component2.GetOriginalChildConfig(_childIndex);
			if (originalChildConfig != null)
			{
				DynamicSpawnChild(_world, _entity, component, component2, originalChildConfig);
			}
		}
	}

	private static void DynamicSpawnChild(World _world, Entity _driftPlatformEntity, DriftPlatformNetDataComponent _netDataCom, SceneChildManageComponent _childCom, CompositeOrganChildConfig _childConfig)
	{
		if (_childConfig.ModuleType == EModuleCfgType.Interact)
		{
			Entity entity = CreateChild_Interact(_world, _netDataCom.EventName, _childConfig);
			if (entity != null)
			{
				_childCom.AddChild(entity.ID, _childConfig);
				MoveUtil.TryAddCarryingEntity(_world, _driftPlatformEntity, entity);
			}
		}
	}

	private static Entity CreateChild_Interact(World _world, string _eventName, CompositeOrganChildConfig _childConfig)
	{
		if (!(_childConfig.SingleConfig is InteractSingalConfig interactSingalConfig))
		{
			return null;
		}
		interactSingalConfig.Moveable = true;
		Entity entity = InteractUtils.SpawnInteract(_world, interactSingalConfig);
		if (entity == null)
		{
			return null;
		}
		return entity;
	}
}

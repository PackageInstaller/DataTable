using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class CompositeOrganUtils
{
	private static bool CheckWorld(World _world)
	{
		if (_world == null)
		{
			return false;
		}
		if (_world.IsStandalone)
		{
			return false;
		}
		return true;
	}

	public static void SpawnStaticCompositeOrgan(World _world, List<Entity> _receiveList = null)
	{
		if (!CheckWorld(_world))
		{
			return;
		}
		List<CompositeOrganSingleConfig> staticSingleConfigList = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_CompositeOrgan>(_world, EModuleCfgType.CompositeOrgan).StaticSingleConfigList;
		if (staticSingleConfigList.Count == 0)
		{
			return;
		}
		foreach (CompositeOrganSingleConfig item in staticSingleConfigList)
		{
			Entity entity = SpawnSingleCompositeOrgan(_world, item, _isDynamic: false);
			if (entity != null)
			{
				_receiveList?.Add(entity);
			}
		}
	}

	public static void SpawnDynamicCompositeOrganByEventName(World _world, string _eventName, List<Entity> _receiveList = null)
	{
		if (!CheckWorld(_world))
		{
			return;
		}
		List<CompositeOrganSingleConfig> originalConfigListByEventName = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_CompositeOrgan>(_world, EModuleCfgType.CompositeOrgan).GetOriginalConfigListByEventName(_eventName);
		if (originalConfigListByEventName.Count == 0)
		{
			return;
		}
		foreach (CompositeOrganSingleConfig item in originalConfigListByEventName)
		{
			Entity entity = SpawnSingleCompositeOrgan(_world, item, _isDynamic: true);
			if (entity != null)
			{
				_receiveList?.Add(entity);
			}
		}
	}

	public static Entity SpawnDynamicCompositeOrgan(World _world, CompositeOrganSingleConfig _singleConfig)
	{
		if (!CheckWorld(_world))
		{
			return null;
		}
		return SpawnSingleCompositeOrgan(_world, _singleConfig, _isDynamic: true);
	}

	public static Entity SpawnSingleCompositeOrgan(World _world, CompositeOrganSingleConfig _singleOrganConfig, bool _isDynamic)
	{
		if (_singleOrganConfig == null)
		{
			return null;
		}
		if (_singleOrganConfig.IsDynamic != _isDynamic)
		{
			return null;
		}
		CompositeOrganSpawnInfo spawnInfo = new CompositeOrganSpawnInfo
		{
			EventName = _singleOrganConfig.EventName,
			InstanceId = _singleOrganConfig.InstanceId,
			CompositeOrganType = _singleOrganConfig.CompositeOrganType
		};
		CompositeOrganSpawnParameters compositeOrganSpawnParameters = _world.AcquireEntitySpawnParameters<CompositeOrganEntityFactor, CompositeOrganSpawnParameters>(0u);
		compositeOrganSpawnParameters.SpawnInfo = spawnInfo;
		Entity entity = _world.CreateEntity<Game>(EEntityUsage.Replicated, compositeOrganSpawnParameters);
		if (entity == null)
		{
			return null;
		}
		SceneChildManageComponent component = entity.GetComponent<SceneChildManageComponent, Game>();
		component.InitOriginalChildConfigDic(_singleOrganConfig.ChildConfigCollectorList);
		CompositeOrganNetDataComponent component2 = entity.GetComponent<CompositeOrganNetDataComponent, Game>();
		foreach (CompositeOrganChildConfig childConfigCollector in _singleOrganConfig.ChildConfigCollectorList)
		{
			if (childConfigCollector.SpawnWithOrgan)
			{
				DynamicSpawnChild(_world, entity, component2, component, childConfigCollector);
			}
		}
		_world.GetService<IFlowService>("FlowService")?.ActiveFlow(_world, EFlowControllerType.Entity, (int)entity.ID);
		return entity;
	}

	public static void DynamicSpawnChild(World _world, uint _organId, int _childIndex)
	{
		if (CheckWorld(_world))
		{
			Entity entity = _world.GetEntity(_organId);
			DynamicSpawnChild(_world, entity, _childIndex);
		}
	}

	public static void DynamicSpawnChild(World _world, Entity _organEntity, int _childIndex)
	{
		if (!CheckWorld(_world) || _organEntity == null)
		{
			return;
		}
		CompositeOrganNetDataComponent component = _organEntity.GetComponent<CompositeOrganNetDataComponent, Game>();
		if (component == null)
		{
			return;
		}
		SceneChildManageComponent component2 = _organEntity.GetComponent<SceneChildManageComponent, Game>();
		if (component2 != null)
		{
			CompositeOrganChildConfig originalChildConfig = component2.GetOriginalChildConfig(_childIndex);
			if (originalChildConfig != null)
			{
				DynamicSpawnChild(_world, _organEntity, component, component2, originalChildConfig);
			}
		}
	}

	private static void DynamicSpawnChild(World _world, Entity _organEntity, CompositeOrganNetDataComponent _netDataCom, SceneChildManageComponent _childCom, CompositeOrganChildConfig _childConfig)
	{
		switch (_childConfig.ModuleType)
		{
		case EModuleCfgType.Interact:
		{
			Entity entity2 = CreateChild_Interact(_world, _organEntity, _netDataCom.EventName, _childConfig);
			if (entity2 != null)
			{
				_childCom.AddChild(entity2.ID, _childConfig);
			}
			break;
		}
		case EModuleCfgType.DriftPlatform:
		{
			Entity entity = CreateChild_DriftPlatform(_world, _organEntity, _netDataCom.EventName, _childConfig);
			if (entity != null)
			{
				_childCom.AddChild(entity.ID, _childConfig);
			}
			break;
		}
		}
	}

	private static Entity CreateChild_Interact(World _world, Entity _organEntity, string _organEventName, CompositeOrganChildConfig _childConfig)
	{
		if (!(_childConfig.SingleConfig is InteractSingalConfig interactSingalConfig))
		{
			return null;
		}
		Entity entity = InteractUtils.SpawnInteract(_world, interactSingalConfig);
		if (entity == null)
		{
			return null;
		}
		if (_childConfig.SpecialType == ECompositeOrganChildSpecialType.DpCtrl)
		{
			InteractDpCtrlComponent interactDpCtrlComponent = entity.AddComponent<InteractDpCtrlComponent>(1);
			interactDpCtrlComponent.CtrlIndex = _childConfig.DpCtrlIndex;
			interactDpCtrlComponent.AllCtrlIndexList.AddRange(_childConfig.DpIndexList);
			interactDpCtrlComponent.ParentOrganId = _organEntity.ID;
		}
		else if (_childConfig.SpecialType == ECompositeOrganChildSpecialType.JumpPlan)
		{
			InteractJumpPlanComponent interactJumpPlanComponent = entity.AddComponent<InteractJumpPlanComponent>(1);
			interactJumpPlanComponent.JumpDuration = _childConfig.JumpDuration;
			interactJumpPlanComponent.JumpScale = _childConfig.JumpScale.ToFloat3();
		}
		return entity;
	}

	private static Entity CreateChild_DriftPlatform(World _world, Entity _organEntity, string _organEventName, CompositeOrganChildConfig _childConfig)
	{
		if (!(_childConfig.SingleConfig is SingleDriftPlatformConfig singleConfig))
		{
			return null;
		}
		Entity entity = DriftPlatformUtil.SpawnSingleDriftPlatform(_world, singleConfig);
		if (entity == null)
		{
			return null;
		}
		return entity;
	}
}

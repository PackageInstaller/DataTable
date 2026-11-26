using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World;
using Azur.Gameplay.World.Service.Map;
using Gameplay.World.Units.World.DestroyShow;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldItem : WorldUnit, IServerPresenceStateHandler
{
	private EDelayDestroyType m_DelayDestroyType;

	private const string delayDestroy = "delayDestroy";

	private string m_RegisteredEventGroupKey = string.Empty;

	public override string ClassName => "WorldItem";

	public bool NeedsServerDamageSync
	{
		get
		{
			if (SpawnerId == 0)
			{
				return false;
			}
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
			if (data != null && data.damageSourceElements != null)
			{
				return data.damageSourceElements.Count > 0;
			}
			return false;
		}
	}

	public WorldItemServerInstanceComponent ServerInstance => GetComponent<WorldItemServerInstanceComponent>();

	internal WorldItemServerCreateContext ServerCreateContext => m_CreateDataCache?.serverCreateContext ?? default(WorldItemServerCreateContext);

	public void SetServerPresenceState(ulong agentUid, ESvrObjPresenceState state, int objIndex = -1)
	{
		WorldItemServerInstanceComponent serverInstance = ServerInstance;
		if (serverInstance == null)
		{
			return;
		}
		switch (state)
		{
		case ESvrObjPresenceState.Disappear:
			serverInstance.OnServerDisappear(agentUid);
			break;
		case ESvrObjPresenceState.Appear:
		{
			if (AzurWorld.service.TryGetMultipleAoiRecord(agentUid, out var dt))
			{
				serverInstance.OnServerAppear(dt);
			}
			break;
		}
		}
	}

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		CheckServerAuthComponent();
		CheckVirtualStateComponent();
		CheckUnitWorldmapExpandParam();
		CheckComponents();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		DeregisterUnitGroupRelated();
		base.OnDispose(varlist);
		m_DelayDestroyType = EDelayDestroyType.None;
		m_RegisteredEventGroupKey = string.Empty;
	}

	public override bool TryGetAOIObjectCreateData(out AOIBaseInfo aoiCreateData, out WorldInstanceCreationData creationData)
	{
		if (!base.TryGetAOIObjectCreateData(out aoiCreateData, out creationData))
		{
			return false;
		}
		creationData.aoiCallbacks = this;
		return true;
	}

	protected override void OnWorldInstanceCreated(IWorldInstance iWorldInstance)
	{
		ExtraInit(iWorldInstance);
		base.OnWorldInstanceCreated(iWorldInstance);
		SetDelayDestroy();
		GetComponent<InteractionComponent>()?.RefreshInteract();
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data != null && data.ObjectType == EWorldObjectType.PuzzleChestItem)
		{
			AddComponent<AzurUnitStateDriverComponent>();
		}
		if (iWorldInstance is WorldItemEntity worldItemEntity)
		{
			CheckEntityCreatedRelated(worldItemEntity);
		}
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
		GetComponent<InteractionComponent>()?.RemoveInteract();
	}

	public override bool OnDelayDestroyUpdate(float deltaTime)
	{
		if (m_DelayDestroyType != EDelayDestroyType.None)
		{
			GetComponent<DestroyShowComponent>()?.OnDelayDestroyUpdate(deltaTime);
			GetComponent<RenderersEffectComponent>()?.OnDelayDestroyUpdate(deltaTime);
		}
		return base.OnDelayDestroyUpdate(deltaTime);
	}

	protected override void OnDestroyStart()
	{
		if (m_DelayDestroyType != EDelayDestroyType.None)
		{
			DestroyShowComponent destroyShowComponent = GetComponent<DestroyShowComponent>();
			if (destroyShowComponent == null)
			{
				destroyShowComponent = AddComponent<DestroyShowComponent>();
			}
			destroyShowComponent.Play(DestroyShowExecuteType.Treasure);
		}
	}

	private void SetDelayDestroy()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (!(data == null))
		{
			string expandParam = data.GetExpandParam("delayDestroy");
			if (!string.IsNullOrEmpty(expandParam))
			{
				m_DelayDestroyType = (EDelayDestroyType)Enum.Parse(typeof(EDelayDestroyType), expandParam);
			}
		}
	}

	protected override void OnAOILevelChange(EAOILevel aoiLevel)
	{
		DispatchAOILevelChange(aoiLevel);
	}

	private void DispatchAOILevelChange(EAOILevel aoiLevel)
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldItemAOILevelChange worldItemAOILevelChange)
			{
				worldItemAOILevelChange.OnAOILevelChange(aoiLevel);
			}
		}
	}

	private void CheckVirtualStateComponent()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (!(data == null))
		{
			TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
			if (data2.rowOffset != 0 && data2.GetShouldUseVirtualState())
			{
				AddComponent<WorldUnitVirtualStateComponent>();
			}
		}
	}

	private void ExtraInit(IWorldInstance iWorldInstance)
	{
		ItemModelControl itemModelControl = null;
		if (iWorldInstance is WorldInstance worldInstance)
		{
			itemModelControl = worldInstance.GetComponent<ItemModelControl>();
			if ((bool)itemModelControl && itemModelControl.worldItemDataAggregate != null)
			{
				itemModelControl.worldItemDataAggregate.SetWorldUnitId(id);
			}
		}
		else if (iWorldInstance is WorldItemEntity worldItemEntity)
		{
			if (worldItemEntity.model is ItemModelControl itemModelControl2 && itemModelControl2.worldItemDataAggregate != null)
			{
				itemModelControl = itemModelControl2;
				itemModelControl.worldItemDataAggregate.SetWorldUnitId(id);
			}
			else
			{
				GameObject gameObject = worldItemEntity.model?.gameObject;
				if ((bool)gameObject)
				{
					WorldItemDataAggregate component = gameObject.GetComponent<WorldItemDataAggregate>();
					if ((bool)component)
					{
						component.SetWorldUnitId(id);
					}
				}
			}
		}
		if (GetComponent<WorldUnitVirtualStateComponent>() == null && (bool)itemModelControl && (bool)itemModelControl.Get<WorldItemVirtualStatesController>())
		{
			AddComponent<WorldUnitVirtualStateComponent>();
		}
	}

	private void CheckUnitWorldmapExpandParam()
	{
		TDWorldmap data = TDWorldmapTable.GetData(WorldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			CheckEventGroup(data);
			CheckSwitchGroup(data);
			CheckWorldPointList(data);
		}
	}

	private void DeregisterUnitGroupRelated()
	{
		DeregisterEventGroup();
		DeregisterSwitchGroupTarget();
	}

	private void CheckEventGroup(TDWorldmap worldMapConfig)
	{
		string expandParam = worldMapConfig.GetExpandParam("eventGroup");
		if (!string.IsNullOrEmpty(expandParam))
		{
			m_RegisteredEventGroupKey = expandParam;
			WorldUnitEventGroupComponent worldUnitEventGroupComp = AddComponent<WorldUnitEventGroupComponent>();
			AzurWorld.WorldUnitGroupManager.RegisterWorldUnitOnCreateWorldUnit(expandParam, WorldMapId, id, worldUnitEventGroupComp);
		}
	}

	private void DeregisterEventGroup()
	{
		if (!string.IsNullOrEmpty(m_RegisteredEventGroupKey))
		{
			AzurWorld.WorldUnitGroupManager.DeregisterEventGroup(m_RegisteredEventGroupKey, id);
			m_RegisteredEventGroupKey = string.Empty;
		}
	}

	private void DeregisterSwitchGroupTarget()
	{
		WorldUnitSwitchGroupTargetComponent component = GetComponent<WorldUnitSwitchGroupTargetComponent>();
		if (component != null)
		{
			AzurWorld.WorldUnitGroupManager.DeregisterSwitchGroupTarget(component);
		}
	}

	private void CheckSwitchGroup(TDWorldmap worldMapConfig)
	{
		string expandParam = worldMapConfig.GetExpandParam("switch");
		if (!string.IsNullOrEmpty(expandParam))
		{
			string[] array = expandParam.Split("~");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (array2.Length != 0)
				{
					string switchGroupName = array2[0];
					bool isOneWaySwitch = false;
					if (array2.Length > 1)
					{
						isOneWaySwitch = array2[1] == "1";
					}
					WorldUnitSwitchGroupSwitchComponent worldUnitSwitchGroupSwitchComponent = GetComponent<WorldUnitSwitchGroupSwitchComponent>() ?? AddComponent<WorldUnitSwitchGroupSwitchComponent>();
					worldUnitSwitchGroupSwitchComponent.AddSwitchGroup(switchGroupName, isOneWaySwitch);
					AzurWorld.WorldUnitGroupManager.RegisterSwitchGroupSwitchComponent(switchGroupName, worldUnitSwitchGroupSwitchComponent);
				}
			}
		}
		expandParam = worldMapConfig.GetExpandParam("switchTarget");
		if (!string.IsNullOrEmpty(expandParam) && WorldUnitSwitchTargetConfig.TryParse(expandParam, out var config))
		{
			WorldUnitSwitchGroupTargetComponent worldUnitSwitchGroupTargetComponent = AddComponent<WorldUnitSwitchGroupTargetComponent>();
			worldUnitSwitchGroupTargetComponent.Init(config);
			AzurWorld.WorldUnitGroupManager.RegisterSwitchGroupTarget(worldUnitSwitchGroupTargetComponent);
		}
	}

	private void CheckWorldPointList(TDWorldmap worldMapConfig)
	{
		string expandParam = worldMapConfig.GetExpandParam("worldPointList");
		if (!string.IsNullOrEmpty(expandParam))
		{
			WorldUnitWorldPointListComponent worldUnitWorldPointListComponent = AddComponent<WorldUnitWorldPointListComponent>();
			string[] array = expandParam.Split("~");
			foreach (string rawValue in array)
			{
				worldUnitWorldPointListComponent.ParseAndAdd(rawValue);
			}
		}
	}

	private void CheckEntityCreatedRelated(WorldItemEntity worldItemEntity)
	{
		TDWorldmap data = TDWorldmapTable.GetData(WorldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			CheckOverrideColliderType(data, worldItemEntity);
		}
	}

	private void CheckOverrideColliderType(TDWorldmap worldMapConfig, WorldItemEntity worldItemEntity)
	{
		string expandParam = worldMapConfig.GetExpandParam("overrideColliderType");
		if (!string.IsNullOrEmpty(expandParam))
		{
			if (int.TryParse(expandParam, out var result))
			{
				worldItemEntity.data.SetCollisionType(1 << result);
			}
			else
			{
				MJLog.LogError("WorldItem | CheckOverrideColliderType | 解析碰撞类型失败: {0}", expandParam, ELogModule.WorldItem);
			}
		}
	}

	private void CheckServerAuthComponent()
	{
		if (NeedsServerDamageSync)
		{
			AddComponent<WorldItemServerInstanceComponent>();
		}
	}

	private void CheckComponents()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data != null)
		{
			if (data.ObjectType == EWorldObjectType.MoveVehicleItem)
			{
				AddComponent<MoveVehicleComponent>();
			}
			if (data.ObjectType == EWorldObjectType.BounceItem)
			{
				AddComponent<BounceComponent>();
			}
		}
	}
}

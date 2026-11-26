using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class MapObjSyncComponent : AzurUnitComponent
{
	public int worldMapId;

	private ObjectServerData m_ServerData;

	private bool m_IsObjectControl;

	public Action<ObjectServerData> onRefresh;

	public Action<bool> onObjectControlRefresh;

	public WorldUnit TargetUnit { get; private set; }

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
		worldMapId = TargetUnit.WorldMapId;
		m_IsObjectControl = AzurWorld.service.map.IsObjectControl(worldMapId);
		m_ServerData = AzurWorld.service.map.GetServerData(worldMapId);
		SetBaseStateData();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
		m_ServerData = null;
		onRefresh = null;
		onObjectControlRefresh = null;
		TargetUnit = null;
		worldMapId = 0;
	}

	private void SetBaseStateData()
	{
		WorldUnitStateComponent component = TargetUnit.GetComponent<WorldUnitStateComponent>();
		WorldUnitVirtualStateComponent component2 = TargetUnit.GetComponent<WorldUnitVirtualStateComponent>();
		if (m_ServerData != null)
		{
			component.SetStep((int)m_ServerData.stateData.step);
			component.SetWorldBlood((int)m_ServerData.stateData.curHp);
			component.SetStateComplete(m_ServerData.complete);
			component2?.SyncVirtualStateFromServer(m_ServerData.stateData.step);
		}
		else if (TargetUnit.ObjectType == EWorldObjectType.RepairVehicleItem)
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
			component.SetStateComplete(data != null && data.InitialComplete);
		}
		else
		{
			component.ResetStateData();
		}
	}

	public void RefreshSyncStateData(ObjectServerData serverData)
	{
		m_ServerData = serverData;
		SetBaseStateData();
		onRefresh?.Invoke(m_ServerData);
	}

	public T GetSyncData<T>() where T : SyncData
	{
		ObjectServerData serverData = m_ServerData;
		if (serverData == null)
		{
			return null;
		}
		return serverData.GetSyncData<T>();
	}

	public void RefreshObjectControlState()
	{
		bool flag = AzurWorld.service.map.IsObjectControl(worldMapId);
		if (flag != m_IsObjectControl)
		{
			m_IsObjectControl = flag;
			onObjectControlRefresh?.Invoke(flag);
		}
	}

	public bool IsObjectControl()
	{
		return m_IsObjectControl;
	}

	private void OnOnlineModeChange(EWorldEvent eventType, VarList varList)
	{
		RefreshObjectControlState();
	}
}

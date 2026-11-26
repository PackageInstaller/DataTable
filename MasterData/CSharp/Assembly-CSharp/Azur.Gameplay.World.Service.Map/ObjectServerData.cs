using System;
using System.Collections.Generic;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.Service.Map;

public class ObjectServerData : IClass
{
	public int objectId;

	public bool dirty;

	public bool active;

	public bool complete;

	public long lastInteractTime;

	public long nextRefreshTime;

	public CommonState.StateData stateData;

	public Vector3 bornPosition;

	public bool hasBornPositionSet;

	public int mapId;

	public bool isControl;

	public Dictionary<ulong, ServerPresenceData> presenceAgents = new Dictionary<ulong, ServerPresenceData>();

	private SyncData _syncData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void AddPresenceData(ulong agentId, int svrObjIndex, ESvrObjPresenceState state)
	{
		if (!presenceAgents.TryGetValue(agentId, out var value))
		{
			value = default;
		}
		value.svrObjIndex = svrObjIndex;
		value.state = state;
		presenceAgents.set_Item(agentId, value);
	}

	public void SetPresenceData(ulong agentId, ESvrObjPresenceState state)
	{
		if (presenceAgents.TryGetValue(agentId, out var value))
		{
			value.state = state;
			presenceAgents.set_Item(agentId, value);
		}
		else
		{
			AddPresenceData(agentId, -1, state);
		}
	}

	public bool TryGetPresenceData(ulong agentId, out ServerPresenceData presenceData)
	{
		return presenceAgents.TryGetValue(agentId, out presenceData);
	}

	public void RemovePresenceData(ulong agentId)
	{
		presenceAgents.Remove(agentId);
	}

	private void ClearPresenceData()
	{
		presenceAgents.Clear();
	}

	public void OnReset()
	{
		ClearPresenceData();
		SetDefault();
	}

	public void SetDefault()
	{
		objectId = 0;
		active = true;
		dirty = false;
		complete = false;
		lastInteractTime = 0L;
		nextRefreshTime = 0L;
		stateData = default;
		bornPosition = default;
		hasBornPositionSet = false;
		isControl = true;
		if (_syncData != null)
		{
			ClassManager.Free(_syncData);
			_syncData = null;
		}
	}

	public void ResetSyncData()
	{
		objectId = 0;
		active = true;
		dirty = false;
		complete = false;
		lastInteractTime = 0L;
		nextRefreshTime = 0L;
		stateData = default;
		if (_syncData != null)
		{
			_syncData.GenDefault();
		}
	}

	public void ParseSyncData(WorldObj.ExpandData expandData, Type syncDataType)
	{
		if (_syncData == null)
		{
			_syncData = (SyncData)ClassManager.Get(syncDataType);
			_syncData.worldMapId = objectId;
			_syncData.mapId = mapId;
		}
		if (expandData != null)
		{
			_syncData.ParseExpand(expandData);
		}
	}

	public T GetSyncData<T>() where T : SyncData
	{
		return _syncData as T;
	}
}

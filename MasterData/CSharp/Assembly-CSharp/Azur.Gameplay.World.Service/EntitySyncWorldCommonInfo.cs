using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Service;

public class EntitySyncWorldCommonInfo : IClass
{
	private Dictionary<ulong, Dictionary<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>> m_SyncWorldCommonInfoDict = new Dictionary<ulong, Dictionary<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		ClearData();
	}

	public void Init()
	{
	}

	public void SendWorldCommonInfo(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key, int value)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			WorldSyncCommonValue worldSyncCommonValue = ProtoFactory.Get<WorldSyncCommonValue>();
			worldSyncCommonValue.key = (uint)key;
			worldSyncCommonValue.value = ProtoFactory.Get<WorldSyncCommonValue.Value>();
			worldSyncCommonValue.value.intValue = value;
			WorldObjCommonValueListSync worldObjCommonValueListSync = ProtoFactory.Get<WorldObjCommonValueListSync>();
			WorldObjCommonValueSync worldObjCommonValueSync = ProtoFactory.Get<WorldObjCommonValueSync>();
			worldObjCommonValueSync.uuid = uuid;
			worldObjCommonValueSync.values.Add(worldSyncCommonValue);
			worldObjCommonValueListSync.objs.Add(worldObjCommonValueSync);
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjCommonValueListSync, worldObjCommonValueListSync, null, isMask: false);
		}
	}

	public void SendWorldCommonInfo(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key, float value)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			WorldSyncCommonValue worldSyncCommonValue = ProtoFactory.Get<WorldSyncCommonValue>();
			worldSyncCommonValue.key = (uint)key;
			worldSyncCommonValue.value = ProtoFactory.Get<WorldSyncCommonValue.Value>();
			worldSyncCommonValue.value.floatValue = value;
			WorldObjCommonValueListSync worldObjCommonValueListSync = ProtoFactory.Get<WorldObjCommonValueListSync>();
			WorldObjCommonValueSync worldObjCommonValueSync = ProtoFactory.Get<WorldObjCommonValueSync>();
			worldObjCommonValueSync.uuid = uuid;
			worldObjCommonValueSync.values.Add(worldSyncCommonValue);
			worldObjCommonValueListSync.objs.Add(worldObjCommonValueSync);
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjCommonValueListSync, worldObjCommonValueListSync, null, isMask: false);
		}
	}

	public void SendWorldCommonInfo(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key, bool value)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			WorldSyncCommonValue worldSyncCommonValue = ProtoFactory.Get<WorldSyncCommonValue>();
			worldSyncCommonValue.key = (uint)key;
			worldSyncCommonValue.value = ProtoFactory.Get<WorldSyncCommonValue.Value>();
			worldSyncCommonValue.value.boolValue = value;
			WorldObjCommonValueListSync worldObjCommonValueListSync = ProtoFactory.Get<WorldObjCommonValueListSync>();
			WorldObjCommonValueSync worldObjCommonValueSync = ProtoFactory.Get<WorldObjCommonValueSync>();
			worldObjCommonValueSync.uuid = uuid;
			worldObjCommonValueSync.values.Add(worldSyncCommonValue);
			worldObjCommonValueListSync.objs.Add(worldObjCommonValueSync);
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldObjCommonValueListSync, worldObjCommonValueListSync, null, isMask: false);
		}
	}

	public void SyncWorldCommonInfo(ulong uuid, List<WorldSyncCommonValue> list)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			for (int i = 0; i < list.Count; i++)
			{
				WorldSyncCommonValue worldSyncCommonValue = list.get_Item(i);
				TryGetSyncWorldCommonInfoBlock(uuid, (WorldConst.EWorldSyncCommonInfoKey)worldSyncCommonValue.key).SyncInfo(worldSyncCommonValue.value);
			}
		}
	}

	public SyncWorldCommonInfoBlock GetSyncInfo(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key)
	{
		if (m_SyncWorldCommonInfoDict.TryGetValue(uuid, out var value) && value.TryGetValue(key, out var value2))
		{
			if (value2.IsValide)
			{
				return value2;
			}
			return null;
		}
		return null;
	}

	private SyncWorldCommonInfoBlock TryGetSyncWorldCommonInfoBlock(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key)
	{
		if (!m_SyncWorldCommonInfoDict.TryGetValue(uuid, out var value))
		{
			value = AzurCollectionPool<Dictionary<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>, KeyValuePair<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>>.Get();
			value.Clear();
			m_SyncWorldCommonInfoDict.set_Item(uuid, value);
		}
		if (!value.TryGetValue(key, out var value2))
		{
			value2 = ClassManager.Get<SyncWorldCommonInfoBlock>();
			value2.Init(key);
			value.set_Item(key, value2);
		}
		return value2;
	}

	public void RemoveSyncInfo(ulong uuid)
	{
		if (!m_SyncWorldCommonInfoDict.Remove(uuid, out var value))
		{
			return;
		}
		foreach (SyncWorldCommonInfoBlock value2 in value.Values)
		{
			ClassManager.Free(value2);
		}
		value.Clear();
		AzurCollectionPool<Dictionary<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>, KeyValuePair<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>>.Release(value);
		m_SyncWorldCommonInfoDict.Remove(uuid);
	}

	public void ClearData()
	{
		foreach (Dictionary<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock> value in m_SyncWorldCommonInfoDict.Values)
		{
			foreach (SyncWorldCommonInfoBlock value2 in value.Values)
			{
				ClassManager.Free(value2);
			}
			value.Clear();
			AzurCollectionPool<Dictionary<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>, KeyValuePair<WorldConst.EWorldSyncCommonInfoKey, SyncWorldCommonInfoBlock>>.Release(value);
		}
		m_SyncWorldCommonInfoDict.Clear();
	}

	public void AddListener(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key, IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener listener)
	{
		TryGetSyncWorldCommonInfoBlock(uuid, key).AddListener(listener);
	}

	public void RemoveListener(ulong uuid, WorldConst.EWorldSyncCommonInfoKey key, IEventDispatcher<WorldConst.EWorldSyncCommonInfoKey>.Listener listener)
	{
		if (m_SyncWorldCommonInfoDict.TryGetValue(uuid, out var value) && value.TryGetValue(key, out var value2))
		{
			value2.RemoveListener(listener);
		}
	}
}

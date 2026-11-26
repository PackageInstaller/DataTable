using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.Azur.BossFirstChest;

public class BossFirstChestManager : BasePlay
{
	private readonly Dictionary<uint, BossFirstChestData> m_DataMap = new Dictionary<uint, BossFirstChestData>();

	private readonly Dictionary<uint, BossFirstChestObject> m_ObjectMap = new Dictionary<uint, BossFirstChestObject>();

	private readonly List<uint> m_PendingDestroy = new List<uint>();

	private readonly Dictionary<int, uint> m_BossWMIdToChestId = new Dictionary<int, uint>();

	private bool m_WaitFullReconnectRefresh;

	protected override void OnCreate()
	{
		ListenNetMsg(CSProtoIDType.CSProtoWorldBossChestInfoSync, OnSyncBossChestInfo);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	protected override void OnDispose()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
		CancelNetMsg(CSProtoIDType.CSProtoWorldBossChestInfoSync, OnSyncBossChestInfo);
		DestroyAllObjects();
		m_DataMap.Clear();
		m_BossWMIdToChestId.Clear();
	}

	private void OnSyncBossChestInfo(int msgid, object protodata)
	{
		if (!(protodata is SCWorldBossChestInfoNtf sCWorldBossChestInfoNtf))
		{
			MJLog.LogError("[BossFirstChest] 协议解析失败", ELogModule.World);
			return;
		}
		foreach (WorldBossChestInfo chestInfo in sCWorldBossChestInfoNtf.chestInfos)
		{
			RefreshData(chestInfo.chestId, chestInfo.state);
			if (!m_WaitFullReconnectRefresh)
			{
				RefreshObject(chestInfo.chestId);
			}
		}
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshBossFirstChestNode);
	}

	private void RefreshData(uint chestId, bool state)
	{
		if (!m_DataMap.TryGetValue(chestId, out var value))
		{
			value = new BossFirstChestData();
			m_DataMap.set_Item(chestId, value);
			value.PopulateFromServer(chestId, state);
			TDBossFirstChestDrop data = TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetData((int)chestId);
			if (data.id == 0)
			{
				MJLog.LogError("[BossFirstChest] 表中不存在 chestId={0} 的配置", chestId, ELogModule.World);
				m_DataMap.Remove(chestId);
				return;
			}
			value.PopulateFromTable(data);
			if (value.bossWorldMapId != 0)
			{
				m_BossWMIdToChestId.set_Item(value.bossWorldMapId, chestId);
			}
		}
		else
		{
			value.PopulateFromServer(chestId, state);
		}
	}

	private void RefreshObject(uint chestId)
	{
		if (m_DataMap.TryGetValue(chestId, out var value) && AzurWorld.Instance.WorldStarted)
		{
			if (value.ShouldShow() && value.cityId == AzurWorld.Instance.CurWorldId)
			{
				CreateObject(value);
			}
			else
			{
				DestroyObject(chestId);
			}
		}
	}

	private void CreateObject(BossFirstChestData chestData)
	{
		if (!m_ObjectMap.ContainsKey(chestData.chestId))
		{
			BossFirstChestObject bossFirstChestObject = new BossFirstChestObject();
			bossFirstChestObject.Create(chestData.chestId);
			m_ObjectMap.set_Item(chestData.chestId, bossFirstChestObject);
		}
	}

	public void DestroyObject(uint chestId, bool needDispose = true)
	{
		if (m_ObjectMap.TryGetValue(chestId, out var value))
		{
			if (needDispose)
			{
				value.Dispose();
			}
			m_ObjectMap.Remove(chestId);
		}
	}

	private void DestroyAllObjects()
	{
		foreach (BossFirstChestObject value in m_ObjectMap.Values)
		{
			value.Dispose();
		}
		m_ObjectMap.Clear();
	}

	private void RefreshAll()
	{
		foreach (KeyValuePair<uint, BossFirstChestObject> item in m_ObjectMap)
		{
			if (!m_DataMap.TryGetValue(item.Key, out var value) || value.cityId != AzurWorld.Instance.CurWorldId || !value.ShouldShow())
			{
				m_PendingDestroy.Add(item.Key);
			}
		}
		if (m_PendingDestroy.Count > 0)
		{
			foreach (uint item2 in m_PendingDestroy)
			{
				DestroyObject(item2);
			}
			m_PendingDestroy.Clear();
		}
		foreach (KeyValuePair<uint, BossFirstChestData> item3 in m_DataMap)
		{
			BossFirstChestData value2 = item3.Value;
			if (value2.ShouldShow() && value2.cityId == AzurWorld.Instance.CurWorldId)
			{
				CreateObject(value2);
			}
		}
	}

	public BossFirstChestData GetChestData(uint chestId)
	{
		m_DataMap.TryGetValue(chestId, out var value);
		return value;
	}

	public uint FindChestIdByEntityId(int entityId)
	{
		foreach (KeyValuePair<uint, BossFirstChestObject> item in m_ObjectMap)
		{
			BossFirstChestObject value = item.Value;
			if (value != null && value.GetSelfEntityId() == entityId)
			{
				return item.Key;
			}
		}
		return 0u;
	}

	public bool IsChestReceived(uint chestId)
	{
		if (m_DataMap.TryGetValue(chestId, out var value))
		{
			return value.isReceived;
		}
		return false;
	}

	public int GetEntityIdByChestId(uint chestId)
	{
		if (m_ObjectMap.TryGetValue(chestId, out var value))
		{
			return value.GetSelfEntityId();
		}
		return 0;
	}

	public bool ShouldShowBossChestIcon(int bossWorldMapId)
	{
		if (!TryGetChestIdByBossWorldMapId(bossWorldMapId, out var chestId))
		{
			return false;
		}
		if (m_DataMap.TryGetValue(chestId, out var value))
		{
			return !value.isReceived;
		}
		return true;
	}

	private bool TryGetChestIdByBossWorldMapId(int bossWorldMapId, out uint chestId)
	{
		if (m_BossWMIdToChestId.TryGetValue(bossWorldMapId, out chestId))
		{
			return true;
		}
		foreach (KeyValuePair<int, TDBossFirstChestDrop> item in TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance())
		{
			TDBossFirstChestDrop value = item.Value;
			List<int> worldFilter = value.worldFilter;
			if (worldFilter != null && worldFilter.Count >= 2 && worldFilter.get_Item(1) == bossWorldMapId)
			{
				chestId = (uint)value.id;
				m_BossWMIdToChestId.set_Item(bossWorldMapId, chestId);
				return true;
			}
		}
		chestId = 0u;
		return false;
	}

	private void OnFlowComplete(EGameFlowEvent id, VarList args)
	{
		if (m_WaitFullReconnectRefresh)
		{
			m_WaitFullReconnectRefresh = false;
		}
		RefreshAll();
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		m_WaitFullReconnectRefresh = true;
		DestroyAllObjects();
	}

	public void AllDestroyGm()
	{
		DestroyAllObjects();
	}
}

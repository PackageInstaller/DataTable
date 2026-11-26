using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Managers.WorldScene;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.Azur;

public class StaminaChestManager : BasePlay
{
	private enum EChestPresentReason
	{
		Sync,
		Reconnect,
		SceneReady
	}

	private Dictionary<uint, StaminaChestData> m_Data = new Dictionary<uint, StaminaChestData>();

	private readonly Dictionary<uint, StaminaChestObject> m_ChestDic = new Dictionary<uint, StaminaChestObject>();

	private List<uint> m_DelList = new List<uint>();

	private int m_BoxTickTimerId;

	private bool m_WaitReconnectPresent;

	private bool m_ReconnectSyncReceived;

	private bool m_AllowFirstWinPerformance;

	protected override void OnCreate()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
		ListenNetMsg(CSProtoIDType.CSProtoStaminaBoxSync, OnSyncStaminaBox);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoadedForReconnect);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonExit, OnDungeonExit);
		StaminaChestSpawnController.Init(() => m_WaitReconnectPresent);
	}

	protected override void OnDispose()
	{
		StaminaChestSpawnController.Dispose();
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoadedForReconnect);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonExit, OnDungeonExit);
		CancelNetMsg(CSProtoIDType.CSProtoStaminaBoxSync, OnSyncStaminaBox);
		foreach (StaminaChestObject value in m_ChestDic.Values)
		{
			value.Dispose();
		}
		m_ChestDic.Clear();
		m_DelList.Clear();
		m_Data.Clear();
		m_ReconnectSyncReceived = false;
		m_AllowFirstWinPerformance = false;
		TimerMgr.instance.Stop(m_BoxTickTimerId);
		m_BoxTickTimerId = 0;
	}

	private void InitAllStaminaChest(EChestPresentReason reason)
	{
		foreach (StaminaChestData value in m_Data.Values)
		{
			ApplyChestPresentation(value.boxId, reason);
		}
	}

	public void RefreshAllAfterMultiDungeonSync(bool allowFirstWinPerformance)
	{
		if (allowFirstWinPerformance)
		{
			m_AllowFirstWinPerformance = true;
		}
		InitAllStaminaChest(EChestPresentReason.Sync);
	}

	public void ResetMultiDungeonChestPerformance()
	{
		m_AllowFirstWinPerformance = false;
	}

	public void RefreshAllAfterMultiDungeonSync()
	{
		InitAllStaminaChest(EChestPresentReason.Sync);
	}

	private void OnDungeonExit(EWorldEvent id, VarList args)
	{
		m_AllowFirstWinPerformance = false;
		int dungeonId = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		ClearDungeonStaminaChestCache(dungeonId);
	}

	private void ClearDungeonStaminaChestCache(int dungeonId)
	{
		if (dungeonId == 0)
		{
			return;
		}
		m_DelList.Clear();
		foreach (KeyValuePair<uint, StaminaChestData> datum in m_Data)
		{
			StaminaChestData value = datum.Value;
			if (value != null && (value.filterType == StaminaBoxSystemType.SbstMultiCampaign || value.filterType == StaminaBoxSystemType.SbstCampaign) && value.ownerDungeonId == dungeonId)
			{
				m_DelList.Add(datum.Key);
			}
		}
		if (m_DelList.Count == 0)
		{
			return;
		}
		foreach (uint del in m_DelList)
		{
			DestroyStaminaChest(del);
			m_Data.Remove(del);
		}
		m_DelList.Clear();
	}

	private void ResetForFullReconnect()
	{
		ResetUnits();
		m_Data.Clear();
	}

	private void RefreshStaminaChestData(StaminaBox data)
	{
		if (!m_Data.TryGetValue(data.boxId, out var value))
		{
			value = new StaminaChestData();
			m_Data.Add(data.boxId, value);
			value.PopulateServerData(data);
			value.PopulateObjData();
		}
		else
		{
			value.PopulateServerData(data);
		}
	}

	private void RefreshStaminaChest(uint boxId)
	{
		if (boxId != 0)
		{
			ApplyChestPresentation(boxId, EChestPresentReason.Sync);
		}
	}

	private void ApplyChestPresentation(uint boxId, EChestPresentReason reason)
	{
		if (boxId == 0 || !m_Data.TryGetValue(boxId, out var value))
		{
			return;
		}
		if (!ShouldPresent(value))
		{
			if (!ShouldKeepMultiCampaignChest(value, boxId))
			{
				if (!value.GetIsAlive())
				{
					DestroyStaminaChest(boxId);
				}
				else if (IsDungeonContextReady(value))
				{
					DestroyStaminaChest(boxId);
				}
			}
		}
		else if (value.filterType != StaminaBoxSystemType.SbstMultiCampaign || (AzurWorld.MultipleDungeonMgr.CheckIsWin() && CanPresentMultiCampaignChestNow(value, reason)))
		{
			bool allowBlueprintPerformance = value.filterType != StaminaBoxSystemType.SbstMultiCampaign || (reason != EChestPresentReason.Reconnect && ConsumeFirstWinPerformance());
			StaminaChestObject orCreateChest = GetOrCreateChest(boxId, allowBlueprintPerformance);
			if (orCreateChest != null)
			{
				PresentChest(orCreateChest, reason);
				StartBoxTickTimer();
			}
		}
	}

	private bool CanPresentMultiCampaignChestNow(StaminaChestData data, EChestPresentReason reason)
	{
		if (data == null)
		{
			return false;
		}
		if (m_WaitReconnectPresent && reason != EChestPresentReason.Reconnect)
		{
			return false;
		}
		if (data.sceneId != 0 && AzurWorld.Instance.CurWorldId != data.sceneId)
		{
			return false;
		}
		if (reason == EChestPresentReason.Sync && !IsSceneReadyForPresent())
		{
			return false;
		}
		return true;
	}

	private bool ShouldPresent(StaminaChestData data)
	{
		if (!data.GetIsShow())
		{
			return false;
		}
		if (!data.isDynamicObj)
		{
			return true;
		}
		return data.sceneId == AzurWorld.Instance.CurWorldId;
	}

	private StaminaChestObject GetOrCreateChest(uint boxId, bool allowBlueprintPerformance)
	{
		if (m_ChestDic.TryGetValue(boxId, out var value))
		{
			return value;
		}
		if (StaminaChestSpawnController.IsSpawning(boxId))
		{
			return null;
		}
		value = new StaminaChestObject();
		value.Spawn(boxId, allowBlueprintPerformance);
		m_ChestDic.Add(boxId, value);
		return value;
	}

	private void PresentChest(StaminaChestObject chest, EChestPresentReason reason)
	{
		if (chest.data == null || chest.IsSpawning)
		{
			return;
		}
		if (chest.data.isDynamicObj)
		{
			chest.EnsureDynamicUnit();
			return;
		}
		int worldGuid = chest.data.worldGuid;
		if (reason == EChestPresentReason.Reconnect || !AzurWorld.service.map.IsObjectActive(worldGuid))
		{
			chest.ActivateStaticMapObject();
		}
	}

	private bool IsSceneReadyForPresent()
	{
		if (!GameFlow.inLoading && WorldSceneManager.IsLoadingComplete(null))
		{
			return AzurWorld.service.map.IsScenePrepared;
		}
		return false;
	}

	private bool IsSceneReadyForReconnectPresent()
	{
		if (WorldSceneManager.IsLoadingComplete(null))
		{
			return AzurWorld.service.map.IsScenePrepared;
		}
		return false;
	}

	private bool IsDungeonContextReady(StaminaChestData data)
	{
		if (data == null)
		{
			return true;
		}
		return data.filterType switch
		{
			StaminaBoxSystemType.SbstCampaign => AzurWorld.DungeonMgr.DungeonID > 0, 
			StaminaBoxSystemType.SbstMultiCampaign => AzurWorld.MultipleDungeonMgr.GetDungeonID() > 0, 
			_ => true, 
		};
	}

	private bool ShouldKeepMultiCampaignChest(StaminaChestData data, uint boxId)
	{
		if (data == null || data.filterType != StaminaBoxSystemType.SbstMultiCampaign)
		{
			return false;
		}
		if (AzurWorld.MultipleDungeonMgr.GetDungeonID() != data.ownerDungeonId)
		{
			return false;
		}
		if (!AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade())
		{
			return false;
		}
		return m_ChestDic.ContainsKey(boxId);
	}

	private bool TryPresentAfterReconnect()
	{
		if (!m_WaitReconnectPresent)
		{
			return false;
		}
		if (!IsSceneReadyForReconnectPresent() || !m_ReconnectSyncReceived)
		{
			return false;
		}
		InitAllStaminaChest(EChestPresentReason.Reconnect);
		m_WaitReconnectPresent = false;
		return true;
	}

	public void DestroyStaminaChest(uint boxId, bool needDispose = true)
	{
		StaminaChestSpawnController.Cancel(boxId);
		if (m_ChestDic.TryGetValue(boxId, out var value))
		{
			if (needDispose)
			{
				value.Dispose();
			}
			m_ChestDic.Remove(boxId);
		}
	}

	private void StartBoxTickTimer()
	{
		TimerMgr.instance.Stop(m_BoxTickTimerId);
		m_BoxTickTimerId = TimerMgr.instance.Repeat(OnTickBox, 0.5f);
	}

	private void OnTickBox(float d)
	{
		if (m_ChestDic.Count == 0)
		{
			TimerMgr.instance.Stop(m_BoxTickTimerId);
			m_BoxTickTimerId = 0;
			return;
		}
		foreach (StaminaChestObject value in m_ChestDic.Values)
		{
			if (value != null && IsDungeonContextReady(value.data) && value.GetNeedUpdate() && !value.data.GetIsShow())
			{
				m_DelList.Add(value.data.boxId);
			}
		}
		if (m_DelList.Count <= 0)
		{
			return;
		}
		foreach (uint del in m_DelList)
		{
			DestroyStaminaChest(del);
		}
		m_DelList.Clear();
	}

	public uint FindBoxIdByBoxEntityId(int boxEntityId)
	{
		foreach (StaminaChestObject value in m_ChestDic.Values)
		{
			if (value != null && value.GetSelfEntityId() == boxEntityId)
			{
				return value.data.boxId;
			}
		}
		return 0u;
	}

	public StaminaChestData GetStaminaChestData(uint boxId)
	{
		m_Data.TryGetValue(boxId, out var value);
		return value;
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		if (m_WaitReconnectPresent)
		{
			TryPresentAfterReconnect();
		}
		else
		{
			InitAllStaminaChest(EChestPresentReason.SceneReady);
		}
	}

	private void OnSceneLoadedForReconnect(EWorldEvent id, VarList args)
	{
		TryPresentAfterReconnect();
	}

	private void OnSyncStaminaBox(int msgid, object protodata)
	{
		if (!(protodata is SCStaminaBoxSync sCStaminaBoxSync))
		{
			return;
		}
		foreach (StaminaBox box in sCStaminaBoxSync.boxes)
		{
			RefreshStaminaChestData(box);
			if (!m_WaitReconnectPresent)
			{
				RefreshStaminaChest(box.boxId);
			}
		}
		if (m_WaitReconnectPresent)
		{
			m_ReconnectSyncReceived = true;
			TryPresentAfterReconnect();
		}
	}

	private void ResetUnits()
	{
		foreach (StaminaChestObject value in m_ChestDic.Values)
		{
			value?.Dispose();
		}
		m_ChestDic.Clear();
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		m_AllowFirstWinPerformance = false;
		m_WaitReconnectPresent = true;
		m_ReconnectSyncReceived = false;
		ResetForFullReconnect();
		TryPresentAfterReconnect();
	}

	private void OnFullReconnected(EGameConnectStatus id, VarList args)
	{
		ResetUnits();
		TryPresentAfterReconnect();
	}

	private bool ConsumeFirstWinPerformance()
	{
		if (!m_AllowFirstWinPerformance)
		{
			return false;
		}
		m_AllowFirstWinPerformance = false;
		return true;
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Dungeon;

public class DungeonPlaying : IDungeonPlaying
{
	private int m_graphOwnerRid;

	private GraphOwnerSetParamData m_setParamData;

	private IReadOnlyList<int> m_worldMapIds;

	private TDDungeonScene m_dungeonSceneCfg;

	private ServerDungeonSceneData m_mapData;

	private CampaignStatusType currentStatus;

	private List<int> m_CreateWorldObjectIds = new List<int>();

	private List<int> m_CompleteIdList = new List<int>();

	private List<int> m_VisibleIdList = new List<int>();

	private Dictionary<int, List<int>> m_CreatedWorldMapIdsBySpawnerId = new Dictionary<int, List<int>>();

	private Dictionary<ServerDataType, Action<VarList>> m_ServerDataHandle;

	private int m_LastCreateObjectId;

	private GameObject m_graphObject;

	private bool isChangeScene;

	private bool isLoadGraph;

	private bool isOver;

	public int GetLastCreateObjectId => m_LastCreateObjectId;

	private GameObject getGraphOwnerObject
	{
		get
		{
			if (m_graphObject == null)
			{
				m_graphObject = new GameObject("DungeonGraph");
			}
			return m_graphObject;
		}
	}

	public int GraphOwnerRid => m_graphOwnerRid;

	public int GetPlayingId()
	{
		return m_mapData.sceneId;
	}

	public int GetCityMapId()
	{
		if (m_dungeonSceneCfg == null)
		{
			return 0;
		}
		return m_dungeonSceneCfg.mapId;
	}

	public bool InitDungeonPlaying(ServerDungeonSceneData info)
	{
		InitServerDataHandle();
		if (isLoadGraph)
		{
			return false;
		}
		isLoadGraph = true;
		if (currentStatus == CampaignStatusType.CstStart)
		{
			return false;
		}
		currentStatus = CampaignStatusType.CstStart;
		m_dungeonSceneCfg = GetDungeonScene(info.sceneId);
		if (m_dungeonSceneCfg == null)
		{
			return false;
		}
		m_worldMapIds = GetWorldMapCfgByCityId(m_dungeonSceneCfg.mapId);
		if (!InitGraphData(m_dungeonSceneCfg.blueprintId))
		{
			return false;
		}
		CreateGraphOwner(m_dungeonSceneCfg.blueprintId);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		return true;
	}

	private void InitServerDataHandle()
	{
		m_ServerDataHandle = AzurCollectionPool<Dictionary<ServerDataType, Action<VarList>>, KeyValuePair<ServerDataType, Action<VarList>>>.Get();
		m_ServerDataHandle.Add(ServerDataType.EntityDead, OnEntityDead);
	}

	public bool FilterWorldObjectToTag(List<int> tag, ref List<int> objIds)
	{
		if (m_worldMapIds == null || m_dungeonSceneCfg == null)
		{
			return false;
		}
		for (int i = 0; i < m_worldMapIds.Count; i++)
		{
			TDWorldmap data = TDWorldmapTable.GetData(m_worldMapIds.get_Item(i), m_dungeonSceneCfg.mapId);
			if (data == null)
			{
				continue;
			}
			for (int j = 0; j < tag.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < data.GetCommonTagList.Count; k++)
				{
					if (data.GetCommonTagList.get_Item(k) == tag.get_Item(j))
					{
						flag = true;
						objIds.Add(m_worldMapIds.get_Item(i));
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return true;
	}

	public bool GetAllWorldObjectIds(ref List<int> objIds)
	{
		if (m_worldMapIds == null || m_dungeonSceneCfg == null)
		{
			return false;
		}
		for (int i = 0; i < m_worldMapIds.Count; i++)
		{
			if (!(TDWorldmapTable.GetData(m_worldMapIds.get_Item(i), m_dungeonSceneCfg.mapId) == null))
			{
				objIds.Add(m_worldMapIds.get_Item(i));
			}
		}
		return true;
	}

	public bool CreateWorldMapByTag(List<int> tags)
	{
		if (m_worldMapIds == null || m_dungeonSceneCfg == null)
		{
			return false;
		}
		bool flag = true;
		int num = 0;
		for (int i = 0; i < m_worldMapIds.Count; i++)
		{
			bool flag2 = false;
			TDWorldmap data = TDWorldmapTable.GetData(m_worldMapIds.get_Item(i), m_dungeonSceneCfg.mapId);
			if (data == null)
			{
				continue;
			}
			for (int j = 0; j < tags.Count; j++)
			{
				for (int k = 0; k < data.GetCommonTagList.Count; k++)
				{
					if (tags.get_Item(j) == data.GetCommonTagList.get_Item(k))
					{
						num++;
						if (flag)
						{
							ClearCreatedWorldMapIds();
							flag = false;
						}
						CreateWorldObject(m_worldMapIds.get_Item(i));
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
		}
		NotifyAllCreatedWorldObjects();
		return true;
	}

	public bool SetWorldVisibleByTag(List<int> tags, bool isVisiable)
	{
		if (m_worldMapIds == null || m_dungeonSceneCfg == null)
		{
			return false;
		}
		for (int i = 0; i < m_worldMapIds.Count; i++)
		{
			bool flag = false;
			TDWorldmap data = TDWorldmapTable.GetData(m_worldMapIds.get_Item(i), m_dungeonSceneCfg.mapId);
			if (data == null)
			{
				continue;
			}
			for (int j = 0; j < tags.Count; j++)
			{
				for (int k = 0; k < data.GetCommonTagList.Count; k++)
				{
					if (tags.get_Item(j) == data.GetCommonTagList.get_Item(k))
					{
						SetWorldObjVisible(m_worldMapIds.get_Item(i), isVisiable);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return true;
	}

	public void LeaveBattle()
	{
		if (m_CreateWorldObjectIds == null || m_CreateWorldObjectIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			int num = m_CreateWorldObjectIds.get_Item(i);
			if (!m_CompleteIdList.Contains(num))
			{
				WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(num);
				if (worldMapUnit != null && worldMapUnit.Group != null)
				{
					worldMapUnit.Group.IsForbidEnterBattle = true;
					worldMapUnit.Group.CutOutBattle();
				}
			}
		}
	}

	private void SetWorldObjVisible(int worldMapid, bool isVisiable)
	{
		m_VisibleIdList.Add(worldMapid);
		AzurWorld.visbleMgr.SetWorldObjectVisible(isVisiable, worldMapid, EEntityHideSource.Dungon);
	}

	public bool Dispose()
	{
		AzurWorld.SettlementMgr.Cancel();
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_graphOwnerRid);
		}
		if (m_graphObject != null)
		{
			UnityEngine.Object.DestroyImmediate(m_graphObject);
		}
		m_graphObject = null;
		m_graphOwnerRid = 0;
		isLoadGraph = false;
		currentStatus = CampaignStatusType.CstNone;
		m_mapData = default;
		m_CreateWorldObjectIds.Clear();
		for (int i = 0; i < m_VisibleIdList.Count; i++)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, m_VisibleIdList.get_Item(i), EEntityHideSource.Dungon);
		}
		m_CompleteIdList.Clear();
		foreach (KeyValuePair<int, List<int>> item in m_CreatedWorldMapIdsBySpawnerId)
		{
			item.Value.Clear();
		}
		m_CreatedWorldMapIdsBySpawnerId.Clear();
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		return true;
	}

	public bool RefreshWorldMapEntity()
	{
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			AzurWorld.service.map.MarkObjectActiveState(m_CreateWorldObjectIds.get_Item(i), isActive: true, immediately: true);
		}
		return true;
	}

	public bool CreateWorldMapEntity(int worldMapEntityId)
	{
		ClearCreatedWorldMapIds();
		CreateWorldObject(worldMapEntityId);
		NotifyAllCreatedWorldObjects();
		return true;
	}

	private bool CreateWorldObject(int objId)
	{
		return CreateWorldObjectToId(objId);
	}

	private bool CreateWorldObjectToId(int id)
	{
		TDWorldmap data = TDWorldmapTable.GetData(id, m_dungeonSceneCfg.mapId);
		if (data == null)
		{
			return false;
		}
		if (data.spawnerId == 0)
		{
			return false;
		}
		m_LastCreateObjectId = id;
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId) == null)
		{
			return false;
		}
		if (!m_CreatedWorldMapIdsBySpawnerId.ContainsKey(data.spawnerId))
		{
			m_CreatedWorldMapIdsBySpawnerId.set_Item(data.spawnerId, new List<int>());
		}
		if (!m_CreatedWorldMapIdsBySpawnerId.get_Item(data.spawnerId).Contains(id))
		{
			m_CreatedWorldMapIdsBySpawnerId.get_Item(data.spawnerId).Add(id);
		}
		AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, id, EEntityHideSource.DungeonPreloadHide);
		AzurWorld.service.map.MarkObjectActiveState(id, isActive: true);
		m_CreateWorldObjectIds.Add(id);
		return true;
	}

	private void ClearCreatedWorldMapIds()
	{
		foreach (KeyValuePair<int, List<int>> item in m_CreatedWorldMapIdsBySpawnerId)
		{
			item.Value.Clear();
		}
		m_CreatedWorldMapIdsBySpawnerId.Clear();
	}

	public List<int> GetCreatedWorldMapIdsBySpawnerId(int spawnerId)
	{
		if (m_CreatedWorldMapIdsBySpawnerId.TryGetValue(spawnerId, out var value))
		{
			return new List<int>(value);
		}
		return new List<int>();
	}

	public IReadOnlyList<int> GetCreatedWorldObjectIds()
	{
		return m_CreateWorldObjectIds;
	}

	public void NotifyAllCreatedWorldObjects()
	{
		IDungeonComponent component = AzurWorld.DungeonMgr.GetDungeonPlayingManager().GetComponent(EDungeonComponentType.DungeonTarget);
		if (component == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<int>> item in m_CreatedWorldMapIdsBySpawnerId)
		{
			foreach (int item2 in item.Value)
			{
				DungeonCreateWorldObject dungeonCreateWorldObject = ClassManager.Get<DungeonCreateWorldObject>();
				dungeonCreateWorldObject.worldMapId = item2;
				component.Refresh(dungeonCreateWorldObject);
				ClassManager.Free(dungeonCreateWorldObject);
			}
		}
	}

	private void CreateGraphOwner(int blueId)
	{
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.StopGraphOwner(m_graphOwnerRid);
			m_graphOwnerRid = 0;
		}
		AzurFlowGraphOwnerCreateData azurFlowGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurFlowGraphOwnerCreateData>();
		azurFlowGraphOwnerCreateData.SetConfigId(blueId);
		azurFlowGraphOwnerCreateData.SetDeserializeCallback(OnGraphDeserialize);
		azurFlowGraphOwnerCreateData.SetInitSuccessCallback(OnGraphInitSuccess);
		azurFlowGraphOwnerCreateData.SetAttachObj(getGraphOwnerObject);
		AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurFlowGraphOwnerCreateData, out m_graphOwnerRid);
		azurFlowGraphOwnerCreateData.OnReset();
		PoolManager.Instance.FastRecycle(azurFlowGraphOwnerCreateData);
	}

	private void OnGraphDeserialize()
	{
		AzurWorld.GraphOwnerMgr.SetGraphOwnerParam(m_graphOwnerRid, m_setParamData);
	}

	private void OnGraphInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_graphOwnerRid);
		DungeonChangeStart();
	}

	private void OnCreateWorldMapByTags(EGraphSendEventType type, VarList args)
	{
		if (args?.GetObject(0) is List<int> { Count: not 0 } list)
		{
			CreateWorldMapByTag(list);
		}
	}

	private TDDungeonScene GetDungeonScene(int dungeonSceneId)
	{
		return TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(dungeonSceneId);
	}

	private IReadOnlyList<int> GetWorldMapCfgByCityId(int cityId)
	{
		return TDWorldmapTable.GetWorldMapsByCityId(cityId);
	}

	private IReadOnlyDictionary<string, string> GetDungeonGraphStringParam()
	{
		if (m_dungeonSceneCfg == null)
		{
			return null;
		}
		return m_dungeonSceneCfg.stringParam;
	}

	private IReadOnlyDictionary<string, int> GetDungeonGraphIntParam()
	{
		if (m_dungeonSceneCfg == null)
		{
			return null;
		}
		return m_dungeonSceneCfg.intParam;
	}

	private IReadOnlyDictionary<string, float> GetDungeonGraphFloatParam()
	{
		if (m_dungeonSceneCfg == null)
		{
			return null;
		}
		return m_dungeonSceneCfg.param;
	}

	private IReadOnlyDictionary<string, bool> GetDungeonGraphBoolParam()
	{
		if (m_dungeonSceneCfg == null)
		{
			return null;
		}
		return m_dungeonSceneCfg.boolParam;
	}

	private bool InitGraphData(int blueId)
	{
		TDWorldBlueprint data = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(blueId);
		if (data == null)
		{
			return false;
		}
		m_setParamData = default;
		m_setParamData.boolParamDict = new Dictionary<string, bool>();
		m_setParamData.floatParamDict = new Dictionary<string, float>();
		m_setParamData.intParamDict = new Dictionary<string, int>();
		m_setParamData.stringParamDict = new Dictionary<string, string>();
		SetGraphBoolParam(data, GetDungeonGraphBoolParam(), ref m_setParamData.boolParamDict);
		SetGraphFloatParam(data, GetDungeonGraphFloatParam(), ref m_setParamData.floatParamDict);
		SetGraphIntParam(data, GetDungeonGraphIntParam(), ref m_setParamData.intParamDict);
		SetGraphStringParam(data, GetDungeonGraphStringParam(), ref m_setParamData.stringParamDict);
		return true;
	}

	private bool SetGraphBoolParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, bool> boolParam, ref Dictionary<string, bool> saveBoolParam)
	{
		if (boolParam == null)
		{
			if (tdData.GetBoolParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetBoolParamCount(); i++)
				{
					KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(i);
					if (saveBoolParam.ContainsKey(boolParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖boolParam参数里key：{0}", boolParamListData.Key));
					}
					else
					{
						saveBoolParam.Add(boolParamListData.Key, boolParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, bool> item in boolParam)
			{
				if (saveBoolParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖boolParam参数里key：{0}", item.Key));
				}
				else
				{
					saveBoolParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private bool SetGraphFloatParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, float> floatParam, ref Dictionary<string, float> saveFloatParam)
	{
		if (floatParam == null)
		{
			if (tdData.GetFloatParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetFloatParamCount(); i++)
				{
					KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
					if (saveFloatParam.ContainsKey(floatParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖FloatParam参数里key：{0}", floatParamListData.Key));
					}
					else
					{
						saveFloatParam.Add(floatParamListData.Key, floatParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, float> item in floatParam)
			{
				if (saveFloatParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖FloatParam参数里key：{0}", item.Key));
				}
				else
				{
					saveFloatParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private bool SetGraphIntParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, int> intParam, ref Dictionary<string, int> saveIntParam)
	{
		if (intParam == null)
		{
			if (tdData.GetIntParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetIntParamCount(); i++)
				{
					KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(i);
					if (saveIntParam.ContainsKey(intParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖IntParam参数里key：{0}", intParamListData.Key));
					}
					else
					{
						saveIntParam.Add(intParamListData.Key, intParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, int> item in intParam)
			{
				if (saveIntParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖IntParam参数里key：{0}", item.Key));
				}
				else
				{
					saveIntParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	private bool SetGraphStringParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, string> stringParam, ref Dictionary<string, string> saveStringParam)
	{
		if (stringParam == null)
		{
			if (tdData.GetStringParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetStringParamCount(); i++)
				{
					KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(i);
					if (saveStringParam.ContainsKey(stringParamListData.Key))
					{
						MJLog.LogError(StringTool.Format("具有相同的key在覆盖StringParam参数里key：{0}", stringParamListData.Key));
					}
					else
					{
						saveStringParam.Add(stringParamListData.Key, stringParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, string> item in stringParam)
			{
				if (saveStringParam.ContainsKey(item.Key))
				{
					MJLog.LogError(StringTool.Format("具有相同的key在覆盖StringParam参数里key：{0}", item.Key));
				}
				else
				{
					saveStringParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	public bool DungeonPlayingChange(ServerDungeonSceneData info)
	{
		if (m_mapData.sceneId == info.sceneId)
		{
			isChangeScene = false;
		}
		else
		{
			isLoadGraph = false;
			isChangeScene = true;
		}
		m_mapData = info;
		if (CheckDungeonPlayingEnd(info) && !isOver)
		{
			isOver = true;
			DungeonChangeEnd();
		}
		return true;
	}

	private bool CheckDungeonPlayingEnd(ServerDungeonSceneData mapData)
	{
		if (mapData.sceneStatue == CampaignSceneStatusType.CsstFinish)
		{
			return true;
		}
		return false;
	}

	public bool DungeonChange(CampaignStatusType status)
	{
		switch (status)
		{
		case CampaignStatusType.CstWin:
			if (currentStatus != status)
			{
				currentStatus = status;
				DungeonChangeWin();
			}
			break;
		case CampaignStatusType.CstLose:
			if (currentStatus != status)
			{
				currentStatus = status;
				DungeonChangeLose();
			}
			break;
		}
		return true;
	}

	private void DungeonChangeStart()
	{
		isOver = false;
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonStart);
	}

	private void DungeonChangeEnd()
	{
		currentStatus = CampaignStatusType.CstNone;
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonEnd);
	}

	private void DungeonChangeWin()
	{
		currentStatus = CampaignStatusType.CstNone;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < 3);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonWin);
	}

	private void DungeonChangeLose()
	{
		currentStatus = CampaignStatusType.CstNone;
		PageFailureEntrustParams pageFailureEntrustParams = ClassManager.Get<PageFailureEntrustParams>();
		pageFailureEntrustParams.restartCallback = () =>
		{
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoCampaignRestart);
		};
		if (m_dungeonSceneCfg != null && m_dungeonSceneCfg.HasTrialFormation)
		{
			pageFailureEntrustParams.showJumpParent = false;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < 4);
		AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.DungeonFail, ESettleCondition.SkillEnd, pageFailureEntrustParams);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.DungeonLose);
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (!(m_dungeonSceneCfg == null))
		{
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
			if (serverData != null && serverData.complete && (!m_CreateWorldObjectIds.Contains(num) || !m_CompleteIdList.Contains(num)))
			{
				m_CompleteIdList.Add(num);
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.WorldObjectDie, VarList.Get() < num < m_dungeonSceneCfg.mapId);
			}
		}
	}

	public void Updata(float deltaTime)
	{
		if (m_graphOwnerRid > 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_graphOwnerRid, deltaTime);
		}
	}

	public void Pause()
	{
		AzurWorld.GraphOwnerMgr.PauseGraphOwner(m_graphOwnerRid);
	}

	public void Resume()
	{
		AzurWorld.GraphOwnerMgr.ResumeGraphOwner(m_graphOwnerRid);
	}

	public void SyncServer(VarList data)
	{
		ServerDataType key = (ServerDataType)data.GetInt(0);
		if (m_ServerDataHandle != null && m_ServerDataHandle.TryGetValue(key, out var value))
		{
			value?.Invoke(data);
		}
	}

	private void OnEntityDead(VarList data)
	{
		int num = data.GetInt(1);
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.EntityDie, VarList.Get() < num);
	}

	public void UpdateBlackboardValue(VarList data)
	{
		AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.RefreshBlackboardValue, data);
	}
}

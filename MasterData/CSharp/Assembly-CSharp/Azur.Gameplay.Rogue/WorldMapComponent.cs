using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Rogue;

public class WorldMapComponent : BaseComponent
{
	private readonly List<int> m_CreateWorldObjectIds = new List<int>();

	private readonly List<int> m_CompleteIdList = new List<int>();

	private readonly List<int> m_ChestCreatedId = new List<int>();

	protected override void OnCreate()
	{
		m_RogueMgr.RegisterEvent(ERogueEvent.BluePrintLoadEnd, OnBluePrintLoadEnd);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
	}

	protected override void OnDispose()
	{
		m_RogueMgr.UnregisterEvent(ERogueEvent.BluePrintLoadEnd, OnBluePrintLoadEnd);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		for (int i = 0; i < m_CreateWorldObjectIds.Count; i++)
		{
			AzurWorld.service.map.MarkObjectActiveState(m_CreateWorldObjectIds.get_Item(i), isActive: false, immediately: true);
		}
		m_CreateWorldObjectIds?.Clear();
		m_CompleteIdList?.Clear();
		m_ChestCreatedId?.Clear();
	}

	internal bool CreateWorldMapByTag(List<int> tags)
	{
		foreach (int tag in tags)
		{
			List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_Data.sceneId, tag);
			if (allDataByTagId != null)
			{
				foreach (TDWorldmap item in allDataByTagId)
				{
					if (!CreateWorldObject(item))
					{
						return false;
					}
				}
			}
			else
			{
				MJLog.LogError("tag:{0}在{1}场景下配置为空，策划检查下配置", tag, m_Data.sceneId, ELogModule.Rogue);
			}
		}
		return true;
	}

	public bool CreateWorldObject(TDWorldmap worldMap)
	{
		int id = worldMap.id;
		if (m_CreateWorldObjectIds.Contains(id))
		{
			return true;
		}
		if (worldMap.spawnerId == 0)
		{
			MJLog.LogError("[大世界对象组件][大世界物件：{0}创建失败][不存在对应worldMap配置或者spawnerId为0]", id, ELogModule.Rogue);
			return false;
		}
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId) == null)
		{
			MJLog.LogError("[大世界对象组件][大世界物件：{0}创建失败][不存在对应spawnerId配置{1}]", id, worldMap.spawnerId, ELogModule.Rogue);
			return false;
		}
		AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, id, EEntityHideSource.DungeonPreloadHide);
		AzurWorld.service.map.MarkObjectActiveState(id, isActive: true);
		m_CreateWorldObjectIds.Add(id);
		return true;
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (!(m_Data.dungeonSceneCfg == null))
		{
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(num);
			if (serverData != null && serverData.complete && (!m_CreateWorldObjectIds.Contains(num) || !m_CompleteIdList.Contains(num)))
			{
				m_CompleteIdList.Add(num);
				AzurWorld.GraphOwnerMgr.GraphDispatch(m_Data.graphOwnerRid, EGraphSendEventType.WorldObjectDie, VarList.Get() < num < m_Data.dungeonSceneCfg.mapId);
			}
		}
	}

	public void RemoveWorldObject(int objId)
	{
		if (m_CreateWorldObjectIds.Contains(objId))
		{
			AzurWorld.service.map.MarkObjectActiveState(objId, isActive: false, immediately: true);
			m_CreateWorldObjectIds.Remove(objId);
		}
	}

	private void OnBluePrintLoadEnd(ERogueEvent ev, VarList data)
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_Data.graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_Data.graphOwnerRid, EGraphSendEventType.CreateWorldMapObjects, OnCreateWorldMapByTags);
	}

	private void OnCreateWorldMapByTags(EGraphSendEventType type, VarList args)
	{
		List<int> tags = args.GetObject(0) as List<int>;
		CreateWorldMapByTag(tags);
	}
}

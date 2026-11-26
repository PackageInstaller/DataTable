using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class AOIEnemyRandomEvtCreateCheck : AOIEnemyCreateCheckBase
{
	public class EnemyData
	{
		public int evtId;

		public List<CheckData> checkDataList = new List<CheckData>();

		public int needCount;

		public List<int> AOIIdList = new List<int>();

		public bool IsFull()
		{
			return AOIIdList.Count == needCount;
		}

		public bool AddEntity(int aoiID)
		{
			if (!AOIIdList.Contains(aoiID))
			{
				AOIIdList.Add(aoiID);
				return true;
			}
			return false;
		}

		public bool RemoveEntity(int aoiID)
		{
			return AOIIdList.Remove(aoiID);
		}

		public bool Contains(int aoiID)
		{
			return AOIIdList.Contains(aoiID);
		}
	}

	public class CheckData
	{
		public int worldMapId;

		public List<int> indexList = new List<int>();
	}

	private Dictionary<int, EnemyData> m_RandomEvtEntityDict = new Dictionary<int, EnemyData>();

	protected override void OnInit()
	{
		m_RandomEvtEntityDict.Clear();
		if (AzurWorld.RandomEvtMgr != null && AzurWorld.RandomEvtMgr.EventHandleDict != null)
		{
			foreach (KeyValuePair<int, WorldRandomEvtInst> item in AzurWorld.RandomEvtMgr.EventHandleDict)
			{
				OnRandomEvtId(item.Key);
			}
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRandomEvtCreate, OnRandomEvtCreate);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRandomEvtDestroy, OnRandomEvtDestroy);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
	}

	protected override void OnDestroy()
	{
		m_RandomEvtEntityDict.Clear();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRandomEvtCreate, OnRandomEvtCreate);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRandomEvtDestroy, OnRandomEvtDestroy);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		m_RandomEvtEntityDict.Clear();
	}

	public bool IsBelongs(AOIEnemyCheckData data)
	{
		foreach (KeyValuePair<int, EnemyData> item in m_RandomEvtEntityDict)
		{
			EnemyData value = item.Value;
			for (int i = 0; i < value.checkDataList.Count; i++)
			{
				CheckData checkData = value.checkDataList.get_Item(i);
				if (checkData.worldMapId == data.worldMapId && checkData.indexList.Contains(data.index))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ChangeEnemyState(AOIEnemyCheckData data, bool isCreate)
	{
		int aoiId = data.aoiId;
		foreach (KeyValuePair<int, EnemyData> item in m_RandomEvtEntityDict)
		{
			EnemyData value = item.Value;
			if (isCreate)
			{
				if (value.Contains(aoiId) || value.IsFull())
				{
					continue;
				}
				for (int i = 0; i < value.checkDataList.Count; i++)
				{
					CheckData checkData = value.checkDataList.get_Item(i);
					if (checkData.worldMapId == data.worldMapId && checkData.indexList.Contains(data.index))
					{
						value.AddEntity(aoiId);
					}
				}
			}
			else
			{
				item.Value.RemoveEntity(aoiId);
			}
		}
	}

	public override bool CanCreate(AOIEnemyCheckShareData shareData, AOIEnemyCheckData data)
	{
		foreach (KeyValuePair<int, EnemyData> item in m_RandomEvtEntityDict)
		{
			if (data.aoiId > 0 && item.Value.AOIIdList.Contains(data.aoiId))
			{
				return true;
			}
			if (item.Value.IsFull())
			{
				continue;
			}
			for (int i = 0; i < item.Value.checkDataList.Count; i++)
			{
				CheckData checkData = item.Value.checkDataList.get_Item(i);
				if (checkData.worldMapId == data.worldMapId && checkData.indexList.Contains(data.index))
				{
					item.Value.AddEntity(data.aoiId);
					return true;
				}
			}
		}
		return false;
	}

	private void OnRandomEvtCreate(EWorldEvent id, VarList args)
	{
		int evtId = args.GetInt(0);
		OnRandomEvtId(evtId);
	}

	private void OnRandomEvtId(int evtId)
	{
		WorldRandomEvtInst randomEventHandle = AzurWorld.RandomEvtMgr.GetRandomEventHandle(evtId);
		if (randomEventHandle == null)
		{
			MJLog.LogError("[{0}]:Cant Find RandomEventHandle [{1}]", "AOI_DEBUG", evtId);
			return;
		}
		FlowScriptController blueprint = randomEventHandle.GetBlueprint();
		if (null == blueprint)
		{
			MJLog.LogError("[{0}]:GetBlueprint not create [{1}]", "AOI_DEBUG", evtId);
		}
		else if (null == blueprint.graph)
		{
			MJLog.LogError("[{0}]:GetBlueprint graph is invalid [{1}] [{2}]", "AOI_DEBUG", evtId, blueprint.graph);
		}
		else
		{
			if (m_RandomEvtEntityDict.TryGetValue(evtId, out var value))
			{
				return;
			}
			value = new EnemyData();
			value.evtId = evtId;
			m_RandomEvtEntityDict.set_Item(evtId, value);
			List<Node> allNodes = blueprint.graph.allNodes;
			for (int i = 0; i < allNodes.Count; i++)
			{
				Node node = allNodes.get_Item(i);
				if (node is RandomEvtSelectEntity randomEvtSelectEntity)
				{
					value.needCount = randomEvtSelectEntity.GetNeedCount();
				}
				else if (node is FindEntityToRange findEntityToRange)
				{
					value.needCount = findEntityToRange.GetNeedCount();
				}
				else if (node is FindEntityListToRangeFilter findEntityListToRangeFilter)
				{
					value.needCount = findEntityListToRangeFilter.GetNeedCount();
				}
			}
			TDWorldEvent data = TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetData(evtId);
			if (null == data)
			{
				MJLog.LogError("[{0}] cant find [{1}] table", "AOI_DEBUG", evtId);
				return;
			}
			List<List<int>> list = data.GetTarParamList();
			if (list == null || list.Count == 0)
			{
				list = data.GetTarEnemyGroupIdList();
			}
			for (int j = 0; j < list.Count; j++)
			{
				List<int> list2 = list.get_Item(j);
				if (list2.Count < 2)
				{
					continue;
				}
				int worldMapId = list2.get_Item(0);
				CheckData checkData = new CheckData();
				checkData.worldMapId = worldMapId;
				value.checkDataList.Add(checkData);
				for (int k = 1; k < list2.Count; k++)
				{
					int item = list2.get_Item(k);
					if (!checkData.indexList.Contains(item))
					{
						checkData.indexList.Add(item);
					}
				}
			}
		}
	}

	private void OnRandomEvtDestroy(EWorldEvent id, VarList args)
	{
	}
}

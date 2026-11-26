using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using AzurEngine.Events;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.WorldSceneLayer;

public class WorldSceneLayerManager : BasePlay
{
	private enum LayerCondStatus
	{
		None,
		Show,
		Hide
	}

	private class LayerCondEntry : IClass
	{
		public int tableId;

		public string sceneLayer;

		public List<int> appearCondIds = new List<int>();

		public List<int> disappearCondIds = new List<int>();

		public LayerCondStatus status;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			tableId = 0;
			sceneLayer = null;
			appearCondIds.Clear();
			disappearCondIds.Clear();
			status = LayerCondStatus.None;
		}
	}

	private List<LayerCondEntry> m_CurrentEntries = new List<LayerCondEntry>();

	private List<LayerCondEntry> m_PreloadEntries = new List<LayerCondEntry>();

	private int m_CurrentCityId = -1;

	protected override void OnCreate()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	protected override void OnDispose()
	{
		ClearCurrentScene();
		ClearPreloadEntries();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		OnEnterScene(AzurWorld.Instance.CurWorldId);
	}

	private void OnEnterScene(int cityId)
	{
		if (m_CurrentCityId == cityId)
		{
			return;
		}
		m_CurrentCityId = cityId;
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.Clear();
		List<int> list2 = new List<int>();
		List<LayerCondEntry> list3 = new List<LayerCondEntry>();
		List<string> list4 = new List<string>();
		foreach (KeyValuePair<int, TDWorldSceneLayer> item in TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance())
		{
			TDWorldSceneLayer value = item.Value;
			if (value.cityId != cityId || (string.IsNullOrEmpty(value.appearCond) && string.IsNullOrEmpty(value.disappearCond)))
			{
				continue;
			}
			if (!list2.Contains(value.id))
			{
				list2.Add(value.id);
			}
			LayerCondEntry layerCondEntry = FindEntry(m_CurrentEntries, value.id);
			bool flag = layerCondEntry != null;
			if (!flag)
			{
				layerCondEntry = ClassManager.Get<LayerCondEntry>();
				layerCondEntry.tableId = value.id;
				layerCondEntry.sceneLayer = value.sceneLayer;
			}
			if (!string.IsNullOrEmpty(value.appearCond))
			{
				List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(value.appearCondVStr);
				CollectCondTypes(listListInt, list);
				if (!flag)
				{
					RegisterCondList(listListInt, layerCondEntry, isAppear: true);
				}
			}
			if (!string.IsNullOrEmpty(value.disappearCond))
			{
				List<List<int>> listListInt2 = Singleton<TableMgr>.Instance.GetListListInt(value.disappearCondVStr);
				CollectCondTypes(listListInt2, list);
				if (!flag)
				{
					RegisterCondList(listListInt2, layerCondEntry, isAppear: false);
				}
			}
			if (!flag)
			{
				m_CurrentEntries.Add(layerCondEntry);
				list3.Add(layerCondEntry);
			}
		}
		for (int num = m_CurrentEntries.Count - 1; num >= 0; num--)
		{
			LayerCondEntry layerCondEntry2 = m_CurrentEntries.get_Item(num);
			if (!list2.Contains(layerCondEntry2.tableId))
			{
				foreach (int appearCondId in layerCondEntry2.appearCondIds)
				{
					AzurWorld.ConditionMgr.Free(appearCondId);
				}
				foreach (int disappearCondId in layerCondEntry2.disappearCondIds)
				{
					AzurWorld.ConditionMgr.Free(disappearCondId);
				}
				if (layerCondEntry2.status == LayerCondStatus.Show)
				{
					SetLayerVisible(layerCondEntry2, visible: false);
					if (!list4.Contains(layerCondEntry2.sceneLayer))
					{
						list4.Add(layerCondEntry2.sceneLayer);
					}
				}
				ClassManager.Free(layerCondEntry2);
				m_CurrentEntries.RemoveAt(num);
			}
		}
		foreach (LayerCondEntry preloadEntry in m_PreloadEntries)
		{
			if (preloadEntry.status == LayerCondStatus.Show)
			{
				LayerCondEntry layerCondEntry3 = FindEntry(m_CurrentEntries, preloadEntry.tableId);
				if (layerCondEntry3 == null)
				{
					SetLayerVisible(preloadEntry, visible: false);
				}
				else if (list3.Contains(layerCondEntry3) && !list4.Contains(layerCondEntry3.sceneLayer))
				{
					layerCondEntry3.status = LayerCondStatus.Show;
				}
			}
			ClassManager.Free(preloadEntry);
		}
		m_PreloadEntries.Clear();
		foreach (LayerCondEntry item2 in list3)
		{
			RefreshLayerVisible(item2);
		}
		RegisterConditionEvents(list);
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
	}

	public void CollectPreloadEntries(int cityId)
	{
		ClearPreloadEntries();
		foreach (KeyValuePair<int, TDWorldSceneLayer> item in TDBaseTable<TDWorldSceneLayerTable, TDWorldSceneLayer, int>.GetInstance())
		{
			TDWorldSceneLayer value = item.Value;
			if (value.cityId == cityId && !string.IsNullOrEmpty(value.appearCond) && (string.IsNullOrEmpty(value.disappearCond) || !CheckCondList(Singleton<TableMgr>.Instance.GetListListInt(value.disappearCondVStr))) && CheckCondList(Singleton<TableMgr>.Instance.GetListListInt(value.appearCondVStr)))
			{
				LayerCondEntry layerCondEntry = ClassManager.Get<LayerCondEntry>();
				layerCondEntry.tableId = value.id;
				layerCondEntry.sceneLayer = value.sceneLayer;
				m_PreloadEntries.Add(layerCondEntry);
			}
		}
		_ = m_PreloadEntries.Count;
		_ = 0;
	}

	public void ApplyPreloadEntries()
	{
		if (m_PreloadEntries.Count == 0)
		{
			return;
		}
		foreach (LayerCondEntry preloadEntry in m_PreloadEntries)
		{
			if (IsLayerShown(preloadEntry.sceneLayer))
			{
				preloadEntry.status = LayerCondStatus.Show;
			}
			else
			{
				SetLayerVisible(preloadEntry, visible: true);
			}
		}
	}

	private void ClearPreloadEntries()
	{
		foreach (LayerCondEntry preloadEntry in m_PreloadEntries)
		{
			ClassManager.Free(preloadEntry);
		}
		m_PreloadEntries.Clear();
	}

	public void ClearCurrentScene()
	{
		if (m_CurrentCityId < 0)
		{
			return;
		}
		foreach (LayerCondEntry currentEntry in m_CurrentEntries)
		{
			foreach (int appearCondId in currentEntry.appearCondIds)
			{
				AzurWorld.ConditionMgr.Free(appearCondId);
			}
			foreach (int disappearCondId in currentEntry.disappearCondIds)
			{
				AzurWorld.ConditionMgr.Free(disappearCondId);
			}
			if (currentEntry.status == LayerCondStatus.Show)
			{
				SetLayerVisible(currentEntry, visible: false);
			}
			ClassManager.Free(currentEntry);
		}
		m_CurrentEntries.Clear();
		m_CurrentCityId = -1;
		UnregisterConditionEvents();
	}

	private void RegisterCondList(List<List<int>> condListListInt, LayerCondEntry entry, bool isAppear)
	{
		if (condListListInt == null || condListListInt.Count == 0)
		{
			return;
		}
		Action<int> changeCallback = (isAppear ? ((Action<int>)((int id) =>
		{
			OnAppearCondChanged(entry, id);
		})) : ((Action<int>)((int id) =>
		{
			OnDisappearCondChanged(entry, id);
		})));
		List<int> list = (isAppear ? entry.appearCondIds : entry.disappearCondIds);
		foreach (List<int> item2 in condListListInt)
		{
			if (item2 != null && item2.Count != 0)
			{
				int item = AzurWorld.ConditionMgr.CreateCond(item2, changeCallback);
				list.Add(item);
			}
		}
	}

	private void OnAppearCondChanged(LayerCondEntry entry, int condId)
	{
		RefreshLayerVisible(entry);
	}

	private void OnDisappearCondChanged(LayerCondEntry entry, int condId)
	{
		RefreshLayerVisible(entry);
	}

	private void RegisterConditionEvents(List<int> conditionIds)
	{
		UnregisterConditionEvents();
		if (conditionIds.Contains(2007) || conditionIds.Contains(12045))
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		}
		if (conditionIds.Contains(12045))
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		}
		if (conditionIds.Contains(2010))
		{
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTimeHourChange, OnGameTimeChange);
		}
	}

	private void UnregisterConditionEvents()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTimeHourChange, OnGameTimeChange);
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		RefreshAllEntries();
	}

	private void OnGameTimeChange(EWorldEvent id, VarList args)
	{
		RefreshAllEntries();
	}

	private void RefreshAllEntries()
	{
		foreach (LayerCondEntry currentEntry in m_CurrentEntries)
		{
			RefreshLayerVisible(currentEntry);
		}
	}

	private void RefreshLayerVisible(LayerCondEntry entry)
	{
		if (entry.disappearCondIds != null && entry.disappearCondIds.Count > 0 && CheckAllCond(entry.disappearCondIds))
		{
			SetLayerVisible(entry, visible: false);
		}
		else if (entry.appearCondIds != null && entry.appearCondIds.Count > 0)
		{
			if (CheckAllCond(entry.appearCondIds))
			{
				SetLayerVisible(entry, visible: true);
			}
			else
			{
				SetLayerVisible(entry, visible: false);
			}
		}
	}

	private bool CheckAllCond(List<int> condIds)
	{
		if (condIds == null || condIds.Count == 0)
		{
			return false;
		}
		foreach (int condId in condIds)
		{
			if (condId != 0 && !AzurWorld.ConditionMgr.CheckCond(condId))
			{
				return false;
			}
		}
		return true;
	}

	private void CollectCondTypes(List<List<int>> condList, List<int> condIdList)
	{
		if (condList == null)
		{
			return;
		}
		foreach (List<int> cond in condList)
		{
			if (cond.Count > 0 && !condIdList.Contains(cond.get_Item(0)))
			{
				condIdList.Add(cond.get_Item(0));
			}
		}
	}

	private bool CheckCondList(List<List<int>> condList)
	{
		if (condList == null || condList.Count == 0)
		{
			return false;
		}
		foreach (List<int> cond in condList)
		{
			if (cond != null && cond.Count != 0 && !AzurWorld.ConditionMgr.CheckCond(cond))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsLayerShown(string sceneLayer)
	{
		foreach (LayerCondEntry currentEntry in m_CurrentEntries)
		{
			if (currentEntry.status == LayerCondStatus.Show && currentEntry.sceneLayer == sceneLayer)
			{
				return true;
			}
		}
		return false;
	}

	private LayerCondEntry FindEntry(List<LayerCondEntry> entries, int tableId)
	{
		foreach (LayerCondEntry entry in entries)
		{
			if (entry.tableId == tableId)
			{
				return entry;
			}
		}
		return null;
	}

	private void SetLayerVisible(LayerCondEntry entry, bool visible)
	{
		if (!((entry.status == LayerCondStatus.Show) & visible) && (entry.status != LayerCondStatus.Hide || visible))
		{
			entry.status = (visible ? LayerCondStatus.Show : LayerCondStatus.Hide);
			EngineEventManager.Trigger(new EngineEvents.EnableLevel
			{
				levelName = entry.sceneLayer,
				enable = visible
			});
		}
	}
}

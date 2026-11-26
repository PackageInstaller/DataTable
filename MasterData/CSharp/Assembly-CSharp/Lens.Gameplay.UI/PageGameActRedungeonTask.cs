using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActRedungeonTask")]
public class PageGameActRedungeonTask : Page, ITopBarRefreshable
{
	private const string RECT_SCALE_HERO_ICON = "rect_scale_heroIcon";

	private RectTransformBinderWrapVector3 m_rectScaleHeroIcon;

	private const string LIST_TASK = "list_task";

	private LTableView m_listTask;

	private TableComponent<CellGameActReDungeonTask> m_cellTask;

	private List<int> m_taskIdList;

	private Dictionary<int, CellGameActReDungeonTask> m_cellTaskDict;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectScaleHeroIcon = new RectTransformBinderWrapVector3("rect_scale_heroIcon", bind);
		m_listTask = bind.GetComponent<LTableView>("list_task");
	}

	public override void Created()
	{
		m_cellTask = AddComponent<TableComponent<CellGameActReDungeonTask>>();
		LTableView listTask = m_listTask;
		listTask.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listTask.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellTask));
		LTableView listTask2 = m_listTask;
		listTask2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(listTask2.refreshCellsFinish, new RefreshCellsFinish(OnAllCellsLoaded));
		m_cellTaskDict = new Dictionary<int, CellGameActReDungeonTask>();
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().RegisterEvent(EGameActReDungeonStoreEvent.refreshTask, OnRefreshTask);
	}

	public override void OnClose()
	{
		LTableView listTask = m_listTask;
		listTask.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listTask.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellTask));
		LTableView listTask2 = m_listTask;
		listTask2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listTask2.refreshCellsFinish, new RefreshCellsFinish(OnAllCellsLoaded));
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().UnregisterEvent(EGameActReDungeonStoreEvent.refreshTask, OnRefreshTask);
		m_taskIdList.Clear();
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		InitData();
		InitView();
		GameAudioManager.PlaySound("Play_SFX_System_UI_RepeatEvent_Task_Open");
	}

	public void OnRefreshTopBar()
	{
		InitCurrencyList();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void InitData()
	{
		int eventId = StoreManager.GetStore<GameActReDungeonStore>().GetEventId();
		TDGameEventsRewardTable instance = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance();
		m_taskIdList = new List<int>(instance.count);
		foreach (KeyValuePair<int, TDGameEventsReward> item in instance)
		{
			if (item.Value.groupId == eventId)
			{
				m_taskIdList.Add(item.Value.id);
			}
		}
	}

	private void InitView()
	{
		RefreshTaskList();
	}

	public override void OnShow()
	{
		base.OnShow();
		InitCurrencyList();
	}

	public void InitCurrencyList()
	{
		List<int> list = new List<int>();
		int resourceIdByItemId = GameUtil.GetResourceIdByItemId(3);
		if (resourceIdByItemId > 0)
		{
			list.Add(resourceIdByItemId);
		}
		int resourceIdByItemId2 = GameUtil.GetResourceIdByItemId(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(StoreManager.GetStore<GameActReDungeonStore>().GetEventId()).ptCurrencyId);
		if (resourceIdByItemId2 > 0)
		{
			list.Add(resourceIdByItemId2);
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(list);
	}

	private void RefreshTaskList()
	{
		ResetSort(m_taskIdList);
		m_cellTaskDict.Clear();
		m_listTask.totalCount = m_taskIdList.Count;
		m_listTask.ReloadData();
	}

	private void RefreshTaskListResetAnim()
	{
		ResetSort(m_taskIdList);
		foreach (KeyValuePair<int, CellGameActReDungeonTask> item in m_cellTaskDict)
		{
			item.Value.ResetAnimState();
		}
		m_cellTaskDict.Clear();
		m_listTask.totalCount = m_taskIdList.Count;
		m_listTask.ReloadData();
		StoreManager.GetStore<GameActReDungeonStore>().ShowCommonRewards();
	}

	public void ResetSort(List<int> taskIdList)
	{
		taskIdList.Sort((int a, int b) =>
		{
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			EGameActTaskState taskState = store.GetTaskState(a);
			EGameActTaskState taskState2 = store.GetTaskState(b);
			if (taskState != taskState2)
			{
				if (taskState == EGameActTaskState.GetReward || taskState2 == EGameActTaskState.Finish)
				{
					return 1;
				}
				if (taskState == EGameActTaskState.Finish || taskState2 == EGameActTaskState.GetReward)
				{
					return -1;
				}
			}
			return a.CompareTo(b);
		});
	}

	private void OnTableViewAddCellTask(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellGameActReDungeonTask cellGameActReDungeonTask = m_cellTask.Spawn(go, id);
		if (id >= 0 && id < m_taskIdList.Count)
		{
			cellGameActReDungeonTask.OnRefresh(id, m_taskIdList.get_Item(id));
			m_cellTaskDict.set_Item(id, cellGameActReDungeonTask);
		}
	}

	public void OnRefreshTask(EGameActReDungeonStoreEvent id, VarList varList)
	{
		bool flag = false;
		foreach (KeyValuePair<int, CellGameActReDungeonTask> item in m_cellTaskDict)
		{
			if (item.Value.CheckPlayGetRewardAnim())
			{
				flag = true;
			}
		}
		if (flag)
		{
			NewOrResetTimer("repeat_task_get_reward", (float _) =>
			{
				RefreshTaskListResetAnim();
			}, 1f);
		}
		else
		{
			RefreshTaskList();
		}
	}

	private void OnAllCellsLoaded()
	{
		LTableView listTask = m_listTask;
		listTask.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listTask.refreshCellsFinish, new RefreshCellsFinish(OnAllCellsLoaded));
		ResetGamepadNavigation();
	}

	private void ResetGamepadNavigation()
	{
		if (navigationBinding != null)
		{
			navigationBinding.ResetCurrentArea();
		}
	}
}

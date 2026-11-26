using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PagePetCatalogueRewardReceive")]
public class PagePetCatalogueRewardReceive : Page
{
	private readonly struct TaskGroupLoadRequest(int rowIndex, int beginIndex, int taskCount, CellPetCatalogueTaskRewardGroup cell, LTableViewCell tableViewCell)
	{
		public readonly int RowIndex = rowIndex;

		public readonly int BeginIndex = beginIndex;

		public readonly int TaskCount = taskCount;

		public readonly CellPetCatalogueTaskRewardGroup Cell = cell;

		public readonly LTableViewCell TableViewCell = tableViewCell;
	}

	protected const string ON_CLICK_EMPTY = "onClickEmpty";

	protected const string RECT_PIVOT_CONTENT = "rectPivotContent";

	protected const string RECT_ANCHORS_MIN_CONTENT = "rectAnchorsMinContent";

	protected const string RECT_ANCHORS_MAX_CONTENT = "rectAnchorsMaxContent";

	protected const string RECT_POS_CONTENT = "rectPosContent";

	protected const string TABLE_VIEW_TOTAL = "tableViewTotal";

	protected LButtonBinderWrap<UnityAction> m_onClickEmpty;

	protected RectTransformBinderWrapVector2 m_rectPivotContent;

	protected RectTransformBinderWrapVector2 m_rectAnchorsMinContent;

	protected RectTransformBinderWrapVector2 m_rectAnchorsMaxContent;

	protected RectTransformBinderWrapVector2 m_rectPosContent;

	protected LTableViewBinderWrapTable m_tableViewTotal;

	private UnityAction<GameObject, int, bool, CellPetCatalogueTaskRewardGroup> m_tableViewTotal_CellPetCatalogueTaskRewardGroup_action;

	private UnityAction<GameObject, int, bool, CellPetCatalogueTotalRewardTitle> m_tableViewTotal_CellPetCatalogueTotalRewardTitle_action;

	private UnityAction<GameObject, int, bool, CellPetCatalogueRewardContent> m_tableViewTotal_CellPetCatalogueRewardContent_action;

	private TableComponent<CellPetCatalogueTaskRewardGroup> m_tableViewTotalCellPetCatalogueTaskRewardGroupTable;

	private TableComponent<CellPetCatalogueTotalRewardTitle> m_tableViewTotalCellPetCatalogueTotalRewardTitleTable;

	private TableComponent<CellPetCatalogueRewardContent> m_tableViewTotalCellPetCatalogueRewardContentTable;

	private const string CELL_REWARD_GROUP = "rewardGroup";

	private const string CELL_TITLE = "title";

	private const string CELL_REWARD_CONTENT = "rewardContent";

	private static readonly ProfilerMarker s_onPreOpenMarker = new ProfilerMarker("PetCatalogueRewardReceive.OnPreOpen");

	private PagePetCatalogueRewardReceiveOption m_targetReceiveOption;

	private int m_animPlayingCount;

	private int m_animDoneCount;

	private int m_taskRowCount;

	private int m_taskTotalCount;

	private int m_rewardRowCount;

	private float m_startTime;

	private readonly Queue<TaskGroupLoadRequest> m_taskGroupLoadQueue = new Queue<TaskGroupLoadRequest>();

	private TaskGroupLoadRequest? m_loadingTaskGroupRequest;

	private int m_taskGroupLoadCompletedFrame = -1;

	private bool m_taskGroupSchedulerRegistered;

	private const string TIMER_NAME_SELF = "PetCatalogueDelayShow";

	private const float TIME_DELAY_SHOW = 1f;

	private const float TIME_ANIM_UP = 0.9f;

	private const int MAX_SHOW_ROW = 4;

	private const int COL_COUNT_TASK = 3;

	private const int COL_COUNT_REWARD = 11;

	private const float MOVE_SPEED = 400f;

	private readonly Dictionary<CellPetCatalogueRewardContent, Action> m_rewardContentLoadCompleteHandlers = new Dictionary<CellPetCatalogueRewardContent, Action>();

	private void AddtableViewTotalAction(GameObject go, int index, bool isAn, string type)
	{
		switch (type)
		{
		case "rewardGroup":
		{
			CellPetCatalogueTaskRewardGroup arg2 = m_tableViewTotalCellPetCatalogueTaskRewardGroupTable.Spawn(go, index);
			m_tableViewTotal_CellPetCatalogueTaskRewardGroup_action?.Invoke(go, index, isAn, arg2);
			break;
		}
		case "title":
		{
			CellPetCatalogueTotalRewardTitle arg3 = m_tableViewTotalCellPetCatalogueTotalRewardTitleTable.Spawn(go, index);
			m_tableViewTotal_CellPetCatalogueTotalRewardTitle_action?.Invoke(go, index, isAn, arg3);
			break;
		}
		case "rewardContent":
		{
			CellPetCatalogueRewardContent arg = m_tableViewTotalCellPetCatalogueRewardContentTable.Spawn(go, index);
			m_tableViewTotal_CellPetCatalogueRewardContent_action?.Invoke(go, index, isAn, arg);
			break;
		}
		}
	}

	private string OnReuseIdentifier(int index)
	{
		if (index < m_taskRowCount)
		{
			return "rewardGroup";
		}
		if (index <= m_taskRowCount)
		{
			return "title";
		}
		return "rewardContent";
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickEmpty = new LButtonBinderWrap<UnityAction>("onClickEmpty", bind);
		m_rectPivotContent = new RectTransformBinderWrapVector2("rectPivotContent", bind);
		m_rectAnchorsMinContent = new RectTransformBinderWrapVector2("rectAnchorsMinContent", bind);
		m_rectAnchorsMaxContent = new RectTransformBinderWrapVector2("rectAnchorsMaxContent", bind);
		m_rectPosContent = new RectTransformBinderWrapVector2("rectPosContent", bind);
		m_tableViewTotal = new LTableViewBinderWrapTable("tableViewTotal", bind);
		m_tableViewTotalCellPetCatalogueTaskRewardGroupTable = AddComponent<TableComponent<CellPetCatalogueTaskRewardGroup>>();
		m_tableViewTotalCellPetCatalogueTotalRewardTitleTable = AddComponent<TableComponent<CellPetCatalogueTotalRewardTitle>>();
		m_tableViewTotalCellPetCatalogueRewardContentTable = AddComponent<TableComponent<CellPetCatalogueRewardContent>>();
		m_tableViewTotal.SetOnAddAction(AddtableViewTotalAction);
		m_tableViewTotal.ReuseIdentifier(OnReuseIdentifier);
	}

	public override void Created()
	{
		m_tableViewTotal_CellPetCatalogueTaskRewardGroup_action = OnTaskGroupAdd;
		m_tableViewTotal_CellPetCatalogueTotalRewardTitle_action = OnTitleAdd;
		m_tableViewTotal_CellPetCatalogueRewardContent_action = OnRewardContentAdd;
	}

	private void OnTaskGroupAdd(GameObject go, int index, bool isReload, CellPetCatalogueTaskRewardGroup cell)
	{
		List<PagePetCatalogueSinglePetLvInfo> petLvInfoList = m_targetReceiveOption.petLvInfoList;
		int num = index * 3;
		if (index >= 0 && num < petLvInfoList.Count && cell != null)
		{
			LTableViewCell component = go.GetComponent<LTableViewCell>();
			if (!(component == null) && component.id == index && !HasTaskGroupLoadRequest(index, cell))
			{
				cell.SetOnAnimEnd(OnTaskCellAnimEnd);
				int taskCount = Mathf.Min(3, petLvInfoList.Count - num);
				CompleteSkippedTaskCount(cell.PrepareForQueuedLoad());
				m_taskGroupLoadQueue.Enqueue(new TaskGroupLoadRequest(index, num, taskCount, cell, component));
				EnsureTaskGroupLoadScheduler();
			}
		}
	}

	private bool HasTaskGroupLoadRequest(int rowIndex, CellPetCatalogueTaskRewardGroup cell)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (m_loadingTaskGroupRequest.HasValue)
		{
			TaskGroupLoadRequest value = m_loadingTaskGroupRequest.Value;
			if (value.RowIndex == rowIndex && value.Cell == cell)
			{
				return true;
			}
		}
		Enumerator<TaskGroupLoadRequest> enumerator = m_taskGroupLoadQueue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				TaskGroupLoadRequest current = enumerator.Current;
				if (current.RowIndex == rowIndex && current.Cell == cell)
				{
					return true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return false;
	}

	private void EnsureTaskGroupLoadScheduler()
	{
		if (!m_taskGroupSchedulerRegistered)
		{
			UpdateSource.AddUpdateEventHandler(UpdateTaskGroupLoad, "PetCatalogueRewardReceive.TaskGroupScheduler");
			m_taskGroupSchedulerRegistered = true;
		}
	}

	private void StopTaskGroupLoadScheduler()
	{
		if (m_taskGroupSchedulerRegistered)
		{
			UpdateSource.RemoveUpdateEventHandler(UpdateTaskGroupLoad);
			m_taskGroupSchedulerRegistered = false;
		}
	}

	private void UpdateTaskGroupLoad()
	{
		if (m_loadingTaskGroupRequest.HasValue)
		{
			TaskGroupLoadRequest value = m_loadingTaskGroupRequest.Value;
			if (!IsTaskGroupLoadRequestValid(value))
			{
				CompleteSkippedTaskCount(value.Cell.StopLoadingAndGetPendingTaskCount());
				m_loadingTaskGroupRequest = null;
				m_taskGroupLoadCompletedFrame = Time.frameCount;
			}
		}
		else
		{
			if (Time.frameCount <= m_taskGroupLoadCompletedFrame)
			{
				return;
			}
			while (m_taskGroupLoadQueue.Count > 0)
			{
				TaskGroupLoadRequest taskGroupLoadRequest = m_taskGroupLoadQueue.Dequeue();
				if (!IsTaskGroupLoadRequestValid(taskGroupLoadRequest))
				{
					CompleteSkippedTaskCount(taskGroupLoadRequest.TaskCount);
					continue;
				}
				List<PagePetCatalogueSinglePetLvInfo> list = m_targetReceiveOption?.petLvInfoList;
				if (list == null || taskGroupLoadRequest.BeginIndex < 0 || taskGroupLoadRequest.BeginIndex >= list.Count)
				{
					CompleteSkippedTaskCount(taskGroupLoadRequest.TaskCount);
					continue;
				}
				m_loadingTaskGroupRequest = taskGroupLoadRequest;
				try
				{
					taskGroupLoadRequest.Cell.RefreshData(list, taskGroupLoadRequest.BeginIndex, m_animPlayingCount <= 0, m_startTime, OnTaskGroupLoadComplete);
					return;
				}
				catch
				{
					CompleteSkippedTaskCount(taskGroupLoadRequest.Cell.StopLoadingAndGetPendingTaskCount());
					m_loadingTaskGroupRequest = null;
					m_taskGroupLoadCompletedFrame = Time.frameCount;
					throw;
				}
			}
			StopTaskGroupLoadScheduler();
		}
	}

	private static bool IsTaskGroupLoadRequestValid(TaskGroupLoadRequest request)
	{
		if (request.Cell != null && request.TableViewCell != null)
		{
			return request.TableViewCell.id == request.RowIndex;
		}
		return false;
	}

	private void OnTaskGroupLoadComplete(CellPetCatalogueTaskRewardGroup cell)
	{
		if (!m_loadingTaskGroupRequest.HasValue)
		{
			return;
		}
		TaskGroupLoadRequest value = m_loadingTaskGroupRequest.Value;
		if (value.Cell == cell)
		{
			if (!IsTaskGroupLoadRequestValid(value))
			{
				CompleteSkippedTaskCount(value.Cell.StopLoadingAndGetPendingTaskCount());
			}
			m_loadingTaskGroupRequest = null;
			m_taskGroupLoadCompletedFrame = Time.frameCount;
		}
	}

	private void ResetTaskGroupLoadScheduler()
	{
		StopTaskGroupLoadScheduler();
		m_taskGroupLoadQueue.Clear();
		foreach (CellPetCatalogueTaskRewardGroup value in m_tableViewTotalCellPetCatalogueTaskRewardGroupTable.GetCells().Values)
		{
			value.ResetLoadingState();
		}
		m_loadingTaskGroupRequest = null;
		m_taskGroupLoadCompletedFrame = -1;
	}

	private void OnTitleAdd(GameObject go, int index, bool isReload, CellPetCatalogueTotalRewardTitle cell)
	{
	}

	private void OnRewardContentAdd(GameObject go, int index, bool isReload, CellPetCatalogueRewardContent cell)
	{
		List<RewardData> rewardDataList = m_targetReceiveOption.rewardDataList;
		int num = (index - m_taskRowCount - 1) * 11;
		if (num >= 0 && num < rewardDataList.Count && cell != null)
		{
			cell.SetData(rewardDataList, num);
			RegisterRewardContentNavigation(go, cell);
		}
	}

	private void RegisterRewardContentNavigation(GameObject go, CellPetCatalogueRewardContent cell)
	{
		if (!m_rewardContentLoadCompleteHandlers.ContainsKey(cell))
		{
			Action value = () =>
			{
				navigationBinding?.InitCurrentAreaContainerCell(go);
			};
			m_rewardContentLoadCompleteHandlers.set_Item(cell, value);
			cell.OnRewardListLoadComplete += value;
		}
	}

	private void UnregisterRewardContentNavigation()
	{
		foreach (KeyValuePair<CellPetCatalogueRewardContent, Action> rewardContentLoadCompleteHandler in m_rewardContentLoadCompleteHandlers)
		{
			if (rewardContentLoadCompleteHandler.Key != null)
			{
				rewardContentLoadCompleteHandler.Key.OnRewardListLoadComplete -= rewardContentLoadCompleteHandler.Value;
			}
		}
		m_rewardContentLoadCompleteHandlers.Clear();
	}

	public override void OnPreOpen()
	{
		using (s_onPreOpenMarker.Auto())
		{
			base.OnPreOpen();
			m_onClickEmpty.Add = OnEmptyClick;
			if (options is LuaUIOptions luaUIOptions)
			{
				GetDataFromLua(luaUIOptions.table);
			}
			else if (options is PagePetCatalogueRewardReceiveOption targetReceiveOption)
			{
				m_targetReceiveOption = targetReceiveOption;
			}
			RefreshData();
		}
	}

	private void GetDataFromLua(LuaTable luaTable)
	{
		m_targetReceiveOption = new PagePetCatalogueRewardReceiveOption();
		LuaTable luaTable2 = luaTable.SafeGet<LuaTable>("reward");
		if (luaTable2 != null)
		{
			for (int i = 0; i < luaTable2.Length; i++)
			{
				int key = i + 1;
				LuaTable luaTable3 = luaTable2.SafeGet<int, LuaTable>(key);
				if (luaTable3 != null)
				{
					RewardData item = new RewardData
					{
						itemId = luaTable3.SafeGet<int>("itemid"),
						itemType = luaTable3.SafeGet<int>("itemtype"),
						itemNum = luaTable3.SafeGet<int>("itemnum")
					};
					m_targetReceiveOption.rewardDataList.Add(item);
				}
			}
		}
		LuaTable luaTable4 = luaTable.SafeGet<LuaTable>("lvInfo");
		if (luaTable4 == null)
		{
			return;
		}
		for (int j = 0; j < luaTable4.Length; j++)
		{
			int key2 = j + 1;
			LuaTable luaTable5 = luaTable4.SafeGet<int, LuaTable>(key2);
			if (luaTable5 != null)
			{
				PagePetCatalogueSinglePetLvInfo item2 = new PagePetCatalogueSinglePetLvInfo
				{
					petId = luaTable5.SafeGet<int>("petId"),
					targetLv = luaTable5.SafeGet<int>("lv"),
					oldLv = luaTable5.SafeGet<int>("rewardedLv")
				};
				m_targetReceiveOption.petLvInfoList.Add(item2);
			}
		}
	}

	private void RefreshData()
	{
		ResetTaskGroupLoadScheduler();
		m_tableViewTotal.Value.disableScroll = true;
		m_startTime = Time.time;
		m_taskTotalCount = m_targetReceiveOption.petLvInfoList.Count;
		int count = m_targetReceiveOption.rewardDataList.Count;
		m_taskRowCount = (m_taskTotalCount + 3 - 1) / 3;
		m_rewardRowCount = (count + 11 - 1) / 11;
		m_animPlayingCount = m_taskTotalCount;
		m_animDoneCount = 0;
		int num = m_taskRowCount + m_rewardRowCount + 1;
		m_tableViewTotal.Count = num;
		Vector2 value = ((num > 4) ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0.5f));
		m_rectPivotContent.Value = value;
		m_rectPosContent.Value = Vector2.zero;
		m_rectAnchorsMinContent.Value = value;
		m_rectAnchorsMaxContent.Value = value;
		NewOrResetTimer("PetCatalogueDelayShow", OnDelayShow, 1f, -1);
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		SkipAllTaskAnim();
	}

	public override void OnClose()
	{
		ResetTaskGroupLoadScheduler();
		m_onClickEmpty.Remove = OnEmptyClick;
		UnregisterRewardContentNavigation();
		base.OnClose();
	}

	private void OnTaskCellAnimEnd(int index)
	{
		m_animPlayingCount--;
		TryFinishTaskAnim();
	}

	private void CompleteSkippedTaskCount(int taskCount)
	{
		if (taskCount > 0)
		{
			m_animPlayingCount = Mathf.Max(0, m_animPlayingCount - taskCount);
			TryFinishTaskAnim();
		}
	}

	private void TryFinishTaskAnim()
	{
		if (m_animPlayingCount <= 0)
		{
			m_animPlayingCount = 0;
			m_tableViewTotal.Value.disableScroll = false;
			m_tableViewTotal.Value.ScrollToShowCell(m_taskRowCount + m_rewardRowCount, 400f);
		}
	}

	private void OnEmptyClick()
	{
		if (m_animPlayingCount <= 0)
		{
			UIManager.Close(name);
		}
		else
		{
			SkipAllTaskAnim();
		}
	}

	private void SkipAllTaskAnim()
	{
		m_tableViewTotal.Value.disableScroll = false;
		StopTimer("PetCatalogueDelayShow");
		if (m_animPlayingCount <= 0)
		{
			return;
		}
		m_animPlayingCount = 0;
		foreach (CellPetCatalogueTaskRewardGroup value in m_tableViewTotalCellPetCatalogueTaskRewardGroupTable.GetCells().Values)
		{
			value.EndAnim();
		}
	}

	private void OnDelayShow(float value)
	{
		m_animDoneCount++;
		if (m_animDoneCount % 3 == 0)
		{
			int index = m_animDoneCount / 3;
			m_tableViewTotal.Value.ScrollToCell(index, 400f);
		}
		if (m_animDoneCount >= m_taskTotalCount)
		{
			StopTimer("PetCatalogueDelayShow");
		}
	}
}

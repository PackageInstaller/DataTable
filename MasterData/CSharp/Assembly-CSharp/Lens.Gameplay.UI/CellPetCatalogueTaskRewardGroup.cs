using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetCatalogueTaskRewardGroup : UIModule
{
	private const string LIST_TASK = "listTask";

	private LListBinderModuleWrap<CellPetCatalogueTotalRewardTask> m_listTask;

	private List<PagePetCatalogueSinglePetLvInfo> m_petLvInfoList;

	private readonly HashSet<CellPetCatalogueTotalRewardTask> m_taskCellHashSet = new HashSet<CellPetCatalogueTotalRewardTask>();

	private readonly HashSet<int> m_pendingTaskIndexHashSet = new HashSet<int>();

	private int m_groupBeginIndex;

	private Action<int> m_onCellAnimEnd;

	private Action<CellPetCatalogueTaskRewardGroup> m_onLoadComplete;

	private float m_startTime;

	private bool m_isSkipAnim;

	private int m_loadVersion;

	private int m_expectedTaskCount;

	private int m_completedTaskCount;

	protected const int COL_COUNT = 3;

	private LList TaskList => m_listTask.bindData.obj as LList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTask = new LListBinderModuleWrap<CellPetCatalogueTotalRewardTask>("listTask", bind, this);
	}

	public override void UnBindComponent()
	{
		CancelLoading(notifyComplete: true);
		LList taskList = TaskList;
		if (taskList != null)
		{
			taskList.onLoadCompleteHandler = (Action)Delegate.Remove(taskList.onLoadCompleteHandler, new Action(OnListTaskLoadComplete));
		}
		base.UnBindComponent();
		m_listTask.Dispose();
	}

	public override void Created()
	{
		m_listTask.SetOnAddAction(OnListTaskItemAdd);
		LList taskList = TaskList;
		if (taskList != null)
		{
			taskList.onLoadCompleteHandler = (Action)Delegate.Combine(taskList.onLoadCompleteHandler, new Action(OnListTaskLoadComplete));
		}
	}

	public override void OnClose()
	{
		CancelLoading(notifyComplete: true);
		m_petLvInfoList = null;
		m_taskCellHashSet.Clear();
		base.OnClose();
	}

	public void SetOnAnimEnd(Action<int> onCellAnimEnd)
	{
		m_onCellAnimEnd = onCellAnimEnd;
	}

	public void RefreshData(List<PagePetCatalogueSinglePetLvInfo> petLvInfoList, int beginIndex, bool isSkipAnim, float startTime, Action<CellPetCatalogueTaskRewardGroup> onLoadComplete)
	{
		CancelLoading(notifyComplete: false);
		m_taskCellHashSet.Clear();
		m_pendingTaskIndexHashSet.Clear();
		m_startTime = startTime;
		m_isSkipAnim = isSkipAnim;
		m_petLvInfoList = petLvInfoList;
		m_groupBeginIndex = beginIndex;
		m_onLoadComplete = onLoadComplete;
		m_expectedTaskCount = Mathf.Max(0, Mathf.Min(3, petLvInfoList.Count - beginIndex));
		m_completedTaskCount = (m_isSkipAnim ? m_expectedTaskCount : 0);
		m_listTask.Count = m_expectedTaskCount;
	}

	private void OnListTaskLoadComplete()
	{
		Action<CellPetCatalogueTaskRewardGroup> onLoadComplete = m_onLoadComplete;
		m_onLoadComplete = null;
		onLoadComplete?.Invoke(this);
	}

	public void StopLoading()
	{
		CancelLoading(notifyComplete: false);
	}

	public int StopLoadingAndGetPendingTaskCount()
	{
		int pendingTaskCount = GetPendingTaskCount();
		CancelLoading(notifyComplete: false);
		m_taskCellHashSet.Clear();
		return pendingTaskCount;
	}

	public int PrepareForQueuedLoad()
	{
		int pendingTaskCount = GetPendingTaskCount();
		CancelLoading(notifyComplete: false);
		m_taskCellHashSet.Clear();
		if (m_listTask.Count > 0)
		{
			m_listTask.Count = 0;
		}
		return pendingTaskCount;
	}

	public void ResetLoadingState()
	{
		CancelLoading(notifyComplete: false);
		m_taskCellHashSet.Clear();
	}

	private int GetPendingTaskCount()
	{
		return Mathf.Max(0, m_expectedTaskCount - m_completedTaskCount);
	}

	private void CancelLoading(bool notifyComplete)
	{
		Action<CellPetCatalogueTaskRewardGroup> onLoadComplete = m_onLoadComplete;
		m_onLoadComplete = null;
		TaskList?.StopFrameLoading();
		m_loadVersion++;
		m_expectedTaskCount = 0;
		m_completedTaskCount = 0;
		m_pendingTaskIndexHashSet.Clear();
		if (notifyComplete)
		{
			onLoadComplete?.Invoke(this);
		}
	}

	private void OnListTaskItemAdd(GameObject go, int index, bool isNew, CellPetCatalogueTotalRewardTask cell)
	{
		int targetCellIndex = GetTargetCellIndex(index);
		if (m_petLvInfoList != null && targetCellIndex >= 0 && targetCellIndex < m_petLvInfoList.Count && cell != null)
		{
			PagePetCatalogueSinglePetLvInfo info = m_petLvInfoList.get_Item(targetCellIndex);
			int loadVersion = m_loadVersion;
			if (!m_isSkipAnim)
			{
				m_pendingTaskIndexHashSet.Add(targetCellIndex);
			}
			cell.SetOnAnimEnd((int index2) =>
			{
				OnTaskCellAnimEnd(index2, loadVersion);
			});
			cell.RefreshData(info, targetCellIndex, m_isSkipAnim, m_startTime);
			m_taskCellHashSet.Add(cell);
			if (index >= m_expectedTaskCount - 1)
			{
				TaskList.FirstFrameLoader.enabled = false;
			}
		}
	}

	private void OnTaskCellAnimEnd(int index, int loadVersion)
	{
		if (loadVersion == m_loadVersion && m_pendingTaskIndexHashSet.Remove(index))
		{
			m_completedTaskCount++;
			m_onCellAnimEnd?.Invoke(index);
		}
	}

	private int GetTargetCellIndex(int index)
	{
		return m_groupBeginIndex + index;
	}

	public void EndAnim()
	{
		m_isSkipAnim = true;
		foreach (CellPetCatalogueTotalRewardTask item in m_taskCellHashSet)
		{
			item.SkipAnim();
		}
		m_pendingTaskIndexHashSet.Clear();
		m_completedTaskCount = m_expectedTaskCount;
	}
}

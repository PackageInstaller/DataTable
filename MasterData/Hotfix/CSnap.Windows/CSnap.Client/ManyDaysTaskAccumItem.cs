#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class ManyDaysTaskAccumItem : AUIItemView
{
	private MonoManyDaysTaskAccumItem _monodata;

	private ModelTask _modelTask;

	private int _actId;

	private List<int> _taskGroup = new List<int>();

	private List<MonoManyDaysTaskAwardItem> _taskItem = new List<MonoManyDaysTaskAwardItem>();

	private float _offsetY = 30f;

	protected override void OnOpen()
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monodata == null)
		{
			_monodata = gameObject.GetComponent<MonoManyDaysTaskAccumItem>();
		}
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<UpdatActDaysAccumItemSignal>().AddListener(OnUpdatActDaysAccumItemSignalSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<UpdatActDaysAccumItemSignal>().RemoveListener(OnUpdatActDaysAccumItemSignalSignal);
		ClearList();
	}

	public void RefreshItem(int ActId)
	{
		_actId = ActId;
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monodata == null)
		{
			_monodata = gameObject.GetComponent<MonoManyDaysTaskAccumItem>();
		}
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i)).OpenType == 2)
			{
				_taskGroup = _modelTask.GetRealTaskListByTaskGroupId(taskGroupListByActId.get_Item(i));
				break;
			}
		}
		InitListItem();
		RefreshData();
	}

	public void InitListItem()
	{
		ClearList();
		float width = _monodata.listAwardList.gameObject.GetComponent<RectTransform>().rect.width;
		int taskNum = _taskGroup.Count;
		for (int i = 0; i < _taskGroup.Count; i++)
		{
			GameObject gameObject = _monodata.listAwardList.AddListItem();
			float x = width / (float)taskNum * (float)(i + 1) - 5f;
			gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, 0f);
			_taskItem.Add(gameObject.GetComponent<MonoManyDaysTaskAwardItem>());
			int taskId = _taskGroup.get_Item(i);
			ComItem comitem = _taskItem.get_Item(i).ComItem.GetComponent<ComItem>();
			comitem.SetClickItemAction(() =>
			{
				if (!_modelTask.TryGetTaskInfo(taskId, out var taskinfo))
				{
					CSnapLogInstance.Error("taskInfo为空");
				}
				else if (taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete)
				{
					if (taskId == _taskGroup.get_Item(taskNum - 1))
					{
						ModelFacade4Lobby.GetModel<ModelStoreScore>().TryRegisterShowScoreView(2);
					}
					_modelTask.Req_GetActivityTaskRewardByTaskIdList(taskId);
				}
				else
				{
					comitem.DefaultCallback();
				}
			});
		}
	}

	public void RefreshData()
	{
		if (_taskGroup.Count != 0)
		{
			RefreshSliderData();
			for (int i = 0; i < _taskGroup.Count; i++)
			{
				RefreshItemData(i);
			}
		}
	}

	private void RefreshSliderData()
	{
		if (_taskGroup.Count == 0)
		{
			return;
		}
		int taskId = _taskGroup.get_Item(_taskGroup.Count - 1);
		int num = 1;
		float value = 1f;
		int num2 = 0;
		if (_modelTask.TryGetTaskInfo(taskId, out var taskinfo))
		{
			num2 = taskinfo.progress;
		}
		if (_modelTask.TryGetTaskTBInfo(taskId, out var taskUIInfo))
		{
			num = taskUIInfo.targets.get_Item(0);
		}
		if (num2 >= num)
		{
			value = 1f;
		}
		else
		{
			int num3 = 0;
			for (int i = 0; i < _taskGroup.Count; i++)
			{
				int taskId2 = _taskGroup.get_Item(i);
				if (_modelTask.TryGetTaskTBInfo(taskId2, out var taskUIInfo2))
				{
					int num4 = taskUIInfo2.targets.get_Item(0);
					if (num2 == num4)
					{
						value = ((float)i + 1f) / (float)_taskGroup.Count;
						break;
					}
					if (num2 < num4)
					{
						double num5 = (double)(num2 - num3) / (double)(num4 - num3);
						value = (float)((double)i + num5) / (float)_taskGroup.Count;
						break;
					}
					num3 = num4;
				}
			}
		}
		_monodata.sliderAccum.value = value;
		_monodata.txtIntegral.SetText(IntToStringCache.ToStringCached(num2));
	}

	private void RefreshItemData(int index)
	{
		if (_taskGroup.Count <= index || _taskItem.Count <= index)
		{
			return;
		}
		int taskId = _taskGroup.get_Item(index);
		if (!_modelTask.TryGetTaskTBInfo(taskId, out var taskUIInfo) || !_modelTask.TryGetTaskInfo(taskId, out var taskinfo))
		{
			return;
		}
		MonoManyDaysTaskAwardItem monoManyDaysTaskAwardItem = _taskItem.get_Item(index);
		monoManyDaysTaskAwardItem.txtValueReach.SetText(IntToStringCache.ToStringCached(taskUIInfo.targets.get_Item(0)));
		monoManyDaysTaskAwardItem.txtValueUnReach.SetText(IntToStringCache.ToStringCached(taskUIInfo.targets.get_Item(0)));
		bool flag = taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete;
		bool flag2 = taskinfo.state == ACTIVITY_TASK_STATE.AtsReceive;
		UIUtils.SetActive(monoManyDaysTaskAwardItem.goCompleted.gameObject, flag | flag2);
		UIUtils.SetActive(monoManyDaysTaskAwardItem.goIncomplete.gameObject, !flag && !flag2);
		UIUtils.SetActive(monoManyDaysTaskAwardItem.goReceive.gameObject, flag);
		ComItem component = monoManyDaysTaskAwardItem.ComItem.GetComponent<ComItem>();
		if (taskUIInfo.rewards.Count <= 0)
		{
			CSnapLogInstance.Error("配置错误，这个任务没奖励 id:" + taskId);
			return;
		}
		KeyValuePair<int, int> keyValuePair = taskUIInfo.rewards.FirstOrDefault();
		component.ShowItemView(keyValuePair.Key, keyValuePair.Value);
		if (flag)
		{
			component.SetState(ComItem.ItemState.CanReceive);
		}
		else if (flag2)
		{
			component.SetState(ComItem.ItemState.Received);
		}
	}

	private void OnUpdatActDaysAccumItemSignalSignal()
	{
		RefreshData();
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		RefreshSliderData();
		for (int i = 0; i < _taskGroup.Count; i++)
		{
			if (_taskGroup.get_Item(i) == taskId)
			{
				RefreshItemData(i);
				break;
			}
		}
	}

	private void ClearList()
	{
		_taskItem.Clear();
		_monodata.listAwardList.IdleAll();
	}

	public void ShowRewardTips(int index)
	{
		if (_taskItem.Count <= index || _taskItem.get_Item(index) == null || !_modelTask.TryGetTaskTBInfo(_taskGroup.get_Item(index), out var taskUIInfo))
		{
			return;
		}
		MonoManyDaysTaskAwardItem monoManyDaysTaskAwardItem = _taskItem.get_Item(index);
		foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(reward.Key, reward.Value, monoManyDaysTaskAwardItem.transform);
		}
	}
}

#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class TotalRechargeTaskItem : AUILoopCell
{
	private MonoTotalRechargeTaskItem _monoData;

	private ModelTask _modelTask;

	private int _taskId;

	private TaskTBInfo _taskUIInfo;

	private float _ratio = 100f;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoTotalRechargeTaskItem>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		_monoData.btnReceive.onClick.AddListener(OnBtnReceive);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnReceive.onClick.RemoveListener(OnBtnReceive);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_taskId = (int)dataList.get_Item(index);
		RefreshTask();
	}

	public void RefreshTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out _taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
		LocalizationManager.Instance.TryGetLanguage(_taskUIInfo.content, out var value);
		string text = string.Format(value, localCurrencySymbol + (float)_taskUIInfo.targets.get_Item(0) / _ratio);
		_monoData.txtTitle.SetText(text);
		_monoData.txtTitleReceived.SetText(text);
		RefreshState();
	}

	private void RefreshState()
	{
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		ACTIVITY_TASK_STATE state = taskinfo.state;
		UIUtils.SetActive(_monoData.txtProgress.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing);
		UIUtils.SetActive(_monoData.btnReceive.gameObject, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceived, state == ACTIVITY_TASK_STATE.AtsReceive);
		_monoData.scrollItem.Clear();
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> reward in _taskUIInfo.rewards)
		{
			RewardData item = new RewardData((uint)reward.Key, reward.Value);
			item.isGet = state == ACTIVITY_TASK_STATE.AtsReceive;
			list.Add(item);
		}
		_monoData.scrollItem.UpdateScrollView(list);
		if (state == ACTIVITY_TASK_STATE.AtsDoing)
		{
			string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
			string text = localCurrencySymbol + (float)_taskUIInfo.targets.get_Item(0) / _ratio;
			string text2 = localCurrencySymbol + ((float)taskinfo.progress / _ratio).ToString("F2");
			_monoData.txtProgress.SetText(text2 + "/" + text);
		}
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		if (taskId == _taskId)
		{
			RefreshTask();
		}
	}

	private void OnBtnReceive()
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
	}
}

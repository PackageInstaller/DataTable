#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class ActivityPreheatingPanelController : ActivityPanelBase
{
	private MonoActivityPreheatingPanelController monoData;

	private ModelTask _modelTask;

	private int _taskGroupId;

	private List<int> _taskList;

	private ActivityTable _actUIInfo;

	private uint _timerId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			_actUIInfo = _modelActivity.GetActTableInfo(_actId);
		}
		if (_actUIInfo != null)
		{
			RefreshTitle();
			RefreshTaskList();
			if (_timerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
				_timerId = 0u;
			}
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
			Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
	}

	protected override void __RefreshId(int id)
	{
		RefreshTitle();
		RefreshTaskList();
	}

	private void RefreshTitle()
	{
		monoData.txtTitle.SetTBText(_actUIInfo.TitleId);
		monoData.txtSubtitle.SetTBText(_actUIInfo.SubTitleId);
	}

	private void RefreshTaskList()
	{
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		if (taskGroupListByActId.Count > 0)
		{
			_taskGroupId = taskGroupListByActId.get_Item(0);
			bool flag = _modelTask.GetTaskGroupRedDot(_taskGroupId) > 0;
			UIUtils.SetActive(monoData.goAllReceiveBtn, flag);
			_taskList = _modelTask.GetTaskListByTaskGroupId(_taskGroupId);
			if (_taskList.Count <= 0)
			{
				CSnapLogInstance.Error("！！！当前任务组任务列表为空：" + _taskGroupId);
				return;
			}
			monoData.scrollTaskList.Clear();
			_taskList.Sort(_modelTask.NormalTaskSort);
			monoData.scrollTaskList.UpdateScrollView(_taskList);
			monoData.scrollTaskList.ScrollToBegin();
		}
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		for (int i = 0; i < _taskList.Count; i++)
		{
			if (_taskList.get_Item(i) == taskId)
			{
				RefreshTaskList();
				break;
			}
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnAllReceiveClick()
	{
		if (_taskGroupId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(_taskGroupId);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityPreheatingPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		monoData.btnAllReceive.onClick.AddListener(OnBtnAllReceiveClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		monoData.btnAllReceive.onClick.RemoveListener(OnBtnAllReceiveClick);
	}
}

using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class ActivityBattleTaskPanelController : ActivityPanelBase
{
	private MonoActivityBattleTaskPanelController monoData;

	private ModelTask _modelTask;

	private uint _timerId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		AddTimers();
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		Signals.Get<UpdateTaskEndSignal>().AddListener(RefreshUI);
		RefreshUI();
	}

	protected override void OnClose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void AddTimers()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
	}

	private void OnTimer()
	{
		monoData.txtDesc.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo == null)
		{
			return;
		}
		monoData.txtTitle.SetTBText(actTableInfo.TitleId);
		List<int> taskListByActId = _modelTask.GetTaskListByActId(_actId);
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		if (taskGroupListByActId.Count <= 0)
		{
			return;
		}
		taskListByActId.Sort(_modelTask.NormalTaskSort);
		_modelTask.DirtyNewDot(taskGroupListByActId.get_Item(0));
		List<ActivityBattleTaskParam> list = new List<ActivityBattleTaskParam>();
		foreach (int item in taskListByActId)
		{
			list.Add(new ActivityBattleTaskParam(taskGroupListByActId.get_Item(0), item));
		}
		monoData.scrollTaskList.UpdateScrollView(list);
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	protected override void __RefreshId(int id)
	{
		RefreshUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityBattleTaskPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

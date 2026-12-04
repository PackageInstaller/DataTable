using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityOPWindowController : ActivityWindowBase
{
	private MonoLaunchActivityOPWindowController monoData;

	private int _actId;

	private ModelTask _modelTask;

	private List<int> normalTaskList = new List<int>();

	private int singleRewardTaskId;

	private int doubleRewardTaskId;

	private uint _timerId;

	[SerializeField]
	private ParticleSystem _particleSystem1;

	[SerializeField]
	private ParticleSystem _particleSystem2;

	protected override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_item_open");
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
			List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.ExclusiveProps);
			if (fatherAndChildByPlay.Count > 0)
			{
				_actId = fatherAndChildByPlay.get_Item(0);
			}
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		AddListener();
		RefreshUI();
		monoData.ComTitleBar.SetTitle(8512);
		monoData.ComTitleBar.SetFuncDesId(95);
	}

	private void AddListener()
	{
		monoData.btnGet01.onClick.AddListener(() =>
		{
			if (_particleSystem1 != null)
			{
				_particleSystem1.gameObject.SetActive(value: true);
				_particleSystem1.Play();
			}
			ClickBtn(singleRewardTaskId);
		});
		monoData.btnGet02.onClick.AddListener(() =>
		{
			if (_particleSystem2 != null)
			{
				_particleSystem2.gameObject.SetActive(value: true);
				_particleSystem2.Play();
			}
			ClickBtn(doubleRewardTaskId);
		});
		Signals.Get<UpdateTaskEndSignal>().AddListener(RefreshUI);
	}

	private void RemoveListner()
	{
		monoData.btnGet01.onClick.RemoveAllListeners();
		monoData.btnGet02.onClick.RemoveAllListeners();
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(RefreshUI);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	protected override void OnClose()
	{
		RemoveListner();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void RefreshUI()
	{
		normalTaskList.Clear();
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			if (activityTaskGroup.Showtype != 0)
			{
				singleRewardTaskId = activityTaskGroup.TaskIdList.get_Item(0);
				doubleRewardTaskId = activityTaskGroup.TaskIdList.get_Item(1);
				continue;
			}
			foreach (int taskId in activityTaskGroup.TaskIdList)
			{
				if (_modelTask.TryGetTaskTBInfo(taskId, out var _))
				{
					normalTaskList.Add(taskId);
				}
			}
		}
		monoData.listTask.IdleAll();
		for (int j = 0; j < normalTaskList.Count; j++)
		{
			monoData.listTask.AddListItem().GetComponent<LaunchActivityOpTaskCellItem>().SetData(normalTaskList.get_Item(j));
		}
		if (_modelTask.TryGetTaskInfo(singleRewardTaskId, out var taskinfo))
		{
			bool flag = taskinfo.state == ACTIVITY_TASK_STATE.AtsReceive;
			monoData.btnGet01.gameObject.SetActive(taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete);
			monoData.btnReceive021.gameObject.SetActive(taskinfo.state == ACTIVITY_TASK_STATE.AtsDoing);
			monoData.txtHint01.gameObject.SetActive(!flag);
			monoData.goReceive01.gameObject.SetActive(flag);
			UIUtils.SetActive(monoData.goReceive0101, flag);
		}
		if (_modelTask.TryGetTaskInfo(doubleRewardTaskId, out var taskinfo2))
		{
			bool flag2 = taskinfo2.state == ACTIVITY_TASK_STATE.AtsReceive;
			monoData.btnGet02.gameObject.SetActive(taskinfo2.state == ACTIVITY_TASK_STATE.AtsComplete);
			monoData.btnReceive02.gameObject.SetActive(taskinfo2.state == ACTIVITY_TASK_STATE.AtsDoing);
			monoData.txtHint02.gameObject.SetActive(!flag2);
			monoData.goReceive02.gameObject.SetActive(flag2);
			UIUtils.SetActive(monoData.goReceive0201, flag2);
			UIUtils.SetActive(monoData.goReceive0202, flag2);
		}
	}

	private void OnBtn01GetClick()
	{
	}

	private void OnBtn02GetClick()
	{
	}

	private void OnBtnReceivedClick()
	{
	}

	protected override void __RefreshId(int id, int param)
	{
		if (_actId == id)
		{
			RefreshUI();
		}
	}

	private void OnRefreshTime()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void ClickBtn(int taskId)
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(taskId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityOPWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGet01.onClick.AddListener(OnBtn01GetClick);
		monoData.btnGet02.onClick.AddListener(OnBtn02GetClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGet01.onClick.RemoveListener(OnBtn01GetClick);
		monoData.btnGet02.onClick.RemoveListener(OnBtn02GetClick);
	}
}

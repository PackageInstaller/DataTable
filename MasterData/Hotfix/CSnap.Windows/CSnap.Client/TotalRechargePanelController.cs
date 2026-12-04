#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class TotalRechargePanelController : ActivityPanelBase
{
	private MonoTotalRechargePanelController monoData;

	private ActivityShowItem _activityShowItem;

	private ModelTask _modelTask;

	private List<int> _taskList;

	private ActivityTable _actUIInfo;

	private uint _timerId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_activityShowItem == null)
		{
			_activityShowItem = monoData.ActivityShowItem.GetComponent<ActivityShowItem>();
		}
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
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
		if (_actUIInfo != null)
		{
			RefreshTitle();
			RefreshTaskList();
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
		ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
	}

	protected override void OnReset()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.TotalRecharge, enable: true);
		RefreshShow();
	}

	private void RefreshTitle()
	{
		monoData.txtTitle.SetTBText(_actUIInfo.TitleId);
		monoData.txtTitleShadow.SetTBText(_actUIInfo.TitleId);
	}

	private void RefreshShow()
	{
		List<int> taskListByActId = _modelTask.GetTaskListByActId(_actId);
		if (taskListByActId.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前活动任务列表为空：" + _actId);
			return;
		}
		List<int> list = new List<int>();
		for (int num = taskListByActId.Count - 1; num >= 0; num--)
		{
			if (!_modelTask.TryGetTaskTBInfo(taskListByActId.get_Item(num), out var taskUIInfo))
			{
				CSnapLogInstance.Error("！！！当前任务查询失败：" + taskListByActId.get_Item(num));
			}
			else
			{
				foreach (int key in taskUIInfo.rewards.Keys)
				{
					ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(key);
					if (itemsBase != null)
					{
						int type = itemsBase.Type;
						if (type == 100 || type == 105 || type == 106 || type == 110)
						{
							list.Add(key);
						}
					}
				}
			}
		}
		_activityShowItem.RefreshShow(list);
	}

	private void RefreshTaskList()
	{
		_taskList = _modelTask.GetTaskListByActId(_actId);
		if (_taskList.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前活动任务列表为空：" + _actId);
			return;
		}
		monoData.scrollTaskList.Clear();
		_taskList.Sort(_modelTask.NormalTaskSort);
		monoData.scrollTaskList.UpdateScrollView(_taskList);
		monoData.scrollTaskList.ScrollToBegin();
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnRechargeClick()
	{
		ModelFacade4Lobby.GetModel<ModelShop>().ShowRechargeWindow();
	}

	protected override void __RefreshId(int id)
	{
		if (_actId == id)
		{
			_actUIInfo = _modelActivity.GetActTableInfo(_actId);
			if (_actUIInfo != null)
			{
				RefreshTitle();
				RefreshShow();
				RefreshTaskList();
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTotalRechargePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		monoData.btnRecharge.onClick.AddListener(OnBtnRechargeClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		monoData.btnRecharge.onClick.RemoveListener(OnBtnRechargeClick);
	}
}

#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class FirstRechargePanelController : APanelController
{
	private MonoFirstRechargePanelController _monoData;

	private ModelActivity _modelActivity;

	private ModelTask _modelTask;

	private CommandFaceFirstRecharge _command;

	private int _actId;

	private ActivityTable _actUIInfo;

	private int _taskId;

	private List<FirstRechargePreviewItem> _rewardItemList = new List<FirstRechargePreviewItem>();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			_actUIInfo = _modelActivity.GetActTableInfo(_actId);
			_modelActivity.Req_LookActivityRedPoint(activityParamData.actId);
		}
		if (_rewardItemList.Count <= 0)
		{
			_rewardItemList.Add(_monoData.FirstRechargePreviewItem1.GetComponent<FirstRechargePreviewItem>());
			_rewardItemList.Add(_monoData.FirstRechargePreviewItem2.GetComponent<FirstRechargePreviewItem>());
			_rewardItemList.Add(_monoData.FirstRechargePreviewItem3.GetComponent<FirstRechargePreviewItem>());
		}
		RefreshUI();
		Signals.Get<UpdateUIActivityIdSignal>().AddListener(__RefreshId);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<UpdateUIActivityIdSignal>().RemoveListener(__RefreshId);
		_command = null;
	}

	private void RefreshUI()
	{
		List<int> taskListByActId = _modelTask.GetTaskListByActId(_actId);
		_taskId = taskListByActId.First();
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		UIUtils.SetImageLocalization(3, _monoData.rawimgTitle);
		UIUtils.SetImageLocalization(3, _monoData.rawimgTitleAnim);
		_monoData.rawimgTitle.SetNativeSize();
		_monoData.rawimgTitleAnim.SetNativeSize();
		UIUtils.SetActive(_monoData.btnReceive.gameObject, taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.btnGoRecharge.gameObject, taskinfo.state == ACTIVITY_TASK_STATE.AtsDoing);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
		{
			list.Add(reward.Key);
		}
		list.Sort(RewardSort);
		if (list.Count > 0)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(list.get_Item(0));
			if (itemsBase == null)
			{
				CSnapLogInstance.Error("当前道具查询不到" + list.get_Item(0));
				return;
			}
			if (itemsBase.Type == 105)
			{
				cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
				_monoData.txtRewardPreview.SetTBText(roleSkin.Name);
			}
			else
			{
				_monoData.txtRewardPreview.SetTBText(itemsBase.Name);
			}
		}
		for (int i = 0; i < list.Count && _rewardItemList.Count - 1 >= i; i++)
		{
			_rewardItemList.get_Item(i).SetData(list.get_Item(i), 0);
		}
	}

	private int RewardSort(int a, int b)
	{
		if (a == b)
		{
			return 0;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(a);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(b);
		if (itemsBase == null || itemsBase2 == null)
		{
			CSnapLogInstance.Error($"当前id查询不到配表，a:{a}  b:{b}");
			return a - b;
		}
		int num = 0;
		int num2 = 0;
		switch (itemsBase.Type)
		{
		case 105:
			num = 100;
			break;
		case 106:
			num = 10;
			break;
		case 100:
			num = 1;
			break;
		}
		switch (itemsBase2.Type)
		{
		case 105:
			num2 = 100;
			break;
		case 106:
			num2 = 10;
			break;
		case 100:
			num2 = 1;
			break;
		}
		if (num != num2)
		{
			return num2 - num;
		}
		if (itemsBase.Quality != itemsBase2.Quality)
		{
			return itemsBase2.Quality - itemsBase.Quality;
		}
		return a - b;
	}

	public void SetCommand(CommandFaceFirstRecharge command)
	{
		_command = command;
	}

	private void OnButtonGoRechargeClick()
	{
		_modelTask.TryGetTaskInfo(_taskId, out var taskinfo);
		if (taskinfo == null)
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		switch (taskinfo.state)
		{
		case ACTIVITY_TASK_STATE.AtsDoing:
			ModelFacade4Lobby.GetModel<ModelShop>().ShowRechargeWindow();
			_command?.SetAsJump();
			CloseUI();
			break;
		case ACTIVITY_TASK_STATE.AtsComplete:
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
			CloseUI();
			break;
		}
	}

	protected void __RefreshId(int id, int param)
	{
		_actId = id;
		_actUIInfo = _modelActivity.GetActTableInfo(_actId);
		_modelActivity.Req_LookActivityRedPoint(_actId);
		RefreshUI();
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoFirstRechargePanelController>();
		}
	}

	protected override void AddListeners()
	{
		_monoData.btnGoRecharge.onClick.AddListener(OnButtonGoRechargeClick);
		_monoData.btnReceive.onClick.AddListener(OnButtonGoRechargeClick);
	}

	protected override void RemoveListeners()
	{
		_monoData.btnGoRecharge.onClick.RemoveListener(OnButtonGoRechargeClick);
		_monoData.btnReceive.onClick.AddListener(OnButtonGoRechargeClick);
	}
}

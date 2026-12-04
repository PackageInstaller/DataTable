#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityActiveTaskRedPanelController : ActivityPanelBase
{
	private enum LanguageID
	{
		Daily = 8006,
		Challenge = 439,
		UnLockTime = 474
	}

	private MonoActivityActiveTaskRedPanelController monoData;

	private ModelTask _modelTask;

	private const ShopUIStyle StoreUIStyle = ShopUIStyle.Normal;

	private ModelShop _modelShop;

	private new int _actId;

	private int _shopId;

	private List<int> _taskGroup = new List<int>();

	private int _curTaskGroupId;

	private List<int> _taskList = new List<int>();

	private List<int> _productList = new List<int>();

	private List<ActivityTaskGroupCellItem> _taskGroupItem = new List<ActivityTaskGroupCellItem>();

	private int _curTaskTab = -1;

	private uint _timerId;

	private const int GameCountId = 80001;

	private ComResourceBtnItemView _comResourceBtnItemView;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
			_shopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
		}
		if (_comResourceBtnItemView == null)
		{
			_comResourceBtnItemView = monoData.ComResourceGroupItem.GetComponent<ComResourceBtnItemView>();
		}
		if (_modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal) <= 0)
		{
			CSnapLogInstance.Error("活动商店查找不到");
		}
		RefreshUI();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<MatchRoomWindowSignal>().AddListener(OnMatchRoom);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.scrollList.Clear();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(OnMatchRoom);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		ClearTaskGroup();
	}

	protected override void OnReset()
	{
		base.OnReset();
		RefreshStore();
		RefreshTaskGroup();
	}

	protected override void __RefreshId(int id)
	{
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		_shopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
		if (_modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal) <= 0)
		{
			CSnapLogInstance.Error("活动商店查找不到");
		}
		RefreshUI();
	}

	private void RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			monoData.txtTitle.SetTBText(actTableInfo.TitleId);
		}
	}

	private void RefreshStore()
	{
		if (_modelShop.TryGetProductList(_shopId, out _productList))
		{
			if (_productList.Count < 1)
			{
				CSnapLogInstance.Error("配表配置错误，必须至少有1个");
				return;
			}
			_productList.Sort(_modelShop.ProductListSort);
			RefreshProductList();
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(_shopId);
			_comResourceBtnItemView.SetResourceBarId(shopList.ResourceId);
		}
	}

	private void RefreshProductList()
	{
		monoData.scrollList.UpdateScrollView(_productList);
	}

	private void RefreshTaskGroup()
	{
		ClearTaskGroup();
		int num = -1;
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		_modelActivity.GetActStartDay(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			if (activityTaskGroup.OpenType == 1 && activityTaskGroup.Params.Count > 0)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(i));
				GameObject gameObject = monoData.listTaskGroup.AddListItem();
				_taskGroupItem.Add(gameObject.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Daily)));
				break;
			}
		}
		for (int j = 0; j < taskGroupListByActId.Count; j++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(j)).OpenType == 0)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(j));
				GameObject gameObject2 = monoData.listTaskGroup.AddListItem();
				_taskGroupItem.Add(gameObject2.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Challenge)));
			}
		}
		if (_curTaskTab >= 0)
		{
			num = _curTaskTab;
			_curTaskTab = -1;
		}
		if (num == -1)
		{
			for (int k = 0; k < _taskGroup.Count; k++)
			{
				int num2 = _taskGroup.get_Item(k);
				PbConfigManager.GetTables().TbActivityTaskGroup.Get(num2);
				if (_modelTask.GetTaskGroupRedDot(num2) > 0)
				{
					num = k;
					break;
				}
			}
		}
		if (num == -1)
		{
			for (int l = 0; l < _taskGroup.Count; l++)
			{
				int num3 = _taskGroup.get_Item(l);
				PbConfigManager.GetTables().TbActivityTaskGroup.Get(num3);
				List<int> taskListByTaskGroupId = _modelTask.GetTaskListByTaskGroupId(num3);
				bool flag = true;
				for (int m = 0; m < taskListByTaskGroupId.Count; m++)
				{
					if (_modelTask.TryGetTaskInfo(taskListByTaskGroupId.get_Item(m), out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					num = l;
					break;
				}
			}
		}
		if (num == -1)
		{
			num = 0;
		}
		for (int n = 0; n < _taskGroup.Count; n++)
		{
			_taskGroupItem.get_Item(n).InitCell(_taskGroup, n);
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().Dispatch(num);
	}

	private void ClearTaskGroup()
	{
		_taskGroup.Clear();
		for (int i = 0; i < _taskGroupItem.Count; i++)
		{
			_taskGroupItem.get_Item(i).DisposeCell();
		}
		_taskGroupItem.Clear();
		monoData.listTaskGroup.IdleAll();
	}

	private void RefreshTaskList()
	{
		if (_modelActivity.GetActState(_actId) != ACTIVITY_STATE.Running)
		{
			RefreshTaskEmpty(isEmpty: true);
			return;
		}
		RefreshTaskEmpty(isEmpty: false);
		bool flag = _modelTask.GetTaskGroupRedDot(_curTaskGroupId) > 0;
		UIUtils.SetActive(monoData.goAllReceiveBtn, flag);
		monoData.scrollTaskList.Clear();
		monoData.scrollTaskList.InitScrollView();
		_taskList = _modelTask.GetTaskListByTaskGroupId(_curTaskGroupId);
		if (_taskList.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前任务组任务列表为空：" + _curTaskGroupId);
			return;
		}
		_taskList.Sort(_modelTask.NormalTaskSort);
		monoData.scrollTaskList.UpdateScrollView(_taskList);
		monoData.scrollTaskList.ScrollToBegin();
	}

	private void RefreshTaskEmpty(bool isEmpty)
	{
		UIUtils.SetActive(monoData.goTask.gameObject, !isEmpty);
		UIUtils.SetActive(monoData.goEmpty.gameObject, isEmpty);
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnUpdateSelectActDaysTaskGroupSignal(int index)
	{
		_curTaskGroupId = _taskGroup.get_Item(index);
		RefreshTaskList();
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

	private void OnMatchRoom()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchRoomPanelController", "LobbyMainWindowController");
	}

	private void OnProductRefresh(int productId)
	{
		RefreshProductList();
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnAllReceiveClick()
	{
		if (_curTaskGroupId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(_curTaskGroupId);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityActiveTaskRedPanelController>();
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

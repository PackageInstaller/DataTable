#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class HalloweenPanelController : ActivityPanelBase
{
	private enum LanguageID
	{
		Daily = 8006,
		Challenge = 439,
		UnLockTime = 474,
		Store = 245
	}

	private MonoHalloweenPanelController monoData;

	private ModelTask _modelTask;

	private ModelShop _modelShop;

	public Transform transTaskCell;

	public Transform transProductCell;

	private uint _timerId;

	private int _shopId;

	private List<int> _taskGroup = new List<int>();

	private int _curTaskGroupId;

	private List<int> _taskList = new List<int>();

	private List<int> _productList = new List<int>();

	private int _bigRewardProductId;

	private List<ActivityTaskGroupCellItem> _taskGroupItem = new List<ActivityTaskGroupCellItem>();

	private int _curTaskTab = -1;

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
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	protected override void OnClose()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		ClearTaskGroup();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		Canvas component = monoData.scrollListCont.GetComponent<Canvas>();
		Canvas component2 = gameObject.GetComponent<Canvas>();
		component.sortingLayerID = component2.sortingLayerID;
		component.sortingOrder = SortingOrder + 2;
		RefreshTaskGroup();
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
		}
	}

	private void RefreshRewardPreview()
	{
		_productList.Sort();
		int key = (_bigRewardProductId = _productList.get_Item(0));
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(key);
		_ = productList.Order;
		using Dictionary<int, int>.Enumerator enumerator = productList.ItemId.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(current.Key);
			ModelFacade4All.GetModel<ModelItem>();
			if (itemsBase.Type == 106)
			{
				cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
				WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId);
				monoData.txtName.SetTBText(weaponBase.Name);
				monoData.txtTitle.SetTBText(weaponSkin.Name);
				monoData.txtDetail.SetTBText(weaponSkin.Explain);
				UIUtils.SetImageQuality(monoData.imgQuality, weaponSkin.Quality);
			}
		}
	}

	private void RefreshProductList()
	{
		monoData.scrollListCont.Clear();
		monoData.scrollListCont.SetUpdateFunc(UpdateProductCell);
		monoData.scrollListCont.SetItemSizeFunc(SetItemSizeFunc_Product);
		_productList.Sort(_modelShop.ProductListSort);
		RefreshTaskEmpty(isEmpty: false);
		monoData.scrollListCont.UpdateScrollView(_productList);
	}

	private int ProductSort(int id_a, int id_b)
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(id_a);
		int shopId = productList.ShopId;
		if (!ModelFacade4Lobby.GetModel<ModelShop>().TryGetProductData(shopId, id_a, out var data))
		{
			return 1;
		}
		bool flag = data.Times >= productList.Time;
		ProductList productList2 = PbConfigManager.GetTables().TbProductList.Get(id_b);
		int shopId2 = productList2.ShopId;
		if (!ModelFacade4Lobby.GetModel<ModelShop>().TryGetProductData(shopId2, id_b, out var data2))
		{
			return -1;
		}
		bool flag2 = data2.Times >= productList2.Time;
		if (flag == flag2)
		{
			return id_a - id_b;
		}
		if (!flag)
		{
			return -1;
		}
		return 1;
	}

	private Vector2 SetItemSizeFunc_Product(int index)
	{
		return new Vector2(636f, 146f);
	}

	private void UpdateProductCell(int index, AUILoopCell cell)
	{
		ActivityHalloweenCellItem activityHalloweenCellItem = cell as ActivityHalloweenCellItem;
		if (cell != null)
		{
			activityHalloweenCellItem.SetIsProduct(isProduct: true);
		}
	}

	private void UpdateTaskCell(int index, AUILoopCell cell)
	{
		ActivityHalloweenCellItem activityHalloweenCellItem = cell as ActivityHalloweenCellItem;
		if (cell != null)
		{
			activityHalloweenCellItem.SetIsProduct(isProduct: false);
		}
	}

	private void RefreshTaskGroup()
	{
		ClearTaskGroup();
		int num = -1;
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		_modelActivity.GetActStartDay(_actId);
		if (!_modelShop.TryGetProductList(_shopId, out _productList))
		{
			return;
		}
		if (_productList.Count >= 1)
		{
			GameObject gameObject = monoData.listTaskGroup.AddListItem();
			_taskGroupItem.Add(gameObject.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Store)));
			RefreshRewardPreview();
		}
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			if (activityTaskGroup.OpenType == 1 && activityTaskGroup.Params.Count > 0)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(i));
				GameObject gameObject2 = monoData.listTaskGroup.AddListItem();
				_taskGroupItem.Add(gameObject2.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Daily)));
				break;
			}
		}
		for (int j = 0; j < taskGroupListByActId.Count; j++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(j)).OpenType == 0)
			{
				_taskGroup.Add(taskGroupListByActId.get_Item(j));
				GameObject gameObject3 = monoData.listTaskGroup.AddListItem();
				_taskGroupItem.Add(gameObject3.GetComponent<ActivityTaskGroupCellItem>().SetName(Util.EnumValue(LanguageID.Challenge)));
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
		for (int n = 0; n < _taskGroupItem.Count; n++)
		{
			_taskGroupItem.get_Item(n).InitCell(_taskGroup, n, isHaveProduct: true);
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

	private void ChangeSelectShop()
	{
		for (int i = 0; i < _taskGroupItem.Count; i++)
		{
		}
		foreach (ActivityTaskGroupCellItem item in _taskGroupItem)
		{
			item.OnUpdateSelectActDaysTaskGroupSignal(0);
			item.SetBtnLock(isLock: true);
		}
	}

	private void RefreshTaskList()
	{
		if (_modelActivity.GetActState(_actId) != ACTIVITY_STATE.Running)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			ChangeSelectShop();
			return;
		}
		RefreshTaskEmpty(isEmpty: false);
		bool flag = _modelTask.GetTaskGroupRedDot(_curTaskGroupId) > 0;
		UIUtils.SetActive(monoData.goAllReceiveBtn, flag);
		monoData.scrollListCont.Clear();
		monoData.scrollListCont.InitScrollView();
		_taskList = _modelTask.GetTaskListByTaskGroupId(_curTaskGroupId);
		if (_taskList.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前任务组任务列表为空：" + _curTaskGroupId);
			return;
		}
		_taskList.Sort(_modelTask.NormalTaskSort);
		monoData.scrollListCont.SetUpdateFunc(UpdateTaskCell);
		monoData.scrollListCont.SetItemSizeFunc(SetItemSizeFunc_Task);
		monoData.scrollListCont.UpdateScrollView(_taskList);
		monoData.scrollListCont.ScrollToBegin();
	}

	private Vector2 SetItemSizeFunc_Task(int index)
	{
		return new Vector2(636f, 186f);
	}

	private void RefreshTaskEmpty(bool isEmpty)
	{
		UIUtils.SetActive(monoData.goTask.gameObject, !isEmpty);
	}

	private void OnUpdateSelectActDaysTaskGroupSignal(int index)
	{
		if (index == 0)
		{
			RefreshProductList();
			monoData.btnAllReceive.gameObject.SetActive(value: false);
		}
		else
		{
			_curTaskGroupId = _taskGroup.get_Item(index - 1);
			RefreshTaskList();
			monoData.btnAllReceive.gameObject.SetActive(value: true);
		}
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

	private void OnProductRefresh(int productId)
	{
		RefreshProductList();
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnBtnAllReceiveClick()
	{
		if (_curTaskGroupId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(_curTaskGroupId);
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnBtnGotoShowClick()
	{
		_modelShop.GetSingleProduct(_bigRewardProductId, out var itemId, out var _);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		int num = 0;
		if (itemsBase.Type == 105)
		{
			num = 0;
		}
		else
		{
			if (itemsBase.Type != 106)
			{
				return;
			}
			num = 1;
		}
		ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(itemsBase.Param1, num);
	}

	protected override void __RefreshId(int id)
	{
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		if (_actId == id)
		{
			_shopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
			if (_modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal) <= 0)
			{
				CSnapLogInstance.Error("活动商店查找不到");
			}
			RefreshUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoHalloweenPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnAllReceive.onClick.AddListener(OnBtnAllReceiveClick);
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnAllReceive.onClick.RemoveListener(OnBtnAllReceiveClick);
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
		monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
	}
}

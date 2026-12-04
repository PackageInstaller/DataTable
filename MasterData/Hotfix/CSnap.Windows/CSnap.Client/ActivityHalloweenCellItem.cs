#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityHalloweenCellItem : AUILoopCell
{
	private MonoActivityHalloweenCellItem _monoData;

	private ModelTask _modelTask;

	private ModelShop _modelShop;

	private ModelItem _modelItem;

	private int _taskId;

	private int _productId;

	private TaskTBInfo _taskUIInfo;

	private ComItem _comItem;

	private ComItem _coinComItem;

	protected Product _productData;

	private bool _isProduct;

	private uint _timer;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityHalloweenCellItem>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		_comItem = _monoData.comItemExchange.GetComponent<ComItem>();
		_coinComItem = _monoData.comItemResourceCoin.GetComponent<ComItem>();
		_monoData.btnGoto.onClick.AddListener(OnBtnGoto);
		_monoData.btnReceive.onClick.AddListener(OnBtnReceive);
		_monoData.btnClaim.onClick.AddListener(OnBtnClaim);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnGoto.onClick.RemoveListener(OnBtnGoto);
		_monoData.btnReceive.onClick.RemoveListener(OnBtnReceive);
		_monoData.btnClaim.onClick.RemoveListener(OnBtnClaim);
	}

	public void SetIsProduct(bool isProduct)
	{
		_isProduct = isProduct;
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		DestroyTimer();
		_taskId = (int)dataList.get_Item(index);
		_productId = (int)dataList.get_Item(index);
		if (_isProduct)
		{
			RefreshProduct();
		}
		else
		{
			RefreshTask();
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTimer();
	}

	public void RefreshProduct()
	{
		_modelShop.GetSingleProduct(_productId, out var itemId, out var itemCount);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList == null)
		{
			return;
		}
		int shopId = productList.ShopId;
		if (!_modelShop.TryGetProductData(shopId, _productId, out _productData) || itemId == 0)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			Debug.LogError($"找不到ItemsBase：{itemId}");
			return;
		}
		_monoData.goTask.SetActive(value: false);
		_monoData.goExchange.SetActive(value: true);
		_comItem.ShowItemView(itemsBase, itemCount);
		_ = productList.Time <= 0;
		bool flag = _productData.Times >= productList.Time;
		UIUtils.SetActive(_monoData.goExchangeReceived, flag);
		UIUtils.SetActive(_monoData.goNormal, !flag);
		_monoData.txtExchangeProgress.text = $"<color=#616161>{_productData.Times}</color>/{productList.Time}";
		if (!flag)
		{
			_coinComItem.ShowItemView(productList.PriceCount[0][0], productList.PriceCount[0][1]);
			long itemCount2 = _modelItem.GetItemCount(productList.PriceCount[0][0]);
			string arg = ((itemCount2 >= productList.PriceCount[0][1]) ? UIUtils.GetNumText(itemCount2) : UIUtils.GetNumTextNoCost((int)itemCount2));
			_coinComItem.SetNumStr($"{arg}/{productList.PriceCount[0][1]}");
			RefreshClaimBtn();
		}
		bool productNoShelvesTime = _modelShop.GetProductNoShelvesTime(_productId, out var _);
		UIUtils.SetActive(_monoData.goAvailable, !productNoShelvesTime);
		UIUtils.SetActive(_monoData.goTimeLimit, productNoShelvesTime);
		RefreshProductTime();
		if (productNoShelvesTime)
		{
			_timer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshProductTime, 0f, -1, 1f);
		}
	}

	private void RefreshProductTime()
	{
		bool productNoShelvesTime = _modelShop.GetProductNoShelvesTime(_productId, out var time);
		UIUtils.SetActive(_monoData.goAvailable, !productNoShelvesTime);
		UIUtils.SetActive(_monoData.goTimeLimit, productNoShelvesTime);
		if (productNoShelvesTime)
		{
			LocalizationManager.Instance.TryGetLanguage(474uL, out var value);
			string arg = UIUtils.TimeSpan2StringShort(TimeSpan.FromMilliseconds(time));
			_monoData.txtTimeLimit.SetText(string.Format(value, arg));
			return;
		}
		if (_timer != 0)
		{
			Signals.Get<ProductDataRefreshSignal>().Dispatch(_productId);
		}
		DestroyTimer();
	}

	public void RefreshClaimBtn()
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		bool flag = ModelFacade4All.GetModel<ModelItem>().GetItemCount(productList.PriceCount[0][0]) >= productList.PriceCount[0][1];
		UIUtils.SetActive(_monoData.btnClaim.gameObject, flag);
		UIUtils.SetActive(_monoData.txtDiscontent.gameObject, !flag);
	}

	public void RefreshTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out _taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		_monoData.txtTitle.SetText(_taskUIInfo.content);
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		_monoData.goTask.SetActive(value: true);
		_monoData.goExchange.SetActive(value: false);
		ACTIVITY_TASK_STATE state = taskinfo.state;
		UIUtils.SetActive(_monoData.goDoing, state == ACTIVITY_TASK_STATE.AtsDoing || state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goComplete, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceive, state == ACTIVITY_TASK_STATE.AtsReceive);
		UIUtils.SetActive(_monoData.btnReceive.gameObject, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceived, state == ACTIVITY_TASK_STATE.AtsReceive);
		cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(_taskId);
		UIUtils.SetActive(_monoData.goDoingState.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing && activityTask.Navigate <= 0);
		UIUtils.SetActive(_monoData.goGoto.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing && activityTask.Navigate > 0);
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
			int num = _taskUIInfo.targets.get_Item(0);
			_monoData.txtGotoProgress.SetText($"<color=#616161>{taskinfo.progress}</color>/{num}");
			_monoData.txtProgress.SetText($"<color=#f27c03>{taskinfo.progress}</color>/{num}");
		}
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		if (taskId == _taskId)
		{
			RefreshTask();
		}
	}

	private void DestroyTimer()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
	}

	private void OnBtnGoto()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}

	private void OnBtnReceive()
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
	}

	private void OnBtnClaim()
	{
		if (_productId == 0)
		{
			CSnapLogInstance.Error("为设置商品id");
			return;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList == null)
		{
			CSnapLogInstance.Error("这个商品查询不到" + _productId);
		}
		else
		{
			if (!_modelShop.TryGetProductData(productList.ShopId, _productId, out var _))
			{
				return;
			}
			if (!_modelShop.ChackProductBuy(_productId, out var _))
			{
				using (Dictionary<int, int>.Enumerator enumerator = productList.ItemId.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						KeyValuePair<int, int> current = enumerator.Current;
						ModelFacade4All.GetModel<ModelItem>()?.ShowItemUsePanel(current.Key, current.Value);
					}
					return;
				}
			}
			_modelShop.ShowStorePurchaseWindow(_productId);
		}
	}
}

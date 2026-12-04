#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldStoreCellIItem : AUILoopCell
{
	private enum UIState
	{
		Lock,
		Normal,
		Received
	}

	private MonoActivityMouldStoreCellIItem _monoData;

	private ModelShop _modelShop;

	private ModelItem _modelItem;

	private int _productId;

	private ComItem _comItem;

	private ComItem _coinComItem;

	protected Product _productData;

	private uint _timer;

	private int _actId;

	private ModelActivity _modelActivity;

	private UIState _state;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldStoreCellIItem>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		_comItem = _monoData.comItemExchange.GetComponent<ComItem>();
		_coinComItem = _monoData.comItemResourceCoin.GetComponent<ComItem>();
		_monoData.btnClaim.onClick.AddListener(OnBtnClaim);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnClaim.onClick.RemoveListener(OnBtnClaim);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		DestroyTimer();
		ActivityMouldStoreData activityMouldStoreData = (ActivityMouldStoreData)dataList.get_Item(index);
		_productId = activityMouldStoreData.ProductId;
		RefreshProduct();
		if (_actId != activityMouldStoreData.actId)
		{
			if (_modelActivity.GetMouldImagePath(activityMouldStoreData.actId, activityMouldStoreData.FuncIndex, 1, out var path))
			{
				UIUtils.SetImageAsync(path, _monoData.rawimgNormalBg);
			}
			if (_modelActivity.GetMouldImagePath(activityMouldStoreData.actId, activityMouldStoreData.FuncIndex, 2, out var path2))
			{
				UIUtils.SetImageAsync(path2, _monoData.imgClaim);
			}
			if (_modelActivity.GetMouldImagePath(activityMouldStoreData.actId, activityMouldStoreData.FuncIndex, 3, out var path3))
			{
				UIUtils.SetImageAsync(path3, _monoData.rawimgLockBg);
			}
			_actId = activityMouldStoreData.actId;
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
		if (itemId == 0)
		{
			return;
		}
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList == null || !_modelShop.TryGetProductData(productList.ShopId, _productId, out _productData))
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"找不到ItemsBase：{itemId}");
			return;
		}
		_state = UIState.Normal;
		if (_productData.Times >= productList.Time)
		{
			_state = UIState.Received;
		}
		else
		{
			ProductcCountdownState productCountdown = _modelShop.GetProductCountdown(_productId, out var _);
			if ((productCountdown == ProductcCountdownState.None && _productData.State == 1) || productCountdown == ProductcCountdownState.NotArrived)
			{
				_state = UIState.Lock;
			}
		}
		UIUtils.SetActive(_monoData.goLock, _state == UIState.Lock);
		UIUtils.SetActive(_monoData.goExchangeReceived, _state == UIState.Received);
		UIUtils.SetActive(_monoData.goNormal, _state == UIState.Normal);
		UIUtils.SetActive(_monoData.goCoin, _state == UIState.Lock || _state == UIState.Normal);
		_comItem.ShowItemView(itemsBase, itemCount);
		switch (_state)
		{
		case UIState.Lock:
			_coinComItem.ShowItemView(productList.PriceCount[0][0], productList.PriceCount[0][1]);
			_timer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshProductTime, 0f, -1, 1f);
			RefreshProductTime();
			break;
		case UIState.Normal:
		{
			_coinComItem.ShowItemView(productList.PriceCount[0][0], productList.PriceCount[0][1]);
			_monoData.txtExchangeProgress.text = $"{_productData.Times}/{productList.Time}";
			long itemCount2 = _modelItem.GetItemCount(productList.PriceCount[0][0]);
			string arg = ((itemCount2 >= productList.PriceCount[0][1]) ? UIUtils.GetNumText(itemCount2) : UIUtils.GetNumTextNoCost((int)itemCount2));
			_coinComItem.SetNumStr($"{arg}/{productList.PriceCount[0][1]}");
			RefreshClaimBtn();
			break;
		}
		case UIState.Received:
			_comItem.SetState(ComItem.ItemState.Received);
			break;
		}
	}

	private void RefreshProductTime()
	{
		long time;
		switch (_modelShop.GetProductCountdown(_productId, out time))
		{
		case ProductcCountdownState.None:
			if (_productData.State == 1)
			{
				_monoData.txtTimeLimit.SetText(_modelShop.ProductBuyConditionStr(_productId));
			}
			break;
		case ProductcCountdownState.NotArrived:
		{
			LocalizationManager.Instance.TryGetLanguage(474uL, out var value);
			string arg = UIUtils.TimeSpan2StringShort(TimeSpan.FromMilliseconds(time));
			_monoData.txtTimeLimit.SetText(string.Format(value, arg));
			break;
		}
		default:
			DestroyTimer();
			RefreshProduct();
			break;
		}
	}

	public void RefreshClaimBtn()
	{
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		bool flag = ModelFacade4All.GetModel<ModelItem>().GetItemCount(productList.PriceCount[0][0]) >= productList.PriceCount[0][1];
		UIUtils.SetActive(_monoData.btnClaim.gameObject, flag);
		UIUtils.SetActive(_monoData.txtDiscontent.gameObject, !flag);
	}

	private void DestroyTimer()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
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

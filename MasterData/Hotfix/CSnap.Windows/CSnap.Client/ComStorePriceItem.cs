#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ComStorePriceItem : AUIItemView
{
	private MonoComStorePriceItem _monoData;

	private ModelShop _modelShop;

	private int _productId;

	private bool _isShowDiscount;

	private bool _isForceShowPrice;

	protected override void OnOpen()
	{
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	protected override void OnClose()
	{
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
	}

	public void SetData(int productId, bool isShowDiscount = true, bool isForceShowPrice = false)
	{
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		_productId = productId;
		_isShowDiscount = isShowDiscount;
		_isForceShowPrice = isForceShowPrice;
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComStorePriceItem>();
		}
		bool flag = true;
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList == null)
		{
			flag = false;
		}
		Product data = null;
		if (flag && !_modelShop.TryGetProductData(productList.ShopId, _productId, out data))
		{
			flag = false;
		}
		if (flag)
		{
			bool flag2 = productList.Time > 0 && productList.Time - (int)data.Times <= 0;
			if (!_isForceShowPrice & flag2)
			{
				flag = false;
			}
		}
		UIUtils.SetActive(_monoData.listPrices.gameObject, flag);
		if (flag)
		{
			RefreshPrice();
		}
	}

	private void RefreshPrice()
	{
		_monoData.listPrices.Clear();
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productList.RechargeId > 0)
		{
			MonoSimpleStorePriceShowItem component = _monoData.listPrices.AddListItem().GetComponent<MonoSimpleStorePriceShowItem>();
			RefreshPriceItemOfPrice(component, productList.RechargeId);
		}
		for (int i = 0; i < productList.PriceCount.Length; i++)
		{
			MonoSimpleStorePriceShowItem component2 = _monoData.listPrices.AddListItem().GetComponent<MonoSimpleStorePriceShowItem>();
			UIUtils.SetActive(component2.goLine, productList.RechargeId > 0 || i > 0);
			RefreshPriceItem(component2, i);
		}
	}

	private void RefreshSellOut()
	{
	}

	private void RefreshPriceItem(MonoSimpleStorePriceShowItem monoItemData, int index)
	{
		_modelShop.GetProductDiscountItemCoust(_productId, index, out var itemId, out var num);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		UIUtils.SetActive(monoItemData.imgCurrency.gameObject, flag: true);
		UIUtils.SetImageAsync(itemsBase.Icon, monoItemData.imgCurrency, small: true);
		monoItemData.txtCurrencyNum.SetText(UIUtils.GetTextCost(itemId, num));
		if (_isShowDiscount)
		{
			ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
			if (_modelShop.TryGetProductData(productList.ShopId, _productId, out var _))
			{
				_modelShop.GetProductItemCoust(_productId, index, out var _, out var num2);
				bool flag = num2 != num;
				UIUtils.SetActive(monoItemData.txtOriginNum.gameObject, flag);
				if (flag)
				{
					monoItemData.txtOriginNum.SetText(IntToStringCache.ToStringCached(num2));
				}
			}
		}
		else
		{
			UIUtils.SetActive(monoItemData.txtOriginNum.gameObject, flag: false);
		}
	}

	private void RefreshPriceItemOfPrice(MonoSimpleStorePriceShowItem monoItemData, int id)
	{
		UIUtils.SetActive(monoItemData.txtOriginNum.gameObject, flag: false);
		UIUtils.SetActive(monoItemData.goLine, flag: false);
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(id);
		UIUtils.SetActive(monoItemData.imgCurrency.gameObject, flag: false);
		string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
		if (recharge != null)
		{
			monoItemData.txtCurrencyNum.SetText(localCurrencySymbol + " " + recharge.PayPriceUs);
		}
	}

	public void OnClick()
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

	public void OnProductRefresh(int productId)
	{
		if (productId == _productId)
		{
			RefreshUI();
		}
	}
}

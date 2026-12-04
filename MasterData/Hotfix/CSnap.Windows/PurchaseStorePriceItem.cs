using CSnap.Client;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

public class PurchaseStorePriceItem : AUIItemView
{
	private MonoPurchaseStorePriceItem _monoData;

	private ModelShop _modelShop;

	private ProductList _productTbData;

	private int _productId;

	private int _count;

	private bool _isShowDiscount;

	private int _selIndex;

	protected override void OnOpen()
	{
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	protected override void OnClose()
	{
		_selIndex = 0;
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
	}

	public void SetData(int productId, int count = 1, bool isShowDiscount = true)
	{
		_selIndex = 0;
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoPurchaseStorePriceItem>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		_productId = productId;
		_count = count;
		_isShowDiscount = isShowDiscount;
		RefreshUI();
	}

	public int GetSelIndex()
	{
		return _selIndex;
	}

	public void RefreshUI()
	{
		_productTbData = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_productTbData != null && _modelShop.TryGetProductData(_productTbData.ShopId, _productId, out var data))
		{
			bool flag = _productTbData.Time > 0 && _productTbData.Time - (int)data.Times <= 0;
			UIUtils.SetActive(_monoData.listPrices.gameObject, !flag);
			if (!flag)
			{
				RefreshPrice();
			}
		}
	}

	private void RefreshPrice()
	{
		_monoData.listPrices.IdleAll();
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		UIToggle uIToggle = null;
		for (int i = 0; i < productList.PriceCount.Length; i++)
		{
			GameObject gameObject = _monoData.listPrices.AddListItem();
			MonoSimpleLineStorePriceShowItem component = gameObject.GetComponent<MonoSimpleLineStorePriceShowItem>();
			RefreshPriceItem(component, i);
			UIToggle uiToggle = gameObject.GetComponent<UIToggle>();
			int index = i;
			uiToggle.onValueChanged.RemoveAllListeners();
			uiToggle.onValueChanged.AddListener((bool isOn) =>
			{
				uiToggle.interactable = !isOn;
				if (isOn)
				{
					_selIndex = index;
				}
			});
			if (i == 0)
			{
				uIToggle = uiToggle;
			}
		}
		if (uIToggle != null)
		{
			uIToggle.isOn = true;
			uIToggle.interactable = !uIToggle.isOn;
		}
	}

	private void RefreshPriceItem(MonoSimpleLineStorePriceShowItem monoItemData, int index)
	{
		_modelShop.GetProductDiscountItemCoust(_productId, index, out var itemId, out var num);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(itemId).Icon, monoItemData.imgCurrency, small: true);
		monoItemData.txtCurrencyNum.SetText(UIUtils.GetTextCost(itemId, num * _count));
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
					monoItemData.txtOriginNum.SetText(IntToStringCache.ToStringCached(num2 * _count));
				}
			}
		}
		else
		{
			UIUtils.SetActive(monoItemData.txtOriginNum.gameObject, flag: false);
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

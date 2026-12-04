using System;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class StorePurchasePriceBtnItem : AUIItemView
{
	private MonoStorePurchasePriceBtnItem _monoData;

	private ModelShop _modelShop;

	private UIButton _button;

	private ProductList _productTbData;

	private Action<int> _onClickBtnCallBack;

	private int _productId;

	private int _count;

	private int _index;

	private int _payId;

	private bool _isShowDiscount;

	protected override void OnOpen()
	{
		BindUI();
	}

	protected override void OnClose()
	{
		_button.onClick.RemoveAllListeners();
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStorePurchasePriceBtnItem>();
		}
	}

	public void SetData(int productId, int index, int count = 1, bool isShowDiscount = true)
	{
		BindUI();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		_productId = productId;
		_count = count;
		_index = index;
		_isShowDiscount = isShowDiscount;
		SetBtnShow(isPay: false);
		RefreshPriceItem();
	}

	public void SetDataOfPay(int productId, int id, int count = 1, bool isShowDiscount = true)
	{
		BindUI();
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		_productId = productId;
		_count = count;
		_payId = id;
		SetBtnShow(isPay: true);
		RefreshPriceItemOfPay();
	}

	private void SetBtnShow(bool isPay)
	{
		UIUtils.SetActive(_monoData.btnUse.gameObject, !isPay);
		UIUtils.SetActive(_monoData.btnUseSpecial.gameObject, isPay);
		if (_button != null)
		{
			_button.onClick.RemoveAllListeners();
		}
		if (!isPay)
		{
			_button = _monoData.btnUse.GetComponent<UIButton>();
		}
		else
		{
			_button = _monoData.btnUseSpecial.GetComponent<UIButton>();
		}
		_button.onClick.AddListener(OnClick);
	}

	public void SetOnClickCallBack(Action<int> callBack = null)
	{
		_onClickBtnCallBack = callBack;
	}

	public void RefreshPriceItemOfPay()
	{
		UIUtils.SetActive(_monoData.txtOriginNum.gameObject, flag: false);
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(_payId);
		UIUtils.SetActive(_monoData.imgCurrency.gameObject, flag: false);
		string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
		_monoData.txtCurrencyNum.SetText(localCurrencySymbol + " " + recharge.PayPriceUs);
		UIUtils.SetActive(_monoData.goProductDiscountItem, flag: false);
	}

	private void RefreshPriceItem()
	{
		_productTbData = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_productTbData == null || !_modelShop.TryGetProductData(_productTbData.ShopId, _productId, out var data))
		{
			return;
		}
		_modelShop.GetProductDiscountItemCoust(_productId, _index, out var itemId, out var num);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		UIUtils.SetActive(_monoData.imgCurrency.gameObject, flag: true);
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgCurrency, small: true);
		_monoData.txtCurrencyNum.SetText(UIUtils.GetTextCost(itemId, num * _count));
		if (_isShowDiscount)
		{
			PbConfigManager.GetTables().TbProductList.Get(_productId);
			_modelShop.GetProductItemCoust(_productId, _index, out var _, out var num2);
			bool flag = num2 != num;
			UIUtils.SetActive(_monoData.txtOriginNum.gameObject, flag);
			if (flag)
			{
				_monoData.txtOriginNum.SetText(IntToStringCache.ToStringCached(num2 * _count));
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.txtOriginNum.gameObject, flag: false);
		}
		int productDiscount = _modelShop.GetProductDiscount(data, _index);
		bool flag2 = productDiscount != 100;
		UIUtils.SetActive(_monoData.goProductDiscountItem, flag2);
		if (flag2)
		{
			_monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
		}
	}

	private void OnClick()
	{
		_onClickBtnCallBack?.Invoke(_index);
	}
}

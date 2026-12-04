#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ActivityValentineStoreCell : AUIItemView
{
	private enum UIState
	{
		Lock,
		Normal,
		SoldOut
	}

	private MonoActivityValentineStoreCell _monoData;

	private ModelShop _modelShop;

	private int _productId;

	protected ProductList _productTbData;

	protected Product _productData;

	private UIState _state;

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_monoData.btnBuy.onClick.AddListener(OnBtnBuyClick);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductDataRefreshSignal);
		Signals.Get<RefreshResourcesItem>().AddListener(OnRefreshResourcesItem);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monoData.btnBuy.onClick.RemoveListener(OnBtnBuyClick);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductDataRefreshSignal);
		Signals.Get<RefreshResourcesItem>().RemoveListener(OnRefreshResourcesItem);
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityValentineStoreCell>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
	}

	public void SetData(int productId)
	{
		_productId = productId;
		RefreshUI();
	}

	private void OnRefreshResourcesItem()
	{
		RefreshUI();
	}

	private void OnProductDataRefreshSignal(int id)
	{
		if (id == _productId)
		{
			RefreshUI();
		}
	}

	private void RefreshUI()
	{
		BindUI();
		_productTbData = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (_productTbData == null)
		{
			CSnapLogInstance.Error("这个商品在配表中找不到：" + IntToStringCache.ToStringCached(_productId));
			return;
		}
		if (!_modelShop.TryGetProductData(_productId, out _productData))
		{
			CSnapLogInstance.Error("这个商品没有后端数据：" + IntToStringCache.ToStringCached(_productId));
			return;
		}
		if (_productData.State == 1)
		{
			_state = UIState.Lock;
		}
		else if (_productTbData.Time > 0 && _productData.Times >= _productTbData.Time)
		{
			_state = UIState.SoldOut;
		}
		else
		{
			_state = UIState.Normal;
		}
		RefreshItem();
		RefreshState();
	}

	private void RefreshPrice(Image icon, UITextMeshPro text)
	{
		if (_productTbData.RechargeId > 0)
		{
			UIUtils.SetActive(icon.gameObject, flag: false);
			Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(_productTbData.RechargeId);
			if (recharge != null)
			{
				string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
				text.SetText(localCurrencySymbol + recharge.PayPriceUs);
			}
		}
		else if (_productTbData.PriceCount.Length != 0)
		{
			_modelShop.GetProductDiscountItemCoust(_productId, 0, out var itemId, out var num);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			UIUtils.SetActive(icon.gameObject, flag: true);
			UIUtils.SetImageAsync(itemsBase.Icon, icon, small: true);
			text.SetText(UIUtils.GetTextCost(itemId, num));
		}
	}

	private void RefreshItem()
	{
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> item in _productTbData.ItemId)
		{
			list.Add(new RewardData((uint)item.Key, item.Value));
		}
		list.Sort(ModelActivity.ValentineActItemSort);
		_monoData.listItemList.IdleAll();
		for (int i = 0; i < list.Count; i++)
		{
			ComItem component = _monoData.listItemList.AddListItem().GetComponent<ComItem>();
			component.ShowItemView(list.get_Item(i));
			switch (_state)
			{
			case UIState.Lock:
				component.SetState(ComItem.ItemState.Dark);
				break;
			case UIState.SoldOut:
				component.SetState(ComItem.ItemState.Dark);
				break;
			}
		}
	}

	private void RefreshState()
	{
		switch (_state)
		{
		case UIState.Lock:
			UIUtils.SetActive(_monoData.goBg, flag: false);
			UIUtils.SetActive(_monoData.goDarkBg, flag: true);
			UIUtils.SetActive(_monoData.goLock, flag: true);
			UIUtils.SetActive(_monoData.goNormal, flag: false);
			UIUtils.SetActive(_monoData.goSoldOut, flag: false);
			RefreshPrice(_monoData.imgLockCurrency, _monoData.txtLockCurrencyNum);
			break;
		case UIState.Normal:
			UIUtils.SetActive(_monoData.goBg, flag: true);
			UIUtils.SetActive(_monoData.goDarkBg, flag: false);
			UIUtils.SetActive(_monoData.goLock, flag: false);
			UIUtils.SetActive(_monoData.goNormal, flag: true);
			UIUtils.SetActive(_monoData.goSoldOut, flag: false);
			RefreshPrice(_monoData.imgCurrency, _monoData.txtCurrencyNum);
			break;
		case UIState.SoldOut:
			UIUtils.SetActive(_monoData.goBg, flag: false);
			UIUtils.SetActive(_monoData.goDarkBg, flag: true);
			UIUtils.SetActive(_monoData.goLock, flag: false);
			UIUtils.SetActive(_monoData.goNormal, flag: false);
			UIUtils.SetActive(_monoData.goSoldOut, flag: true);
			break;
		}
	}

	private void OnBtnBuyClick()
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
		else if (productList.RechargeId > 0)
		{
			ModelFacade4All.GetModel<ModelPay>().Pay(productList.RechargeId);
		}
		else
		{
			OnBtnOpenClick(0);
		}
	}

	private void OnBtnOpenClick(int index)
	{
		ProductList productTbData = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (productTbData == null)
		{
			CSnapLogInstance.Error("这个商品查询不到" + _productId);
			return;
		}
		int selIndex = index;
		int _sltCount = 1;
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		_modelShop.GetProductDiscountItemCoust(_productId, selIndex, out var itemId, out var num);
		num *= _sltCount;
		if (model.CheckIsEnoughTryExChange(itemId, num))
		{
			LocalizationManager.Instance.TryGetLanguage(711uL, out var value);
			LocalizationManager.Instance.TryGetLanguage(194285uL, out var value2);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value3);
			value2 = string.Format(value2, num + value3);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(value2, value, 0, () =>
			{
				ModelFacade4Lobby.GetModel<ModelShop>().Req_BuyProduct(productTbData.ShopId, _productId, _sltCount, selIndex);
			});
		}
	}
}

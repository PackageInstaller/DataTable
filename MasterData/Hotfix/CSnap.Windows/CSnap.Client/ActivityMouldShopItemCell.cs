#define LOG_PUBLISH
using System;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldShopItemCell : StoreProductCellBase
{
	[SerializeField]
	protected ComStorePriceItem comStorePriceItem;

	private MonoActivityMouldShopItemCell _monoData;

	private ComItem _comItem;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldShopItemCell>();
		}
		if (_comItem == null)
		{
			_comItem = _monoData.ComItem.GetComponent<ComItem>();
		}
		if (comStorePriceItem == null)
		{
			CSnapLogInstance.Error("ComStorePriceItem组件没有绑定！");
		}
		_comItem.SetClickItemAction(OnClickCell);
		Signals.Get<OnItemDataRefresh>().AddListener(OnItemDataRefreshFunc);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_comItem.SetClickItemAction(null);
		Signals.Get<OnItemDataRefresh>().RemoveListener(OnItemDataRefreshFunc);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
	}

	protected override void RefreshUI()
	{
		base.RefreshUI();
		_modelShop.GetSingleProduct(_productId, out var itemId, out var itemCount);
		if (itemId == 0)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			Debug.LogError($"找不到ItemsBase：{itemId}");
			return;
		}
		comStorePriceItem.SetData(_productId, isShowDiscount: false, isForceShowPrice: true);
		_comItem.ShowItemView(itemsBase, itemCount);
		_monoData.txtName.SetText(GetItemName(itemsBase, itemCount));
		UIUtils.SetActive(_monoData.rawimgSuperBg.gameObject, _productTbData.HightlightColor > 0);
		UIUtils.SetActive(_monoData.goBg, _productTbData.HightlightColor <= 0);
		bool flag = _productTbData.Time <= 0;
		_monoData.goInventory.SetActive(!flag);
		if (!flag)
		{
			_monoData.txtInventory.SetText(GetItemInventory());
		}
		RefreshStateAndTime();
	}

	protected override void OnRefreshTime()
	{
		RefreshStateAndTime();
	}

	private void RefreshStateAndTime()
	{
		if (!_modelShop.ChackProductBuy(_productId, out var reasonStr))
		{
			UIUtils.SetActive(_monoData.goSoldOut, flag: true);
			_monoData.txtSoldOut.SetText(reasonStr);
			return;
		}
		UIUtils.SetActive(_monoData.goSoldOut, flag: false);
		UIUtils.SetActive(_monoData.goDarkMask, flag: false);
		long time;
		switch (_modelShop.GetProductCountdown(_productId, out time))
		{
		case ProductcCountdownState.NotArrived:
		{
			UIUtils.SetActive(_monoData.goDarkMask.gameObject, flag: true);
			_modelShop.SetTagImage(ProductcCountdownState.NotArrived, _monoData.imgDarkMaskTag, isSmall: false);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value);
			value = string.Format(value, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			_monoData.txtDarkMaskDesc.SetText(value);
			break;
		}
		case ProductcCountdownState.Ended:
			Signals.Get<ShopDataRefreshSignal>().Dispatch();
			break;
		}
	}

	protected override void OnClickCell()
	{
		base.OnClickCell();
		_modelShop.Req_LookProduct(_shopId, _productId);
		comStorePriceItem.OnClick();
	}

	private void OnItemDataRefreshFunc()
	{
		comStorePriceItem.RefreshUI();
	}
}

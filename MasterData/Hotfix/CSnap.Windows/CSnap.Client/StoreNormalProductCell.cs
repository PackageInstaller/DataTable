#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreNormalProductCell : StoreProductCellBase
{
	[SerializeField]
	protected ComStorePriceItem comStorePriceItem;

	private MonoStoreNormalProductCell _monoData;

	private static readonly string[] BGQUALITYImage = new string[6]
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_1.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_2.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_3.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_4.png"
	};

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreNormalProductCell>();
		}
		if (comStorePriceItem == null)
		{
			CSnapLogInstance.Error("ComStorePriceItem组件没有绑定！");
		}
		UIUtils.SetActive(_monoData.goExpireTime, flag: false);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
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
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgIcon);
		_monoData.txtName.SetText(GetItemName(itemsBase, itemCount));
		if (_productTbData.Quality == 5)
		{
			_monoData.aniGolden.Play("StoreItemGolden_In");
		}
		else
		{
			_monoData.aniGolden.Play("StoreItemGolden_Out");
		}
		Texture texture = AssetFacadeAdapter.LoadAsset<Texture>(BGQUALITYImage[_productTbData.Quality]);
		if (texture != null)
		{
			_monoData.rawimgQualityBg.texture = texture;
		}
		bool flag = _productTbData.Time <= 0;
		_monoData.goInventory.SetActive(!flag);
		if (!flag)
		{
			_monoData.txtInventory.SetText(GetItemInventory());
		}
		UIUtils.SetActive(_monoData.goNew, _modelShop.IsProductNew(_shopId, _productId));
		int productDiscount = _modelShop.GetProductDiscount(_productData);
		if (productDiscount != 100)
		{
			UIUtils.SetActive(_monoData.goProductDiscountState, flag: true);
			_monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
		}
		else
		{
			UIUtils.SetActive(_monoData.goProductDiscountState, flag: false);
		}
		if (!_modelShop.ChackProductBuy(_productId, out var reasonStr))
		{
			UIUtils.SetActive(_monoData.goNewState, flag: false);
			UIUtils.SetActive(_monoData.goExpireTime, flag: false);
			UIUtils.SetActive(_monoData.goProductDiscountState, flag: false);
			UIUtils.SetActive(_monoData.goDarkMask, flag: false);
			UIUtils.SetActive(_monoData.goSoldOut, flag: true);
			_monoData.txtSoldOut.SetText(reasonStr);
			return;
		}
		UIUtils.SetActive(_monoData.goSoldOut, flag: false);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (!string.IsNullOrEmpty(reasonStr) && productList != null && productList.ResourceCheckSwitch)
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			ItemsBase itemsBase3 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase2.Transform.get_Item(0));
			UIUtils.SetActive(_monoData.goConversion, flag: true);
			UIUtils.SetImage(itemsBase3.Icon, _monoData.imgConversionIcon);
			_monoData.txtConversionNum.SetText(reasonStr);
		}
		else
		{
			UIUtils.SetActive(_monoData.goConversion, flag: false);
		}
		UIUtils.SetActive(_monoData.goNewState, flag: true);
		if (_modelShop.GetProductCountdown(_productId, out var _) == ProductcCountdownState.None && _productData.State == 1)
		{
			_monoData.txtDarkMaskDesc.SetText(_modelShop.ProductBuyConditionStr(_productId));
		}
		RefreshStateAndTime();
	}

	protected override void OnRefreshTime()
	{
		RefreshStateAndTime();
	}

	private void RefreshStateAndTime()
	{
		if (!_modelShop.ChackProductBuy(_productId, out var _))
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		ProductcCountdownState productCountdown = _modelShop.GetProductCountdown(_productId, out var time);
		switch (productCountdown)
		{
		case ProductcCountdownState.None:
			if (_productData.State == 1)
			{
				flag = true;
			}
			break;
		case ProductcCountdownState.NotArrived:
		{
			flag = true;
			_modelShop.SetTagImage(productCountdown, _monoData.imgDarkMaskTag, isSmall: false);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value2);
			value2 = string.Format(value2, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			_monoData.txtDarkMaskDesc.SetText(value2);
			break;
		}
		case ProductcCountdownState.DisCountEnd:
		case ProductcCountdownState.Refresh:
			flag2 = true;
			_modelShop.SetTagImage(productCountdown, _monoData.imgExpireTag, isSmall: true);
			_monoData.txtExpireTime.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			break;
		case ProductcCountdownState.End:
		{
			flag2 = true;
			_modelShop.SetTagImage(productCountdown, _monoData.imgExpireTag, isSmall: true);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.RemoveTime), out var value);
			value = string.Format(value, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			_monoData.txtExpireTime.SetText(value);
			break;
		}
		case ProductcCountdownState.Ended:
			Signals.Get<ShopDataRefreshSignal>().Dispatch();
			break;
		}
		UIUtils.SetActive(_monoData.goDarkMask, flag);
		UIUtils.SetActive(_monoData.goExpireTime, flag2);
	}

	protected override void OnClickCell()
	{
		base.OnClickCell();
		_modelShop.Req_LookProduct(_shopId, _productId);
		UIUtils.SetActive(_monoData.goNew, flag: false);
		if (_productData.State != 1)
		{
			comStorePriceItem.OnClick();
		}
	}
}

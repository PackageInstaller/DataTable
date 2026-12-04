#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StorePackProductCell : StoreProductCellBase
{
	[SerializeField]
	protected ComStorePriceItem comStorePriceItem;

	private MonoStorePackProductCell _monoData;

	private UIButton _button;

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
			_monoData = GetComponent<MonoStorePackProductCell>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
		if (comStorePriceItem == null)
		{
			CSnapLogInstance.Error("ComStorePriceItem组件没有绑定！");
		}
		_monoData.btnPrice.onClick.AddListener(OnBtnPriceClick);
		UIUtils.SetActive(_monoData.goExpireTime, flag: false);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnPrice.onClick.RemoveListener(OnBtnPriceClick);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_button.interactable = !isSelect;
	}

	protected override void RefreshUI()
	{
		base.RefreshUI();
		_modelShop.GetSingleProduct(_productId, out var itemId, out var _);
		ProductList productList = PbConfigManager.GetTables().TbProductList.Get(_productId);
		if (itemId == 0 || productList == null)
		{
			return;
		}
		if (PbConfigManager.GetTables().TbItemsBase.Get(itemId) == null)
		{
			Debug.LogError($"找不到ItemsBase：{itemId}");
			return;
		}
		comStorePriceItem.SetData(_productId, isShowDiscount: false, isForceShowPrice: true);
		UIUtils.SetImageAsync(productList.Icon, _monoData.rawimgIcon);
		_monoData.txtName.SetTBText(productList.ProductName);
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
		bool flag2 = false;
		_monoData.goInventory.SetActive(!flag);
		if (!flag)
		{
			_monoData.txtInventory.SetText(GetItemInventory());
			flag2 = _productTbData.Time > 0 && _productTbData.Time - (int)_productData.Times <= 0;
		}
		if (flag2)
		{
			UIUtils.SetActive(_monoData.goNew, flag: false);
			UIUtils.SetActive(_monoData.goProductDiscountItem, flag: false);
		}
		else
		{
			UIUtils.SetActive(_monoData.goNew, _modelShop.IsProductNew(_shopId, _productId));
			int productDiscount = _modelShop.GetProductDiscount(_productData);
			if (productDiscount != 100 && _modelShop.CheckProduckIsLaunch(_productTbData))
			{
				UIUtils.SetActive(_monoData.goProductDiscountItem, flag: true);
				_monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
			}
			else
			{
				UIUtils.SetActive(_monoData.goProductDiscountItem, flag: false);
			}
		}
		RefreshStateAndTime();
	}

	protected override void OnRefreshTime()
	{
		RefreshStateAndTime();
	}

	private void RefreshStateAndTime()
	{
		bool flag = _productTbData.Time > 0 && _productTbData.Time - (int)_productData.Times <= 0;
		if (CheckAllProductIsGet())
		{
			flag = true;
		}
		UIUtils.SetActive(_monoData.goSoldOut, flag);
		if (!flag)
		{
			UIUtils.SetActive(_monoData.goDarkMask, flag: false);
			UIUtils.SetActive(_monoData.goExpireTime, flag: false);
			long time;
			switch (_modelShop.GetProductCountdown(_productId, out time))
			{
			case ProductcCountdownState.NotArrived:
			{
				UIUtils.SetActive(_monoData.goDarkMask.gameObject, flag: true);
				_modelShop.SetTagImage(ProductcCountdownState.NotArrived, _monoData.imgDarkMaskTag, isSmall: false);
				LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value2);
				value2 = string.Format(value2, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
				_monoData.txtDarkMaskDesc.SetText(value2);
				break;
			}
			case ProductcCountdownState.DisCountEnd:
				UIUtils.SetActive(_monoData.goExpireTime, flag: true);
				_modelShop.SetTagImage(ProductcCountdownState.DisCountEnd, _monoData.imgExpireTag, isSmall: true);
				_monoData.txtExpireTime.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
				break;
			case ProductcCountdownState.End:
			{
				UIUtils.SetActive(_monoData.goExpireTime, flag: true);
				_modelShop.SetTagImage(ProductcCountdownState.End, _monoData.imgExpireTag, isSmall: true);
				LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.RemoveTime), out var value);
				value = string.Format(value, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
				_monoData.txtExpireTime.SetText(value);
				break;
			}
			case ProductcCountdownState.Ended:
				Signals.Get<ShopDataRefreshSignal>().Dispatch();
				break;
			case ProductcCountdownState.None:
			case ProductcCountdownState.SellLock:
			case ProductcCountdownState.DisCountStart:
				break;
			}
		}
	}

	private bool CheckAllProductIsGet()
	{
		PbConfigManager.GetTables().TbProductList.Get(_productId);
		foreach (int product in _modelShop.GetProductList(_productId))
		{
			if (!_modelShop.CheckItemIsGet(product))
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnClickCell()
	{
		base.OnClickCell();
		_modelShop.Req_LookProduct(_shopId, _productId);
		UIUtils.SetActive(_monoData.goNew, flag: false);
	}

	private void OnBtnPriceClick()
	{
		_modelShop.Req_LookProduct(_shopId, _productId);
		UIUtils.SetActive(_monoData.goNew, flag: false);
		comStorePriceItem.OnClick();
	}
}

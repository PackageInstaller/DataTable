#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreWeaponSkinProductCell : StoreProductCellBase
{
	private MonoStoreWeaponSkinProductCell _monoData;

	private ComStorePriceItem _priceItem;

	private static readonly string[] BGQUALITYImage = new string[6]
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_1.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_2.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_3.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_4.png"
	};

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStoreWeaponSkinProductCell>();
		}
		if (_priceItem == null)
		{
			_priceItem = _monoData.transComStorePriceItem.GetComponent<ComStorePriceItem>();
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
		_modelShop.GetSingleProduct(_productId, out var itemId, out var _);
		if (itemId == 0)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"找不到ItemsBase：{itemId}");
			return;
		}
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
		if (weaponSkin == null)
		{
			CSnapLogInstance.Error("商品配置错误");
			return;
		}
		UIUtils.SetImageAsync(weaponSkin.SIcon, _monoData.rawImgSkinIcon);
		_monoData.txtSkinName.SetTBText(itemsBase.Name);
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
			_monoData.rawimgQuality.texture = texture;
		}
		UIUtils.SetActive(_monoData.goNew, _modelShop.IsProductNew(_shopId, _productId));
		int productDiscount = _modelShop.GetProductDiscount(_productData);
		if (productDiscount != 100)
		{
			UIUtils.SetActive(_monoData.goProductDiscountItem, flag: true);
			_monoData.txtDiscount.SetText("-" + IntToStringCache.ToStringCached(100 - productDiscount) + "%");
		}
		else
		{
			UIUtils.SetActive(_monoData.goProductDiscountItem, flag: false);
		}
		bool flag = ModelFacade4All.GetModel<ModelSkin>().HasWeaponSkin(weaponSkin.Id);
		UIUtils.SetActive(_priceItem.gameObject, !flag);
		_priceItem.SetData(_productId);
	}

	protected override void OnRefreshTime()
	{
		RefreshStateAndTime();
	}

	private void RefreshStateAndTime()
	{
		if (_productTbData != null && _productData != null && (_productTbData.Time <= 0 || _productTbData.Time - (int)_productData.Times > 0))
		{
			UIUtils.SetActive(_monoData.goExpireTime, flag: false);
			long time;
			switch (_modelShop.GetProductCountdown(_productId, out time))
			{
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
			}
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(_monoData.imgSlc.gameObject, isSelect);
	}

	protected override void OnClickCell()
	{
		base.OnClickCell();
		_modelShop.Req_LookProduct(_shopId, _productId);
		UIUtils.SetActive(_monoData.goNew, flag: false);
	}
}

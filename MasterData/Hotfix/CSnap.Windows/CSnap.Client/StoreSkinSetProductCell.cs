using System;
using CSnap.Gameplay;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class StoreSkinSetProductCell : StoreProductCellBase
{
	private MonoStoreSkinSetProductCell _monoData;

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
			_monoData = gameObject.GetComponent<MonoStoreSkinSetProductCell>();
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
		UIUtils.SetImageAsync(_productTbData.Icon, _monoData.rawImgSkinIcon);
		_monoData.txtSkinName.SetTBText(_productTbData.ProductName);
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
		_priceItem.SetData(_productId, isShowDiscount: false);
	}

	protected override void OnRefreshTime()
	{
		RefreshStateAndTime();
	}

	private void RefreshStateAndTime()
	{
		if (_productTbData.Time <= 0 || _productTbData.Time - (int)_productData.Times > 0)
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

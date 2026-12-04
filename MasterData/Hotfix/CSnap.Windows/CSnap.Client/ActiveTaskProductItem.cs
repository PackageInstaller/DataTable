#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActiveTaskProductItem : StoreProductItemBase
{
	private enum LanguageID
	{
		CanBuy = 473,
		SoldOut = 219,
		UnLockTime = 474
	}

	private MonoActiveTaskProductItem _monoData;

	private string[] _itemQualityIcon = new string[6]
	{
		string.Empty,
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Atlas/activity/ActiveTask/Img_ActiveTask_quality2.png",
		"Assets/GameRes/UI/Lobby/Atlas/activity/ActiveTask/Img_ActiveTask_quality1.png",
		"Assets/GameRes/UI/Lobby/Atlas/activity/ActiveTask/Img_ActiveTask_quality3.png"
	};

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActiveTaskProductItem>();
		}
	}

	protected override void OnRefreshUI()
	{
		base.OnRefreshUI();
		_modelShop.GetSingleProduct(_productId, out var itemId, out var itemCount);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (string.IsNullOrEmpty(_itemQualityIcon[itemsBase.Quality]))
		{
			int quality = itemsBase.Quality;
			CSnapLogInstance.Error("在线奖励道具品质背景查不到：" + quality);
			return;
		}
		Sprite sprite = AssetFacade4Lobby.LoadSprite(_itemQualityIcon[itemsBase.Quality]);
		_monoData.imgQuality.sprite = sprite;
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItem);
		if (itemCount <= 1)
		{
			_monoData.txtCount.SetText(string.Empty);
		}
		else
		{
			_monoData.txtCount.SetText(UIUtils.Number2String(itemCount));
		}
		RefreshState();
	}

	private void RefreshState()
	{
		UIUtils.SetActive(_monoData.goDarkMask, flag: false);
		UIUtils.SetActive(_monoData.goLock, flag: false);
		UIUtils.SetActive(_monoData.goReceived, flag: false);
		bool productNoShelvesTime = _modelShop.GetProductNoShelvesTime(_productId, out var time);
		bool flag = _productTbData.Time <= 0;
		int num = _productTbData.Time - (int)_productDate.Times;
		if (productNoShelvesTime)
		{
			UIUtils.SetActive(_monoData.goDarkMask, flag: true);
			UIUtils.SetActive(_monoData.goLock, flag: true);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.UnLockTime), out var value);
			value = string.Format(value, UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(time)));
			_monoData.txtDesc.SetText(value);
		}
		else if (flag)
		{
			UIUtils.SetActive(_monoData.goDarkMask, flag: false);
			UIUtils.SetActive(_monoData.goReceived, flag: false);
			_monoData.txtDesc.SetText(string.Empty);
		}
		else if (num > 0)
		{
			_monoData.txtDesc.SetText(IntToStringCache.ToStringCached(num) + "/<color=#A2AAAB>" + IntToStringCache.ToStringCached(_productTbData.Time) + "</color>");
		}
		else
		{
			UIUtils.SetActive(_monoData.goDarkMask, flag: true);
			UIUtils.SetActive(_monoData.goReceived, flag: true);
			_monoData.txtDesc.SetText(Util.EnumValue(LanguageID.SoldOut));
		}
	}
}

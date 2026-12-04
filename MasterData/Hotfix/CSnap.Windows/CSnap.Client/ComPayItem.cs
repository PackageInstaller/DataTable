#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ComPayItem : AUIItemView
{
	public enum LanguageID
	{

	}

	private MonoComPayItem _monoData;

	private ModelPay _modelPay;

	private List<GameObject> _paySfxList = new List<GameObject>(10);

	private List<string> _payBgList = new List<string>
	{
		string.Empty,
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg1.png",
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg1.png",
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg1.png",
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg1.png",
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg2.png",
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg3.png",
		"Assets/GameRes/UI/Lobby/Atlas/Shop/StoreRecharge/Icon_Shop_Recharge_Bg4.png"
	};

	private int _id;

	private UIButton _button;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComPayItem>();
		}
		if (_modelPay == null)
		{
			_modelPay = ModelFacade4All.GetModel<ModelPay>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
		if (_paySfxList.Count == 0)
		{
			_paySfxList.Add(_monoData.imgPayIconDeco01.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco01.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco01.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco02.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco03.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco04.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco05.gameObject);
			_paySfxList.Add(_monoData.imgPayIconDeco06.gameObject);
		}
		_button.onClick.AddListener(OnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_button.onClick.RemoveListener(OnClick);
	}

	public void SetData(int payId)
	{
		_id = payId;
		RefreshUI();
	}

	public void RefreshUI()
	{
		bool flag = _modelPay.CheckRechargeRebate(_id);
		RechargeRebate rechargeRebate = PbConfigManager.GetTables().TbRechargeRebate.Get(_id);
		if (rechargeRebate == null)
		{
			CSnapLogInstance.Error("!!!致命异常，直充id查询不到" + _id);
			return;
		}
		UIUtils.SetActive(_monoData.goDiscount, flag && rechargeRebate.PermanentGiftCurrency.Count > 0);
		UIUtils.SetActive(_monoData.goDouble, !flag && rechargeRebate.PermanentGiftCurrency.Count > 0);
		UIUtils.SetImageAsync(rechargeRebate.IconId, _monoData.imgPayIcon);
		foreach (KeyValuePair<int, int> item in rechargeRebate.PaidCurrency)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(item.Key);
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
			_monoData.txtObtainNum.SetText(value + "×" + IntToStringCache.ToStringCached(item.Value));
		}
		if (flag)
		{
			if (rechargeRebate.PermanentGiftCurrency.Count > 0)
			{
				UIUtils.SetActive(_monoData.txtObtainNumAdd.gameObject, flag: true);
				foreach (KeyValuePair<int, int> item2 in rechargeRebate.PermanentGiftCurrency)
				{
					ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(item2.Key);
					LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase2.Name, out var _);
					_monoData.txtObtainNumAdd.SetText("(+" + IntToStringCache.ToStringCached(item2.Value) + ")");
				}
			}
			else
			{
				UIUtils.SetActive(_monoData.txtObtainNumAdd.gameObject, flag: false);
			}
		}
		else if (rechargeRebate.DoubleGiftCurrency.Count > 0)
		{
			UIUtils.SetActive(_monoData.txtObtainNumAdd.gameObject, flag: true);
			foreach (KeyValuePair<int, int> item3 in rechargeRebate.DoubleGiftCurrency)
			{
				ItemsBase itemsBase3 = PbConfigManager.GetTables().TbItemsBase.Get(item3.Key);
				LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase3.Name, out var _);
				_monoData.txtObtainNumAdd.SetText("(+" + IntToStringCache.ToStringCached(item3.Value) + ")");
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.txtObtainNumAdd.gameObject, flag: false);
		}
		Recharge recharge = PbConfigManager.GetTables().TbRecharge.Get(_id);
		if (recharge != null)
		{
			string localCurrencySymbol = UIUtils.GetLocalCurrencySymbol();
			_monoData.txtPayPrice.SetText(localCurrencySymbol + " " + recharge.PayPriceUs);
		}
		for (int i = 0; i < _paySfxList.Count; i++)
		{
			UIUtils.SetActive(_paySfxList.get_Item(i), i + 1 == _id);
		}
		if (_payBgList.Count > _id)
		{
			UIUtils.SetImageAsync(_payBgList.get_Item(_id), _monoData.imgItemBg);
		}
		for (int j = 0; j < _paySfxList.Count; j++)
		{
			UIUtils.SetActive(_paySfxList.get_Item(j), flag: false);
		}
		UIUtils.SetActive(_paySfxList.get_Item(_id), flag: true);
		UIUtils.SetActive(_monoData.ParLiziLoop01.gameObject, _id < 4);
		UIUtils.SetActive(_monoData.ParLiziLoop02.gameObject, _id < 4);
		UIUtils.SetActive(_monoData.ParLiziLoop03.gameObject, _id >= 4);
		UIUtils.SetActive(_monoData.ParLiziLoop04.gameObject, _id >= 4);
	}

	private void OnClick()
	{
		ModelFacade4All.GetModel<ModelPay>().Pay(_id);
	}
}

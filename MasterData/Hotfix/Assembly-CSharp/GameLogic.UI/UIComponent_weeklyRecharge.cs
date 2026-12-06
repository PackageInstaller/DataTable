using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_weeklyRecharge : UIComponentBase
{
	private static readonly Vector3 GRID_LEFT_POS = new Vector3(-196f, 0f, 0f);

	private static readonly Vector3 GRID_CENTER_POS = new Vector3(0f, 0f, 0f);

	public UIWidget uiWidget;

	public UILabel uiLabel_name;

	public GameObject uiObj_got;

	public GameObject uiObj_normalBgGot;

	public GameObject uiObj_freeBgGot;

	public GameObject uiObj_reach;

	public UILabel uiLabel_priceReach;

	public GameObject uiObj_normalBgReach;

	public GameObject uiObj_freeBgReach;

	public GameObject uiObj_unreach;

	public UILabel uiLabel_priceUnreach;

	public GameObject uiObj_normalBgUnreach;

	public GameObject uiObj_freeBgUnreach;

	public UIGrid uiGrid_items;

	public UI2DSprite uiSprite_next;

	public GameObject uiObj_addTo;

	private CSV_shop _csv;

	private int _boughtCount;

	private bool _preBought;

	private List<UIComponent_RewardItem> _listReward = new List<UIComponent_RewardItem>();

	public CSV_shop Csv => _csv;

	public override void Reset()
	{
		_csv = null;
		_boughtCount = 0;
		_preBought = false;
		ClearComponent();
	}

	public void RefreshData(CSV_shop in_shopCsv)
	{
		Reset();
		if (in_shopCsv == null)
		{
			uiWidget.alpha = 0f;
			return;
		}
		uiWidget.alpha = 1f;
		_csv = in_shopCsv;
		uiLabel_name.text = Localization.Get(_csv.name);
		for (int i = 0; i < _csv.ArrItems.Length; i++)
		{
			ProtoData_UseItem protoData_UseItem = _csv.ArrItems[i];
			GameData_Item dataItem = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_UseItem.cItemId);
			if (dataItem != null)
			{
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiGrid_items.transform);
				uIComponent.RefreshData(dataItem, protoData_UseItem.itemNum, () =>
				{
					CommonUI.ShowCommonItemTips(dataItem);
				});
				_listReward.Add(uIComponent);
			}
		}
		if (_csv.ArrItems.Length > 4)
		{
			uiGrid_items.pivot = UIWidget.Pivot.Left;
			uiObj_addTo.transform.localPosition = GRID_LEFT_POS;
		}
		else
		{
			uiGrid_items.pivot = UIWidget.Pivot.Center;
			uiObj_addTo.transform.localPosition = GRID_CENTER_POS;
		}
		uiGrid_items.Reposition();
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_csv.id);
		if (cSV_shopPay == null)
		{
			return;
		}
		if (_csv.is_pay == 1)
		{
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(uiLabel_priceUnreach, productModel.formatterPrice);
				GLMisc.SetText(uiLabel_priceReach, productModel.formatterPrice);
				GLMisc.SetActive(uiObj_freeBgGot, in_enable: false);
				GLMisc.SetActive(uiObj_freeBgReach, in_enable: false);
				GLMisc.SetActive(uiObj_freeBgUnreach, in_enable: false);
				GLMisc.SetActive(uiObj_normalBgGot, in_enable: true);
				GLMisc.SetActive(uiObj_normalBgReach, in_enable: true);
				GLMisc.SetActive(uiObj_normalBgUnreach, in_enable: true);
			}
			else if (cSV_shopPay.amount_cny > 0)
			{
				GLMisc.SetText(uiLabel_priceUnreach, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
				GLMisc.SetText(uiLabel_priceReach, uiLabel_priceUnreach.text);
				GLMisc.SetActive(uiObj_freeBgGot, in_enable: false);
				GLMisc.SetActive(uiObj_freeBgReach, in_enable: false);
				GLMisc.SetActive(uiObj_freeBgUnreach, in_enable: false);
				GLMisc.SetActive(uiObj_normalBgGot, in_enable: true);
				GLMisc.SetActive(uiObj_normalBgReach, in_enable: true);
				GLMisc.SetActive(uiObj_normalBgUnreach, in_enable: true);
			}
			else
			{
				GLMisc.SetText(uiLabel_priceUnreach, Localization.Get("Prefab_AutoExportText64"));
				GLMisc.SetText(uiLabel_priceReach, uiLabel_priceUnreach.text);
				GLMisc.SetActive(uiObj_freeBgGot, in_enable: true);
				GLMisc.SetActive(uiObj_freeBgReach, in_enable: true);
				GLMisc.SetActive(uiObj_freeBgUnreach, in_enable: true);
				GLMisc.SetActive(uiObj_normalBgGot, in_enable: false);
				GLMisc.SetActive(uiObj_normalBgReach, in_enable: false);
				GLMisc.SetActive(uiObj_normalBgUnreach, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetText(uiLabel_priceUnreach, Localization.Get("Prefab_AutoExportText64"));
			GLMisc.SetText(uiLabel_priceReach, uiLabel_priceUnreach.text);
			GLMisc.SetActive(uiObj_freeBgGot, in_enable: true);
			GLMisc.SetActive(uiObj_freeBgReach, in_enable: true);
			GLMisc.SetActive(uiObj_freeBgUnreach, in_enable: true);
			GLMisc.SetActive(uiObj_normalBgGot, in_enable: false);
			GLMisc.SetActive(uiObj_normalBgReach, in_enable: false);
			GLMisc.SetActive(uiObj_normalBgUnreach, in_enable: false);
		}
	}

	public void RefreshState(int boughtCount, bool in_isPreBought, bool hasNext)
	{
		_boughtCount = boughtCount;
		_preBought = in_isPreBought;
		uiObj_got.SetActive(value: false);
		uiObj_reach.SetActive(value: false);
		uiObj_unreach.SetActive(value: false);
		if (IsBought())
		{
			uiObj_got.SetActive(value: true);
		}
		else if (in_isPreBought)
		{
			uiObj_reach.SetActive(value: true);
		}
		else
		{
			uiObj_unreach.SetActive(value: true);
		}
		if (hasNext)
		{
			uiSprite_next.alpha = 1f;
			if (IsBought())
			{
				uiSprite_next.color = GLMisc.Color(255, 133, 6);
			}
			else
			{
				uiSprite_next.color = Color.white;
			}
		}
		else
		{
			uiSprite_next.alpha = 0f;
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listReward.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listReward.get_Item(i));
		}
		_listReward.Clear();
	}

	public bool IsBought()
	{
		if (_csv == null)
		{
			return true;
		}
		return _boughtCount > 0;
	}

	public void CB_Buy()
	{
		if (_csv == null || IsBought())
		{
			return;
		}
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_csv.id);
		if (_preBought && cSV_shopPay != null)
		{
			if (_csv.is_pay == 1)
			{
				Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
			}
			else
			{
				GLMisc.BuyItem(_csv.id, 1);
			}
		}
	}
}

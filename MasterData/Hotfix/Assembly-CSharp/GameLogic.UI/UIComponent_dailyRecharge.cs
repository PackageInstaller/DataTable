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

public class UIComponent_dailyRecharge : UIComponentBase
{
	public UIWidget uiWidget;

	public GameObject uiObj_got;

	public GameObject uiObj_reach;

	public GameObject uiObj_unreach;

	public UI2DSprite uiSprite_item1Icon;

	public UILabel uiLabel_item1Number;

	public UILabel uiLabel_item1Name;

	public UIComponent_RewardItem[] uiArrComp_item234 = new UIComponent_RewardItem[3];

	public UILabel uiLabel_price1;

	public UILabel uiLabel_price2;

	private CSV_shop _csv;

	private GameData_Item _dataItem1;

	private int _boughtCount;

	public override void Reset()
	{
		_csv = null;
		_dataItem1 = null;
		_boughtCount = 0;
	}

	public void RefreshData(CSV_shop in_shopCsv, Dictionary<int, int> in_boughtHistory, bool in_isPreBought)
	{
		Reset();
		if (in_shopCsv == null)
		{
			uiWidget.alpha = 0f;
			return;
		}
		uiWidget.alpha = 1f;
		_csv = in_shopCsv;
		if (in_boughtHistory != null && in_boughtHistory.ContainsKey(_csv.id))
		{
			_boughtCount = in_boughtHistory.get_Item(_csv.id);
		}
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
		if (_csv.ArrItems != null && _csv.ArrItems.Length != 0 && _csv.ArrItems[0] != null)
		{
			ProtoData_UseItem protoData_UseItem = _csv.ArrItems[0];
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_UseItem.cItemId);
			if (data != null)
			{
				uiSprite_item1Icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
				uiLabel_item1Name.text = data.name;
				_dataItem1 = data;
			}
			uiLabel_item1Number.text = protoData_UseItem.itemNum.ToString();
		}
		for (int i = 0; i < uiArrComp_item234.Length; i++)
		{
			UIComponent_RewardItem uIComponent_RewardItem = uiArrComp_item234[i];
			int num = i + 1;
			if (_csv.ArrItems == null || _csv.ArrItems.Length <= num || _csv.ArrItems[num] == null)
			{
				continue;
			}
			ProtoData_UseItem protoData_UseItem2 = _csv.ArrItems[num];
			GameData_Item dataItem = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_UseItem2.cItemId);
			if (dataItem != null)
			{
				uIComponent_RewardItem.RefreshData(dataItem, protoData_UseItem2.itemNum, () =>
				{
					CommonUI.ShowCommonItemTips(dataItem);
				});
			}
		}
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_csv.id);
		if (cSV_shopPay != null && _csv.is_pay == 1)
		{
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(uiLabel_price1, productModel.formatterPrice);
				uiLabel_price2.text = uiLabel_price1.text;
			}
			else
			{
				GLMisc.SetText(uiLabel_price1, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
				uiLabel_price2.text = uiLabel_price1.text;
			}
		}
	}

	public void CB_clickItem1()
	{
		if (_dataItem1 != null)
		{
			CommonUI.ShowCommonItemTips(_dataItem1);
		}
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
		if (_csv != null)
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_csv.id);
			if (cSV_shopPay != null && _csv.is_pay == 1)
			{
				Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
			}
		}
	}
}

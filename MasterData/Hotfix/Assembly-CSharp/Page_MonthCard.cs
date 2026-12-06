using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

public class Page_MonthCard : PageBase
{
	public static readonly int MONTH_CARD_SHOP_PAY_ID = 7;

	public GameObject uiObj_active;

	public GameObject uiObj_noActive;

	public UILabel label_title;

	public UILabel label_desc1;

	public UILabel label_desc2;

	public UILabel label_desc3;

	public UILabel label_remainTime;

	public GameObject uiObj_buy;

	public UILabel label_currency;

	public UILabel label_price;

	public override void PlayCloseAnim()
	{
		_anim.Play("UI_Mall_MonthCard_Close");
	}

	public override void PlayOpenAnim()
	{
		_anim.Play("UI_Mall_MonthCard_Open");
		_anim.PlayQueued("UI_Mall_MonthCard_Loop");
	}

	public void CB_ClickBuy()
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(MONTH_CARD_SHOP_PAY_ID);
		if (cSV_shopPay != null)
		{
			Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
		}
	}

	public override void RefreshData()
	{
		if (Singleton<SignRewardManager>.Get().MonthlyCardActive)
		{
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_noActive, in_enable: false);
			long monthlyCardUntil = Singleton<SignRewardManager>.Get().MonthlyCardUntil;
			GLMisc.SetText(label_remainTime, GLMisc.GetRemainDay(monthlyCardUntil));
		}
		else
		{
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_noActive, in_enable: true);
		}
		RefreshMonthCardDesc();
		RefreshPrice();
	}

	private void RefreshMonthCardDesc()
	{
		GLMisc.SetText(label_title, "");
		GLMisc.SetText(label_desc1, "");
		GLMisc.SetText(label_desc2, "");
		GLMisc.SetText(label_desc3, "");
		List<VecInt2> giftList = GetGiftList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_MONTH_CARD_REWARD));
		if (giftList.Count > 0)
		{
			int x = giftList.get_Item(0).x;
			int y = giftList.get_Item(0).y;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				GLMisc.SetText(label_desc1, GLMisc.StringText("UI_Mall_AutoExportText18", data.name, y.ToString()));
			}
		}
		List<VecInt2> giftList2 = GetGiftList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_MONTHLY_CARD_ITEMS));
		for (int i = 0; i < giftList2.Count; i++)
		{
			int x2 = giftList2.get_Item(i).x;
			int y2 = giftList2.get_Item(i).y;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x2);
			if (data2 != null)
			{
				switch (i)
				{
				case 0:
					GLMisc.SetText(label_desc2, GLMisc.StringText("UI_Mall_AutoExportText19", data2.name, y2.ToString()));
					break;
				case 1:
					GLMisc.SetText(label_desc3, GLMisc.StringText("UI_Mall_AutoExportText19", data2.name, y2.ToString()));
					break;
				}
				if (x2 == 5)
				{
					GLMisc.SetText(label_title, GLMisc.StringText("UI_Mall_AutoExportText20", data2.name, (y2 * 30).ToString()));
				}
			}
		}
	}

	public void RefreshPrice()
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(MONTH_CARD_SHOP_PAY_ID);
		ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
		if (productModel != null)
		{
			GLMisc.SetText(label_price, productModel.formatterPrice);
		}
		else if (cSV_shopPay != null)
		{
			GLMisc.SetText(label_price, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
		}
		else
		{
			GLMisc.SetText(label_price, "");
		}
	}

	private List<VecInt2> GetGiftList(string extraTip)
	{
		List<VecInt2> list = new List<VecInt2>();
		if (!string.IsNullOrEmpty(extraTip))
		{
			string[] array = GLMisc.ParseCsvContent(extraTip);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = GLMisc.ParseCsvContent(array[i], ';');
				try
				{
					int in_x = int.Parse(array2[0]);
					int in_y = int.Parse(array2[1]);
					list.Add(new VecInt2(in_x, in_y));
				}
				catch
				{
					Debug.LogError("是不是表配错了，看看");
				}
			}
		}
		return list;
	}
}

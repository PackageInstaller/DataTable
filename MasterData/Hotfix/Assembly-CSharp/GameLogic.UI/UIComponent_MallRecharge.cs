using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_MallRecharge : UIComponentBase
{
	public UI2DSprite sprite_icon;

	public UILabel label_currency;

	public UILabel label_price;

	public UILabel label_name;

	[Header("额外奖励")]
	public GameObject uiObj_extra;

	public UILabel label_extra_desc;

	public UILabel label_extra_num;

	private CSV_shopPay csv_shopPay;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (csv_shopPay != null)
		{
			Singleton<PayManager>.Get().CreatePayOrder(csv_shopPay.id);
		}
	}

	public void RefreshData(CSV_shopPay csv, bool IsFirstPayed)
	{
		csv_shopPay = csv;
		if (csv_shopPay != null)
		{
			RefreshName(csv_shopPay.ProductName);
			RefreshIcon(csv_shopPay.icon);
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(csv_shopPay);
			if (productModel != null)
			{
				RefreshPrice(productModel.formatterPrice);
			}
			else
			{
				RefreshPrice(PayManager.PAY_CURRENCY + " " + ((float)csv_shopPay.amount_cny / 100f).ToString("F2"));
			}
			RefreshExtra(IsFirstPayed);
		}
	}

	public void RefreshName(string name)
	{
		GLMisc.SetText(label_name, GLMisc.StringText(name));
	}

	public void RefreshIcon(string icon)
	{
		GLMisc.SetUI2DSprite_Item(sprite_icon, icon);
	}

	public void RefreshPrice(string price)
	{
		GLMisc.SetText(label_price, price);
	}

	public void RefreshExtra(bool isPayed)
	{
		if (csv_shopPay != null && csv_shopPay.double_num > 0 && !isPayed)
		{
			GLMisc.SetActive(uiObj_extra, in_enable: true);
			GLMisc.SetText(label_extra_num, GLMisc.StringText("UIComponent_MallRecharge_Text1", csv_shopPay.double_num.ToString()));
			GLMisc.SetText(label_extra_desc, GLMisc.StringText("UIComponent_MallRecharge_Text2"));
		}
		else if (csv_shopPay != null && csv_shopPay.more_num > 0)
		{
			GLMisc.SetActive(uiObj_extra, in_enable: true);
			GLMisc.SetText(label_extra_num, GLMisc.StringText("UIComponent_MallRecharge_Text1", csv_shopPay.more_num.ToString()));
			GLMisc.SetText(label_extra_desc, GLMisc.StringText("UIComponent_MallRecharge_Text3"));
		}
		else
		{
			GLMisc.SetActive(uiObj_extra, in_enable: false);
		}
	}
}

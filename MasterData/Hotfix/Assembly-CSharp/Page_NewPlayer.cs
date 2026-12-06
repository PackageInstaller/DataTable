using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

public class Page_NewPlayer : PageBase
{
	public static readonly int NEW_PLAYER_SHOP_PAY_ID = 10001;

	public UILabel label_price;

	public GameObject uiObj_buy;

	public override void PlayCloseAnim()
	{
		_anim.Play("UI_Mall_NewPlayer_Close");
	}

	public override void PlayOpenAnim()
	{
		_anim.Play("UI_Mall_NewPlayer_Open");
		_anim.PlayQueued("UI_Mall_NewPlayer_Loop");
	}

	public override bool IsActive()
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(NEW_PLAYER_SHOP_PAY_ID);
		Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
		if (cSV_shopPay != null && controller != null)
		{
			CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(cSV_shopPay.shop_id);
			if (cSV_shop != null)
			{
				return controller.CheckShopItemCanBuy(cSV_shop);
			}
		}
		return false;
	}

	public void CB_ClickBuy()
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(NEW_PLAYER_SHOP_PAY_ID);
		if (cSV_shopPay != null)
		{
			Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
		}
	}

	public override void RefreshData()
	{
		base.RefreshData();
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPay(NEW_PLAYER_SHOP_PAY_ID);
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
}

using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Mall : UIController<MallModel>
{
	private Ctrl_Shop ctrl_Shop => MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(callback_refreshAfterBuy);
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall__SwitchPage>(callback_switchPage);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(callback_refreshAfterBuy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall__SwitchPage>(callback_switchPage);
	}

	private void callback_refreshAfterBuy()
	{
		if (Model.CurrSelectPage == 0)
		{
			FlushData_RefreshRecommondPage();
		}
		else if (Model.CurrSelectPage == 1)
		{
			List<CSV_shop> shopData = ctrl_Shop.GetShopData(Model.CurrShopId, Model.CurrShopId == 202);
			Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(Model.CurrShopId);
			Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshGiftPackList>()?.Invoke(Model.CurrShopId, shopData, shopHistoryBought);
		}
		else
		{
			FlushData_RefreshRechargePage();
		}
	}

	private void callback_switchPage(int type, int page)
	{
		type--;
		page--;
		Model.CurrSelectPage = type;
		FlushData_RefreshCurrPage();
		Singleton<SignalManager>.Get().Find<Signal_Mall_SwitchBottomPage>()?.Invoke(type);
		if (type == 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Mall_SwitchGiftPackPage>()?.Invoke(page);
		}
	}

	public void RP_RequestMallData()
	{
		Model.CurrSelectPage = 0;
		ctrl_Shop.RP_RequestShopData();
		RP_SwitchPage(Model.CurrSelectPage);
	}

	public void RP_SwitchPage(int page)
	{
		Model.CurrSelectPage = page;
		FlushData_RefreshCurrPage();
	}

	public void RP_SwitchGiftShop(int shopId)
	{
		Model.CurrShopId = shopId;
		if (Model.CurrShopId != 0)
		{
			List<CSV_shop> shopData = ctrl_Shop.GetShopData(Model.CurrShopId, Model.CurrShopId == 202);
			Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(Model.CurrShopId);
			Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshGiftPackList>()?.Invoke(Model.CurrShopId, shopData, shopHistoryBought);
		}
	}

	private void FlushData_RefreshCurrPage()
	{
		if (Model.CurrSelectPage == 0)
		{
			FlushData_RefreshRecommondPage(isRefesh: false);
		}
		else if (Model.CurrSelectPage == 1)
		{
			FlushData_RefreshGiftPackPage();
		}
		else
		{
			FlushData_RefreshRechargePage();
		}
	}

	private void FlushData_RefreshRecommondPage(bool isRefesh = true)
	{
		if (isRefesh)
		{
			Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshRecommondPage>()?.Invoke();
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Mall_InitRecommondPage>()?.Invoke();
		}
	}

	private void FlushData_RefreshGiftPackPage()
	{
		List<CSV_shopType> shopTypeList = ctrl_Shop.GetShopTypeList(ShopType.Mall);
		Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshGiftPackPage>()?.Invoke(shopTypeList);
	}

	private void FlushData_RefreshRechargePage()
	{
		List<CSV_shopPay> allRechargeItemData = GetAllRechargeItemData();
		List<int> firstRechargeList = ctrl_Shop.GetFirstRechargeList();
		Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshRechargePage>()?.Invoke(allRechargeItemData, firstRechargeList);
	}

	public List<int> GetMallTopMoney()
	{
		return new List<int> { 1, 5 };
	}

	public List<CSV_shopPay> GetAllRechargeItemData()
	{
		List<CSV_shopPay> list = new List<CSV_shopPay>();
		List<CSV_shopPay> all_shopPay = ClientCsvCacheSystem.GetAll_shopPay();
		for (int i = 0; i < all_shopPay.Count; i++)
		{
			if (all_shopPay.get_Item(i).type == 1)
			{
				list.Add(all_shopPay.get_Item(i));
			}
		}
		return list;
	}
}

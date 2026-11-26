using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI;

public class MonthCardLuaWrapper
{
	public static void ActiveMonthCard(int day)
	{
		int purchaseSdkId = TDMallGameExtend.intVal(TDMallGameTable.GetData("MONTHLY_CADR_PURCHASE_SDK_ID"));
		StoreManager.GetStore<ShopStore>().BuyNoneMallPurchaseGoods(purchaseSdkId, "montlyCard", 1, () =>
		{
			StoreManager.GetStore<MonthCardStore>().ActiveMonthCard();
		});
	}

	public static void ReqGetMonthCardReward()
	{
		StoreManager.GetStore<MonthCardStore>().ReqMonthlyCardReward(null);
	}

	public static void GetHasMonthCard()
	{
		StoreManager.GetStore<MonthCardStore>().GetHasMonthCard();
	}

	public static void GetHasOpenedMonthCardPage()
	{
		StoreManager.GetStore<MonthCardStore>().GetHasOpenedMonthCardPage();
	}
}

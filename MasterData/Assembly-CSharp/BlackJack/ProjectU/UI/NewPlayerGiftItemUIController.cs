using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class NewPlayerGiftItemUIController : ScrollItemBaseUIController
{
	public Action<StoreGiftWareItem> ActionOnGiftItemClick;

	private NewPlayerGiftWareItem m_giftWareItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_rdComp;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_giftWareItem = GameObjectUtility.AddControllerToGameObject<NewPlayerGiftWareItem>(gameObject);
		m_giftWareItem.BuyOperation = OnBuyGiftGoods;
	}

	public void FillInfo(GiftWareItemData p1)
	{
		m_giftWareItem.FillItem(p1);
		int num = (p1.IsFixStoreItem ? p1.ItemGold.itemfix.Cfg.ID : p1.ItemCfg.ID);
		m_rdComp.mDynamicParams.Clear();
		m_rdComp.mDynamicParams.Add(num.ToString());
		m_rdComp.mDynamicParams.Add(p1.IsFixStoreItem ? "free" : "pay");
		m_rdComp._0024nPb();
		int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		if (p1.IsFixStoreItem)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1.ItemGold.itemfix.Cfg.ID);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1.ItemGold.itemfix.Cfg.ID, dayOfYear);
		}
		else if (p1.ItemCfg.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, p1.ItemCfg.ID);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, p1.ItemCfg.ID, dayOfYear);
		}
	}

	private void OnBuyGiftGoods(StoreGiftWareItem p1)
	{
		if (ActionOnGiftItemClick != null)
		{
			ActionOnGiftItemClick(p1);
		}
	}
}

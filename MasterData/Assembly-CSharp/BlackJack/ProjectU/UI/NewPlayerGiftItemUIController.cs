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

	public void FillInfo(GiftWareItemData _1)
	{
		m_giftWareItem.FillItem(_1);
		int num = (_1.IsFixStoreItem ? _1.ItemGold.itemfix.Cfg.ID : _1.ItemCfg.ID);
		m_rdComp.mDynamicParams.Clear();
		m_rdComp.mDynamicParams.Add(num.ToString());
		m_rdComp.mDynamicParams.Add(_1.IsFixStoreItem ? "free" : "pay");
		m_rdComp._0024cpb();
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		if (_1.IsFixStoreItem)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, _1.ItemGold.itemfix.Cfg.ID);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, _1.ItemGold.itemfix.Cfg.ID, dayOfYear);
		}
		else if (_1.ItemCfg.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, _1.ItemCfg.ID);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, _1.ItemCfg.ID, dayOfYear);
		}
	}

	private void OnBuyGiftGoods(StoreGiftWareItem _1)
	{
		if (ActionOnGiftItemClick != null)
		{
			ActionOnGiftItemClick(_1);
		}
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewPlayerGiftWareItem : StoreGiftWareItem
{
	[AutoBind("./TimeRemainText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeRemain;

	public override void ShowSurplus(GiftWareItemData p1)
	{
		if (p1.HasEndSaleTime && !p1.SellOut)
		{
			m_timeRemain.SetActiveSafely(p2: true);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
			text = (p1.EndSaleTime - PlayerContext.GetCurrServerTime()).Days + 1 + text;
			string p2 = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), text);
			m_timeRemain.SetTextSafely(p2);
		}
		else
		{
			m_timeRemain.SetActiveSafely(p2: false);
		}
		if (p1.IsFixStoreItem && p1.IsNewPlayerLimitGift && PlayerContext.GamePlayer._0024wjD() < p1.PlayerBuyMinLevel)
		{
			m_commonUIState.SetToUIStateExtra("GreyFree");
		}
	}

	protected override void UpdateNewState(GiftWareItemData p1)
	{
		int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, p1.ItemCfg.ID, out var _) && p1.ItemCfg.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, p1.ItemCfg.ID);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, p1.ItemCfg.ID, dayOfYear);
		}
	}

	protected override void UpdateNewState(GoldWareItemData p1)
	{
		int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1.itemfix.Cfg.ID, out var _))
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1.itemfix.Cfg.ID);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, p1.itemfix.Cfg.ID, dayOfYear);
		}
	}
}

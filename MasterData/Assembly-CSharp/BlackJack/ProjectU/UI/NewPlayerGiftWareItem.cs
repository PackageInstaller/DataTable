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

	public override void ShowSurplus(GiftWareItemData _1)
	{
		if (_1.HasEndSaleTime && !_1.SellOut)
		{
			m_timeRemain.SetActiveSafely(_1: true);
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
			text = (_1.EndSaleTime - PlayerContext.GetCurrServerTime()).Days + 1 + text;
			string text2 = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), text);
			m_timeRemain.SetTextSafely(text2);
		}
		else
		{
			m_timeRemain.SetActiveSafely(_1: false);
		}
		if (_1.IsFixStoreItem && _1.IsNewPlayerLimitGift && PlayerContext.GamePlayer._0024VdD() < _1.PlayerBuyMinLevel)
		{
			m_commonUIState.SetToUIStateExtra("GreyFree");
		}
	}

	protected override void UpdateNewState(GiftWareItemData _1)
	{
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		if (!GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, _1.ItemCfg.ID, out var _) && _1.ItemCfg.SpecialRedPoint != SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, _1.ItemCfg.ID);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, _1.ItemCfg.ID, dayOfYear);
		}
	}

	protected override void UpdateNewState(GoldWareItemData _1)
	{
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		if (!GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, _1.itemfix.Cfg.ID, out var _))
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, _1.itemfix.Cfg.ID);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, _1.itemfix.Cfg.ID, dayOfYear);
		}
	}
}

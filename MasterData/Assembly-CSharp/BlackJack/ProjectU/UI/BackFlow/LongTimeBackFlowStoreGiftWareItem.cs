using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LongTimeBackFlowStoreGiftWareItem : StoreGiftWareItem
{
	[AutoBind("./TimeRemainText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeRemain;

	public override void ShowSurplus(GiftWareItemData _1)
	{
		if (_1.HasEndSaleTime)
		{
			m_timeRemain.SetActiveSafely(_1: true);
			string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Day);
			text = (_1.EndSaleTime - PlayerContext.GetCurrServerTime()).Days + 1 + text;
			string text2 = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), text);
			m_timeRemain.SetTextSafely(text2);
		}
		else
		{
			m_timeRemain.SetActiveSafely(_1: false);
		}
	}
}

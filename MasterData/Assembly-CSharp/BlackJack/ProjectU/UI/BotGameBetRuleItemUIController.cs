using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetRuleItemUIController : UIControllerBase
{
	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./NumState/RankValue", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankValue;

	[AutoBind("./Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coefficient;

	public void FillInfo(ConfigDataBotGameBotDistributeInfo p1)
	{
		if (p1 != null && p1.RankRange.Count >= 2)
		{
			int num = p1.RankRange.get_Item(0);
			int num2 = p1.RankRange.get_Item(1);
			if (num == num2 && num < 4)
			{
				m_rankState.SetToUIStateExtra(num switch
				{
					3 => "Third", 
					2 => "Second", 
					1 => "First", 
					_ => "Other", 
				});
			}
			else
			{
				m_rankState.SetToUIStateExtra("Other");
			}
			string p2 = ((num == num2) ? num.ToString() : string.Format(StringTableId.StringTableId_RankRangeFromTo.GetString(), num, num2));
			m_rankValue.SetTextSafely(p2);
			m_coefficient.SetTextSafely(p1.Rate);
		}
	}
}

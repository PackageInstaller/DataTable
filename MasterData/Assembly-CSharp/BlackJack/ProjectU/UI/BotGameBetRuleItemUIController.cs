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

	public void FillInfo(ConfigDataBotGameBotDistributeInfo _1)
	{
		if (_1 != null && _1.RankRange.Count >= 2)
		{
			int num = _1.RankRange.get_Item(0);
			int num2 = _1.RankRange.get_Item(1);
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
			string text = ((num == num2) ? num.ToString() : string.Format(StringTableId.StringTableId_RankRangeFromTo.GetString(), num, num2));
			m_rankValue.SetTextSafely(text);
			m_coefficient.SetTextSafely(_1.Rate);
		}
	}
}

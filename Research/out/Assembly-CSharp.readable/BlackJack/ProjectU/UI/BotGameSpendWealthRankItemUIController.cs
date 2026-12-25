using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameSpendWealthRankItemUIController : BotGameBetRankItemUIControllerBase
{
	[AutoBind("./Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scrollText;

	public void UpdateItem(int p1, RankingListPlayerInfo p2)
	{
		UpdateBaseInfo(p1, p2);
		m_scrollText.SetTextSafely(p2.Score);
	}
}

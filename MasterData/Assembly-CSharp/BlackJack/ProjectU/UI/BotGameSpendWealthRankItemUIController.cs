using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameSpendWealthRankItemUIController : BotGameBetRankItemUIControllerBase
{
	[AutoBind("./Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scrollText;

	public void UpdateItem(int _1, RankingListPlayerInfo _1)
	{
		UpdateBaseInfo(_1, _1);
		m_scrollText.SetTextSafely(_1.Score);
	}
}

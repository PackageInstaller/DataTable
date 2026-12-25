using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBringWealthRankItemUIController : BotGameBetRankItemUIControllerBase
{
	[AutoBind("./Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scrollText;

	[AutoBind("./Record/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleRankText;

	[AutoBind("./Record", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleRankStateCtrl;

	public void UpdateItem(int p1, RankingListPlayerInfo p2, int p3)
	{
		UpdateBaseInfo(p1, p2);
		m_scrollText.SetTextSafely(p2.Score);
		m_battleRankStateCtrl.SetToUIStateExtra((p3 > 0) ? "Normal" : "None");
		m_battleRankText.SetTextSafely($"榜{p3}");
	}
}

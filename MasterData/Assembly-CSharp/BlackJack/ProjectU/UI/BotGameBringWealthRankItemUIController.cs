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

	public void UpdateItem(int _1, RankingListPlayerInfo _1, int _1)
	{
		UpdateBaseInfo(_1, _1);
		m_scrollText.SetTextSafely(_1.Score);
		m_battleRankStateCtrl.SetToUIStateExtra((_1 > 0) ? "Normal" : "None");
		m_battleRankText.SetTextSafely($"榜{_1}");
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultTianDiZhanJiActorScoreUIController : UIControllerBase
{
	[AutoBind("./TurnText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_turnText;

	[AutoBind("./ScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText;

	public void UpdateView(int p1, int p2)
	{
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_TianDiZhanJiChallengeRecordTurn);
		string singleChineseNumber = UIUtility.GetSingleChineseNumber(p1);
		m_turnText.text = string.Format(format, singleChineseNumber);
		m_scoreText.text = p2.ToString();
	}
}

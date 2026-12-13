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

	public void UpdateView(int _1, int _1)
	{
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TianDiZhanJiChallengeRecordTurn);
		string singleChineseNumber = UIUtility.GetSingleChineseNumber(_1);
		m_turnText.text = string.Format(format, singleChineseNumber);
		m_scoreText.text = _1.ToString();
	}
}

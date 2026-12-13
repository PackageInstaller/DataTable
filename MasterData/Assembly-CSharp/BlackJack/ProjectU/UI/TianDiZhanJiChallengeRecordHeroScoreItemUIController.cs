using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeRecordHeroScoreItemUIController : UIControllerBase
{
	[AutoBind("./RoundText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./ScoreNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int _1, int _1)
	{
		m_roundText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TianDiZhanJiChallengeRecordTurn), UIUtility.GetSingleChineseNumber(_1 + 1));
		m_scoreText.text = _1.ToString();
	}
}

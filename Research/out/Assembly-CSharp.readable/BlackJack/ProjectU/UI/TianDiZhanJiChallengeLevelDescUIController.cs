using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeLevelDescUIController : UIControllerBase
{
	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int p1)
	{
		m_levelText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TianDiZhanJiChallengeLevelDesc), p1.ToString());
		int num = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(p1).ScoreMulti / 100;
		m_scoreText.text = $"+{num}%";
	}
}

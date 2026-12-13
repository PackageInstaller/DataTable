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

	public void RefreshView(int _1)
	{
		m_levelText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TianDiZhanJiChallengeLevelDesc), _1.ToString());
		int num = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(_1).ScoreMulti / 100;
		m_scoreText.text = $"+{num}%";
	}
}

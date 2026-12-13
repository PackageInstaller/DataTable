using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeAffixDescItemUIController : UIControllerBase
{
	[AutoBind("./TopLayout/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TopLayout/ScoreNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int _1)
	{
		ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(_1);
		int num = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(_1).ScoreMulti / 100;
		m_scoreText.text = $"+{num}%";
		m_descText.text = ConfigDataUtils._0024MGb(configDataAffixInfo.DescStrKey);
		m_nameText.text = ConfigDataUtils._0024MGb(configDataAffixInfo.NameStrKey);
	}
}

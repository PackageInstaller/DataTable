using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InBattleAffixItemUIController : UIControllerBase
{
	public int m_affixId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	public void Show(int p1, int p2, bool p3, bool p4 = true)
	{
		m_valueText.text = BuddhaHelper._0024AoB(p1, p2).ToString();
		string p5 = (p3 ? "Help" : "Hard");
		if (!m_stateCtrl.CheckCurrentUIState(p5))
		{
			m_stateCtrl.SetToUIStateExtra(p5, p2: false, p3: false);
		}
		if (m_affixId != p2)
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
			if (configDataBuddhaAffixInfo != null)
			{
				m_affixId = p2;
				m_descText.text = ConfigDataUtils._0024Shb(configDataBuddhaAffixInfo.BuddhaAffixInfoStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataBuddhaAffixInfo.Icon);
			}
		}
	}
}

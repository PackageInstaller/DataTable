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

	public void Show(int _1, int _1, bool _1, bool _1 = true)
	{
		m_valueText.text = BuddhaHelper._0024tmB(_1, _1).ToString();
		string text = (_1 ? "Help" : "Hard");
		if (!m_stateCtrl.CheckCurrentUIState(text))
		{
			m_stateCtrl.SetToUIStateExtra(text, false, false);
		}
		if (m_affixId != _1)
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
			if (configDataBuddhaAffixInfo != null)
			{
				m_affixId = _1;
				m_descText.text = ConfigDataUtils._0024kGb(configDataBuddhaAffixInfo.BuddhaAffixInfoStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataBuddhaAffixInfo.Icon);
			}
		}
	}
}

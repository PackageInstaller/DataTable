using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeBattleTeamHeroUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	public void UpdateView(CharSimpleInfo _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "SP" : "Normal");
		UIUtility.SetSmallHeadIconWithCharSimpleInfo(m_charImage, m_rarityImage, _1);
	}
}

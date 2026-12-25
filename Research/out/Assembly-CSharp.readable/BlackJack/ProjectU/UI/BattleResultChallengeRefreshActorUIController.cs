using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultChallengeRefreshActorUIController : UIControllerBase
{
	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	public void UpdateView(int p1)
	{
		UIUtility.SetSmallHeadIcon(m_charImage, m_rarityImage, p1);
	}
}

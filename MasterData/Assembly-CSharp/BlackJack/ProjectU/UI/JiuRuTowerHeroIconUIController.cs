using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerHeroIconUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgIcon;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIconImage;

	public virtual void UpdateHeroIcon(int p1, bool p2 = true)
	{
		if (p2)
		{
			UIUtility.SetSmallHeadIcon(m_heroIconImage, m_bgIcon, p1);
		}
		else
		{
			UIUtility.SetSmallHeadIconWithoutSkin(m_heroIconImage, m_bgIcon, p1);
		}
	}

	public virtual void UpdateHeroIcon(CharSimpleInfo p1)
	{
		UIUtility.SetSmallHeadIconWithCharSimpleInfo(m_heroIconImage, m_bgIcon, p1);
	}
}

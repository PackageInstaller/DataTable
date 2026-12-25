using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SimpleHeroIconUIController : UIControllerBase
{
	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyImage;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgIcon;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIconImage;

	public void UpdateHeroIcon(int p1, bool p2 = false)
	{
		UpdateEmptyIcon(p1: false);
		if (p2)
		{
			UIUtility.SetSmallHeadIcon(m_heroIconImage, m_bgIcon, p1);
		}
		else
		{
			UIUtility.SetSmallHeadIconWithoutSkin(m_heroIconImage, m_bgIcon, p1);
		}
	}

	public void UpdateEmptyIcon(bool p1 = true)
	{
		m_emptyImage.SetActiveSafely(p1);
		m_bgIcon.SetActiveSafely(!p1);
		m_heroIconImage.SetActiveSafely(!p1);
	}
}

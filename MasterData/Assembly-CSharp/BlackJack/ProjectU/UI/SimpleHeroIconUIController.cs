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

	public void UpdateHeroIcon(int _1, bool _1 = false)
	{
		UpdateEmptyIcon(_1: false);
		if (_1)
		{
			UIUtility.SetSmallHeadIcon(m_heroIconImage, m_bgIcon, _1);
		}
		else
		{
			UIUtility.SetSmallHeadIconWithoutSkin(m_heroIconImage, m_bgIcon, _1);
		}
	}

	public void UpdateEmptyIcon(bool _1 = true)
	{
		m_emptyImage.SetActiveSafely(_1);
		m_bgIcon.SetActiveSafely(!_1);
		m_heroIconImage.SetActiveSafely(!_1);
	}
}

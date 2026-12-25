using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankUICharTipController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./JiYiGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spTag;

	public void UpdatePanel(CharSimpleInfo p1, bool p2)
	{
		m_spTag.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			UIUtility.SetSmallHeadIcon(m_iconImage, m_rarityImage, p1.CharId, p4: false, p1.Star, p1.SkinId);
			m_spTag.SetActiveSafely(p2);
		}
	}
}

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

	public void UpdatePanel(CharSimpleInfo _1, bool _1)
	{
		m_spTag.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			UIUtility.SetSmallHeadIcon(m_iconImage, m_rarityImage, _1.CharId, _1: false, _1.Star, _1.SkinId);
			m_spTag.SetActiveSafely(_1);
		}
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallHeroIconUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rect;

	[AutoBind("./SSRImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgIcon;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIconImage;

	public void UpdateHeroIcon(int p1)
	{
		m_rect.localPosition = Vector3.zero;
		gameObject.SetActiveSafely(p2: true);
		UIUtility.SetSmallHeadIconWithoutSkin(m_heroIconImage, m_bgIcon, p1);
	}

	public void UpdateEmptyIcon()
	{
		gameObject.SetActiveSafely(p2: false);
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerHeroIconWithEmptyUIController : JiuRuTowerHeroIconUIController
{
	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyImage;

	public override void UpdateHeroIcon(int p1, bool p2 = true)
	{
		UpdateEmptyIcon(p1: false);
		base.UpdateHeroIcon(p1);
	}

	public void UpdateEmptyIcon(bool p1 = true)
	{
		m_emptyImage.SetActiveSafely(p1);
		m_bgIcon.SetActiveSafely(!p1);
		m_heroIconImage.SetActiveSafely(!p1);
	}
}

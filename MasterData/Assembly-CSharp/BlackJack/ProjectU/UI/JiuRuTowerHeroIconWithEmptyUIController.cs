using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerHeroIconWithEmptyUIController : JiuRuTowerHeroIconUIController
{
	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyImage;

	public override void UpdateHeroIcon(int _1, bool _1 = true)
	{
		UpdateEmptyIcon(_1: false);
		base.UpdateHeroIcon(_1);
	}

	public void UpdateEmptyIcon(bool _1 = true)
	{
		m_emptyImage.SetActiveSafely(_1);
		m_bgIcon.SetActiveSafely(!_1);
		m_heroIconImage.SetActiveSafely(!_1);
	}
}

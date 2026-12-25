using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpAssistHeroUIController : UIControllerBase
{
	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroBgImage;

	public void FillInfo(int p1)
	{
		UIUtility.SetSmallHeadIcon(m_heroImage, m_heroBgImage, p1, p4: false);
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleReportActorItem : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	public void RefreshUI(int p1)
	{
		UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, p1);
	}

	public void SetEmpty()
	{
		m_mainUIState.SetToUIStateExtra("UnSelect", p2: true);
	}
}

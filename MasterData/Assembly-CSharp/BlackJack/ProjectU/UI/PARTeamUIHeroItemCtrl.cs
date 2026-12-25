using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PARTeamUIHeroItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	public void UpdateView(int p1)
	{
		m_stateCtrl.SetToUIStateExtra((p1 == 0) ? "UnSelect" : "Select");
		if (p1 > 0)
		{
			UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, p1, p4: false);
		}
	}
}

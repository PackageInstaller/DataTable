using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class KillEffectBottomSlotUI : UIControllerBase
{
	public int m_charId;

	public bool m_selected;

	public int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_emptyImage;

	[AutoBind("./Selected", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	public void RefreshUI(int p1, int p2, bool p3)
	{
		m_charId = p1;
		m_index = p2;
		SetSelect(p3);
		if (p1 == 0)
		{
			m_emptyImage.SetActiveSafely(p2: true);
			m_heroImage.SetActiveSafely(p2: false);
			m_qualityImage.SetActiveSafely(p2: false);
		}
		else
		{
			m_emptyImage.SetActiveSafely(p2: false);
			m_heroImage.SetActiveSafely(p2: true);
			m_qualityImage.SetActiveSafely(p2: true);
			UIUtility.SetSmallHeadIcon(m_heroImage, m_qualityImage, p1);
		}
	}

	public void SetSelect(bool p1)
	{
		m_selected = p1;
		m_selectedImage.SetActiveSafely(p1);
	}
}

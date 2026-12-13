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

	public void RefreshUI(int _1, int _1, bool _1)
	{
		m_charId = _1;
		m_index = _1;
		SetSelect(_1);
		if (_1 == 0)
		{
			m_emptyImage.SetActiveSafely(_1: true);
			m_heroImage.SetActiveSafely(_1: false);
			m_qualityImage.SetActiveSafely(_1: false);
		}
		else
		{
			m_emptyImage.SetActiveSafely(_1: false);
			m_heroImage.SetActiveSafely(_1: true);
			m_qualityImage.SetActiveSafely(_1: true);
			UIUtility.SetSmallHeadIcon(m_heroImage, m_qualityImage, _1);
		}
	}

	public void SetSelect(bool _1)
	{
		m_selected = _1;
		m_selectedImage.SetActiveSafely(_1);
	}
}

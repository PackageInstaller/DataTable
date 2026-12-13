using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildHeroEquipLeftPanelItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonEx;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectedUIStateController;

	[AutoBind("./Detail/HeadGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalOrEmptyCommonUIStateController;

	[AutoBind("./Detail/HeadGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/HeadGroup/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIconImage;

	public void UpdateItem(StaticActor _1)
	{
		if (_1 != null)
		{
			m_normalOrEmptyCommonUIStateController.SetToUIStateExtra("Normal");
			UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityImage, _1._0024MIC());
		}
		else
		{
			m_normalOrEmptyCommonUIStateController.SetToUIStateExtra("Empty");
		}
	}

	public void SetToSelected(bool _1)
	{
		m_selectedUIStateController.SetToUIStateExtra(_1 ? "Select" : "Unselect");
	}
}

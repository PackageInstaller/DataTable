using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorAccessoriesItemUI : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityUIState;

	public void RefreshUI()
	{
	}
}

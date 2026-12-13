using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringFavorabilityRewardUI : UIControllerBase
{
	public int m_charId;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	public void RefreshUI(int _1)
	{
		m_charId = _1;
	}
}

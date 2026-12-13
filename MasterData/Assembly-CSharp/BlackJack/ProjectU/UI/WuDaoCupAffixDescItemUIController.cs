using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupAffixDescItemUIController : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./DetailText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	public void UpdateItem(ConfigDataWuDaoCupAffixInfo _1)
	{
		m_titleText.SetTextSafely((_1 != null) ? _1.Name : string.Empty);
		m_descText.SetTextSafely((_1 != null) ? _1.Desc : string.Empty);
	}
}

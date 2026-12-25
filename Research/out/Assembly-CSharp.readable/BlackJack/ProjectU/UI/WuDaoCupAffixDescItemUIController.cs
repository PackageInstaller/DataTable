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

	public void UpdateItem(ConfigDataWuDaoCupAffixInfo p1)
	{
		m_titleText.SetTextSafely((p1 != null) ? p1.Name : string.Empty);
		m_descText.SetTextSafely((p1 != null) ? p1.Desc : string.Empty);
	}
}

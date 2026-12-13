using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuildingDescUIController : UIControllerBase
{
	[AutoBind("./TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	public void Refresh(ConfigDataHomeBuildingDescInfo _1)
	{
		m_titleText.text = ConfigDataUtils._0024kGb(_1.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(_1.DescriptionStrKey);
	}
}

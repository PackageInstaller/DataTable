using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeRecipeItemPropUIController : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	public void ShowView(int _1, int _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(_1);
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ExtraAddition);
		m_titleText.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey) + text + ":";
		m_valueText.text = CharacterUtil.GetPropertyValueById(_1, _1);
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulPropItemMod : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgProp;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValueMod;

	public void ShowProp(PropertiesId p1, int p2, int p3)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_title.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, p1);
		if (p2 <= 0)
		{
			m_itemState.SetToUIStateExtra("New");
			m_txtValueMod.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p3);
		}
		else if (p3 > p2)
		{
			m_itemState.SetToUIStateExtra("Add");
			m_txtValueMod.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p3 - p2);
		}
		else
		{
			m_itemState.SetToUIStateExtra("Reduce");
			m_txtValueMod.text = CharacterUtil.GetPropertyValueById((int)p1, p3 - p2);
		}
	}
}

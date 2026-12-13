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

	public void ShowProp(PropertiesId _1, int _1, int _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_title.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, _1);
		if (_1 <= 0)
		{
			m_itemState.SetToUIStateExtra("New");
			m_txtValueMod.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		}
		else if (_1 > _1)
		{
			m_itemState.SetToUIStateExtra("Add");
			m_txtValueMod.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1 - _1);
		}
		else
		{
			m_itemState.SetToUIStateExtra("Reduce");
			m_txtValueMod.text = CharacterUtil.GetPropertyValueById((int)_1, _1 - _1);
		}
	}
}

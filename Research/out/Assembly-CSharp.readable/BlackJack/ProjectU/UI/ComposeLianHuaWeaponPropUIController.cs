using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeLianHuaWeaponPropUIController : UIControllerBase
{
	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_addValueText1;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_addValueText2;

	[AutoBind("./ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_arrowImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage;

	public void ShowProp(bool p1, PropertiesId p2, int p3, int p4)
	{
		if (p1)
		{
			gameObject.SetActiveSafely(p2: true);
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p2);
			m_addValueText1.text = CharacterUtil.GetPropertyValueById((int)p2, p3);
			m_addValueText2.text = CharacterUtil.GetPropertyValueById((int)p2, p4);
			m_titleText.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
			UIUtility.SetCharacterPropImg(m_iconImage, p2);
		}
		else
		{
			gameObject.SetActiveSafely(p2: false);
		}
	}
}

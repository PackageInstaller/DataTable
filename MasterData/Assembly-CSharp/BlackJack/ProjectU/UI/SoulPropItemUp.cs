using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulPropItemUp : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgProp;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sucValuePre;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sucValueNext;

	public void ShowProp(PropertiesId p1, int p2, int p3)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_title.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, p1);
		m_sucValuePre.text = CharacterUtil.GetPropertyValueById((int)p1, p2);
		m_sucValueNext.text = CharacterUtil.GetPropertyValueById((int)p1, p3);
	}
}

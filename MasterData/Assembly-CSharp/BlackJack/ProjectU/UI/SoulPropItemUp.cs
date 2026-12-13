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

	public void ShowProp(PropertiesId _1, int _1, int _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_title.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, _1);
		m_sucValuePre.text = CharacterUtil.GetPropertyValueById((int)_1, _1);
		m_sucValueNext.text = CharacterUtil.GetPropertyValueById((int)_1, _1);
	}
}

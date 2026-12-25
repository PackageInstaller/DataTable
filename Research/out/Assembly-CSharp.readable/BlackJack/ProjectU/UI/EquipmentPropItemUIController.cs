using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class EquipmentPropItemUIController : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propImg;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propNumText;

	public void ShowProp(PropertiesId p1, int p2)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterEquiptPropUIController , get conf error !");
			return;
		}
		m_propText.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		m_propNumText.text = CharacterUtil.GetPropertyValueById((int)p1, p2);
		UIUtility.SetCharacterPropImg(m_propImg, p1);
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactQuestPropItemUIController : UIControllerBase
{
	public static Color32 colGreen = new Color32(28, 160, 32, byte.MaxValue);

	public static Color32 colRed = Color.red;

	[AutoBind("./AddValueText1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_addValueText1;

	[AutoBind("./AddValueText2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_addValueText2;

	[AutoBind("./ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_arrowImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage;

	public void ShowProp(bool _1, PropertiesId _1, int _1, int _1, bool _1)
	{
		if (_1)
		{
			gameObject.SetActiveSafely(_1: true);
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
			m_addValueText1.text = CharacterUtil.GetPropertyValueById((int)_1, _1);
			m_addValueText2.text = CharacterUtil.GetPropertyValueById((int)_1, _1);
			m_addValueText2.color = ((_1 > _1) ? colRed : colGreen);
			m_titleText.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
			UIUtility.SetCharacterPropImg(m_iconImage, _1);
			m_arrowImage.SetActiveSafely(_1);
			m_addValueText2.SetActiveSafely(_1);
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
		}
	}
}

using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouGrowRateItemCtrl : UIControllerBase
{
	[AutoBind("./IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public void ShowProp(PropertiesId _1, int _1)
	{
		gameObject.SetActiveSafely(_1: true);
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)_1, _1);
		m_numText.text = propertyValueById;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataPropertiesInfo.SmallIconImage);
			m_titleText.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		}
	}
}

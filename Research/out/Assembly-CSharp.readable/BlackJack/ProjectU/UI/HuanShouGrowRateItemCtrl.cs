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

	public void ShowProp(PropertiesId p1, int p2)
	{
		gameObject.SetActiveSafely(p2: true);
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)p1, p2);
		m_numText.text = propertyValueById;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		if (configDataPropertiesInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataPropertiesInfo.SmallIconImage);
			m_titleText.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		}
	}
}

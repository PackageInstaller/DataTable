using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropGrowthUIController : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_labelText;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_addValueText;

	public void UpdatePropGrowthInfo(SoulStonePackGrowthUIController.PropGrowth _1)
	{
		CommonPropertyInfo propInfo = _1.m_propInfo;
		UIUtility.SetCharacterPropImg(m_iconImage, propInfo.Id);
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPropertiesInfo((int)propInfo.Id);
		m_labelText.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		m_addValueText.text = "+" + CharacterUtil.GetPropertyValueById((int)propInfo.Id, (int)(long)_1.m_growCoefficient);
	}
}

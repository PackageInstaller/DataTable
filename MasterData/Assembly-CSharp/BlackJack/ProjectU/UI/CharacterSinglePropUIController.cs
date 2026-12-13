using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSinglePropUIController : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeText;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeNumText;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeAddNumText;

	[AutoBind("./Symbol", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_symbolText;

	[AutoBind("./IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_iconImage;

	public void UpdateAttributeItem(PropertiesId _1, CharSimpleInfo _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharId);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		m_attributeText.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		string text = "0";
		int num = 0;
		Property property = _1.Property;
		switch (_1)
		{
		case PropertiesId.PropertiesId_HpMax_F:
			text = property.HpMaxBase.ToString();
			num = property.HpMax - property.HpMaxBase;
			break;
		case PropertiesId.PropertiesId_Attack_F:
			text = property.AttackBase.ToString();
			num = property.Attack - property.AttackBase;
			break;
		case PropertiesId.PropertiesId_PhysicDefend_F:
			text = property.PhysicDefendBase.ToString();
			num = property.PhysicDefend - property.PhysicDefendBase;
			break;
		case PropertiesId.PropertiesId_Spirit_F:
			text = property.SpiritBase.ToString();
			num = property.Spirit - property.SpiritBase;
			break;
		case PropertiesId.PropertiesId_MagicDefend_F:
			text = property.MagicDefendBase.ToString();
			num = property.MagicDefend - property.MagicDefendBase;
			break;
		case PropertiesId.PropertiesId_CriticalRate_F:
		{
			int num2 = property.CriticalRateBase / 10;
			int num3 = property.CriticalRate / 10 - property.CriticalRateBase / 10;
			text = $"{num2}";
			num = num3;
			break;
		}
		}
		m_attributeNumText.text = text;
		m_attributeAddNumText.text = num.ToString();
		m_attributeAddNumText.SetActiveSafely(num != 0);
		m_symbolText.SetActiveSafely(num != 0);
		CharPropertyQuality charQualityInfo = CharacterUtil.GetCharQualityInfo(configDataCharacterBaseInfo, (int)_1);
		m_propText.text = CharacterUtil.GetCharQualityStr(charQualityInfo);
		m_iconImage.SetToUIStateExtra((charQualityInfo == CharPropertyQuality.CharPropertyQuality_A) ? "Jia" : "Other");
	}
}

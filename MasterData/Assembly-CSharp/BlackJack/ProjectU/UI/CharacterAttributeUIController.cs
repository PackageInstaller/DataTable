using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAttributeUIController : UIControllerBase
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

	public void UpdateAttributeItem(PropertiesId _1, IStaticActor _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1._0024MIC());
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		m_attributeText.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		string text = "0";
		int num = 0;
		switch (_1)
		{
		case PropertiesId.PropertiesId_HpMax_F:
			text = ((int)(long)_1._0024zNC()).ToString();
			num = (int)(long)(_1._0024WoC() - _1._0024zNC());
			break;
		case PropertiesId.PropertiesId_Attack_F:
			text = ((int)(long)_1._0024ZNC()).ToString();
			num = (int)(long)(_1.GetAttack() - _1._0024ZNC());
			break;
		case PropertiesId.PropertiesId_PhysicDefend_F:
			text = ((int)(long)_1._0024aoC()).ToString();
			num = (int)(long)(_1._0024SfC() - _1._0024aoC());
			break;
		case PropertiesId.PropertiesId_Spirit_F:
			text = ((int)(long)_1._0024AoC()).ToString();
			num = (int)(long)(_1.GetSpirit() - _1._0024AoC());
			break;
		case PropertiesId.PropertiesId_MagicDefend_F:
			text = ((int)(long)_1._0024boC()).ToString();
			num = (int)(long)(_1._0024TfC() - _1._0024boC());
			break;
		case PropertiesId.PropertiesId_CriticalRate_F:
		{
			int num2 = Mathf.RoundToInt((float)_1._0024BoC() / 10f);
			int num3 = _1._0024BUb() - num2;
			text = $"{num2}";
			num = num3;
			break;
		}
		}
		num = ((num > 0) ? num : 0);
		m_attributeNumText.text = text;
		m_attributeAddNumText.text = num.ToString();
		m_attributeAddNumText.SetActiveSafely(num != 0);
		m_symbolText.SetActiveSafely(num != 0);
		m_propText.SetActiveSafely(_1: true);
		m_iconImage.SetActiveSafely(_1: true);
		CharPropertyQuality charQualityInfo = CharacterUtil.GetCharQualityInfo(_1._0024MIC(), (int)_1);
		m_propText.text = CharacterUtil.GetCharQualityStr(charQualityInfo);
		m_iconImage.SetToUIStateExtra((charQualityInfo == CharPropertyQuality.CharPropertyQuality_A) ? "Jia" : "Other");
	}

	public void UpdateAttributeItem(PropertiesId _1, int _1)
	{
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(_1);
		string text = "0";
		foreach (CommonPropertyInfo properties in configDataCharPropertiesTemplate.PropertiesList)
		{
			if (properties.Id == _1)
			{
				text = ((PropertiesId.PropertiesId_CriticalRateBase_S == properties.Id) ? (properties.Value / 10).ToString() : properties.Value.ToString());
			}
		}
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_attributeText.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		m_attributeNumText.text = text;
		m_attributeAddNumText.SetActiveSafely(_1: false);
		m_symbolText.SetActiveSafely(_1: false);
		m_propText.SetActiveSafely(_1: false);
		m_iconImage.SetActiveSafely(_1: false);
	}
}

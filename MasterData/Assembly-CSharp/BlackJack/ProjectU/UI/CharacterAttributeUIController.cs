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

	public void UpdateAttributeItem(PropertiesId p1, IStaticActor p2)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p2._0024IJC());
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		m_attributeText.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		string text = "0";
		int num = 0;
		switch (p1)
		{
		case PropertiesId.PropertiesId_HpMax_F:
			text = ((int)(long)p2._0024XOC()).ToString();
			num = (int)(long)(p2._0024vpC() - p2._0024XOC());
			break;
		case PropertiesId.PropertiesId_Attack_F:
			text = ((int)(long)p2._0024yOC()).ToString();
			num = (int)(long)(p2.GetAttack() - p2._0024yOC());
			break;
		case PropertiesId.PropertiesId_PhysicDefend_F:
			text = ((int)(long)p2._0024YOC()).ToString();
			num = (int)(long)(p2._0024ogC() - p2._0024YOC());
			break;
		case PropertiesId.PropertiesId_Spirit_F:
			text = ((int)(long)p2._0024zOC()).ToString();
			num = (int)(long)(p2.GetSpirit() - p2._0024zOC());
			break;
		case PropertiesId.PropertiesId_MagicDefend_F:
			text = ((int)(long)p2._0024ZOC()).ToString();
			num = (int)(long)(p2._0024pgC() - p2._0024ZOC());
			break;
		case PropertiesId.PropertiesId_CriticalRate_F:
		{
			int num2 = Mathf.RoundToInt((float)p2._0024apC() / 10f);
			int num3 = p2._0024jvb() - num2;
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
		m_propText.SetActiveSafely(p2: true);
		m_iconImage.SetActiveSafely(p2: true);
		CharPropertyQuality charQualityInfo = CharacterUtil.GetCharQualityInfo(p2._0024IJC(), (int)p1);
		m_propText.text = CharacterUtil.GetCharQualityStr(charQualityInfo);
		m_iconImage.SetToUIStateExtra((charQualityInfo == CharPropertyQuality.CharPropertyQuality_A) ? "Jia" : "Other");
	}

	public void UpdateAttributeItem(PropertiesId p1, int p2)
	{
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(p2);
		string text = "0";
		foreach (CommonPropertyInfo properties in configDataCharPropertiesTemplate.PropertiesList)
		{
			if (properties.Id == p1)
			{
				text = ((PropertiesId.PropertiesId_CriticalRateBase_S == properties.Id) ? (properties.Value / 10).ToString() : properties.Value.ToString());
			}
		}
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_attributeText.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		m_attributeNumText.text = text;
		m_attributeAddNumText.SetActiveSafely(p2: false);
		m_symbolText.SetActiveSafely(p2: false);
		m_propText.SetActiveSafely(p2: false);
		m_iconImage.SetActiveSafely(p2: false);
	}
}

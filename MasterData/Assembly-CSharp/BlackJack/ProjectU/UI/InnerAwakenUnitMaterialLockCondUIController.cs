using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenUnitMaterialLockCondUIController : MonoBehaviour
{
	public Image m_icon;

	public Text m_descTxt;

	public Text m_valueTxt;

	public CommonUIStateController m_colorStateCtrl;

	public CommonUIStateController m_styleStateCtrl;

	private void Awake()
	{
		m_icon = transform.Find("IconDummy").GetComponent<Image>();
		m_descTxt = transform.Find("LvNum/DescText").GetComponent<Text>();
		m_valueTxt = transform.Find("LvNum/Text").GetComponent<Text>();
		m_colorStateCtrl = transform.Find("LvNum").GetComponent<CommonUIStateController>();
		m_styleStateCtrl = transform.GetComponent<CommonUIStateController>();
	}

	public void UpdateView(PropertiesId p1, int p2, int p3)
	{
		m_colorStateCtrl.SetToUIStateExtra((p3 >= p2) ? "Normal" : "Red");
		m_styleStateCtrl.SetToUIStateExtra("Full");
		m_descTxt.SetActiveSafely(p2: true);
		m_valueTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_WeaponDivineTip1) + p3 + "/" + p2;
		ConfigDataInnerForceRefinedProperties configDataInnerForceRefinedProperties = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedProperties((int)p1);
		if (configDataInnerForceRefinedProperties != null)
		{
			m_descTxt.text = ConfigDataUtils._0024Shb(configDataInnerForceRefinedProperties.NameStrKey);
			m_icon.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.Icon);
			m_icon.SetNativeSize();
		}
	}

	public void UpdateViewForForcePoint(int p1, int p2)
	{
		m_colorStateCtrl.SetToUIStateExtra((p2 >= p1) ? "Normal" : "Red");
		m_styleStateCtrl.SetToUIStateExtra("Full");
		m_descTxt.SetActiveSafely(p2: false);
		m_valueTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceTip) + " " + p1;
		m_icon.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Icon/Icon_SkillCost.png@Icon_SkillCost");
		m_icon.SetNativeSize();
	}

	public void UpdateViewFroSkill(int p1, bool p2)
	{
		m_colorStateCtrl.SetToUIStateExtra(p2 ? "Normal" : "Red");
		m_styleStateCtrl.SetToUIStateExtra("OneText");
		m_descTxt.SetActiveSafely(p2: false);
		string text = p1 switch
		{
			1 => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill1), 
			0 => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill0), 
			_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill2), 
		};
		m_valueTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkillTip) + " " + text;
	}

	public void UpdateViewForInner(InnerPowerType p1, int p2, int p3)
	{
		m_colorStateCtrl.SetToUIStateExtra((p3 >= p2) ? "Normal" : "Red");
		m_styleStateCtrl.SetToUIStateExtra("OneText");
		m_descTxt.SetActiveSafely(p2: false);
		string text = ((p1 != InnerPowerType.InnerPowerType_Unknow) ? CharacterInnerUIUtil.TypeStrs[(int)(p1 - 1)] : string.Empty);
		string text2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedInnerLevel), text + "-", UIUtility.GetComplexChineseNumber(p2));
		m_valueTxt.text = text2;
	}

	public void UpdateViewForHeroLv(int p1, int p2)
	{
		m_colorStateCtrl.SetToUIStateExtra((p2 >= p1) ? "Normal" : "Red");
		m_styleStateCtrl.SetToUIStateExtra("OneText");
		string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedCharLevel), p1);
		m_valueTxt.text = text;
		m_descTxt.SetActiveSafely(p2: false);
	}
}

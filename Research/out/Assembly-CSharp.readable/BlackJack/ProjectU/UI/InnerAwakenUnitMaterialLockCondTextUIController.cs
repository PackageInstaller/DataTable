using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenUnitMaterialLockCondTextUIController : MonoBehaviour
{
	public Text m_descTxt;

	public CommonUIStateController m_colorStateCtrl;

	private void Awake()
	{
		m_descTxt = transform.Find("Text").GetComponent<Text>();
		m_colorStateCtrl = transform.GetComponent<CommonUIStateController>();
	}

	public void UpdateViewFroSkill(int p1, bool p2)
	{
		m_colorStateCtrl.SetToUIStateExtra(p2 ? "Normal" : "Red");
		string text = p1 switch
		{
			1 => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill1), 
			0 => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill0), 
			_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill2), 
		};
		m_descTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkillTip) + " " + text;
	}

	public void UpdateViewForInner(InnerPowerType p1, int p2, int p3)
	{
		m_colorStateCtrl.SetToUIStateExtra((p3 >= p2) ? "Normal" : "Red");
		string text = ((p1 != InnerPowerType.InnerPowerType_Unknow) ? CharacterInnerUIUtil.TypeStrs[(int)(p1 - 1)] : string.Empty);
		string text2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedInnerLevel), text + "-", UIUtility.GetComplexChineseNumber(p2));
		m_descTxt.text = text2;
	}

	public void UpdateViewForHeroLv(int p1, int p2)
	{
		m_colorStateCtrl.SetToUIStateExtra((p2 >= p1) ? "Normal" : "Red");
		string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNeedCharLevel), p1);
		m_descTxt.text = text;
	}
}

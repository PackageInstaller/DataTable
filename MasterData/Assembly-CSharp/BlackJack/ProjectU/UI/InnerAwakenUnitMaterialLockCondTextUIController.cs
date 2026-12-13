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

	public void UpdateViewFroSkill(int _1, bool _1)
	{
		m_colorStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Red");
		string text = _1 switch
		{
			1 => ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerForceSkill1), 
			0 => ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerForceSkill0), 
			_ => ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerForceSkill2), 
		};
		m_descTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerForceSkillTip) + " " + text;
	}

	public void UpdateViewForInner(InnerPowerType _1, int _1, int _1)
	{
		m_colorStateCtrl.SetToUIStateExtra((_1 >= _1) ? "Normal" : "Red");
		string text = ((_1 != InnerPowerType.InnerPowerType_Unknow) ? CharacterInnerUIUtil.TypeStrs[(int)(_1 - 1)] : string.Empty);
		string text2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerNeedInnerLevel), text + "-", UIUtility.GetComplexChineseNumber(_1));
		m_descTxt.text = text2;
	}

	public void UpdateViewForHeroLv(int _1, int _1)
	{
		m_colorStateCtrl.SetToUIStateExtra((_1 >= _1) ? "Normal" : "Red");
		string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerNeedCharLevel), _1);
		m_descTxt.text = text;
	}
}

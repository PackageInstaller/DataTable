using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenPracticeNodeTipInternalUIControllder : UIControllerBase
{
	private int m_nodeId;

	public Action<string> EventOnLinkCb;

	public Action<string> EventOnBufLinkCb;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	[AutoBind("./InfoGroup/ClamDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdText;

	[AutoBind("./InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillSelectRangeText;

	[AutoBind("./InfoGroup/Scope/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeText;

	[AutoBind("./DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillDesc;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buttonGroup;

	[AutoBind("./CostSpendText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costSpendText;

	public void ShowSkillDesc(int _1)
	{
		m_nodeId = _1;
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(_1);
		if (configDataFengShenPracticeNodeInfo != null)
		{
			m_nameText.SetTextSafely(configDataFengShenPracticeNodeInfo.Name);
			string text = ConfigDataUtils._0024kGb(configDataFengShenPracticeNodeInfo.DescStrKey);
			m_skillDesc.text = text;
			if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId != 0)
			{
				ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(configDataFengShenPracticeNodeInfo.UnlockFaBaoId);
				SkillTypeEnum skillType = SBSectMechanismUIUtil.GetSkillType(skillInfoByFaBaoId.ID);
				SkillUIInfo skillUIInfo = new SkillUIInfo(skillInfoByFaBaoId.ID, skillType);
				m_typeText.text = skillUIInfo.m_typeValue;
				m_cdText.text = skillUIInfo.m_cdValue;
				m_skillSelectRangeText.text = skillUIInfo.m_selectRangleValue;
				m_skillRangeText.text = skillUIInfo.m_rangeValue;
			}
			else
			{
				string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FengShenPassiveSkillTip);
				m_typeText.text = text2;
				string text3 = "-";
				m_cdText.text = text3;
				m_skillSelectRangeText.text = text3;
				m_skillRangeText.text = text3;
			}
			m_costSpendText.SetActiveSafely(_1: false);
			m_costGroup.SetActiveSafely(_1: false);
			m_buttonGroup.SetActiveSafely(_1: false);
			gameObject.SetActiveSafely(_1: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_skillDesc as UnderscoreLinkText != null)
		{
			(m_skillDesc as UnderscoreLinkText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("skill") && EventOnLinkCb != null)
		{
			EventOnLinkCb(_1);
		}
		else if (_1.Equals("buff") && EventOnBufLinkCb != null)
		{
			EventOnBufLinkCb(_1);
		}
	}
}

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

	public void ShowSkillDesc(int p1)
	{
		m_nodeId = p1;
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(p1);
		if (configDataFengShenPracticeNodeInfo != null)
		{
			m_nameText.SetTextSafely(configDataFengShenPracticeNodeInfo.Name);
			string text = ConfigDataUtils._0024Shb(configDataFengShenPracticeNodeInfo.DescStrKey);
			m_skillDesc.text = text;
			if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId != 0)
			{
				ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(configDataFengShenPracticeNodeInfo.UnlockFaBaoId);
				SkillUIInfo skillUIInfo = new SkillUIInfo(p2: SBSectMechanismUIUtil.GetSkillType(skillInfoByFaBaoId.ID), p1: skillInfoByFaBaoId.ID);
				m_typeText.text = skillUIInfo.m_typeValue;
				m_cdText.text = skillUIInfo.m_cdValue;
				m_skillSelectRangeText.text = skillUIInfo.m_selectRangleValue;
				m_skillRangeText.text = skillUIInfo.m_rangeValue;
			}
			else
			{
				string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_FengShenPassiveSkillTip);
				m_typeText.text = text2;
				string text3 = "-";
				m_cdText.text = text3;
				m_skillSelectRangeText.text = text3;
				m_skillRangeText.text = text3;
			}
			m_costSpendText.SetActiveSafely(p2: false);
			m_costGroup.SetActiveSafely(p2: false);
			m_buttonGroup.SetActiveSafely(p2: false);
			gameObject.SetActiveSafely(p2: true);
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

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("skill") && EventOnLinkCb != null)
		{
			EventOnLinkCb(p2);
		}
		else if (p1.Equals("buff") && EventOnBufLinkCb != null)
		{
			EventOnBufLinkCb(p2);
		}
	}
}

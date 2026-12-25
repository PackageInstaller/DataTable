using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillDescInternalUIControllder : UIControllerBase
{
	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private SkillDescFormatScrollViewUIController m_formatDescCtrl;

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

	[AutoBind("./DescState", AutoBindAttribute.InitState.NotInit, true)]
	protected CommonUIStateController m_descState;

	[AutoBind("./DescScrollView_New", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_formatDescScrollView;

	[AutoBind("./DescScrollView_New/Viewport/Content", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_formatDescItemParent;

	[AutoBind("./DescScrollView_New/Viewport/Content/DescItem", AutoBindAttribute.InitState.Inactive, true)]
	protected GameObject m_formatDescItemPrefab;

	[AutoBind("./ButtonGroup/RemoveButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_removeBtn;

	[AutoBind("./ButtonGroup/Learned", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_learned;

	[AutoBind("./ButtonGroup/LearnCondition", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_learnCondition;

	[AutoBind("./ButtonGroup/LearnCondition/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_learnConditionText;

	[AutoBind("./ButtonGroup/LearnGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_learnGroup;

	[AutoBind("./ButtonGroup/LearnGroup/EnergyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_learnEnengyText;

	[AutoBind("./CostSpendText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costSpendText;

	public void ShowSkillDesc(int p1, SkillTypeEnum p2, bool p3 = false)
	{
		m_skillId = p1;
		m_skillType = p2;
		SkillUIInfo p4 = new SkillUIInfo(p1, p2);
		Text p5 = (ShowFormatSkillDesc(p4, p3) ? null : m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p4, m_costGroup, m_nameText, p5, null, m_costSpendText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p4, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		gameObject.SetActiveSafely(p2: true);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		UnderscoreLinkText underscoreLinkText = m_skillDesc as UnderscoreLinkText;
		if (underscoreLinkText != null)
		{
			underscoreLinkText.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		if (m_formatDescScrollView != null)
		{
			m_formatDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescFormatScrollViewUIController>(m_formatDescScrollView);
			m_formatDescCtrl.Init(m_formatDescItemPrefab, m_formatDescItemParent);
			m_formatDescCtrl.EventOnLinkTextClick = OnContentLinkTextClick;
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

	private bool ShowFormatSkillDesc(SkillUIInfo p1, bool p2 = false)
	{
		if (m_descState == null || m_formatDescCtrl == null || p1 == null)
		{
			return false;
		}
		bool p3 = !((p1.m_skillType == SkillTypeEnum.PassiveSkill) & p2);
		if (!m_formatDescCtrl.ShowFormatDesc(p1.m_desc, p1.m_skillType, p3))
		{
			m_descState.SetToUIStateExtra("Normal");
			return false;
		}
		m_descState.SetToUIStateExtra("Format");
		return true;
	}
}

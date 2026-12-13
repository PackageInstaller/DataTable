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

	public void ShowSkillDesc(int _1, SkillTypeEnum _1, bool _1 = false)
	{
		m_skillId = _1;
		m_skillType = _1;
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		Text text = (ShowFormatSkillDesc(skillUIInfo, _1) ? null : m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_costGroup, m_nameText, text, null, m_costSpendText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		gameObject.SetActiveSafely(_1: true);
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

	private bool ShowFormatSkillDesc(SkillUIInfo _1, bool _1 = false)
	{
		if (m_descState == null || m_formatDescCtrl == null || _1 == null)
		{
			return false;
		}
		bool flag = !((_1.m_skillType == SkillTypeEnum.PassiveSkill) & _1);
		if (!m_formatDescCtrl.ShowFormatDesc(_1.m_desc, _1.m_skillType, flag))
		{
			m_descState.SetToUIStateExtra("Normal");
			return false;
		}
		m_descState.SetToUIStateExtra("Format");
		return true;
	}
}

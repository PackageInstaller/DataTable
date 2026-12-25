using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenSkillDescInternalUIControllder : UIControllerBase
{
	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private GameObjectPoolIns m_costItemPool = new GameObjectPoolIns();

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

	[AutoBind("./CostGroup/Image1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costItem;

	[AutoBind("./CostSpendText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costSpendText;

	public void ShowSkillDesc(int p1, SkillTypeEnum p2, bool p3 = true)
	{
		m_skillId = p1;
		m_skillType = p2;
		SkillUIInfo skillUIInfo = new SkillUIInfo(p1, p2);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, null, m_nameText, m_skillDesc, null, m_costSpendText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		base.gameObject.SetActiveSafely(p2: true);
		m_costGroup.SetActiveSafely(p3);
		m_costSpendText.SetActiveSafely(p3);
		if (p3)
		{
			m_costItemPool.Deactive();
			int num = skillUIInfo.m_skillCost * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			for (int i = 100; i < num + 100; i += 100)
			{
				bool p4 = false;
				GameObject gameObject = m_costItemPool.Allocate(out p4);
				Transform p5 = gameObject.transform.Find("Image_Full");
				Transform p6 = gameObject.transform.Find("Image_Half");
				p5.SetActiveSafely(i <= num);
				p6.SetActiveSafely(i > num);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_skillDesc as UnderscoreLinkText != null)
		{
			(m_skillDesc as UnderscoreLinkText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		m_costItemPool.Setup(m_costItem, m_costGroup);
		m_costItem.SetActiveSafely(p2: false);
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

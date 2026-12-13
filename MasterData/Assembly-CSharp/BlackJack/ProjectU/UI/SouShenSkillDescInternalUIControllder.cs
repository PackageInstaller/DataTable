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

	public void ShowSkillDesc(int _1, SkillTypeEnum _1, bool _1 = true)
	{
		m_skillId = _1;
		m_skillType = _1;
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, null, m_nameText, m_skillDesc, null, m_costSpendText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		base.gameObject.SetActiveSafely(_1: true);
		m_costGroup.SetActiveSafely(_1);
		m_costSpendText.SetActiveSafely(_1);
		if (_1)
		{
			m_costItemPool.Deactive();
			int num = skillUIInfo.m_skillCost * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			for (int i = 100; i < num + 100; i += 100)
			{
				bool _2 = false;
				GameObject gameObject = m_costItemPool.Allocate(out _2);
				Transform transform = gameObject.transform.Find("Image_Full");
				Transform transform2 = gameObject.transform.Find("Image_Half");
				transform.SetActiveSafely(i <= num);
				transform2.SetActiveSafely(i > num);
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
		m_costItem.SetActiveSafely(_1: false);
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

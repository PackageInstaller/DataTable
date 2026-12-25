using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReinforceSkillDescInternalUIController : UIControllerBase
{
	private int m_skillId;

	private SkillDescFormatScrollViewUIController m_formatDescCtrl;

	public Action<string> EventOnLinkCb;

	public Action<string> EventOnBufLinkCb;

	[AutoBind("./LineImage/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./InfoGroup/Type/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_categoryText;

	[AutoBind("./InfoGroup/CD/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cdText;

	[AutoBind("./InfoGroup/SkillSelectRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillSelectRangeText;

	[AutoBind("./InfoGroup/SkillRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillRangeText;

	[AutoBind("./DescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private UnderscoreLinkText m_skillDesc;

	[AutoBind("./DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descScrollView;

	[AutoBind("./DescScrollView_New", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_formatDescScrollView;

	[AutoBind("./DescScrollView_New/Viewport/Content", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_formatDescItemParent;

	[AutoBind("./DescScrollView_New/Viewport/Content/DescItem", AutoBindAttribute.InitState.Inactive, true)]
	private GameObject m_formatDescItemPrefab;

	public void ShowSkillDesc(int p1, ISkill p2 = null)
	{
		m_skillId = p1;
		SkillUIInfo p3 = new SkillUIInfo(p1, SkillTypeEnum.PositiveSkill);
		UnderscoreLinkText p4 = (ShowFormatSkillDesc(p3) ? null : m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p3, null, m_nameText, p4);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p3, m_cdText, m_categoryText, m_skillRangeText, m_skillSelectRangeText);
		gameObject.SetActiveSafely(p2: true);
		UpdateSkillRangeInBattle(p2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		UnderscoreLinkText skillDesc = m_skillDesc;
		if (skillDesc != null)
		{
			skillDesc.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		if (m_formatDescScrollView != null)
		{
			m_formatDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescFormatScrollViewUIController>(m_formatDescScrollView);
			m_formatDescCtrl.Init(m_formatDescItemPrefab, m_formatDescItemParent);
			m_formatDescCtrl.EventOnLinkTextClick = OnContentLinkTextClick;
		}
	}

	private bool ShowFormatSkillDesc(SkillUIInfo p1)
	{
		m_formatDescScrollView.SetActiveSafely(p2: false);
		m_descScrollView.SetActiveSafely(p2: false);
		if (m_formatDescCtrl == null || p1 == null)
		{
			m_descScrollView.SetActiveSafely(p2: true);
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(p1.m_desc, p1.m_skillType))
		{
			m_descScrollView.SetActiveSafely(p2: true);
			return false;
		}
		m_formatDescScrollView.SetActiveSafely(p2: true);
		return true;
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

	private void UpdateSkillRangeInBattle(ISkill p1)
	{
		if (!(p1 is ActorSkillBase actorSkillBase))
		{
			return;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		SkillFormType skillFormType = configDataSkillInfo.GridSelectFormType;
		SkillFormType skillFormType2 = configDataSkillInfo.CastAreaFormType;
		Color p2 = m_skillSelectRangeText.color;
		Color p3 = m_skillRangeText.color;
		SkillFormType skillFormType3 = actorSkillBase._0024HEA();
		if (skillFormType != skillFormType3)
		{
			if (skillFormType3 > skillFormType)
			{
				p2 = Color.green;
			}
			else if (skillFormType3 < skillFormType)
			{
				p2 = Color.red;
			}
			skillFormType = skillFormType3;
		}
		if (!actorSkillBase._0024FCA())
		{
			int num = (int)(long)actorSkillBase._0024vdA();
			SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num);
			if (skillFormType2 != effectFormByAdditionalRange)
			{
				if (num > 0)
				{
					p3 = Color.green;
				}
				else if (num < 0)
				{
					p3 = Color.red;
				}
				skillFormType2 = effectFormByAdditionalRange;
			}
		}
		UpdateSkillRangeInfo(skillFormType, p2, skillFormType2, p3, p5: false);
	}

	private void UpdateSkillRangeInfo(SkillFormType p1, Color p2, SkillFormType p3, Color p4, bool p5)
	{
		m_skillSelectRangeText.text = "-";
		m_skillRangeText.text = "-";
		Dictionary<int, ConfigDataSkillRangeInfo> allConfigDataSkillRangeInfo = ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in allConfigDataSkillRangeInfo)
		{
			if (!flag && item.Value.SrcSkillFromType == p1)
			{
				flag = true;
				string p6 = (p5 ? item.Value.BossSkillSelectRangeStrKey : item.Value.SkillSelectRangeStrKey);
				m_skillSelectRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024Shb(p6), p2);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == p3)
			{
				flag2 = true;
				string p7 = (p5 ? item.Value.BossSkillEffectRangeStrKey : item.Value.SkillEffectRangeStrKey);
				m_skillRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024Shb(p7), p4);
				if (flag)
				{
					break;
				}
			}
		}
	}
}

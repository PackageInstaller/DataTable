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

	public void ShowSkillDesc(int _1, ISkill _1 = null)
	{
		m_skillId = _1;
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, SkillTypeEnum.PositiveSkill);
		UnderscoreLinkText underscoreLinkText = (ShowFormatSkillDesc(skillUIInfo) ? null : m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, null, m_nameText, underscoreLinkText);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_cdText, m_categoryText, m_skillRangeText, m_skillSelectRangeText);
		gameObject.SetActiveSafely(_1: true);
		UpdateSkillRangeInBattle(_1);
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

	private bool ShowFormatSkillDesc(SkillUIInfo _1)
	{
		m_formatDescScrollView.SetActiveSafely(_1: false);
		m_descScrollView.SetActiveSafely(_1: false);
		if (m_formatDescCtrl == null || _1 == null)
		{
			m_descScrollView.SetActiveSafely(_1: true);
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(_1.m_desc, _1.m_skillType))
		{
			m_descScrollView.SetActiveSafely(_1: true);
			return false;
		}
		m_formatDescScrollView.SetActiveSafely(_1: true);
		return true;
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

	private void UpdateSkillRangeInBattle(ISkill _1)
	{
		if (!(_1 is ActorSkillBase actorSkillBase))
		{
			return;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024AoC());
		SkillFormType skillFormType = configDataSkillInfo.GridSelectFormType;
		SkillFormType skillFormType2 = configDataSkillInfo.CastAreaFormType;
		Color color = m_skillSelectRangeText.color;
		Color color2 = m_skillRangeText.color;
		SkillFormType skillFormType3 = actorSkillBase._0024fEA();
		if (skillFormType != skillFormType3)
		{
			if (skillFormType3 > skillFormType)
			{
				color = Color.green;
			}
			else if (skillFormType3 < skillFormType)
			{
				color = Color.red;
			}
			skillFormType = skillFormType3;
		}
		if (!actorSkillBase._0024dCA())
		{
			int num = (int)(long)actorSkillBase._0024SdA();
			SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num);
			if (skillFormType2 != effectFormByAdditionalRange)
			{
				if (num > 0)
				{
					color2 = Color.green;
				}
				else if (num < 0)
				{
					color2 = Color.red;
				}
				skillFormType2 = effectFormByAdditionalRange;
			}
		}
		UpdateSkillRangeInfo(skillFormType, color, skillFormType2, color2, _1: false);
	}

	private void UpdateSkillRangeInfo(SkillFormType _1, Color _1, SkillFormType _1, Color _1, bool _1)
	{
		m_skillSelectRangeText.text = "-";
		m_skillRangeText.text = "-";
		Dictionary<int, ConfigDataSkillRangeInfo> allConfigDataSkillRangeInfo = ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in allConfigDataSkillRangeInfo)
		{
			if (!flag && item.Value.SrcSkillFromType == _1)
			{
				flag = true;
				string text = (_1 ? item.Value.BossSkillSelectRangeStrKey : item.Value.SkillSelectRangeStrKey);
				m_skillSelectRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024kGb(text), _1);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == _1)
			{
				flag2 = true;
				string text2 = (_1 ? item.Value.BossSkillEffectRangeStrKey : item.Value.SkillEffectRangeStrKey);
				m_skillRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024kGb(text2), _1);
				if (flag)
				{
					break;
				}
			}
		}
	}
}

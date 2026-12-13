using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerAwaken3CItemUIController : MonoBehaviour
{
	public CommonUIStateController m_powerTypeCtrl;

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_innerBtn;

	public Image m_iconImage;

	public Image m_iconImageGrey;

	public CommonUIStateController m_stateSelectCtrl;

	public Transform m_activeEffectGroup;

	public GameObject m_innerItemActiveEffect;

	public int m_charId { get; private set; }

	public int m_orgSkillId { get; private set; }

	public event Action<int> EventOnItemClick;

	private void Awake()
	{
		m_powerTypeCtrl = transform.Find("IconItemButton/ColorCtrl").GetComponent<CommonUIStateController>();
		m_stateCtrl = transform.Find("IconItemButton").GetComponent<CommonUIStateController>();
		m_innerBtn = transform.Find("IconItemButton/IconGroup").GetComponent<ButtonEx>();
		m_iconImage = transform.Find("IconItemButton/IconGroup/EffectPattern/IconImage").GetComponent<Image>();
		m_iconImageGrey = transform.Find("IconItemButton/IconGroup/EffectPattern/GrayIconImage").GetComponent<Image>();
		m_activeEffectGroup = transform.Find("IconItemButton/EffectGroup");
		m_innerBtn.OnClick.AddListener(ClickBtn);
		m_stateSelectCtrl = transform.GetComponent<CommonUIStateController>();
	}

	public void UpdateView(int _1, int _1, InnerPowerType _1)
	{
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, _1);
		if (configDataInnerForceArcaneSkillInfo != null && configDataInnerForceArcaneSkillInfo.SkillId != 0)
		{
			_1 = configDataInnerForceArcaneSkillInfo.SkillId;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!(null == m_iconImage) && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			m_charId = _1;
			m_orgSkillId = _1;
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
			ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
			staticActor?._0024yhd();
			CharacterInnerUIUtil.HaveLearnedInnerSkill(_1, _1);
			bool flag = configDataInnerForceArcaneSkillInfo != null && CharacterInnerUIUtil.HaveLearnedArcaneSkillId(_1, configDataInnerForceArcaneSkillInfo.Skill1);
			bool flag2 = configDataInnerForceArcaneSkillInfo != null && CharacterInnerUIUtil.HaveLearnedArcaneSkillId(_1, configDataInnerForceArcaneSkillInfo.Skill2);
			int _2 = 0;
			bool flag3 = staticActor != null && configDataInnerForceArcaneSkillInfo != null && projectUPlayerContext.GamePlayer._0024sHD(m_charId, configDataInnerForceArcaneSkillInfo.Skill1, out _2);
			bool flag4 = staticActor != null && configDataInnerForceArcaneSkillInfo != null && projectUPlayerContext.GamePlayer._0024sHD(m_charId, configDataInnerForceArcaneSkillInfo.Skill2, out _2);
			if (_1 != InnerPowerType.InnerPowerType_Unknow)
			{
				m_powerTypeCtrl.SetToUIStateExtra(CharacterInnerUIUtil.TypeStateNames[(int)(_1 - 1)]);
			}
			string empty = string.Empty;
			SkillTypeEnum skillTypeEnum = SkillTypeEnum.PositiveSkill;
			if (flag)
			{
				skillTypeEnum = (configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				empty = SkillUIInfo._0024VSb(configDataInnerForceArcaneSkillInfo.Skill2, skillTypeEnum);
			}
			else
			{
				skillTypeEnum = (configDataInnerForceArcaneSkillInfo.IsActive1 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				empty = SkillUIInfo._0024VSb(configDataInnerForceArcaneSkillInfo.Skill1, skillTypeEnum);
			}
			m_iconImage.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(staticActor, empty));
			m_iconImageGrey.sprite = m_iconImage.sprite;
			if (flag3)
			{
				m_stateCtrl.SetToUIStateExtra("NotOpen");
			}
			else if (flag4)
			{
				m_stateCtrl.SetToUIStateExtra("OpenBreathe");
			}
			else if (flag | flag2)
			{
				m_stateCtrl.SetToUIStateExtra("Open");
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Locked");
			}
		}
	}

	public void GetActiveEffects(List<UIPlayingEffectInfo> _1, bool _1 = true)
	{
		if (_1 != null && !(null == m_stateCtrl))
		{
			_1.Add(new UIPlayingEffectInfo(m_stateCtrl, "Active", false, true));
			CommonUIStateController commonUIStateController = null;
			commonUIStateController = ((m_activeEffectGroup.childCount >= 1) ? m_activeEffectGroup.GetChild(0).gameObject.GetComponent<CommonUIStateController>() : GameObjectUtility.CreateObject(m_innerItemActiveEffect, m_activeEffectGroup).gameObject.GetComponent<CommonUIStateController>());
			if (null != commonUIStateController)
			{
				_1.Add(new UIPlayingEffectInfo(commonUIStateController, "Active", false, true));
			}
		}
	}

	public void GetOpenEffects(List<UIPlayingEffectInfo> _1, bool _1 = true)
	{
		if (_1 != null && !(null == m_stateCtrl))
		{
			_1.Add(new UIPlayingEffectInfo(m_stateCtrl, "Open", false, true));
		}
	}

	private bool IsLockUIState()
	{
		if (!m_stateCtrl.CheckCurrentUIState("NotOpen"))
		{
			return m_stateCtrl.CheckCurrentUIState("Locked");
		}
		return true;
	}

	private void ClickBtn()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_orgSkillId);
		}
	}

	public void Select(bool _1)
	{
		if (!(null == m_stateSelectCtrl))
		{
			m_stateSelectCtrl.SetToUIStateExtra(_1 ? "Selected" : "Normal");
		}
	}
}

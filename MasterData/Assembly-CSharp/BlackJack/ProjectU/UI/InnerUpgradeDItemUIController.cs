using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeDItemUIController : MonoBehaviour, IInnerUpgradeItemUIController
{
	private InnerPowerBranch m_selectBranch;

	public CommonUIStateController m_powerTypeCtrl;

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_innerBtn;

	public Image m_iconImage;

	public Image m_iconImageGrey;

	public BlackJack.BJFramework.Runtime.UI.Gradient m_iconGradient;

	public CommonUIStateController m_stateSelectCtrl;

	public Transform m_activeEffectGroup;

	public GameObject m_innerItemActiveEffect;

	public ConfigDataInnerPowerUnitInfo InnerInfo { get; private set; }

	public InnerPowerSkillInfo InnerSkillInfo { get; private set; }

	public InnerPowerUnitTypeWrap InnerUnitType { get; private set; }

	public int m_charId { get; private set; }

	public event Action<ENInnerPipeLineMaskType, object> EventOnItemClick;

	private void Awake()
	{
		m_powerTypeCtrl = transform.Find("IconItemButton/ColorCtrl").GetComponent<CommonUIStateController>();
		m_stateCtrl = transform.Find("IconItemButton").GetComponent<CommonUIStateController>();
		m_innerBtn = transform.Find("IconItemButton/IconGroup").GetComponent<ButtonEx>();
		m_iconImage = transform.Find("IconItemButton/IconGroup/EffectPattern/IconImage").GetComponent<Image>();
		m_iconImageGrey = transform.Find("IconItemButton/IconGroup/EffectPattern/GrayIconImage").GetComponent<Image>();
		m_iconGradient = transform.Find("IconItemButton/IconGroup/EffectPattern/GradientBGImage").GetComponent<BlackJack.BJFramework.Runtime.UI.Gradient>();
		m_activeEffectGroup = transform.Find("IconItemButton/EffectGroup");
		m_stateSelectCtrl = transform.GetComponent<CommonUIStateController>();
		m_innerBtn.OnClick.AddListener(ClickBtn);
	}

	private void ClickBtn()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(ENInnerPipeLineMaskType.ClickDSkill, InnerSkillInfo);
		}
	}

	public void UpdateView(int p1, InnerPowerSkillInfo p2, InnerPowerBranch p3)
	{
		m_charId = p1;
		m_selectBranch = p3;
		InnerUnitType = ((p2 != null) ? InnerPowerUnitTypeWrap.DSKILL : InnerPowerUnitTypeWrap.Error);
		InnerSkillInfo = p2;
		UpdateGroupActive();
		if (InnerUnitType != InnerPowerUnitTypeWrap.Error)
		{
			UpdateIcon();
			UpdateState();
			UpdatePowerType();
		}
	}

	public void CloseUnitInfo()
	{
		m_stateSelectCtrl.SetToUIStateExtra("Normal");
	}

	public void OpenUnitInfo(int p1 = 0)
	{
		m_stateSelectCtrl.SetToUIStateExtra("Selected");
	}

	public void GetActiveEffects(List<UIPlayingEffectInfo> p1, bool p2 = true)
	{
		if (p1 != null && ((IsLockUIState() & p2) || !p2))
		{
			p1.Add(new UIPlayingEffectInfo(m_stateCtrl, "Active", p3: false, p4: true));
			CommonUIStateController commonUIStateController = null;
			commonUIStateController = ((m_activeEffectGroup.childCount >= 1) ? m_activeEffectGroup.GetChild(0).gameObject.GetComponent<CommonUIStateController>() : GameObjectUtility.CreateObject(m_innerItemActiveEffect, m_activeEffectGroup).gameObject.GetComponent<CommonUIStateController>());
			if (null != commonUIStateController)
			{
				p1.Add(new UIPlayingEffectInfo(commonUIStateController, "Active", p3: false, p4: true));
			}
		}
	}

	public void GetOpenEffects(List<UIPlayingEffectInfo> p1, bool p2 = true)
	{
		if (p1 != null && ((IsLockUIState() & p2) || !p2))
		{
			p1.Add(new UIPlayingEffectInfo(m_stateCtrl, "Open", p3: false, p4: true));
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

	private void UpdateGroupActive()
	{
		bool flag = InnerUnitType != InnerPowerUnitTypeWrap.Error;
		gameObject.SetActiveSafely(flag);
		CharacterInnerUIUtil.SetLineActive(transform, "Group10", flag, flag, flag);
		CharacterInnerUIUtil.SetLineActive(transform, "Group11", flag, flag, flag);
	}

	private void UpdatePowerType()
	{
		bool p = false;
		bool p2 = false;
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, InnerSkillInfo, out p, out p2);
		List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(m_charId, InnerSkillInfo);
		InnerPowerType innerPowerType = InnerPowerType.InnerPowerType_Unknow;
		innerPowerType = ((innerDSkillInfos.Count > 1) ? CharacterInnerUIUtil.GetInnerPowerType(m_charId, innerDSkillInfos.get_Item(1).InnerBranch) : InnerPowerType.InnerPowerType_Unknow);
		if (innerPowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			CharacterInnerUIUtil.SetLineColor(transform, "Group10", innerPowerType, p);
			m_iconGradient.m_color2 = CharacterInnerUIUtil.TypeColors[(int)(innerPowerType - 1)];
		}
		innerPowerType = ((innerDSkillInfos.Count > 0) ? CharacterInnerUIUtil.GetInnerPowerType(m_charId, innerDSkillInfos.get_Item(0).InnerBranch) : InnerPowerType.InnerPowerType_Unknow);
		if (innerPowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			CharacterInnerUIUtil.SetLineColor(transform, "Group11", innerPowerType, p);
			m_iconGradient.m_color1 = CharacterInnerUIUtil.TypeColors[(int)(innerPowerType - 1)];
		}
	}

	private void UpdateIcon()
	{
		string p = ((InnerSkillInfo != null) ? SkillUIInfo._0024HTb(InnerSkillInfo.Id, InnerSkillInfo.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill) : string.Empty);
		p = CommonUtility.GetEffectSkinSkillIcon(InnerFakeStaticActorHelper.GetStaticActor(m_charId), p);
		m_iconImage.sprite = AssetUtility.GetSprite(p);
		m_iconImageGrey.sprite = m_iconImage.sprite;
		transform.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}

	private void UpdateState()
	{
		_ = GameManager.Instance.PlayerContext;
		if (InnerUnitType != InnerPowerUnitTypeWrap.Error)
		{
			bool p = false;
			bool p2 = false;
			CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, InnerSkillInfo, out p, out p2);
			if (p)
			{
				m_stateCtrl.SetToUIStateExtra("Open");
			}
			else if (p2)
			{
				m_stateCtrl.SetToUIStateExtra("NotOpen");
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Locked");
			}
		}
	}
}

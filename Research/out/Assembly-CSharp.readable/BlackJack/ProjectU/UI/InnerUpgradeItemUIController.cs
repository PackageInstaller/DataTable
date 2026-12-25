using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeItemUIController : MonoBehaviour, IInnerUpgradeItemUIController
{
	private InnerPowerBranch m_selectBranch;

	public CommonUIStateController m_powerTypeCtrl;

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_innerBtn;

	public Image m_iconImage;

	public Image m_iconImageGrey;

	public Transform m_activeEffectGroup;

	public CommonUIStateController m_stateSelectCtrl;

	public GameObject m_innerItemActiveEffect;

	private string linePath => "Group" + CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);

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
		m_activeEffectGroup = transform.Find("IconItemButton/EffectGroup");
		m_innerBtn.OnClick.AddListener(ClickBtn);
		m_stateSelectCtrl = transform.GetComponent<CommonUIStateController>();
	}

	private void ClickBtn()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(ENInnerPipeLineMaskType.ClickInnerUnit, InnerInfo);
		}
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, InnerPowerBranch p3)
	{
		m_charId = p1;
		InnerInfo = p2;
		m_selectBranch = p3;
		InnerUnitType = CharacterInnerUIUtil.GetInnerTypeWrap(p1, InnerInfo);
		InnerSkillInfo = CharacterInnerUIUtil.GetInnerSkill(p1, InnerInfo);
		UpdateGroupActive();
		UpdateIcon();
		UpdateState();
		UpdatePowerType();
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
		gameObject.SetActiveSafely(InnerUnitType != InnerPowerUnitTypeWrap.Error);
	}

	private void UpdatePowerType()
	{
		bool flag = false;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, InnerInfo);
		flag = CharacterInnerUIUtil.GetCurInnerLevel(m_charId, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);
		InnerPowerType innerPowerType = InnerPowerType.InnerPowerType_Unknow;
		innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(m_charId, InnerInfo);
		if (innerPowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			m_powerTypeCtrl.SetToUIStateExtra(CharacterInnerUIUtil.TypeStateNames[(int)(innerPowerType - 1)]);
		}
		CharacterInnerUIUtil.SetLineColor(transform.parent, linePath, innerPowerType, flag);
	}

	private void UpdateIcon()
	{
		string empty = string.Empty;
		float num = 0.55f;
		switch (InnerUnitType)
		{
		case InnerPowerUnitTypeWrap.SSKILL:
		{
			empty = ((InnerSkillInfo != null) ? SkillUIInfo._0024HTb(InnerSkillInfo.Id, InnerSkillInfo.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill) : string.Empty);
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
			m_iconImage.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(staticActor, empty));
			num = 1f;
			break;
		}
		case InnerPowerUnitTypeWrap.WeaponLevel:
			m_iconImage.sprite = AssetUtility.GetSprite(CharacterInnerUIUtil.weaponBreakPath);
			break;
		case InnerPowerUnitTypeWrap.Buff:
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(InnerInfo.BuffId);
			m_iconImage.sprite = ((configDataActorBufInfo != null) ? AssetUtility.GetSprite(configDataActorBufInfo.Icon) : m_iconImage.sprite);
			break;
		}
		case InnerPowerUnitTypeWrap.BattleAssit:
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(InnerInfo.BattleAssistId);
			m_iconImage.sprite = ((configDataBattleAssistInfo != null) ? AssetUtility.GetSprite(configDataBattleAssistInfo.Icon) : m_iconImage.sprite);
			num = 1f;
			break;
		}
		case InnerPowerUnitTypeWrap.Property:
			m_iconImage.sprite = AssetUtility.GetSprite(InnerInfo.Icon);
			num = 0.45f;
			break;
		case InnerPowerUnitTypeWrap.PropertyExt:
			m_iconImage.sprite = AssetUtility.GetSprite(CharacterInnerUIUtil.metalPath);
			num = 1f;
			break;
		}
		m_iconImageGrey.sprite = m_iconImage.sprite;
		transform.parent.GetComponent<RectTransform>().localScale = new Vector3(num, num, 1f);
	}

	private void UpdateState()
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		if (InnerUnitType != InnerPowerUnitTypeWrap.Error)
		{
			int p = 0;
			bool flag = false;
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, InnerInfo);
			bool flag2 = CharacterInnerUIUtil.GetCurInnerLevel(m_charId, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, InnerInfo);
			flag = staticActor != null && staticActor._0024YMd(innerPowerBranch, out p) && CharacterInnerUIUtil.IsNextInnerUnit(m_charId, innerPowerBranch, InnerInfo);
			if (flag2)
			{
				m_stateCtrl.SetToUIStateExtra("Open");
			}
			else if (flag)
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

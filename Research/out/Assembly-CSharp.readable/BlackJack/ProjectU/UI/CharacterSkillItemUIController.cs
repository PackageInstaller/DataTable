using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSkillItemUIController : UIControllerBase
{
	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private int m_skillCost;

	private bool m_isShowUnLock;

	private IStaticActor m_staticActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillButtonEx;

	[AutoBind("./CostGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_skillCostGroup;

	[AutoBind("./SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIcon;

	[AutoBind("./PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_selectBg;

	[AutoBind("./SelectImage1", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_checkImage;

	[AutoBind("./LockCondition", AutoBindAttribute.InitState.Inactive, true)]
	public Transform m_unlockCondition;

	[AutoBind("./LockCondition/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockConditionTxt;

	public int SkillId => m_skillId;

	public SkillTypeEnum SkillType => m_skillType;

	public SkillStatus SkillStatus { get; private set; }

	public UISkillStatus uiSkillStatus { get; private set; }

	public int SkillCost => m_skillCost;

	public event Action<CharacterSkillItemUIController, IStaticActor> EventOnSkillItemClick;

	public void ShowSkillItemInfo(int p1, SkillTypeEnum p2, SkillStatus p3 = SkillStatus.Learned, bool p4 = true, bool p5 = false, UISkillStatus p6 = UISkillStatus.Unknow, IStaticActor p7 = null)
	{
		m_isShowUnLock = p5;
		m_skillId = p1;
		m_skillType = p2;
		SkillStatus = p3;
		m_staticActor = p7;
		uiSkillStatus = ((p6 == UISkillStatus.Unknow) ? ((UISkillStatus)p3) : p6);
		m_passiveTag.SetActiveSafely(p2: false);
		SetCheckImgActive(p1: false);
		if (p1 <= 0)
		{
			m_panelState.SetToUIStateExtra(p4 ? "None" : "None1", p2: true);
			UIUtility.SetImageDefault(m_panelState.gameObject);
			return;
		}
		SkillUIInfo skillUIInfo = new SkillUIInfo(p1, p2);
		m_skillCost = skillUIInfo.m_skillCost;
		m_skillButtonEx.gameObject.SetActiveSafely(p2: true);
		if (!string.IsNullOrEmpty(skillUIInfo.m_icon))
		{
			m_skillIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(p7, skillUIInfo.m_icon));
		}
		UIUtility.SetGameObjectChildrenActive(m_skillCostGroup, skillUIInfo.m_skillCost);
		if (SkillStatus != SkillStatus.Locked)
		{
			m_passiveTag.SetActiveSafely(p2 == SkillTypeEnum.PassiveSkill);
		}
		SetSelectActive(p1: false);
	}

	public void SetSelectActive(bool p1)
	{
		if (uiSkillStatus == UISkillStatus.Unlocked)
		{
			m_panelState.SetToUIStateExtra(p1 ? "GreySelect" : "Grey", p2: true);
			UIUtility.SetImageGray(m_panelState.gameObject);
		}
		else if (uiSkillStatus == UISkillStatus.Locked)
		{
			if (!m_isShowUnLock)
			{
				m_panelState.SetToUIStateExtra(p1 ? "LockSelect" : "Lock", p2: true);
				UIUtility.SetImageDefault(m_panelState.gameObject);
			}
			else
			{
				m_panelState.SetToUIStateExtra(p1 ? "GreySelect" : "Grey", p2: true);
				UIUtility.SetImageGray(m_panelState.gameObject);
			}
		}
		else if (uiSkillStatus == UISkillStatus.LockCondition)
		{
			m_panelState.SetToUIStateExtra("LockCondition", p2: true);
		}
		else
		{
			m_panelState.SetToUIStateExtra(p1 ? "Select" : "Normal", p2: true);
			UIUtility.SetImageDefault(m_panelState.gameObject);
		}
	}

	public void SetUnlockCondtion(string p1)
	{
		m_unlockConditionTxt.SetTextSafely(p1);
	}

	public void SetSkillNoneState(bool p1 = true)
	{
		m_panelState.SetToUIStateExtra(p1 ? "None" : "None1", p2: true);
	}

	public void SetCostGroupActive(bool p1)
	{
		m_skillCostGroup.SetActiveSafely(p1);
	}

	public void SetCheckImgActive(bool p1)
	{
		m_checkImage.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillButtonEx", OnSkillItemCb);
	}

	private void OnSkillItemCb(UIControllerBase p1)
	{
		CharacterSkillItemUIController characterSkillItemUIController = p1 as CharacterSkillItemUIController;
		if ((bool)characterSkillItemUIController && EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(characterSkillItemUIController, m_staticActor);
		}
	}
}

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

	public void ShowSkillItemInfo(int _1, SkillTypeEnum _1, SkillStatus _1 = SkillStatus.Learned, bool _1 = true, bool _1 = false, UISkillStatus _1 = UISkillStatus.Unknow, IStaticActor _1 = null)
	{
		m_isShowUnLock = _1;
		m_skillId = _1;
		m_skillType = _1;
		SkillStatus = _1;
		m_staticActor = _1;
		uiSkillStatus = ((_1 == UISkillStatus.Unknow) ? ((UISkillStatus)_1) : _1);
		m_passiveTag.SetActiveSafely(_1: false);
		SetCheckImgActive(_1: false);
		if (_1 <= 0)
		{
			m_panelState.SetToUIStateExtra(_1 ? "None" : "None1", true);
			UIUtility.SetImageDefault(m_panelState.gameObject);
			return;
		}
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		m_skillCost = skillUIInfo.m_skillCost;
		m_skillButtonEx.gameObject.SetActiveSafely(_1: true);
		if (!string.IsNullOrEmpty(skillUIInfo.m_icon))
		{
			m_skillIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(_1, skillUIInfo.m_icon));
		}
		UIUtility.SetGameObjectChildrenActive(m_skillCostGroup, skillUIInfo.m_skillCost);
		if (SkillStatus != SkillStatus.Locked)
		{
			m_passiveTag.SetActiveSafely(_1 == SkillTypeEnum.PassiveSkill);
		}
		SetSelectActive(_1: false);
	}

	public void SetSelectActive(bool _1)
	{
		if (uiSkillStatus == UISkillStatus.Unlocked)
		{
			m_panelState.SetToUIStateExtra(_1 ? "GreySelect" : "Grey", true);
			UIUtility.SetImageGray(m_panelState.gameObject);
		}
		else if (uiSkillStatus == UISkillStatus.Locked)
		{
			if (!m_isShowUnLock)
			{
				m_panelState.SetToUIStateExtra(_1 ? "LockSelect" : "Lock", true);
				UIUtility.SetImageDefault(m_panelState.gameObject);
			}
			else
			{
				m_panelState.SetToUIStateExtra(_1 ? "GreySelect" : "Grey", true);
				UIUtility.SetImageGray(m_panelState.gameObject);
			}
		}
		else if (uiSkillStatus == UISkillStatus.LockCondition)
		{
			m_panelState.SetToUIStateExtra("LockCondition", true);
		}
		else
		{
			m_panelState.SetToUIStateExtra(_1 ? "Select" : "Normal", true);
			UIUtility.SetImageDefault(m_panelState.gameObject);
		}
	}

	public void SetUnlockCondtion(string _1)
	{
		m_unlockConditionTxt.SetTextSafely(_1);
	}

	public void SetSkillNoneState(bool _1 = true)
	{
		m_panelState.SetToUIStateExtra(_1 ? "None" : "None1", true);
	}

	public void SetCostGroupActive(bool _1)
	{
		m_skillCostGroup.SetActiveSafely(_1);
	}

	public void SetCheckImgActive(bool _1)
	{
		m_checkImage.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillButtonEx", OnSkillItemCb);
	}

	private void OnSkillItemCb(UIControllerBase _1)
	{
		CharacterSkillItemUIController characterSkillItemUIController = _1 as CharacterSkillItemUIController;
		if ((bool)characterSkillItemUIController && EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(characterSkillItemUIController, m_staticActor);
		}
	}
}

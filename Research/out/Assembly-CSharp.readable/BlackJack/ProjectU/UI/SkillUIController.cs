using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillUIController : UIControllerBase
{
	private SkillWrap m_skillWrap;

	private bool m_clickInvokeFlag = true;

	private BattlePlayerReinforceInfoCtrl m_reinforceHeroCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillTypeUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillButton;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./Ni", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_niTag;

	[AutoBind("./Zheng", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_zhengTag;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillState;

	[AutoBind("./State/CDRoot/CDText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_positiveCdText;

	[AutoBind("./State/LimitTime/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_passiveCdText;

	[AutoBind("./ActiveEffect", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeEffect;

	[AutoBind("./AngerPointRoot/SkillEnergyGroup2", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillEnergyGroup2;

	[AutoBind("./AngerPointRoot/SkillEnergyGroup3", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillEnergyGroup3;

	[AutoBind("./AngerPointRoot/SkillEnergyGroup4", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillEnergyGroup4;

	[AutoBind("./ItemHero", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_heroItem;

	[AutoBind("./Times", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_times;

	[AutoBind("./Times/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_timesText;

	[AutoBind("./HouYuanTag", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_reinforceTag;

	public bool ButtonInteration
	{
		get
		{
			return m_skillButton.interactable;
		}
		set
		{
			m_skillButton.interactable = value;
		}
	}

	public event Action<SkillWrap> EventOnSkillButtonClick;

	public event Action<SkillWrap> EventOnSkillButtonLongPressBegin;

	public event Action EventOnSkillButtonLongPressEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillButton", SkillButtonOnClick);
		SetButtonLongPressStartListener("m_skillButton", SkillButtonOnLongPressBegin);
		SetButtonLongPressEndListener("m_skillButton", SkillButtonOnLongPressEnd);
	}

	public override void Clear()
	{
		base.Clear();
		Clean();
	}

	public void Clean()
	{
		EventOnSkillButtonClick = null;
		EventOnSkillButtonLongPressBegin = null;
		EventOnSkillButtonLongPressEnd = null;
		m_skillWrap = null;
		m_clickInvokeFlag = true;
		gameObject.SetActive(value: false);
	}

	public void Initialize(SkillWrap p1, BattleActorBase p2, bool p3 = true)
	{
		m_clickInvokeFlag = true;
		m_skillWrap = p1;
		if (p1.Skill is ActorSkillBase actorSkillBase && actorSkillBase._0024CDA())
		{
			actorSkillBase._0024qTC(p2);
		}
		if (p1.SkillType == SkillTypeEnum.PositiveSkill)
		{
			m_skillTypeUIState.SetToUIStateExtra("Positive");
			InitPositiveSkillInfo(p2);
			UpdateReinforceInfo();
		}
		else if (p1.SkillType == SkillTypeEnum.PassiveSkill)
		{
			m_skillTypeUIState.SetToUIStateExtra("Passive");
			InitPassiveSkillInfo(p2);
		}
		UpdatePracticeTag(p2, p3);
		gameObject.SetActiveSafely(p2: true);
	}

	private void InitPositiveSkillInfo(BattleActorBase p1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillWrap.SkillId);
		UpdateSkillEnergyState();
		UnityEngine.Object resource = Singleton<LoaderManager>.Instance.GetResource(CommonUtility.GetEffectSkinSkillIcon(p1, configDataSkillInfo.Icon));
		m_icon.sprite = resource as Sprite;
		if (m_skillWrap._0024NUb(out var p2))
		{
			m_skillState.SetToUIStateExtra("Normal");
		}
		else
		{
			switch (p2)
			{
			case 1027:
				m_positiveCdText.text = m_skillWrap.SkillCd.ToString();
				m_skillState.SetToUIStateExtra("InCD");
				break;
			case 1049:
				m_skillState.SetToUIStateExtra("HpLess");
				break;
			case 1060:
				m_skillState.SetToUIStateExtra("Normal");
				break;
			case 1127:
			{
				int num = BattleStaticVar.mainBattle._0024LVC(BattleStaticVar.hostTeamControllerId)._0024LIA();
				m_positiveCdText.text = num.ToString();
				m_skillState.SetToUIStateExtra("InCD");
				break;
			}
			case 1128:
				m_skillState.SetToUIStateExtra("Used");
				break;
			default:
				m_skillState.SetToUIStateExtra("Locked");
				break;
			}
		}
		UpdateSkillSwapInfo(configDataSkillInfo.SkillSwap);
	}

	private void InitPassiveSkillInfo(BattleActorBase p1)
	{
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillWrap.SkillId);
		UpdateSkillEnergyState();
		UnityEngine.Object resource = Singleton<LoaderManager>.Instance.GetResource(CommonUtility.GetEffectSkinSkillIcon(p1, configDataPassiveSkillInfo.Icon));
		m_icon.sprite = resource as Sprite;
		int p2;
		if (m_skillWrap.SkillCd > 0)
		{
			m_passiveCdText.text = m_skillWrap.SkillCd.ToString();
			m_skillState.SetToUIStateExtra("LimitTime");
		}
		else if (!m_skillWrap._0024NUb(out p2))
		{
			m_skillState.SetToUIStateExtra("Locked");
		}
		else
		{
			m_skillState.SetToUIStateExtra("Normal");
		}
		UpdateSkillSwapInfo(configDataPassiveSkillInfo.SkillSwap);
	}

	private void UpdatePracticeTag(BattleActorBase p1, bool p2)
	{
		int num = ((p2 && p1 != null && m_skillWrap.SkillType == SkillTypeEnum.PositiveSkill && CanShowPracticeTag()) ? p1._0024OhC() : 0);
		int num2 = ((m_skillWrap.Skill != null) ? m_skillWrap.Skill._0024LhA() : m_skillWrap.SkillId);
		m_niTag.SetActiveSafely(num != 0 && num == num2);
		m_zhengTag.SetActiveSafely(num != 0 && num != num2);
	}

	private bool CanShowPracticeTag()
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillWrap.SkillId);
		ConfigDataSkillGroupSet configDataSkillGroupSet = ((configDataSkillInfo != null) ? ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet) : null);
		if (configDataSkillGroupSet == null)
		{
			return false;
		}
		RepeatedField<SkillGroup> skillGroupList = configDataSkillGroupSet.SkillGroupList;
		if (skillGroupList.Contains(SkillGroup.SkillGroup_Damage) && !skillGroupList.Contains(SkillGroup.SkillGroup_ExtraSkill))
		{
			return !skillGroupList.Contains(SkillGroup.SkillGroup_ArtifactSkill);
		}
		return false;
	}

	private void UpdateSkillSwapInfo(int p1)
	{
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1);
		if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SkillSignIndex > 0)
		{
			m_times.SetActiveSafely(p2: true);
			m_timesText.text = configDataSkillSwapInfo.SkillSignIndex.ToString();
		}
		else
		{
			m_times.SetActiveSafely(p2: false);
		}
	}

	private void UpdateSkillEnergyState()
	{
		if (m_skillWrap != null && m_skillWrap._0024pUb())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillWrap.SkillId);
			if (configDataSkillInfo == null || !configDataSkillInfo.HideAngrySlot)
			{
				int angerPoint = m_skillWrap.AngerPoint;
				switch (m_skillWrap.MaxAngerPoint)
				{
				case 2:
					m_skillEnergyGroup3.SetActiveSafely(p2: false);
					m_skillEnergyGroup4.SetActiveSafely(p2: false);
					m_skillEnergyGroup2.SetActiveSafely(p2: true);
					m_skillEnergyGroup2.SetToUIStateExtra(angerPoint.ToString(), p2: true, p3: false);
					m_activeEffect.SetActiveSafely(angerPoint == 2);
					return;
				case 3:
					m_skillEnergyGroup2.SetActiveSafely(p2: false);
					m_skillEnergyGroup4.SetActiveSafely(p2: false);
					m_skillEnergyGroup3.SetActiveSafely(p2: true);
					m_skillEnergyGroup3.SetToUIStateExtra(angerPoint.ToString(), p2: true, p3: false);
					m_activeEffect.SetActiveSafely(angerPoint == 3);
					return;
				case 4:
					m_skillEnergyGroup2.SetActiveSafely(p2: false);
					m_skillEnergyGroup3.SetActiveSafely(p2: false);
					m_skillEnergyGroup4.SetActiveSafely(p2: true);
					m_skillEnergyGroup4.SetToUIStateExtra(angerPoint.ToString(), p2: true, p3: false);
					m_activeEffect.SetActiveSafely(angerPoint == 4);
					return;
				}
			}
		}
		m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
		m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
		m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
		m_activeEffect.SetActiveSafely(p2: false);
	}

	private void UpdateReinforceInfo()
	{
		m_heroItem.SetActiveSafely(p2: false);
		m_reinforceTag.SetActiveSafely(p2: false);
		if (m_skillWrap.ReinforceItem != null)
		{
			m_reinforceTag.SetActiveSafely(p2: true);
			m_heroItem.SetActiveSafely(p2: true);
			if ((object)m_reinforceHeroCtrl == null)
			{
				m_reinforceHeroCtrl = m_heroItem.AddPrefabController<BattlePlayerReinforceInfoCtrl>();
			}
			m_reinforceHeroCtrl.InitInfo(m_skillWrap.ReinforceItem, p2: false);
			m_reinforceHeroCtrl.UpdateInfo(BattleStaticVar.ActiveTeamControllerId);
			m_reinforceHeroCtrl.SetButtonInteractable(p1: false);
		}
	}

	private void SkillButtonOnClick(UIControllerBase p1)
	{
		if (!m_clickInvokeFlag)
		{
			m_clickInvokeFlag = true;
			return;
		}
		if (m_skillWrap.SkillType == SkillTypeEnum.PassiveSkill)
		{
			if (EventOnSkillButtonClick != null)
			{
				EventOnSkillButtonClick(m_skillWrap);
			}
			return;
		}
		if (m_skillWrap._0024oUb(out var p2))
		{
			if (EventOnSkillButtonClick != null)
			{
				EventOnSkillButtonClick(m_skillWrap);
			}
			return;
		}
		switch (p2)
		{
		case 1027:
		case 1127:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkillInCDTip);
			return;
		case 1049:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkillDisableByHpLessTip);
			return;
		case 1060:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkillAngerNotEnoughTip);
			return;
		case 1023:
			TipWindowUITask.ShowTipWindow(1023, TipWindowUITask.TipType.Normal);
			return;
		}
		if (m_skillWrap.ReinforceItem != null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceHasUsed);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkillLockTip);
		}
	}

	private void SkillButtonOnLongPressBegin(UIControllerBase p1)
	{
		if (!Singleton<GuideManager>.Instance.isGuidingAction)
		{
			m_clickInvokeFlag = false;
			if (EventOnSkillButtonLongPressBegin != null)
			{
				EventOnSkillButtonLongPressBegin(m_skillWrap);
			}
		}
	}

	private void SkillButtonOnLongPressEnd(UIControllerBase p1)
	{
		if (Singleton<GuideManager>.Instance.isGuidingAction)
		{
			SkillButtonOnClick(p1);
			return;
		}
		m_clickInvokeFlag = true;
		if (EventOnSkillButtonLongPressEnd != null)
		{
			EventOnSkillButtonLongPressEnd();
		}
	}
}

using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Variant;

[CSPage("pageOuterCultivation_Qiandai")]
public class PageOuterCultivation_Qiandai : PageOuterCultivation
{
	protected const string GO_EXTRA_CONDITION = "go_extraCondition";

	protected const string TXT_EXTRA_CONDITION = "txt_extraCondition";

	protected const string BTN_NO_UPGRADE = "btn_noUpgrade";

	protected const string GO_INTRO_MASK = "go_intro_mask";

	protected GameObjectBinderWrapBool m_goExtraCond;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraCond;

	protected LButtonBinderWrap<UnityAction> m_btnNoUpgrade;

	protected GameObjectBinderWrapBool m_goIntroMask;

	protected const string GO_EX_POS_1 = "ex_skill_pos_1";

	protected const string GO_EX_POS_2 = "ex_skill_pos_2";

	protected const string GO_EX_POS_3 = "ex_skill_pos_3";

	protected const string GO_EX_POS_4 = "ex_skill_pos_4";

	protected const string GO_EX_POS_5 = "ex_skill_pos_5";

	protected const string GO_POS_19 = "go_pos_19";

	protected const string ANIM_SKILL_ROOT = "skill_root_anim";

	protected const string SCROLLVIEW = "scrollView";

	protected RectTransform m_exPos1;

	protected RectTransform m_exPos2;

	protected RectTransform m_exPos3;

	protected RectTransform m_exPos4;

	protected RectTransform m_exPos5;

	protected RectTransform m_goPos19;

	protected Animation m_skillRootAnim;

	protected LScrollView m_scrollView;

	private const float SKILL_CHECK_INTERVAL = 0.8f;

	private const float HEAD_CHECK_INTERVAL = 0.85f;

	private const float SKILL_BETWEEN_INTERVAL = 0.033f;

	private const float ANIM_MASK_TIME = 0.8f;

	private const float ACTIVE_TIME_NO_UNLOCK = 1.2f;

	private const float ACTIVE_TIME_SKILL_UNLOCK = 2f;

	private const float ACTIVE_TIME_CHAR_UNLOCK = 2.5f;

	private const string SKILL_ROOT_SHAKE_ANIM = "anim_OuterCultivation_unlockshake_cul104001";

	protected ListComponent<ModuleExCultSkillIcon> m_skillListData;

	protected List<ModuleExCultSkillIcon> m_skillsPendingAnim = new List<ModuleExCultSkillIcon>(5);

	private HashSet<ModuleOutCultivationHeroHead> m_headsPendingAnim = new HashSet<ModuleOutCultivationHeroHead>(20);

	protected int m_skillAnimIndex;

	protected int m_nextSkillStartUnlockTimerHandle;

	protected int m_checkSkillUnlockTimerHandle;

	protected int m_checkAssistCharUnlockTimerHandle;

	protected int m_animMaskTimerHandle;

	protected float m_maskActiveTime;

	private TimerComponent m_timer;

	private LScrollViewVirtualCursorScroll m_scrollViewVirtualCursorScroll;

	protected override void BindAnchors()
	{
		base.BindAnchors();
		m_goPos19 = bind.GetComponent<RectTransform>("go_pos_19");
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_exPos1 = bind.GetComponent<RectTransform>("ex_skill_pos_1");
		m_exPos2 = bind.GetComponent<RectTransform>("ex_skill_pos_2");
		m_exPos3 = bind.GetComponent<RectTransform>("ex_skill_pos_3");
		m_exPos4 = bind.GetComponent<RectTransform>("ex_skill_pos_4");
		m_exPos5 = bind.GetComponent<RectTransform>("ex_skill_pos_5");
		m_skillRootAnim = bind.GetComponent<Animation>("skill_root_anim");
		m_scrollView = bind.GetComponent<LScrollView>("scrollView");
		m_goExtraCond = new GameObjectBinderWrapBool("go_extraCondition", bind);
		m_txtExtraCond = new LTextMeshProUGUIBinderWrap<string>("txt_extraCondition", bind);
		m_btnNoUpgrade = new LButtonBinderWrap<UnityAction>("btn_noUpgrade", bind);
		m_goIntroMask = new GameObjectBinderWrapBool("go_intro_mask", bind);
	}

	private string GetNextLvlUnlockDescForSelected()
	{
		if (m_selectIndex < 0 || m_selectIndex >= m_cardList.Count)
		{
			return null;
		}
		int num = m_cardList.get_Item(m_selectIndex);
		int num2 = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, num) + 1;
		foreach (var (_, tDGameEventsCulExcultivation2) in TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance())
		{
			if (tDGameEventsCulExcultivation2.type == num && tDGameEventsCulExcultivation2.lvl == num2 && tDGameEventsCulExcultivation2.eventsid == activityID)
			{
				return tDGameEventsCulExcultivation2.unlockdesc.ToString();
			}
		}
		return null;
	}

	private void OnClickNoUpgradeBtn()
	{
		string nextLvlUnlockDescForSelected = GetNextLvlUnlockDescForSelected();
		if (nextLvlUnlockDescForSelected != null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(nextLvlUnlockDescForSelected);
		}
	}

	private void InitScrollViewVirtualCursorScroll()
	{
		if (!(m_scrollView == null))
		{
			m_scrollViewVirtualCursorScroll = m_scrollView.GetComponent<LScrollViewVirtualCursorScroll>();
			if (m_scrollViewVirtualCursorScroll == null)
			{
				m_scrollViewVirtualCursorScroll = m_scrollView.gameObject.AddComponent<LScrollViewVirtualCursorScroll>();
			}
			m_scrollViewVirtualCursorScroll.SetScrollView(m_scrollView);
			m_scrollViewVirtualCursorScroll.SetPageName("pageOuterCultivation_Qiandai");
			m_scrollViewVirtualCursorScroll.enabled = true;
		}
	}

	private void ClearScrollViewVirtualCursorScroll()
	{
		if (m_scrollViewVirtualCursorScroll != null)
		{
			m_scrollViewVirtualCursorScroll.enabled = false;
		}
	}

	private void RefreshCell(int cellIndex)
	{
		int type = m_cardList.get_Item(cellIndex);
		int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel);
		if (!(data == null))
		{
			RefreshCellAt(cellIndex, data.id, !IsUnlock(data.type), excultivationLevel > 1);
		}
	}

	private void OnSkillModuleCreated(int spawnIdx, GameObject go)
	{
		ModuleExCultSkillIcon moduleExCultSkillIcon = m_skillListData.Spawn(go);
		go.transform.localScale = Vector3.one;
		int type = m_cardList.get_Item(spawnIdx);
		int excultivationLevel = AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(activityID, type);
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetData(activityID, type, excultivationLevel);
		if (!(data == null))
		{
			moduleExCultSkillIcon.InitData(spawnIdx, data.id, !IsUnlock(data.type));
			moduleExCultSkillIcon.SetAction(OnSelectCard);
		}
	}

	private bool IsSkillIndex(int index)
	{
		if (index >= 0 && index < m_uxList.Count)
		{
			return m_uxList.get_Item(index) <= 5;
		}
		return false;
	}

	protected override void RefreshAnimStatus()
	{
		m_skillAnimIndex = 0;
		m_checkSkillUnlockTimerHandle = m_timer.AddTimerOnce(OnSkillAnimCheck, 0.8f);
		m_checkAssistCharUnlockTimerHandle = m_timer.AddTimerOnce(OnHeadAnimCheck, 0.85f);
	}

	protected override void AddCardAnchors()
	{
		m_goList.Add(m_exPos1);
		m_goList.Add(m_exPos2);
		m_goList.Add(m_exPos3);
		m_goList.Add(m_exPos4);
		m_goList.Add(m_exPos5);
		base.AddCardAnchors();
		m_goList.Add(m_goPos19);
	}

	protected override void CreateHead()
	{
		m_cardListData.Clear();
		m_skillListData.Clear();
		m_skillsPendingAnim.Clear();
		for (int i = 0; i < m_cardList.Count; i++)
		{
			RectTransform anchorByCardIndex = GetAnchorByCardIndex(i);
			if (!(anchorByCardIndex == null))
			{
				if (IsSkillIndex(i))
				{
					OnSkillModuleCreated(i, anchorByCardIndex.gameObject);
				}
				else
				{
					OnCharModuleCreated(i, anchorByCardIndex.gameObject, shouldCheckLvl: true);
				}
			}
		}
		foreach (ModuleExCultSkillIcon skillListDatum in m_skillListData)
		{
			if (!skillListDatum.IsUnlockAnimShown() && IsUnlock(m_cardList.get_Item(skillListDatum.GetIndex())))
			{
				m_skillsPendingAnim.Add(skillListDatum);
			}
		}
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			if (IsUnlock(m_cardList.get_Item(cardListDatum.GetIndex())) && !cardListDatum.IsUnlockAnimPlayed())
			{
				m_headsPendingAnim.Add(cardListDatum);
			}
		}
	}

	protected override void OnGrowUp(EScenarioEvent events, VarList varList)
	{
		foreach (ModuleExCultSkillIcon skillListDatum in m_skillListData)
		{
			RefreshCell(skillListDatum.GetIndex());
		}
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			RefreshCell(cardListDatum.GetIndex());
		}
		if (m_goContent.Value)
		{
			RefreshDetail();
		}
	}

	protected override void RefreshCellAt(int index, int id, bool isLocked, bool isLvlVisible)
	{
		if (IsSkillIndex(index))
		{
			foreach (ModuleExCultSkillIcon skillListDatum in m_skillListData)
			{
				if (skillListDatum.GetIndex() == index)
				{
					skillListDatum.InitData(index, id, isLocked);
					skillListDatum.ShowUnlockAnim(isLocked);
					break;
				}
			}
			return;
		}
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			if (cardListDatum.GetIndex() == index)
			{
				cardListDatum.InitData(index, id, isLocked);
				cardListDatum.ShowUnlockAnim(isLocked, showImmediate: false);
				break;
			}
		}
	}

	protected override RectTransform GetSelectedTipTransform()
	{
		if (IsSkillIndex(m_selectIndex))
		{
			foreach (ModuleExCultSkillIcon skillListDatum in m_skillListData)
			{
				if (m_selectIndex == skillListDatum.GetIndex())
				{
					return skillListDatum.GetTipRect();
				}
			}
		}
		else
		{
			foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
			{
				if (m_selectIndex == cardListDatum.GetIndex())
				{
					return cardListDatum.GetOutRoot();
				}
			}
		}
		return null;
	}

	protected override void ResetSelectedCellState()
	{
		if (IsSkillIndex(m_selectIndex))
		{
			foreach (ModuleExCultSkillIcon skillListDatum in m_skillListData)
			{
				if (m_selectIndex == skillListDatum.GetIndex())
				{
					skillListDatum.ResetState();
				}
			}
			return;
		}
		foreach (ModuleOutCultivationHeroHead cardListDatum in m_cardListData)
		{
			if (m_selectIndex == cardListDatum.GetIndex())
			{
				cardListDatum.ChangeButtonState();
			}
		}
	}

	protected override void SetHighLevelLock(bool enabled)
	{
		if (enabled)
		{
			m_goExtraCond.Value = true;
			string nextLvlUnlockDescForSelected = GetNextLvlUnlockDescForSelected();
			if (nextLvlUnlockDescForSelected != null)
			{
				m_txtExtraCond.Value = nextLvlUnlockDescForSelected;
			}
		}
		else
		{
			m_goExtraCond.Value = false;
		}
	}

	protected override string GetNotEnoughCurrencyText()
	{
		return TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1087");
	}

	private void OnAnimMaskTimeout(float _)
	{
		m_canSelectCard = true;
		m_animMaskTimerHandle = 0;
	}

	private void OnSkillAnimCheck(float _)
	{
		m_checkSkillUnlockTimerHandle = 0;
		if (m_skillsPendingAnim.Count > 0)
		{
			m_skillRootAnim?.Play("anim_OuterCultivation_unlockshake_cul104001");
			if (m_skillAnimIndex < m_skillsPendingAnim.Count)
			{
				m_skillsPendingAnim.get_Item(m_skillAnimIndex++).ShowUnlockAnim(isLocked: false);
				m_nextSkillStartUnlockTimerHandle = m_timer.AddTimerOnce(OnPlayNextSkill, 0.033f);
			}
		}
	}

	private void OnPlayNextSkill(float _)
	{
		if (m_skillAnimIndex < m_skillsPendingAnim.Count)
		{
			m_skillsPendingAnim.get_Item(m_skillAnimIndex++).ShowUnlockAnim(isLocked: false);
			m_nextSkillStartUnlockTimerHandle = m_timer.AddTimerOnce(OnPlayNextSkill, 0.033f);
		}
	}

	private void OnHeadAnimCheck(float _)
	{
		m_checkAssistCharUnlockTimerHandle = 0;
		if (m_headsPendingAnim == null || m_headsPendingAnim.Count <= 0)
		{
			return;
		}
		foreach (ModuleOutCultivationHeroHead item in m_headsPendingAnim)
		{
			item.ShowUnlockAnim(isLocked: false, showImmediate: true);
		}
	}

	public override void Created()
	{
		m_canSelectCard = false;
		m_timer = AddComponent<TimerComponent>();
		m_animMaskTimerHandle = m_timer.AddTimerOnce(OnAnimMaskTimeout, 0.8f);
		m_skillListData = AddComponent<ListComponent<ModuleExCultSkillIcon>>();
		InitScrollViewVirtualCursorScroll();
		m_btnNoUpgrade.Add = OnClickNoUpgradeBtn;
		base.Created();
		ref float maskActiveTime = ref m_maskActiveTime;
		float num;
		if ((float)m_headsPendingAnim.Count > 0f)
		{
			num = 2.5f;
		}
		else
		{
			num = (((float)m_skillsPendingAnim.Count > 0f) ? 2f : 1.2f);
		}
		maskActiveTime = num;
	}

	public override void Destroy()
	{
		ClearScrollViewVirtualCursorScroll();
		base.Destroy();
		m_btnNoUpgrade.Remove = OnClickNoUpgradeBtn;
		if (m_checkAssistCharUnlockTimerHandle != 0)
		{
			m_timer.RemoveTimer(m_checkAssistCharUnlockTimerHandle);
			m_checkAssistCharUnlockTimerHandle = 0;
		}
		if (m_checkSkillUnlockTimerHandle != 0)
		{
			m_timer.RemoveTimer(m_checkSkillUnlockTimerHandle);
			m_checkSkillUnlockTimerHandle = 0;
		}
		if (m_nextSkillStartUnlockTimerHandle != 0)
		{
			m_timer.RemoveTimer(m_nextSkillStartUnlockTimerHandle);
			m_nextSkillStartUnlockTimerHandle = 0;
		}
		if (m_animMaskTimerHandle != 0)
		{
			m_timer.RemoveTimer(m_animMaskTimerHandle);
			m_animMaskTimerHandle = 0;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!(m_goIntroMask.bindData.obj == null) && m_timer != null)
		{
			if (m_maskActiveTime == 0f)
			{
				m_goIntroMask.Value = false;
			}
			m_timer.AddTimerOnce("introMask", (float _) =>
			{
				m_goIntroMask.Value = false;
			}, m_maskActiveTime);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		m_timer.RemoveTimer("introMask");
		if (m_goIntroMask.bindData.obj != null)
		{
			m_goIntroMask.Value = false;
		}
	}
}

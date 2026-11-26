using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Scenario;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Variant;

public class ModuleScenarioSelectCell_Chiyo : ModuleScenarioSelectCell
{
	protected const string GO_LOCK_ICON = "go_lock_icon";

	protected const string BTN_LOCK_ON_CLICK = "lock_btn_onClick";

	protected const string GO_LOCK_OVERLAY = "go_lock_overlay";

	protected const string TOGGLE_DIFFICULTY_SET = "set_toggle_difficulty";

	protected const string GO_DIFFICULTY_TOGGLE = "go_difficulty_toggle";

	protected const string TXT_EXTRA_BUFF_1 = "txt_extra_buff_1";

	protected const string TXT_EXTRA_BUFF_2 = "txt_extra_buff_2";

	protected const string TXT_EXTRA_BUFF_3 = "txt_extra_buff_3";

	protected const string TXT_EXTRA_BUFF_4 = "txt_extra_buff_4";

	protected const string GO_EXTRA_BUFF_1 = "go_extra_buff_1";

	protected const string GO_EXTRA_BUFF_2 = "go_extra_buff_2";

	protected const string GO_EXTRA_BUFF_3 = "go_extra_buff_3";

	protected const string GO_EXTRA_BUFF_4 = "go_extra_buff_4";

	protected GameObjectBinderWrapBool m_goLockIcon;

	protected LButtonBinderWrap<UnityAction> m_lockBtnOnClick;

	protected GameObjectBinderWrapBool m_goLockOverlay;

	protected LToggleGroupBinderWrapInt m_setDifficultyToggle;

	protected GameObjectBinderWrapBool m_goDifficultyToggle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraBuff1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraBuff2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraBuff3;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraBuff4;

	protected GameObjectBinderWrapBool m_goExtraBuff1;

	protected GameObjectBinderWrapBool m_goExtraBuff2;

	protected GameObjectBinderWrapBool m_goExtraBuff3;

	protected GameObjectBinderWrapBool m_goExtraBuff4;

	protected const string TOGGLE_DIFFICULTY = "difficulty_toggle";

	protected LToggleGroup m_difficultyToggle;

	protected int m_selectedDifficultyIndex;

	protected int m_hardStartingId;

	private string m_hardLockedMsg;

	private List<string> m_extraBuffs = new List<string>(5);

	private Action<int, bool> m_hardRefreshAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goLockIcon = new GameObjectBinderWrapBool("go_lock_icon", bind);
		m_lockBtnOnClick = new LButtonBinderWrap<UnityAction>("lock_btn_onClick", bind);
		m_goLockOverlay = new GameObjectBinderWrapBool("go_lock_overlay", bind);
		m_setDifficultyToggle = new LToggleGroupBinderWrapInt("set_toggle_difficulty", bind);
		m_goDifficultyToggle = new GameObjectBinderWrapBool("go_difficulty_toggle", bind);
		m_difficultyToggle = bind.GetComponent<LToggleGroup>("difficulty_toggle");
		m_txtExtraBuff1 = new LTextMeshProUGUIBinderWrap<string>("txt_extra_buff_1", bind);
		m_txtExtraBuff2 = new LTextMeshProUGUIBinderWrap<string>("txt_extra_buff_2", bind);
		m_txtExtraBuff3 = new LTextMeshProUGUIBinderWrap<string>("txt_extra_buff_3", bind);
		m_txtExtraBuff4 = new LTextMeshProUGUIBinderWrap<string>("txt_extra_buff_4", bind);
		m_goExtraBuff1 = new GameObjectBinderWrapBool("go_extra_buff_1", bind);
		m_goExtraBuff2 = new GameObjectBinderWrapBool("go_extra_buff_2", bind);
		m_goExtraBuff3 = new GameObjectBinderWrapBool("go_extra_buff_3", bind);
		m_goExtraBuff4 = new GameObjectBinderWrapBool("go_extra_buff_4", bind);
	}

	public override void Created()
	{
		base.Created();
		m_lockBtnOnClick.Add = OnOverlayClicked;
		m_difficultyToggle.onValueChanged.AddListener(OnDifficultyToggle);
		m_goDifficultyToggle.Value = false;
	}

	public override void RefreshView(int activityID, int dataId, int cardIdx, int startingId, List<int> list, int maxNum)
	{
		base.RefreshView(activityID, dataId, cardIdx, startingId, list, maxNum);
		m_hardStartingId = GetHardDataForCurrentStarting();
		GetHardUnlockConditionDesc();
		m_goDifficultyToggle.Value = m_hardStartingId != 0;
		RefreshDifficultyMask();
		GetExtraBuffsDec(dataId, m_extraBuffs);
		RefreshExtraBuffs(m_extraBuffs);
	}

	private void GetExtraBuffsDec(int dataId, List<string> buffs)
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
		if (data == null)
		{
			return;
		}
		buffs.Clear();
		foreach (LangString item in data.startingDesc2)
		{
			SpanSplitEnumerator enumerator2 = item.value.SplitSpan('|').GetEnumerator();
			while (enumerator2.MoveNext())
			{
				buffs.Add(enumerator2.Current.ToString());
			}
		}
	}

	private void RefreshExtraBuffs(List<string> buffs)
	{
		m_goExtraBuff1.Value = false;
		m_goExtraBuff2.Value = false;
		m_goExtraBuff3.Value = false;
		m_goExtraBuff4.Value = false;
		if (buffs != null && buffs.Count != 0)
		{
			if (buffs.Count > 3 && !string.IsNullOrEmpty(buffs.get_Item(3)))
			{
				m_txtExtraBuff4.Value = buffs.get_Item(3);
				m_goExtraBuff4.Value = true;
			}
			if (buffs.Count > 2 && !string.IsNullOrEmpty(buffs.get_Item(2)))
			{
				m_txtExtraBuff3.Value = buffs.get_Item(2);
				m_goExtraBuff3.Value = true;
			}
			if (buffs.Count > 1 && !string.IsNullOrEmpty(buffs.get_Item(1)))
			{
				m_txtExtraBuff2.Value = buffs.get_Item(1);
				m_goExtraBuff2.Value = true;
			}
			if (buffs.Count > 0 && !string.IsNullOrEmpty(buffs.get_Item(0)))
			{
				m_txtExtraBuff1.Value = buffs.get_Item(0);
				m_goExtraBuff1.Value = true;
			}
		}
	}

	public override void SetHardRefreshAction(Action<int, bool> inAction)
	{
		m_hardRefreshAction = inAction;
	}

	protected override void OnClickHead()
	{
		m_headAction?.Invoke(m_startingId, m_cardIdx, m_selectedDifficultyIndex == 1);
		RefreshTrueEndingReddot();
	}

	protected override void OnClickConfirm()
	{
		m_confirmAction?.Invoke();
		RefreshSelectedAssists();
		AzurWorld.scenarioManager.NewScenario((uint)GetStartingId(), curSelected.ToArray(), (EScenarioDifficulty)m_selectedDifficultyIndex);
		SetConfirmMask();
	}

	private void GetHardUnlockConditionDesc()
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(m_hardStartingId);
		if (!(data == null))
		{
			m_hardLockedMsg = data.unlockDesc.ToString();
		}
	}

	private void RefreshDifficultyMask()
	{
		bool flag = false;
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(m_hardStartingId);
		if (data == null)
		{
			flag = true;
		}
		else if (!AzurWorld.scenarioManager.ConditionChecker.Check(data.condition))
		{
			flag = true;
		}
		if (flag)
		{
			m_setDifficultyToggle.Value = 0;
			SetMask(isOn: true);
		}
		else
		{
			SetMask(isOn: false);
		}
	}

	private int GetHardDataForCurrentStarting()
	{
		foreach (var (result, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (tDGameEventsCulStarting2.systemId == m_activityID && tDGameEventsCulStarting2.startingId == m_startingId && tDGameEventsCulStarting2.difficult == 1)
			{
				return result;
			}
		}
		return 0;
	}

	private int GetNormalDataForCurrentStarting()
	{
		foreach (var (_, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (tDGameEventsCulStarting2.systemId == m_activityID && tDGameEventsCulStarting2.startingId == m_startingId && tDGameEventsCulStarting2.difficult == 0)
			{
				return tDGameEventsCulStarting2.id;
			}
		}
		return 0;
	}

	private void SetMask(bool isOn)
	{
		m_goLockIcon.Value = isOn;
		m_goLockOverlay.Value = isOn;
	}

	private void OnOverlayClicked()
	{
		if (!string.IsNullOrEmpty(m_hardLockedMsg))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(m_hardLockedMsg);
		}
	}

	private void OnDifficultyToggle(int index)
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData((index == 0) ? GetNormalDataForCurrentStarting() : GetHardDataForCurrentStarting());
		if (data != null && m_selectedDifficultyIndex != data.difficult)
		{
			m_selectedDifficultyIndex = data.difficult;
			m_hardRefreshAction?.Invoke(m_cardIdx, index == 1);
		}
	}

	public override string GetOpenAnim()
	{
		return "anim_ScenarioSelect_104001_unfold";
	}

	public override string GetReturnAnim()
	{
		return "anim_ScenarioSelect_104001_fold";
	}
}

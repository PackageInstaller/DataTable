using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace Lens.Gameplay.UI;

public class ModuleScenarioSelectCell : UIModule
{
	protected const string MODULE_SCENARIO_SELECT_CARD = "ModuleScenarioSelectCard";

	protected const string TXT_NUMBER = "txt_number";

	protected const string BTN_EDIT_HERO = "btn_editHero";

	protected const string GO_RIGHT = "go_right";

	protected const string HEAD_TABLE = "head_table";

	protected const string TXT_BUFF_1 = "txt_buff_1";

	protected const string TXT_BUFF_2 = "txt_buff_2";

	protected const string TXT_BUFF_3 = "txt_buff_3";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected const string GO_BUFF_1 = "go_buff_1";

	protected const string GO_BUFF_2 = "go_buff_2";

	protected const string GO_BUFF_3 = "go_buff_3";

	protected UIBindingBinderWrap<ModuleScenarioSelectCard> m_moduleScenarioSelectCard;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	protected LButtonBinderWrap<UnityAction> m_btnEditHero;

	protected GameObjectBinderWrapBool m_goRight;

	protected LGridViewBinderModuleWrap<ModuleScenarioSelectAssistHead> m_headTable;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuff1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuff2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuff3;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected GameObjectBinderWrapBool m_goBuff1;

	protected GameObjectBinderWrapBool m_goBuff2;

	protected GameObjectBinderWrapBool m_goBuff3;

	protected const string BTN_FOLD = "btn_fold";

	protected const string ROOT = "Root";

	protected const string ROOT_ANIMATION = "root_animation";

	protected LButton m_btnFold;

	protected RectTransform m_root;

	protected RectTransform m_rootAnimation;

	private Action<int> m_editHeroAction;

	protected Action m_confirmAction;

	protected Action<int, int, bool> m_headAction;

	private string m_number = "({0}/{1})";

	private int m_dataId;

	protected int m_startingId;

	protected int m_cardIdx;

	private int m_curSelectBuffId;

	protected int m_activityID;

	private List<int> m_herdIdList = new List<int>(4);

	protected List<uint> curSelected = new List<uint>();

	private List<string> m_buffs = new List<string>(3);

	private Action<bool> m_showTipAction;

	protected Action<string, string, Vector3> m_setTipAction;

	protected Action m_onClickedConfirm;

	protected int m_maskTimerHandle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnFold = bind.GetComponent<LButton>("btn_fold");
		m_root = bind.GetComponent<RectTransform>("Root");
		m_rootAnimation = bind.GetComponent<RectTransform>("root_animation");
		m_moduleScenarioSelectCard = new UIBindingBinderWrap<ModuleScenarioSelectCard>("ModuleScenarioSelectCard", bind, this);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
		m_btnEditHero = new LButtonBinderWrap<UnityAction>("btn_editHero", bind);
		m_goRight = new GameObjectBinderWrapBool("go_right", bind);
		m_headTable = new LGridViewBinderModuleWrap<ModuleScenarioSelectAssistHead>("head_table", bind, this);
		m_txtBuff1 = new LTextMeshProUGUIBinderWrap<string>("txt_buff_1", bind);
		m_txtBuff2 = new LTextMeshProUGUIBinderWrap<string>("txt_buff_2", bind);
		m_txtBuff3 = new LTextMeshProUGUIBinderWrap<string>("txt_buff_3", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_goBuff1 = new GameObjectBinderWrapBool("go_buff_1", bind);
		m_goBuff2 = new GameObjectBinderWrapBool("go_buff_2", bind);
		m_goBuff3 = new GameObjectBinderWrapBool("go_buff_3", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleScenarioSelectCard.Dispose();
		m_headTable.Dispose();
	}

	public override void Created()
	{
		m_btnEditHero.Add = OnClickEditHero;
		m_btnConfirm.Add = OnClickConfirm;
		m_moduleScenarioSelectCard.Value?.SetAction(OnClickHead);
		m_headTable.SetOnAddAction(OnRefreshCell);
		m_btnFold.onSelected.AddListener(OnSelect);
		m_btnFold.onDeselected.AddListener(OnDeselect);
	}

	public override void Destroy()
	{
		m_herdIdList.Clear();
		curSelected.Clear();
		m_btnEditHero.Remove = OnClickEditHero;
		m_btnConfirm.Remove = OnClickConfirm;
		m_moduleScenarioSelectCard.Value?.RemoveAction();
		if (m_maskTimerHandle != 0)
		{
			TimerMgr.instance.Stop(m_maskTimerHandle);
			m_maskTimerHandle = 0;
		}
		m_btnFold.onSelected.RemoveListener(OnSelect);
		m_btnFold.onDeselected.RemoveListener(OnDeselect);
		base.Destroy();
	}

	public int GetStartingId()
	{
		return m_startingId;
	}

	public int GetDataId()
	{
		return m_dataId;
	}

	public virtual void RefreshView(int activityID, int dataId, int cardIdx, int startingId, List<int> list, int maxNum)
	{
		m_dataId = dataId;
		m_startingId = startingId;
		m_cardIdx = cardIdx;
		m_activityID = activityID;
		if (list != null)
		{
			m_herdIdList.Clear();
			m_herdIdList.AddRange(list);
		}
		RefreshAssistHero(m_herdIdList);
		RefreshCardInfo(dataId, startingId);
		GetBuffsDec(dataId, ref m_buffs);
		RefreshBuffs(m_buffs);
		RefreshShowNumber(m_herdIdList.Count, maxNum);
	}

	public void SetAllAction(Action<int> editHeroAction, Action confirmAction, Action<int, int, bool> headAction)
	{
		m_editHeroAction = null;
		m_confirmAction = null;
		m_headAction = null;
		m_editHeroAction = editHeroAction;
		m_confirmAction = confirmAction;
		m_headAction = headAction;
	}

	public void SetBuffAction(Action<bool> showTipAction, Action<string, string, Vector3> SetTipAction)
	{
		m_showTipAction = showTipAction;
		m_setTipAction = SetTipAction;
	}

	public void SetConfirmAction(Action inAction)
	{
		m_onClickedConfirm = inAction;
	}

	public virtual void SetHardRefreshAction(Action<int, bool> inAction)
	{
	}

	public void RemoveAllAction()
	{
		m_editHeroAction = null;
		m_confirmAction = null;
		m_headAction = null;
		m_showTipAction = null;
		m_setTipAction = null;
	}

	public void RefreshShowNumber(int currernt, int max)
	{
		RefreshNumber(string.Format(m_number, currernt, max));
	}

	public void AddAssistHero(int id)
	{
		if (m_herdIdList.Contains(id))
		{
			MJLog.LogError("已添加过该辅助英雄：{0}", id, ELogModule.Scenario);
			return;
		}
		m_herdIdList.Add(id);
		m_headTable.Count = m_herdIdList.Count;
	}

	public void RefreshAssistHero(List<int> list)
	{
		List<int> value;
		using (ListPool<int>.Get(out value))
		{
			value.AddRange(list);
			m_herdIdList.Clear();
			m_herdIdList.AddRange(value);
			m_headTable.Count = value.Count;
		}
	}

	public void RemoveAssistHero(int id)
	{
		if (!m_herdIdList.Contains(id))
		{
			MJLog.LogError("未添加过该辅助英雄：{0}", id, ELogModule.Scenario);
			return;
		}
		m_herdIdList.Remove(id);
		m_headTable.Count = m_herdIdList.Count;
	}

	public virtual string GetOpenAnim()
	{
		return "anim_ScenarioSelect_104001_unfold";
	}

	public virtual string GetReturnAnim()
	{
		return "anim_ScenarioSelect_104001_fold";
	}

	public void PlayOpenAnimation()
	{
		Animation animation = m_rootAnimation?.GetComponent<Animation>();
		if (animation != null)
		{
			animation.Play(GetOpenAnim());
		}
	}

	public void StopAnimation()
	{
		Animation animation = m_rootAnimation?.GetComponent<Animation>();
		if (animation != null)
		{
			animation.Stop();
		}
	}

	public void PlayFoldAnimation()
	{
		Animation animation = m_rootAnimation?.GetComponent<Animation>();
		if (animation != null && !string.IsNullOrEmpty(GetReturnAnim()))
		{
			animation.Play(GetReturnAnim());
		}
	}

	private void OnClickEditHero()
	{
		m_editHeroAction?.Invoke(m_startingId);
	}

	private Vector3 GetLocalPos(int assistId)
	{
		Vector3 result = Vector3.one;
		foreach (KeyValuePair<GameObject, ModuleScenarioSelectAssistHead> cell in m_headTable.GetCells())
		{
			if (cell.Value.GetAssistId() == assistId)
			{
				result = cell.Value.GetBuffPos();
				break;
			}
		}
		return result;
	}

	protected void RefreshSelectedAssists()
	{
		curSelected.Clear();
		foreach (int herdId in m_herdIdList)
		{
			if (!IsConstAssistId(herdId))
			{
				curSelected.Add((uint)herdId);
			}
		}
	}

	protected virtual void OnClickConfirm()
	{
		m_confirmAction?.Invoke();
		RefreshSelectedAssists();
		AzurWorld.scenarioManager.NewScenario((uint)m_startingId, curSelected.ToArray());
		SetConfirmMask();
	}

	protected void SetConfirmMask()
	{
		m_btnConfirm.Remove = OnClickConfirm;
		m_onClickedConfirm?.Invoke();
		m_maskTimerHandle = TimerMgr.instance.Once((float _) =>
		{
			m_maskTimerHandle = 0;
			m_btnConfirm.Add = OnClickConfirm;
		}, 8f);
	}

	protected virtual void OnClickHead()
	{
		m_headAction?.Invoke(m_startingId, m_cardIdx, arg3: false);
		RefreshTrueEndingReddot();
	}

	protected void RefreshTrueEndingReddot()
	{
		if (m_activityID != 0 && !GameUtil.GetLocalBoolValue(Const.GetRegisterKey_TrueEndingViewed(m_activityID)))
		{
			ScenarioDataHelper dataHelper = AzurWorld.scenarioManager.DataHelper;
			if (dataHelper != null && dataHelper.IsStartingTrueEnding(m_activityID, m_startingId) && dataHelper.IsTrueEndingTimeUnlocked(m_activityID) && dataHelper.IsTrueEndingCondUnlocked(m_activityID))
			{
				GameUtil.SetLocalBoolValue(Const.GetRegisterKey_TrueEndingViewed(m_activityID), flag: true);
				AzurWorld.scenarioManager.MarkTrueEndingReddotDirty();
			}
		}
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, ModuleScenarioSelectAssistHead cell)
	{
		if (index >= m_herdIdList.Count)
		{
			return;
		}
		ModuleScenarioSelectAssistCell.AssistCellState state = ModuleScenarioSelectAssistCell.AssistCellState.None;
		foreach (KeyValuePair<int, TDGameEventsCulStarting> item in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (item.Value.systemId == m_activityID && item.Value.startingId == m_startingId && item.Value.initialCharacter.Contains(m_herdIdList.get_Item(index)))
			{
				state = ModuleScenarioSelectAssistCell.AssistCellState.Default;
				break;
			}
		}
		cell.RefreshSelect(m_herdIdList.get_Item(index), state, OnSelectBuff);
	}

	private void OnSelectBuff(int assistId)
	{
		m_curSelectBuffId = assistId;
		if (m_curSelectBuffId == 0)
		{
			m_showTipAction?.Invoke(obj: false);
			return;
		}
		m_showTipAction?.Invoke(obj: true);
		string arg = string.Empty;
		string arg2 = string.Empty;
		int level = 0;
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistId, out var value))
		{
			level = value.level;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistId, level);
		if (data != null)
		{
			arg = data.name.value;
			arg2 = data.desc.value;
		}
		Vector3 localPos = GetLocalPos(assistId);
		m_setTipAction?.Invoke(arg, arg2, localPos);
	}

	private void GetBuffsDec(int dataId, ref List<string> buffs_list)
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
		if (data == null)
		{
			return;
		}
		buffs_list.Clear();
		foreach (LangString item2 in data.startingDesc)
		{
			string[] array = item2.value.Split("|");
			foreach (string item in array)
			{
				buffs_list.Add(item);
			}
		}
	}

	private bool IsConstAssistId(int id)
	{
		foreach (KeyValuePair<int, TDGameEventsCulStarting> item in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (item.Value.systemId == m_activityID && item.Value.startingId == m_startingId && item.Value.initialCharacter.Contains(id))
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshNumber(string number)
	{
		if (!string.IsNullOrEmpty(number))
		{
			m_txtNumber.Value = number;
		}
	}

	public void SetRightPanelVisible(bool isShow)
	{
		m_goRight.Value = isShow;
		if (!isShow)
		{
			OnSelectBuff(0);
		}
	}

	public void RefreshFoldState(bool isFold)
	{
		m_moduleScenarioSelectCard.Value?.SwitchFold(isFold);
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = !isFold;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = !isFold;
		}
	}

	private void RefreshBuffs(List<string> buffs)
	{
		if (buffs != null && buffs.Count != 0)
		{
			if (buffs.Count > 0 && !string.IsNullOrEmpty(buffs.get_Item(0)))
			{
				m_txtBuff1.Value = buffs.get_Item(0);
				m_goBuff1.Value = true;
			}
			else
			{
				m_goBuff1.Value = false;
			}
			if (buffs.Count > 1 && !string.IsNullOrEmpty(buffs.get_Item(1)))
			{
				m_txtBuff2.Value = buffs.get_Item(1);
				m_goBuff2.Value = true;
			}
			else
			{
				m_goBuff2.Value = false;
			}
			if (buffs.Count > 2 && !string.IsNullOrEmpty(buffs.get_Item(2)))
			{
				m_txtBuff3.Value = buffs.get_Item(2);
				m_goBuff3.Value = true;
			}
			else
			{
				m_goBuff3.Value = false;
			}
		}
	}

	private void RefreshCardInfo(int dataId, int startingId)
	{
		m_moduleScenarioSelectCard.Value?.InitDate(dataId, startingId);
	}

	private void SetBuffVisible(bool isShow)
	{
	}

	private void OnSelect()
	{
		if ((bool)inputActionBinding)
		{
			inputActionBinding.enabled = true;
		}
		if ((bool)navigationBinding)
		{
			navigationBinding.enabled = true;
		}
	}

	private void OnDeselect()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			if ((bool)inputActionBinding)
			{
				inputActionBinding.enabled = false;
			}
			if ((bool)navigationBinding)
			{
				navigationBinding.enabled = false;
			}
		}
	}
}

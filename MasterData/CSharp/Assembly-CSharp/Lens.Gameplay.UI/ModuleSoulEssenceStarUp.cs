using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceStarUp : UIModule
{
	protected const string AFTER_STAR_LIST = "afterStarList";

	protected const string SKILL_LIST = "skillList";

	protected const string COST_LIST = "costList";

	protected const string FILTER_TYPE_TEXT = "filterTypeText";

	protected const string MAX_AREA_ACTIVE = "maxAreaActive";

	protected const string ON_CLICK_AUTO = "OnClickAuto";

	protected const string ON_CLICK_STAR_UP = "OnClickStarUp";

	protected const string CUR_STAR_LIST = "curStarList";

	protected const string COST_AREA_ACTIVE = "costAreaActive";

	protected const string ACTIVE_COST_BTN_LEFT = "active_costBtnLeft";

	protected const string TXT_COST_BTN = "txt_costBtn";

	protected LListBinderModuleWrap<cellStarContainer> m_afterStarList;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_skillList;

	protected LListBinderModuleWrap<CellSoulEssenceSubmitItem> m_costList;

	protected LTextMeshProUGUIBinderWrap<string> m_filterTypeText;

	protected GameObjectBinderWrapBool m_maxAreaActive;

	protected LButtonBinderWrap<UnityAction> m_onClickAuto;

	protected LButtonBinderWrap<UnityAction> m_onClickStarUp;

	protected LListBinderModuleWrap<cellStarContainer> m_curStarList;

	protected GameObjectBinderWrapBool m_costAreaActive;

	protected GameObjectBinderWrapBool m_activeCostBtnLeft;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCostBtn;

	protected const string SKILL_LIST_TRANS = "skillListTrans";

	protected const string TOP_PART_ANIMATOR = "topPartAnimator";

	protected const string GO_AFTER_STAR_NODE = "go_afterStarNode";

	protected const string GO_BEFORE_STAR_NODE = "go_beforeStarNode";

	protected RectTransform m_skillListTrans;

	protected Animator m_topPartAnimator;

	protected RectTransform m_goAfterStarNode;

	protected RectTransform m_goBeforeStarNode;

	private const string TopPartAnimTriggerNormal = "Normal";

	private const string TopPartAnimTriggerLevelUp = "LevelUp";

	private const string TopPartAnimTriggerLevelUpMax = "LevelUpMax";

	private const string TopPartAnimTriggerMax = "Max";

	private const string CurStarRefreshTimerKey = "CurStarRefresh";

	private const string AfterStarLevelUpTimerKey = "AfterStarLevelUp";

	private const string AfterStarWaitTimerKey = "AfterStarWait";

	private const float CurStarRefreshDelay = 0.6f;

	private const float AfterStarWaitDelay = 1.5f;

	private TimerComponent m_timer;

	private int MaxStar = TDGameTable.GetData("SOULESSENCE_MAX_GRADE").intVal;

	private const int MaxCostSlot = 4;

	private int m_soulEssenceGuid;

	private bool m_reachStarCap;

	private float m_skillDesAlpha = 1f;

	private int m_curStarNum = 1;

	private int m_targetStarNum;

	private bool m_isMax;

	private EAnimType m_refreshAnimType;

	private readonly List<SoulEssenceManager.SelectItem> m_selectItems = new List<SoulEssenceManager.SelectItem>();

	private readonly List<CellSoulEssenceSkillItemParams> m_skillListData = new List<CellSoulEssenceSkillItemParams>();

	private readonly List<CellSoulEssenceSubmitItemParams> m_costListData = new List<CellSoulEssenceSubmitItemParams>();

	private CellSoulEssenceSubmitItem m_currentSelectCostCell;

	private const string BOTTOM_GROUP_MAIN = "Main";

	private const string BOTTOM_GROUP_REDUCE = "ReduceGroup";

	private UIInputActionBinding m_inputActionBinding;

	private UINavigationBinding m_navigationBinding;

	public override void BindComponent()
	{
		base.BindComponent();
		m_skillListTrans = bind.GetComponent<RectTransform>("skillListTrans");
		m_topPartAnimator = bind.GetComponent<Animator>("topPartAnimator");
		m_goAfterStarNode = bind.GetComponent<RectTransform>("go_afterStarNode");
		m_goBeforeStarNode = bind.GetComponent<RectTransform>("go_beforeStarNode");
		m_afterStarList = new LListBinderModuleWrap<cellStarContainer>("afterStarList", bind, this);
		m_skillList = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("skillList", bind, this);
		m_costList = new LListBinderModuleWrap<CellSoulEssenceSubmitItem>("costList", bind, this);
		m_filterTypeText = new LTextMeshProUGUIBinderWrap<string>("filterTypeText", bind);
		m_maxAreaActive = new GameObjectBinderWrapBool("maxAreaActive", bind);
		m_onClickAuto = new LButtonBinderWrap<UnityAction>("OnClickAuto", bind);
		m_onClickStarUp = new LButtonBinderWrap<UnityAction>("OnClickStarUp", bind);
		m_curStarList = new LListBinderModuleWrap<cellStarContainer>("curStarList", bind, this);
		m_costAreaActive = new GameObjectBinderWrapBool("costAreaActive", bind);
		m_activeCostBtnLeft = new GameObjectBinderWrapBool("active_costBtnLeft", bind);
		m_txtCostBtn = new LTextMeshProUGUIBinderWrap<string>("txt_costBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_afterStarList.Dispose();
		m_skillList.Dispose();
		m_costList.Dispose();
		m_curStarList.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_skillList.SetOnAddAction(OnSkillItemAdd);
		m_costList.SetOnAddAction(OnCostItemAdd);
		m_curStarList.SetOnAddAction(OnCurStarItemAdd);
		m_afterStarList.SetOnAddAction(OnAfterStarItemAdd);
		m_onClickAuto.Add = OnClickAuto;
		m_onClickStarUp.Add = OnClickStarUp;
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		string parentPageName = GetParentPageName();
		UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Down, OnSquareKeyDown);
		UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Up, OnSquareKeyUp);
	}

	public override void OnClose()
	{
		string parentPageName = GetParentPageName();
		UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Down, OnSquareKeyDown);
		UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Up, OnSquareKeyUp);
		base.OnClose();
		m_timer?.RemoveTimer("CurStarRefresh");
		m_timer?.RemoveTimer("AfterStarLevelUp");
		m_timer?.RemoveTimer("AfterStarWait");
		m_skillList.SetOnAddAction(null);
		m_costList.SetOnAddAction(null);
		m_curStarList.SetOnAddAction(null);
		m_afterStarList.SetOnAddAction(null);
		m_selectItems.Clear();
	}

	public void InitModule(int soulEssenceGuid, bool playInitAnimation = true)
	{
		m_soulEssenceGuid = soulEssenceGuid;
		m_selectItems.Clear();
		m_reachStarCap = false;
		RefreshView(EAnimType.Init, playInitAnimation);
	}

	private void RefreshView(EAnimType type, bool playAnimation = true)
	{
		m_refreshAnimType = type;
		m_activeCostBtnLeft.Value = false;
		m_txtCostBtn.Value = TDWordsTable.GetValue("ui_btn_text_soulessence_upgrade");
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		m_isMax = soulessenceItem.star >= MaxStar;
		m_costAreaActive.Value = !m_isMax;
		m_maxAreaActive.Value = m_isMax;
		RefreshCost();
		if (playAnimation)
		{
			PlayAnimation(type);
		}
	}

	public void PlayAnimation(EAnimType type)
	{
		if (!(m_topPartAnimator == null))
		{
			switch (type)
			{
			case EAnimType.Init:
				SetTopPartAnimatorTrigger(m_isMax ? "Max" : "Normal");
				break;
			case EAnimType.StarUp:
				SetTopPartAnimatorTrigger(m_isMax ? "LevelUpMax" : "LevelUp");
				break;
			}
		}
	}

	private void SetTopPartAnimatorTrigger(string trigger)
	{
		m_topPartAnimator.SetTrigger(trigger);
	}

	public void RefreshCost()
	{
		RefreshCostSummary();
		RefreshCostList();
		RefreshBottomCutsGroupByCell(m_currentSelectCostCell);
	}

	private void RefreshCostSummary()
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		Tuple<int, int, bool> starUpSelectItem = AzurWorld.SoulEssenceMgr.getStarUpSelectItem(m_selectItems, m_soulEssenceGuid);
		int num = soulessenceItem.star - 1;
		if (m_selectItems.Count == 0)
		{
			m_targetStarNum = Mathf.Min(num + 1, MaxStar - 1);
		}
		else
		{
			m_targetStarNum = Mathf.Clamp(starUpSelectItem.Item2 - 1, 1, MaxStar - 1);
		}
		int num2 = MaxStar - soulessenceItem.star;
		m_reachStarCap = m_selectItems.Count > 0 && starUpSelectItem.Item1 >= num2;
		RefreshStarList(soulessenceItem);
		RefreshSkillList(soulessenceItem);
		RefreshAutoBtnText();
	}

	private void RefreshAutoBtnText()
	{
		m_filterTypeText.Value = TDWordsTable.GetValue(m_reachStarCap ? "ui_soulessence_auto_clear" : "ui_soulessence_auto_put");
	}

	private void RefreshCostAfterSelectChange(int slotIndex)
	{
		RefreshCostSummary();
		RefreshCostCell(slotIndex);
	}

	private void RefreshCostCell(int slotIndex)
	{
		if (slotIndex >= 0 && slotIndex < m_costListData.Count && m_costList.ModuleTable != null && m_costList.ModuleTable.TryGetCell(slotIndex, out var cell))
		{
			cell?.UpdateSelectView();
		}
	}

	private void RefreshStarList(SoulEssenceManager.SoulessenceItem currSpData)
	{
		m_curStarNum = currSpData.star - 1;
		if (m_refreshAnimType == EAnimType.StarUp)
		{
			m_refreshAnimType = EAnimType.None;
			DelayRefreshStarLists();
			return;
		}
		m_timer?.RemoveTimer("CurStarRefresh");
		m_timer?.RemoveTimer("AfterStarLevelUp");
		m_timer?.RemoveTimer("AfterStarWait");
		m_afterStarList.Count = MaxStar - 1;
		m_curStarList.Count = MaxStar - 1;
	}

	private void DelayRefreshStarLists()
	{
		m_timer?.RemoveTimer("CurStarRefresh");
		m_timer?.RemoveTimer("AfterStarLevelUp");
		m_timer?.RemoveTimer("AfterStarWait");
		EnsureAfterStarListCells();
		m_timer?.AddTimerOnce("CurStarRefresh", (float _) =>
		{
			m_curStarList.Count = MaxStar - 1;
		}, 0.6f);
		int levelUpIndex = m_curStarNum - 1;
		int waitIndex = m_targetStarNum - 1;
		PlayAfterStarUpCellAnims(levelUpIndex);
		if (!m_isMax && waitIndex >= 0 && waitIndex < MaxStar - 1)
		{
			m_timer?.AddTimerOnce("AfterStarWait", (float _) =>
			{
				PlayAfterStarCellAnim(waitIndex, ESoulEseenceAnimType.Wait);
			}, 1.5f);
		}
	}

	private void PlayAfterStarUpCellAnims(int levelUpIndex)
	{
		for (int i = 0; i < levelUpIndex; i++)
		{
			PlayAfterStarCellAnim(i, ESoulEseenceAnimType.Act);
		}
		PlayAfterStarCellAnim(levelUpIndex, ESoulEseenceAnimType.LevelUp);
	}

	private void PlayAfterStarCellAnim(int index, ESoulEseenceAnimType animType)
	{
		if (index >= 0 && index < MaxStar - 1 && m_afterStarList.ModuleTable != null && m_afterStarList.ModuleTable.TryGetCell(index, out var cell))
		{
			cell?.Refresh(2, animType);
		}
	}

	private void EnsureAfterStarListCells()
	{
		if (m_afterStarList.ModuleTable == null || m_afterStarList.ModuleTable.Count() <= 0)
		{
			m_afterStarList.Count = MaxStar - 1;
		}
	}

	private void RefreshSkillList(SoulEssenceManager.SoulessenceItem currSpData)
	{
		m_skillListData.Clear();
		bool flag = m_targetStarNum > m_curStarNum;
		if (AzurWorld.SoulEssenceMgr.getExclusiveSkill(currSpData.soulEssenceId, currSpData.star - 1) != null)
		{
			AccessoryManager.SkillEntry exclusiveSkill = AzurWorld.SoulEssenceMgr.getExclusiveSkill(currSpData.soulEssenceId, currSpData.star - 1);
			int skillLv = exclusiveSkill.skillLv;
			string skillDesc = AzurWorld.SoulEssenceMgr.getExclusiveSkill(currSpData.soulEssenceId, m_curStarNum).skillDesc;
			if (flag)
			{
				skillLv = AzurWorld.SoulEssenceMgr.getExclusiveSkill(currSpData.soulEssenceId, m_targetStarNum).skillLv;
				skillDesc = AzurWorld.SoulEssenceMgr.getExclusiveSkill(currSpData.soulEssenceId, m_targetStarNum).skillDesc;
			}
			m_skillListData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill.skillName ?? string.Empty),
				skillLv = exclusiveSkill.skillLv,
				nextSkillLv = skillLv,
				id = exclusiveSkill.id,
				skillEntryId = exclusiveSkill.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(currSpData.soulEssenceId).validProfession,
				skillDesc = skillDesc
			});
		}
		List<AccessoryManager.SkillEntry> skillEntry = AzurWorld.SoulEssenceMgr.getSkillEntry(currSpData.soulEssenceId, currSpData.star - 1);
		List<AccessoryManager.SkillEntry> list = null;
		if (flag)
		{
			list = AzurWorld.SoulEssenceMgr.getSkillEntry(currSpData.soulEssenceId, m_targetStarNum);
		}
		for (int i = 0; i < skillEntry.Count; i++)
		{
			AccessoryManager.SkillEntry skillEntry2 = skillEntry.get_Item(i);
			int skillLv2 = skillEntry2.skillLv;
			if (flag && list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j).skillEntryId == skillEntry2.skillEntryId)
					{
						skillLv2 = list.get_Item(j).skillLv;
						break;
					}
				}
			}
			m_skillListData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (skillEntry2.skillName ?? string.Empty),
				skillLv = skillEntry2.skillLv,
				nextSkillLv = skillLv2,
				id = skillEntry2.id,
				skillEntryId = skillEntry2.skillEntryId,
				locked = skillEntry2.bLock,
				bExclusive = false
			});
		}
		m_skillList.Count = m_skillListData.Count;
		RefreshSkillListLayout();
	}

	private void RefreshSkillListLayout()
	{
		if (m_skillListTrans == null || !m_skillListTrans.gameObject.activeInHierarchy)
		{
			return;
		}
		for (int i = 0; i < m_skillListTrans.childCount; i++)
		{
			RectTransform rectTransform = m_skillListTrans.GetChild(i) as RectTransform;
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillListTrans);
	}

	private void RefreshCostList()
	{
		m_costListData.Clear();
		List<SoulEssenceManager.SelectItem> list = BuildDisplaySelectItems();
		for (int i = 0; i < 4; i++)
		{
			SoulEssenceManager.SelectItem selectItem = ((i < list.Count) ? list.get_Item(i) : null);
			if (selectItem == null)
			{
				m_costListData.Add(new CellSoulEssenceSubmitItemParams
				{
					empty = true,
					itemType = 0,
					itemId = 0,
					guid = 0,
					itemSelectNum = 0,
					itemNum = 0,
					bMuti = true,
					selectDeltaFunc = (int cellIndex, int delta) =>
					{
						if (delta <= 0)
						{
							return false;
						}
						OnClickAddCostSlot();
						return true;
					},
					clickAddBtnCallback = OnClickAddCostSlot,
					selectCallback = OnCostCellSelect,
					deselectCallback = OnCostCellDeselect
				});
				continue;
			}
			int itemType = selectItem.itemType;
			int num = selectItem.itemId;
			int guid = selectItem.guid;
			int itemNum = 1;
			int level = 0;
			int rarity = 0;
			int lockState = 0;
			int getTime = 0;
			switch (itemType)
			{
			case 3:
				itemNum = AzurWorld.BagMgr.getItemNumByItemId(num);
				rarity = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(num).rarity;
				break;
			case 9:
			{
				SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(guid);
				if (soulessenceItem != null)
				{
					num = soulessenceItem.soulEssenceId;
					level = soulessenceItem.level;
					lockState = (soulessenceItem.bLock ? 1 : 0);
					getTime = soulessenceItem.getTime;
					rarity = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(num).rarity;
				}
				break;
			}
			}
			m_costListData.Add(new CellSoulEssenceSubmitItemParams
			{
				empty = false,
				itemType = itemType,
				itemId = num,
				guid = guid,
				itemSelectNum = ((selectItem.itemSelectNum <= 0) ? 1 : selectItem.itemSelectNum),
				itemNum = itemNum,
				level = level,
				rarity = rarity,
				getTime = getTime,
				lockState = lockState,
				bMuti = (itemType == 3),
				selectDeltaFunc = (int cellIndex, int delta) => ValidateCostItemSelectChange(cellIndex, delta),
				clickAddBtnCallback = null,
				selectCallback = OnCostCellSelect,
				deselectCallback = OnCostCellDeselect
			});
		}
		m_costList.Count = m_costListData.Count;
		for (int num2 = 0; num2 < m_costListData.Count; num2++)
		{
			if (m_costList.ModuleTable != null && m_costList.ModuleTable.TryGetCell(num2, out var cell))
			{
				cell?.Refresh(m_costListData.get_Item(num2), num2);
			}
		}
		if (m_navigationBinding != null)
		{
			m_navigationBinding.ResetCurrentArea();
		}
	}

	private bool ValidateCostItemSelectChange(int slotIndex, int delta)
	{
		if (m_selectItems == null || slotIndex < 0 || slotIndex >= m_costListData.Count)
		{
			return false;
		}
		return ApplyStarUpSelectChange(m_costListData.get_Item(slotIndex), delta, slotIndex);
	}

	private bool ApplyStarUpSelectChange(CellSoulEssenceSubmitItemParams cellData, int delta, int costSlotIndex = -1)
	{
		if (cellData == null || cellData.empty || m_selectItems == null)
		{
			return false;
		}
		SoulEssenceManager.SoulEssenceCostSlotSelectResult ev = AzurWorld.SoulEssenceMgr.EvaluateStarUpSelectDelta(m_selectItems, m_soulEssenceGuid, cellData, delta, 4, costSlotIndex);
		CellSoulEssenceSubmitItemParams costCellData = ((costSlotIndex >= 0 && costSlotIndex < m_costListData.Count) ? m_costListData.get_Item(costSlotIndex) : null);
		return ApplyStarUpSelectResult(ev, costCellData, costSlotIndex);
	}

	private bool ValidateStarMaterialSelectChangeFromMaterialPage(CellSoulEssenceSubmitItemParams cellData, int delta)
	{
		return ApplyStarUpSelectChange(cellData, delta);
	}

	private bool ApplyStarUpSelectResult(SoulEssenceManager.SoulEssenceCostSlotSelectResult ev, CellSoulEssenceSubmitItemParams costCellData = null, int costSlotIndex = -1)
	{
		if (!ev.Success)
		{
			ShowStarMaterialSelectRejectMsg(ev.RejectReason);
			return false;
		}
		if (ev.RemoveItem)
		{
			if (ev.RemoveIndex >= 0 && ev.RemoveIndex < m_selectItems.Count)
			{
				m_selectItems.RemoveAt(ev.RemoveIndex);
			}
			RefreshCost();
			return true;
		}
		if (ev.AddItem && ev.ItemToAdd != null)
		{
			m_selectItems.Add(ev.ItemToAdd);
			RefreshCost();
			return true;
		}
		if (ev.UpdateIndex >= 0 && ev.UpdateIndex < m_selectItems.Count && m_selectItems.get_Item(ev.UpdateIndex) != null)
		{
			m_selectItems.get_Item(ev.UpdateIndex).itemSelectNum = ev.NewQuantity;
			if (costCellData != null)
			{
				costCellData.itemSelectNum = ev.NewQuantity;
			}
			if (ev.NewQuantity <= 0 || costSlotIndex < 0)
			{
				RefreshCost();
			}
			else
			{
				RefreshCostAfterSelectChange(costSlotIndex);
			}
			return true;
		}
		return false;
	}

	private List<SoulEssenceManager.SelectItem> BuildDisplaySelectItems()
	{
		List<SoulEssenceManager.SelectItem> list = new List<SoulEssenceManager.SelectItem>();
		if (m_selectItems == null)
		{
			return list;
		}
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
			if (selectItem != null && selectItem.itemType == 3)
			{
				list.Add(selectItem);
			}
		}
		for (int j = 0; j < m_selectItems.Count; j++)
		{
			SoulEssenceManager.SelectItem selectItem2 = m_selectItems.get_Item(j);
			if (selectItem2 != null && selectItem2.itemType == 9)
			{
				list.Add(selectItem2);
			}
		}
		return list;
	}

	private void OnSelectItemChangeFromMaterialPage(List<SoulEssenceManager.SelectItem> selectItems)
	{
		if (selectItems == null)
		{
			m_selectItems.Clear();
		}
		else if (selectItems != m_selectItems)
		{
			m_selectItems.Clear();
			m_selectItems.AddRange(CloneSelectItems(selectItems));
		}
		RefreshView(EAnimType.None);
	}

	private void OnClickAuto()
	{
		if (m_reachStarCap && m_selectItems.Count > 0)
		{
			m_selectItems.Clear();
			RefreshView(EAnimType.None);
			return;
		}
		Tuple<List<SoulEssenceManager.SelectItem>, int> itemsForAutoStarSelect = AzurWorld.SoulEssenceMgr.getItemsForAutoStarSelect(m_soulEssenceGuid);
		List<SoulEssenceManager.SelectItem> autoItems = itemsForAutoStarSelect.Item1;
		switch (itemsForAutoStarSelect.Item2)
		{
		case 0:
			ShowFlyMsg("notice_ui_no_soulessence");
			return;
		case 1:
		case 2:
			m_selectItems.Clear();
			m_selectItems.AddRange(CloneSelectItems(autoItems));
			break;
		case 3:
			m_selectItems.Clear();
			if (autoItems.Count > 0)
			{
				ShowUnLockedSoulTips(autoItems, () =>
				{
					m_selectItems.AddRange(CloneSelectItems(autoItems));
					RefreshView(EAnimType.None);
				});
			}
			return;
		}
		RefreshView(EAnimType.None);
	}

	private void ShowUnLockedSoulTips(List<SoulEssenceManager.SelectItem> lockedCandidates, Action afterUnlockConfirm)
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		for (int i = 0; i < lockedCandidates.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = lockedCandidates.get_Item(i);
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(selectItem.guid);
			list.Add(new CellBasicItemParams
			{
				itemType = 9,
				itemId = soulessenceItem.soulEssenceId,
				guid = (ulong)selectItem.guid,
				qualityLineActive = true,
				noTip = true,
				noReddot = true
			});
		}
		if (list.Count == 0)
		{
			afterUnlockConfirm?.Invoke();
			return;
		}
		pageSoulEssenceTipUIOptions pageSoulEssenceTipUIOptions2 = ClassManager.Get<pageSoulEssenceTipUIOptions>();
		pageSoulEssenceTipUIOptions2.txtContent = TDWordsTable.GetValue("ui_soulessence_auto_unlock_notice");
		pageSoulEssenceTipUIOptions2.itemList = list;
		pageSoulEssenceTipUIOptions2.confirmCallback = () =>
		{
			UnlockLockedSoulsAndProceed(lockedCandidates, afterUnlockConfirm);
		};
		UIManager.Open("pageSoulEssenceTip", pageSoulEssenceTipUIOptions2);
	}

	private void UnlockLockedSoulsAndProceed(List<SoulEssenceManager.SelectItem> lockedCandidates, Action afterUnlockConfirm)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < lockedCandidates.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = lockedCandidates.get_Item(i);
			if (selectItem != null && selectItem.guid != 0)
			{
				SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(selectItem.guid);
				if (soulessenceItem != null && soulessenceItem.bLock)
				{
					list.Add((uint)soulessenceItem.guid);
				}
			}
		}
		if (list.Count == 0)
		{
			afterUnlockConfirm?.Invoke();
			return;
		}
		AzurWorld.SoulEssenceMgr.req_lockMultipleSoulEssences(list.ToArray(), bLock: false, (int errorCode, object _) =>
		{
			if (errorCode == 0)
			{
				afterUnlockConfirm?.Invoke();
			}
		});
	}

	private void OnClickAddCostSlot()
	{
		pageSoulEssenceMaterialOptions pageSoulEssenceMaterialOptions2 = ClassManager.Get<pageSoulEssenceMaterialOptions>();
		pageSoulEssenceMaterialOptions2.funcType = 2;
		pageSoulEssenceMaterialOptions2.selectItems = m_selectItems;
		pageSoulEssenceMaterialOptions2.soulEssenceGuid = m_soulEssenceGuid;
		pageSoulEssenceMaterialOptions2.onSelectItemChange = OnSelectItemChangeFromMaterialPage;
		pageSoulEssenceMaterialOptions2.onStarMaterialSelectDelta = ValidateStarMaterialSelectChangeFromMaterialPage;
		UIManager.Open("pageSoulEssenceMaterial", pageSoulEssenceMaterialOptions2);
	}

	private void ShowStarMaterialSelectRejectMsg(SoulEssenceManager.ESoulEssenceSelectRejectReason reason)
	{
		switch (reason)
		{
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.MaterialSlotFull:
			ShowFlyMsg("ui_soulessence_material_num_limit");
			break;
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.SoulLocked:
			ShowFlyMsg("ui_soulessence_lock_tip");
			break;
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.StarOverFlow:
			ShowFlyMsg("ui_soulessence_star_limit");
			break;
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.ExpOverflow:
			break;
		}
	}

	private string BuildStarUpConsumeConfirmContent(SoulEssenceManager.SoulEssenceCostWarnCollectResult warnCollect)
	{
		List<string> list = new List<string>(4);
		if (warnCollect.WarnHighRarity)
		{
			list.Add(TDWordsTable.Get("soul_essence_star_up_high_rarity"));
		}
		if (warnCollect.WarnStarred)
		{
			list.Add(TDWordsTable.Get("soul_essence_star_up_already_starred"));
		}
		if (warnCollect.WarnStrengthened)
		{
			list.Add(TDWordsTable.Get("soul_essence_star_up_already_enhanced"));
		}
		if (warnCollect.WarnOverStar)
		{
			list.Add(TDWordsTable.Get("soul_essence_star_up_exceed_max"));
		}
		string text = ((list.Count > 0) ? list.get_Item(0) : string.Empty);
		string text2 = ((list.Count > 1) ? ("、" + list.get_Item(1)) : string.Empty);
		string text3 = ((list.Count > 2) ? ("、" + list.get_Item(2)) : string.Empty);
		string text4 = ((list.Count > 3) ? ("、" + list.get_Item(3)) : string.Empty);
		return string.Format(TDWordsTable.GetValue("ui_soulessence_consume_second_check_notice"), text, text2, text3, text4);
	}

	private void ShowStarUpConsumeConfirmTip()
	{
		SoulEssenceManager.SoulEssenceCostWarnCollectResult warnCollect = AzurWorld.SoulEssenceMgr.CollectWarnSoulEssencesInCost(m_selectItems, m_soulEssenceGuid);
		if ((warnCollect.Result == null || warnCollect.Result.Count <= 0) && !warnCollect.WarnOverStar)
		{
			ProceedStarUpRequest();
			return;
		}
		string txtContent = BuildStarUpConsumeConfirmContent(warnCollect);
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		for (int i = 0; i < warnCollect.Result.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = warnCollect.Result.get_Item(i);
			if (selectItem != null && selectItem.itemType == 9)
			{
				SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(selectItem.guid);
				list.Add(new CellBasicItemParams
				{
					itemType = 9,
					itemId = soulessenceItem.soulEssenceId,
					guid = (ulong)soulessenceItem.guid,
					qualityLineActive = true,
					noTip = true,
					noReddot = true
				});
			}
		}
		pageSoulEssenceTipUIOptions pageSoulEssenceTipUIOptions2 = ClassManager.Get<pageSoulEssenceTipUIOptions>();
		pageSoulEssenceTipUIOptions2.txtContent = txtContent;
		pageSoulEssenceTipUIOptions2.itemList = list;
		pageSoulEssenceTipUIOptions2.confirmCallback = ProceedStarUpRequest;
		UIManager.Open("pageSoulEssenceTip", pageSoulEssenceTipUIOptions2);
	}

	private void OnClickStarUp()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1014).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		Tuple<int, int, bool> starUpSelectItem = AzurWorld.SoulEssenceMgr.getStarUpSelectItem(m_selectItems, m_soulEssenceGuid);
		if (m_selectItems.Count == 0 || starUpSelectItem.Item1 <= 0)
		{
			ShowFlyMsg("notice_soulessence_no_item");
		}
		else
		{
			ShowStarUpConsumeConfirmTip();
		}
	}

	private void ProceedStarUpRequest()
	{
		CSRisingStarSoulEssence cSRisingStarSoulEssence = ProtoFactory.Get<CSRisingStarSoulEssence>();
		cSRisingStarSoulEssence.SetGuid((uint)m_soulEssenceGuid);
		List<uint> list = new List<uint>();
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
			if (selectItem.itemType == 3)
			{
				SoulEssenceAddLvCost soulEssenceAddLvCost = ProtoFactory.Get<SoulEssenceAddLvCost>();
				soulEssenceAddLvCost.SetId((uint)selectItem.itemId);
				soulEssenceAddLvCost.SetNum((uint)selectItem.itemSelectNum);
				cSRisingStarSoulEssence.costItems.Add(soulEssenceAddLvCost);
			}
			else if (selectItem.itemType == 9)
			{
				list.Add((uint)selectItem.guid);
			}
		}
		cSRisingStarSoulEssence.guids = list.ToArray();
		AzurWorld.SoulEssenceMgr.req_risingStarSoulEssence(cSRisingStarSoulEssence, (int errorCode, object _) =>
		{
			if (errorCode == 0)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Equip_StarUp");
				m_selectItems.Clear();
				RefreshView(EAnimType.StarUp);
			}
		});
	}

	private void OnCurStarItemAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		cell = m_curStarList.ModuleTable?.Spawn(go, index);
		cell?.Refresh(2, (index < m_curStarNum) ? ESoulEseenceAnimType.Act : ESoulEseenceAnimType.Idle);
	}

	private void OnAfterStarItemAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		cell = m_afterStarList.ModuleTable?.Spawn(go, index);
		cell?.Refresh(2, GetAfterStarAnimType(index));
	}

	private ESoulEseenceAnimType GetAfterStarAnimType(int index)
	{
		if (index < m_curStarNum)
		{
			return ESoulEseenceAnimType.Act;
		}
		if (index >= m_curStarNum && index <= m_targetStarNum - 1)
		{
			return ESoulEseenceAnimType.Wait;
		}
		return ESoulEseenceAnimType.Idle;
	}

	private void OnSkillItemAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		if (cell != null && index >= 0 && index < m_skillListData.Count)
		{
			cell.Refresh(m_skillListData.get_Item(index));
		}
	}

	private void OnCostItemAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSubmitItem cell)
	{
		if (cell != null && index >= 0 && index < m_costListData.Count)
		{
			CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = m_costListData.get_Item(index);
			cellSoulEssenceSubmitItemParams.selectCallback = OnCostCellSelect;
			cellSoulEssenceSubmitItemParams.deselectCallback = OnCostCellDeselect;
			cell.Refresh(m_costListData.get_Item(index), index);
		}
	}

	private static void ShowFlyMsg(string wordsKey)
	{
		string value = TDWordsTable.GetValue(wordsKey);
		if (!string.IsNullOrEmpty(value))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	private static List<SoulEssenceManager.SelectItem> CloneSelectItems(List<SoulEssenceManager.SelectItem> src)
	{
		List<SoulEssenceManager.SelectItem> list = new List<SoulEssenceManager.SelectItem>();
		if (src == null)
		{
			return list;
		}
		for (int i = 0; i < src.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = src.get_Item(i);
			if (selectItem != null)
			{
				list.Add(new SoulEssenceManager.SelectItem
				{
					itemType = selectItem.itemType,
					itemId = selectItem.itemId,
					guid = selectItem.guid,
					itemSelectNum = selectItem.itemSelectNum
				});
			}
		}
		return list;
	}

	public static bool IsSoulEssenceHighRarityWarn(SoulEssenceManager.SoulessenceItem soul)
	{
		if (soul == null)
		{
			return false;
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soul.soulEssenceId);
		if (data.id != 0)
		{
			return data.rarity >= 3;
		}
		return false;
	}

	public static List<SoulEssenceManager.SelectItem> CollectHighRarityWarnSoulsInItems(List<SoulEssenceManager.SelectItem> items)
	{
		List<SoulEssenceManager.SelectItem> list = new List<SoulEssenceManager.SelectItem>();
		if (items == null)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < items.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = items.get_Item(i);
			if (selectItem != null && selectItem.itemType == 9 && selectItem.guid != 0 && !hashSet.Contains(selectItem.guid) && IsSoulEssenceHighRarityWarn(AzurWorld.SoulEssenceMgr.getsoulessenceItem(selectItem.guid)))
			{
				hashSet.Add(selectItem.guid);
				list.Add(selectItem);
			}
		}
		return list;
	}

	private void OnSquareKeyDown(bool isPressed)
	{
		if (m_currentSelectCostCell != null)
		{
			m_currentSelectCostCell.OnDownReduceBtn();
		}
	}

	private void OnSquareKeyUp(bool isPressed)
	{
		if (m_currentSelectCostCell != null)
		{
			m_currentSelectCostCell.OnUpReduceBtn();
		}
	}

	private void OnCostCellSelect(CellSoulEssenceSubmitItem cell)
	{
		m_currentSelectCostCell = cell;
		RefreshBottomCutsGroupByCell(cell);
	}

	private void OnCostCellDeselect(CellSoulEssenceSubmitItem cell)
	{
		if (m_currentSelectCostCell == cell)
		{
			m_currentSelectCostCell = null;
		}
	}

	private void RefreshBottomCutsGroupByCell(CellSoulEssenceSubmitItem cell)
	{
		if (m_inputActionBinding != null)
		{
			CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = cell?.Data;
			if (cellSoulEssenceSubmitItemParams != null && cellSoulEssenceSubmitItemParams.itemSelectNum > 0)
			{
				m_inputActionBinding.SetBottomCutsGroupInitName("ReduceGroup", "Default", bDispatchEvent: true);
			}
			else
			{
				m_inputActionBinding.SetBottomCutsGroupInitName("Main", "Default", bDispatchEvent: true);
			}
		}
	}
}

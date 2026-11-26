using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Gameplay.UI.Page.Common;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceLevelUp : UIModule
{
	protected const string CURRENT_EXP_BAR = "currentExpBar";

	protected const string COST_LIST = "costList";

	protected const string LEVEL_UP_BTN = "levelUpBtn";

	protected const string OPTION_LIST = "optionList";

	protected const string FILTER_CONTENT_ACTIVE = "filterContentActive";

	protected const string TXT_LV = "txt_lv";

	protected const string TXT_LIMIT_LV = "txt_limitLv";

	protected const string TXT_EXP = "txt_exp";

	protected const string TXT_FILTER_TYPE = "txt_filterType";

	protected const string TXT_CURRENT_FILTER = "txt_currentFilter";

	protected const string ON_CLICK_AUTO_BTN = "onClickAutoBtn";

	protected const string ON_CLICK_FILTER_BTN = "onClickFilterBtn";

	protected const string MODULE_SOUL_ESSENCE_ATT = "moduleSoulEssenceAtt";

	protected const string TXT_LOCK = "txt_lock";

	protected const string TXT_NEXT_LV = "txt_next_lv";

	protected const string ACTIVE_ABLE_STACK = "active_ableStack";

	protected const string ACTIVE_DISABLE_STACK = "active_disableStack";

	protected const string CLICK_ABLE_STACK = "click_ableStack";

	protected const string TXT_NEXT_LIMIT_LV = "txt_next_limitLv";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected const string DISACTIVE_ARROW = "disactive_arrow";

	protected const string TXT_NEXTEXP = "txt_nextexp";

	protected const string INERTACTIVE_MAX_PART = "inertactive_maxPart";

	protected const string INERTACTIVE_LOCK_PART = "inertactive_lockPart";

	protected const string INERTACTIVE_UPGRATE_PART = "inertactive_upgratePart";

	protected const string GAMEPAD_BTN_POP = "gamepadBtnPop";

	protected LImageBinderWrapFloat m_currentExpBar;

	protected LGridViewBinderModuleWrap<CellSoulEssenceSubmitItem> m_costList;

	protected UIBindingBinderWrap<ModuleCommonBtn> m_levelUpBtn;

	protected LListBinderModuleWrap<CellFilterSortDropDown> m_optionList;

	protected GameObjectBinderWrapBool m_filterContentActive;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLimitLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFilterType;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrentFilter;

	protected LButtonBinderWrap<UnityAction> m_onClickAutoBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickFilterBtn;

	protected UIBindingBinderWrap<ModuleSoulEssenceAttr> m_moduleSoulEssenceAtt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLv;

	protected GameObjectBinderWrapBool m_activeAbleStack;

	protected GameObjectBinderWrapBool m_activeDisableStack;

	protected LButtonBinderWrap<UnityAction> m_clickAbleStack;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLimitLv;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected GameObjectBinderWrapBool m_disactiveArrow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextexp;

	protected CanvasGroupBinderWrapBool m_inertactiveMaxPart;

	protected CanvasGroupBinderWrapBool m_inertactiveLockPart;

	protected CanvasGroupBinderWrapBool m_inertactiveUpgratePart;

	protected LButtonBinderWrap<UnityAction> m_gamepadBtnPop;

	protected const string BOARD_ANIMATOR = "boardAnimator";

	protected Animator m_boardAnimator;

	private const int MaxCostSlot = 4;

	private const int BlueRarity = 2;

	private const string BoardAnimTriggerMax = "Max";

	private const string BoardAnimTriggerNormal = "Normal";

	private const string BoardAnimTriggerLevelUp = "LevelUp";

	private const string BoardAnimTriggerLevelUpMax = "LevelUp_Max";

	private const string BoardAnimTriggerUpgrade = "Upgrade";

	private const string BoardAnimTriggerUpgradeLock = "UpgradeLock";

	private const string BoardAnimTriggerUpgradeMax = "UpgradeMax";

	private const string BoardAnimTriggerChangeToMax = "ChangeToMax";

	private const string BoardAnimTriggerChangeToLock = "ChangeToLock";

	private const float ExpBarTweenDuration = 0.3f;

	private const string ExpPreviewColor = "#02a0e9";

	private const string ExpMaxText = "Max";

	private int m_filterQuality = 3;

	private int m_soulEssenceGuid;

	private int m_soulEssenceConfigId;

	private bool m_isInBreak;

	private bool m_isMaxLevel;

	private bool m_isUp;

	private bool m_reachLevelCap;

	private Tween m_expTween;

	private int m_displayLevel = -1;

	private bool m_currencyEnough = true;

	private bool m_MaterialIsLock;

	private bool m_bRQualityStackOpen = true;

	private int m_curLv;

	private int m_curRank;

	private int m_afterLv;

	private bool m_bfilterListActive;

	private List<SoulEssenceManager.SelectItem> m_selectItems = new List<SoulEssenceManager.SelectItem>();

	private readonly List<CellSoulEssenceSubmitItemParams> m_costListData = new List<CellSoulEssenceSubmitItemParams>();

	private static readonly int[] AutoFilterQualities = new int[2] { 2, 3 };

	private readonly List<CellFilterSortDropDownParams> m_optionListData = new List<CellFilterSortDropDownParams>();

	private CellSoulEssenceSubmitItem m_currentSelectCostCell;

	private const string BOTTOM_GROUP_MAIN = "Main";

	private const string BOTTOM_GROUP_REDUCE = "ReduceGroup";

	private const string INPUT_AREA_FILTER = "moduleSoulEssenceLevelUp_FilterArea";

	private UIInputActionBinding m_inputActionBinding;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_boardAnimator = bind.GetComponent<Animator>("boardAnimator");
		m_currentExpBar = new LImageBinderWrapFloat("currentExpBar", bind);
		m_costList = new LGridViewBinderModuleWrap<CellSoulEssenceSubmitItem>("costList", bind, this);
		m_levelUpBtn = new UIBindingBinderWrap<ModuleCommonBtn>("levelUpBtn", bind, this);
		m_optionList = new LListBinderModuleWrap<CellFilterSortDropDown>("optionList", bind, this);
		m_filterContentActive = new GameObjectBinderWrapBool("filterContentActive", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_lv", bind);
		m_txtLimitLv = new LTextMeshProUGUIBinderWrap<string>("txt_limitLv", bind);
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txt_exp", bind);
		m_txtFilterType = new LTextMeshProUGUIBinderWrap<string>("txt_filterType", bind);
		m_txtCurrentFilter = new LTextMeshProUGUIBinderWrap<string>("txt_currentFilter", bind);
		m_onClickAutoBtn = new LButtonBinderWrap<UnityAction>("onClickAutoBtn", bind);
		m_onClickFilterBtn = new LButtonBinderWrap<UnityAction>("onClickFilterBtn", bind);
		m_moduleSoulEssenceAtt = new UIBindingBinderWrap<ModuleSoulEssenceAttr>("moduleSoulEssenceAtt", bind, this);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txt_lock", bind);
		m_txtNextLv = new LTextMeshProUGUIBinderWrap<string>("txt_next_lv", bind);
		m_activeAbleStack = new GameObjectBinderWrapBool("active_ableStack", bind);
		m_activeDisableStack = new GameObjectBinderWrapBool("active_disableStack", bind);
		m_clickAbleStack = new LButtonBinderWrap<UnityAction>("click_ableStack", bind);
		m_txtNextLimitLv = new LTextMeshProUGUIBinderWrap<string>("txt_next_limitLv", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_disactiveArrow = new GameObjectBinderWrapBool("disactive_arrow", bind);
		m_txtNextexp = new LTextMeshProUGUIBinderWrap<string>("txt_nextexp", bind);
		m_inertactiveMaxPart = new CanvasGroupBinderWrapBool("inertactive_maxPart", bind);
		m_inertactiveLockPart = new CanvasGroupBinderWrapBool("inertactive_lockPart", bind);
		m_inertactiveUpgratePart = new CanvasGroupBinderWrapBool("inertactive_upgratePart", bind);
		m_gamepadBtnPop = new LButtonBinderWrap<UnityAction>("gamepadBtnPop", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_costList.Dispose();
		m_levelUpBtn.Dispose();
		m_optionList.Dispose();
		m_moduleSoulEssenceAtt.Dispose();
	}

	public override void Created()
	{
		m_costList.SetOnAddAction(OnCostItemAdd);
		m_optionList.SetOnAddAction(OnOptionItemAdd);
		m_onClickFilterBtn.Add = OnClickFilterBtn;
		m_onClickAutoBtn.Add = OnClickAutoBtn;
		m_clickAbleStack.Add = OnClickAbleStack;
		m_gamepadBtnPop.Add = OnClickGamepadFilterBtn;
		string parentPageName = GetParentPageName();
		UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Down, OnSquareKeyDown);
		UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Up, OnSquareKeyUp);
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		m_timer = AddComponent<TimerComponent>();
	}

	public override void Destroy()
	{
		m_selectItems.Clear();
		string parentPageName = GetParentPageName();
		UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Down, OnSquareKeyDown);
		UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square_Up, OnSquareKeyUp);
		base.Destroy();
	}

	public void InitModule(int guid)
	{
		m_bfilterListActive = false;
		m_soulEssenceGuid = guid;
		m_soulEssenceConfigId = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid).soulEssenceId;
		m_displayLevel = -1;
		m_selectItems.Clear();
		RefreshView();
		RefreshFilterUI();
	}

	public void RefreshView(bool bAfterLvup = false)
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		m_curLv = soulessenceItem.level;
		m_curRank = soulessenceItem.rank;
		m_isMaxLevel = soulessenceItem.level == AzurWorld.SoulEssenceMgr.MaxLevel;
		m_isInBreak = AzurWorld.SoulEssenceMgr.getIsInBreakState(m_soulEssenceGuid);
		if (m_isMaxLevel)
		{
			m_txtLv.Value = AzurWorld.SoulEssenceMgr.MaxLevel.ToString();
			m_txtLimitLv.Value = AzurWorld.SoulEssenceMgr.MaxLevel.ToString();
			RefreshAtt();
			RefreshExp();
		}
		else if (m_isInBreak)
		{
			int level = soulessenceItem.level;
			int maxRankByGuid = AzurWorld.SoulEssenceMgr.getMaxRankByGuid(m_soulEssenceGuid);
			string condition = TDSoulessenceRankTable.GetRankUpTableDataByIdAndRank(soulessenceItem.soulEssenceId, maxRankByGuid).condition;
			if (!string.IsNullOrEmpty(condition) && condition != "0")
			{
				bool isGroup = condition.Contains(',');
				m_txtLock.Value = WorldAdapter.GetConditionTipDesc(condition, isGroup);
			}
			m_txtLv.Value = level.ToString();
			m_txtLimitLv.Value = level.ToString();
			m_txtNextLv.Value = level.ToString();
			m_txtNextLimitLv.Value = AzurWorld.SoulEssenceMgr.getMaxLevelByRank(soulessenceItem.soulEssenceId, soulessenceItem.rank + 1).ToString();
			RefreshAtt();
			RefreshExp();
		}
		else
		{
			RefreshCost();
			RefreshOptionList();
			RefreshEableStackUI();
		}
		RefreshBoardAnimator(bAfterLvup);
	}

	private void RefreshAfterCompose(bool levelChanged)
	{
		if (levelChanged)
		{
			RefreshView(bAfterLvup: true);
			m_moduleSoulEssenceAtt.Value?.PlayAttLevelUpAnim();
			return;
		}
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		m_curLv = soulessenceItem.level;
		m_curRank = soulessenceItem.rank;
		m_afterLv = m_curLv;
		m_isInBreak = AzurWorld.SoulEssenceMgr.getIsInBreakState(m_soulEssenceGuid);
		RefreshCostList();
		RefreshExp();
	}

	private void RefreshBoardAnimator(bool bAfterLvup)
	{
		if (m_boardAnimator == null)
		{
			return;
		}
		bool flag = !m_isMaxLevel && !m_isInBreak;
		if (bAfterLvup)
		{
			if (m_isMaxLevel | flag)
			{
				AudioManager.Play("Play_SFX_System_UI_SoulEssence_Upgrade");
				SetBoardAnimatorTrigger("LevelUp");
			}
			else if (m_isInBreak)
			{
				AudioManager.Play("Play_SFX_System_UI_SoulEssence_Upgrade");
				SetBoardAnimatorTrigger("LevelUp_Max");
			}
			if (m_isMaxLevel)
			{
				SetBoardAnimatorTrigger("ChangeToMax");
			}
			else if (m_isInBreak)
			{
				SetBoardAnimatorTrigger("ChangeToLock");
			}
		}
		else
		{
			if (m_isInBreak)
			{
				SetBoardAnimatorTrigger("Max");
			}
			else if (m_isMaxLevel | flag)
			{
				SetBoardAnimatorTrigger("Normal");
			}
			if (m_isMaxLevel)
			{
				SetBoardAnimatorTrigger("UpgradeMax");
			}
			else if (m_isInBreak)
			{
				SetBoardAnimatorTrigger("UpgradeLock");
			}
			else
			{
				SetBoardAnimatorTrigger("Upgrade");
			}
		}
	}

	private void SetBoardAnimatorTrigger(string trigger)
	{
		if (m_isInBreak)
		{
			m_inertactiveMaxPart.Value = false;
			m_inertactiveLockPart.Value = true;
			m_inertactiveUpgratePart.Value = false;
		}
		else if (m_isMaxLevel)
		{
			m_inertactiveMaxPart.Value = true;
			m_inertactiveLockPart.Value = false;
			m_inertactiveUpgratePart.Value = false;
		}
		else
		{
			m_inertactiveMaxPart.Value = false;
			m_inertactiveLockPart.Value = false;
			m_inertactiveUpgratePart.Value = true;
		}
		m_boardAnimator.SetTrigger(trigger);
	}

	public void RefreshCost()
	{
		RefreshCostSummary();
		RefreshCostList();
		m_currentSelectCostCell = null;
		RefreshBottomCutsGroupByCell(m_currentSelectCostCell);
	}

	private void RefreshCostSummary()
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		int rarity = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_soulEssenceConfigId).rarity;
		TDSoulessenceLevel tplById = TDSoulessenceLevelTable.GetTplById(m_curLv, rarity);
		int item = CalculateExp().addExp;
		TDSoulessenceLevel tplByExp = TDSoulessenceLevelTable.GetTplByExp(TDSoulessenceLevelTable.GetExpAll(tplById) + (int)soulessenceItem.exp + item, rarity);
		m_afterLv = TDSoulessenceLevelTable.GetLv(tplByExp);
		RefreshAtt();
		RefreshExp();
		RefreshAutoBtnText();
	}

	private void RefreshAutoBtnText()
	{
		m_txtFilterType.Value = TDWordsTable.GetValue(m_reachLevelCap ? "ui_soulessence_auto_clear" : "ui_soulessence_auto_put");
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

	public void RefreshAtt()
	{
		if (m_afterLv > m_curLv)
		{
			m_moduleSoulEssenceAtt.Value.setCompareLevel(m_soulEssenceGuid, m_afterLv, m_curRank);
		}
		else
		{
			m_moduleSoulEssenceAtt.Value.InitModule(m_soulEssenceConfigId, m_curLv, m_curRank);
		}
	}

	public void RefreshExp()
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		int maxLevelByUnlockedRank = AzurWorld.SoulEssenceMgr.getMaxLevelByUnlockedRank(soulessenceItem.soulEssenceId);
		int rarity = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId).rarity;
		(int addExp, int needCost) tuple = CalculateExp();
		int item = tuple.addExp;
		int item2 = tuple.needCost;
		float value = m_currentExpBar.Value;
		float barTo = value;
		m_levelUpBtn.Value?.SetData(new ModuleCommonBtnParams
		{
			txtName = TDWordsTable.GetValue("ui_soulessence_level_up"),
			callback = OnClickLevelUp,
			itemType = 10,
			itemId = 2,
			itemNum = item2
		});
		m_txtLimitLv.Value = maxLevelByUnlockedRank.ToString();
		bool reachedCap = false;
		int targetLevel;
		if (item > 0)
		{
			int num = TDSoulessenceLevelTable.GetExpAll(TDSoulessenceLevelTable.GetTplById(soulessenceItem.level, rarity)) + (int)soulessenceItem.exp + item;
			TDSoulessenceLevel tplByExp = TDSoulessenceLevelTable.GetTplByExp(num, rarity);
			int lv = TDSoulessenceLevelTable.GetLv(tplByExp);
			int num2 = Mathf.Max(1, TDSoulessenceLevelTable.GetExp(tplByExp));
			TDSoulessenceLevel tplById = TDSoulessenceLevelTable.GetTplById(lv, rarity);
			int num3 = ((tplById.id != 0) ? TDSoulessenceLevelTable.GetExpAll(tplById) : 0);
			int exp = Mathf.Max(0, num - num3);
			bool flag = lv > soulessenceItem.level;
			targetLevel = lv;
			m_txtLv.Value = (flag ? GameUtil.FillColor(lv.ToString(), "#02a0e9") : soulessenceItem.level.ToString());
			if (flag && lv >= maxLevelByUnlockedRank)
			{
				reachedCap = true;
				TDSoulessenceLevel tplById2 = TDSoulessenceLevelTable.GetTplById(Mathf.Max(1, lv - 1), rarity);
				num2 = Mathf.Max(1, TDSoulessenceLevelTable.GetExp(tplById2));
				exp = num2;
			}
			SetExpDisplay(exp, num2, ref barTo, preview: true);
		}
		else
		{
			m_txtLv.Value = soulessenceItem.level.ToString();
			targetLevel = soulessenceItem.level;
			if (soulessenceItem.level >= maxLevelByUnlockedRank)
			{
				reachedCap = true;
				TDSoulessenceLevel tplById3 = TDSoulessenceLevelTable.GetTplById(Mathf.Max(1, soulessenceItem.level - 1), rarity);
				int num4 = Mathf.Max(1, TDSoulessenceLevelTable.GetExp(tplById3));
				SetExpDisplay(num4, num4, ref barTo, preview: false);
			}
			else
			{
				GetCurrentLevelExp(soulessenceItem, rarity, out var curExp, out var curNeedExp);
				SetExpDisplay(curExp, curNeedExp, ref barTo, preview: false);
			}
		}
		PlayExpBarAnim(value, barTo, targetLevel, reachedCap);
		m_isUp = false;
	}

	private void PlayExpBarAnim(float barFrom, float barTo, int targetLevel, bool reachedCap)
	{
		bool flag = m_displayLevel >= 0 && targetLevel > m_displayLevel;
		bool flag2 = m_displayLevel >= 0 && targetLevel < m_displayLevel;
		m_displayLevel = targetLevel;
		if (reachedCap)
		{
			DotweenMoveExp(barFrom, barTo, 0.3f);
			return;
		}
		if (flag)
		{
			DotweenMoveExpCrossLevel(barFrom, 1f, 0f, barTo);
			return;
		}
		if (flag2)
		{
			DotweenMoveExpCrossLevel(barFrom, 0f, 0f, barTo);
			return;
		}
		if (m_isUp || !Mathf.Approximately(barFrom, barTo))
		{
			DotweenMoveExp(barFrom, barTo, 0.3f);
			return;
		}
		m_expTween?.Kill();
		m_currentExpBar.Value = barTo;
	}

	public void RefreshEableStackUI()
	{
		m_activeAbleStack.Value = m_bRQualityStackOpen;
		m_activeDisableStack.Value = !m_bRQualityStackOpen;
	}

	private void RefreshOptionList()
	{
		m_optionListData.Clear();
		string value = string.Empty;
		for (int i = 0; i < AutoFilterQualities.Length; i++)
		{
			int num = AutoFilterQualities[i];
			string text = TDWordsTable.Get("ui_filter_quality", TDBaseTable<TDRarityTable, TDRarity, int>.GetData(num).name.value);
			bool flag = m_filterQuality == num;
			m_optionListData.Add(new CellFilterSortDropDownParams
			{
				key = num,
				name = text,
				sel = flag,
				onClickSelect = OnClickOptionQuality
			});
			if (flag)
			{
				value = text;
			}
		}
		m_txtCurrentFilter.Value = value;
		m_optionList.Count = m_optionListData.Count;
	}

	public void RefreshCostList()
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
			bool flag = IsBlueStackDisplayItem(selectItem);
			List<int> guidList = (flag ? CollectBlueStackSelectedGuids() : null);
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
				num = soulessenceItem.soulEssenceId;
				level = soulessenceItem.level;
				lockState = (soulessenceItem.bLock ? 1 : 0);
				getTime = soulessenceItem.getTime;
				if (flag)
				{
					itemNum = GetBlueStackCandidateCount();
				}
				rarity = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(num).rarity;
				break;
			}
			}
			m_costListData.Add(new CellSoulEssenceSubmitItemParams
			{
				empty = false,
				itemType = itemType,
				itemId = num,
				guid = guid,
				guidList = guidList,
				itemSelectNum = ((selectItem.itemSelectNum <= 0) ? 1 : selectItem.itemSelectNum),
				itemNum = itemNum,
				level = level,
				rarity = rarity,
				getTime = getTime,
				lockState = lockState,
				bMuti = ((itemType == 3) | flag),
				bSoulEssenceStack = flag,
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
	}

	private bool ValidateCostItemSelectChange(int slotIndex, int delta)
	{
		if (m_selectItems == null || slotIndex < 0 || slotIndex >= m_costListData.Count)
		{
			return false;
		}
		return ApplyLevelUpSelectChange(m_costListData.get_Item(slotIndex), delta, slotIndex);
	}

	private bool ApplyLevelUpSelectChange(CellSoulEssenceSubmitItemParams cellData, int delta, int costSlotIndex = -1)
	{
		if (cellData == null || cellData.empty || m_selectItems == null)
		{
			return false;
		}
		if (cellData.bSoulEssenceStack)
		{
			return ValidateBlueStackCostChange(costSlotIndex, cellData.itemSelectNum + delta);
		}
		if (cellData.itemType == 9 && IsBlueStackSoulGuid(cellData.guid))
		{
			return ValidateBlueStackSelectByGuid(cellData, delta);
		}
		int count = BuildDisplaySelectItems().Count;
		SoulEssenceManager.SoulEssenceCostSlotSelectResult ev = AzurWorld.SoulEssenceMgr.EvaluateLevelUpSelectDelta(m_selectItems, m_soulEssenceGuid, cellData, delta, 4, count);
		CellSoulEssenceSubmitItemParams costCellData = ((costSlotIndex >= 0 && costSlotIndex < m_costListData.Count) ? m_costListData.get_Item(costSlotIndex) : null);
		return ApplyLevelUpSelectResult(ev, costCellData, costSlotIndex);
	}

	private bool ApplyLevelUpSelectResult(SoulEssenceManager.SoulEssenceCostSlotSelectResult ev, CellSoulEssenceSubmitItemParams costCellData = null, int costSlotIndex = -1)
	{
		if (!ev.Success)
		{
			if (ev.RejectReason == SoulEssenceManager.ESoulEssenceSelectRejectReason.ExpOverflow)
			{
				string value = TDWordsTable.GetValue("ui_soulessence_exp_limit");
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
			else
			{
				ShowMaterialSelectRejectMsg(ev.RejectReason);
			}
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

	private void OnOptionItemAdd(GameObject go, int index, bool isAnim, CellFilterSortDropDown cell)
	{
		if (cell != null && index >= 0 && index < m_optionListData.Count)
		{
			cell.Refresh(m_optionListData.get_Item(index));
		}
	}

	private void OnClickOptionQuality(int quality)
	{
		m_filterQuality = quality;
		RefreshOptionList();
	}

	private void OnClickAbleStack()
	{
		if (m_bRQualityStackOpen)
		{
			TrimSelectItemsForUnstackMode();
		}
		m_bRQualityStackOpen = !m_bRQualityStackOpen;
		RefreshEableStackUI();
		RefreshCost();
	}

	private void TrimSelectItemsForUnstackMode()
	{
		if (m_selectItems != null && m_selectItems.Count != 0)
		{
			List<SoulEssenceManager.SelectItem> collection = TakeSelectItemsByTypePriority(m_selectItems, 4, 3, 9);
			m_selectItems.Clear();
			m_selectItems.AddRange(collection);
		}
	}

	private static List<SoulEssenceManager.SelectItem> TakeSelectItemsByTypePriority(List<SoulEssenceManager.SelectItem> source, int maxCount, params int[] typePriority)
	{
		List<SoulEssenceManager.SelectItem> list = new List<SoulEssenceManager.SelectItem>(Mathf.Min(maxCount, source?.Count ?? 0));
		if (maxCount <= 0 || source == null || typePriority == null || typePriority.Length == 0)
		{
			return list;
		}
		for (int i = 0; i < typePriority.Length; i++)
		{
			if (list.Count >= maxCount)
			{
				break;
			}
			int num = typePriority[i];
			for (int j = 0; j < source.Count; j++)
			{
				if (list.Count >= maxCount)
				{
					break;
				}
				SoulEssenceManager.SelectItem selectItem = source.get_Item(j);
				if (selectItem != null && selectItem.itemType == num)
				{
					list.Add(selectItem);
				}
			}
		}
		return list;
	}

	private void OnClickAutoBtn()
	{
		if (m_bfilterListActive)
		{
			m_bfilterListActive = false;
			RefreshFilterUI();
			AudioManager.Play("Play_SFX_System_UI_General_Drop_Close");
		}
		CalculateExp();
		if (m_reachLevelCap && m_selectItems != null && m_selectItems.Count > 0)
		{
			m_selectItems.Clear();
			RefreshCost();
			return;
		}
		m_selectItems.Clear();
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		int maxLevelByGuid = AzurWorld.SoulEssenceMgr.getMaxLevelByGuid(m_soulEssenceGuid);
		TDSoulessenceLevel tplById = TDSoulessenceLevelTable.GetTplById(soulessenceItem.level, data.rarity);
		TDSoulessenceLevel tplById2 = TDSoulessenceLevelTable.GetTplById(maxLevelByGuid, data.rarity);
		int num = ((tplById.id != 0) ? TDSoulessenceLevelTable.GetExpAll(tplById) : 0);
		int num2 = ((tplById2.id != 0) ? TDSoulessenceLevelTable.GetExpAll(tplById2) : 0);
		int num3 = Mathf.Max(0, num2 - (int)soulessenceItem.exp - num);
		TDGame data2 = TDGameTable.GetData("SOULESSENCE_EXP_ITEM");
		List<(int, int, int, int)> list = new List<(int, int, int, int)>();
		if (!data2.IsEmpty())
		{
			for (int i = 0; i < data2.listVal.Count; i++)
			{
				int num4 = data2.listVal.get_Item(i);
				TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(num4);
				if (data3.id != 0 && data3.rarity <= m_filterQuality)
				{
					int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(num4);
					if (itemNumByItemId > 0)
					{
						int itemUnitExp = AzurWorld.SoulEssenceMgr.getItemUnitExp(num4);
						list.Add((num4, data3.rarity, itemUnitExp, itemNumByItemId));
					}
				}
			}
		}
		list.Sort(((int itemId, int rarity, int unitExp, int bagNum) a, (int itemId, int rarity, int unitExp, int bagNum) b) =>
		{
			int num8 = a.rarity.CompareTo(b.rarity);
			return (num8 != 0) ? num8 : a.itemId.CompareTo(b.itemId);
		});
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			if (GetDisplaySelectItemCount() >= 4)
			{
				break;
			}
			(int, int, int, int) tuple = list.get_Item(num5);
			int num6 = tuple.Item4;
			if (num3 > 0)
			{
				num6 = Mathf.Min(tuple.Item4, Mathf.CeilToInt((float)num3 / (float)tuple.Item3));
			}
			if (num6 > 0)
			{
				m_selectItems.Add(new SoulEssenceManager.SelectItem
				{
					itemType = 3,
					itemId = tuple.Item1,
					guid = 0,
					itemSelectNum = num6
				});
				num3 -= num6 * tuple.Item3;
				if (num3 <= 0)
				{
					break;
				}
			}
		}
		m_selectItems.Sort((SoulEssenceManager.SelectItem a, SoulEssenceManager.SelectItem b) => a.itemId.CompareTo(b.itemId));
		if (num3 > 0)
		{
			List<SoulEssenceManager.SoulessenceItem> list2 = BuildAutoSoulCandidates();
			for (int num7 = 0; num7 < list2.Count; num7++)
			{
				SoulEssenceManager.SoulessenceItem soulessenceItem2 = list2.get_Item(num7);
				SoulEssenceManager.SelectItem item = new SoulEssenceManager.SelectItem
				{
					itemType = 9,
					itemId = soulessenceItem2.soulEssenceId,
					guid = soulessenceItem2.guid,
					itemSelectNum = 1
				};
				if (!CanAddSoulSelectItem(item) || AzurWorld.SoulEssenceMgr.IsLevelUpExpOverCapacity(m_selectItems, m_soulEssenceGuid))
				{
					break;
				}
				m_selectItems.Add(item);
			}
		}
		DropMaterialsCoveredByOverflow();
		if (m_selectItems.Count == 0)
		{
			string value = TDWordsTable.GetValue("ui_soulessence_auto_empty");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
		RefreshCost();
	}

	private void DropMaterialsCoveredByOverflow()
	{
		if (m_selectItems == null || m_soulEssenceGuid == 0)
		{
			return;
		}
		int num = AzurWorld.SoulEssenceMgr.getLevelUpSelectItemExp(m_selectItems, m_soulEssenceGuid).Item4;
		while (num > 0)
		{
			int num2 = -1;
			int num3 = 0;
			for (int i = 0; i < m_selectItems.Count; i++)
			{
				SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
				if (selectItem != null && selectItem.itemSelectNum > 0)
				{
					int num4 = SelectItemUnitExp(selectItem);
					if (num4 > num3 && num4 <= num)
					{
						num2 = i;
						num3 = num4;
					}
				}
			}
			if (num2 < 0)
			{
				break;
			}
			SoulEssenceManager.SelectItem selectItem2 = m_selectItems.get_Item(num2);
			num -= num3;
			if (selectItem2.itemType == 9 || selectItem2.itemSelectNum <= 1)
			{
				m_selectItems.RemoveAt(num2);
			}
			else
			{
				selectItem2.itemSelectNum--;
			}
		}
	}

	private static int SelectItemUnitExp(SoulEssenceManager.SelectItem item)
	{
		if (item.itemType == 9)
		{
			return AzurWorld.SoulEssenceMgr.getSoulessenceUnitExp(item.guid).Item1;
		}
		return AzurWorld.SoulEssenceMgr.getItemUnitExp(item.itemId);
	}

	private List<SoulEssenceManager.SoulessenceItem> BuildAutoSoulCandidates()
	{
		List<SoulEssenceManager.SoulessenceItem> list = new List<SoulEssenceManager.SoulessenceItem>();
		Dictionary<int, SoulEssenceManager.SoulessenceItem> soulEssenceMap = AzurWorld.SoulEssenceMgr.getSoulEssenceMap();
		if (soulEssenceMap == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, SoulEssenceManager.SoulessenceItem> item in soulEssenceMap)
		{
			SoulEssenceManager.SoulessenceItem value = item.Value;
			if (value != null && value.guid != m_soulEssenceGuid && value.wearHero == 0L && !value.bLock)
			{
				TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(value.soulEssenceId);
				if (data.id != 0 && data.rarity <= m_filterQuality && value.level <= 1 && value.star <= 1 && value.exp == 0)
				{
					list.Add(value);
				}
			}
		}
		list.Sort((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) =>
		{
			TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(a.soulEssenceId);
			TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(b.soulEssenceId);
			if (data2.rarity != data3.rarity)
			{
				return data2.rarity.CompareTo(data3.rarity);
			}
			int validProfession = data2.validProfession;
			int validProfession2 = data3.validProfession;
			if (validProfession != validProfession2)
			{
				return validProfession.CompareTo(validProfession2);
			}
			if (a.soulEssenceId != b.soulEssenceId)
			{
				return b.soulEssenceId.CompareTo(a.soulEssenceId);
			}
			return (a.order != b.order) ? b.order.CompareTo(a.order) : b.guid.CompareTo(a.guid);
		});
		return list;
	}

	private int GetDisplaySelectItemCount()
	{
		return BuildDisplaySelectItems().Count;
	}

	private bool CanAddSoulSelectItem(SoulEssenceManager.SelectItem item)
	{
		List<SoulEssenceManager.SelectItem> list = BuildDisplaySelectItems();
		if (IsBlueStackDisplayItem(item))
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (IsBlueStackDisplayItem(list.get_Item(i)))
				{
					return true;
				}
			}
		}
		return list.Count < 4;
	}

	private List<SoulEssenceManager.SelectItem> BuildDisplaySelectItems()
	{
		List<SoulEssenceManager.SelectItem> list = new List<SoulEssenceManager.SelectItem>();
		SoulEssenceManager.SelectItem selectItem = null;
		HashSet<int> hashSet = new HashSet<int>();
		if (m_selectItems == null)
		{
			return list;
		}
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem2 = m_selectItems.get_Item(i);
			if (selectItem2 == null)
			{
				continue;
			}
			if (IsBlueStackDisplayItem(selectItem2))
			{
				if (selectItem == null)
				{
					selectItem = new SoulEssenceManager.SelectItem
					{
						itemType = 9,
						itemId = selectItem2.itemId,
						guid = selectItem2.guid,
						itemSelectNum = 0
					};
				}
				if (hashSet.Add(selectItem2.guid))
				{
					selectItem.itemSelectNum += Mathf.Max(1, selectItem2.itemSelectNum);
				}
			}
			else
			{
				list.Add(selectItem2);
			}
		}
		if (selectItem != null)
		{
			list.Insert(0, selectItem);
		}
		return list;
	}

	private bool IsBlueStackDisplayItem(SoulEssenceManager.SelectItem item)
	{
		if (!m_bRQualityStackOpen || item == null || item.itemType != 9 || item.guid == 0)
		{
			return false;
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item.itemId);
		if (data.id == 0 || data.rarity != 2)
		{
			return false;
		}
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(item.guid);
		if (soulessenceItem != null && soulessenceItem.level == 1 && soulessenceItem.star == 1)
		{
			return soulessenceItem.exp == 0;
		}
		return false;
	}

	private List<int> CollectBlueStackSelectedGuids()
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		if (m_selectItems == null)
		{
			return list;
		}
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
			if (selectItem != null && IsBlueStackDisplayItem(selectItem) && hashSet.Add(selectItem.guid))
			{
				list.Add(selectItem.guid);
			}
		}
		return list;
	}

	private bool ValidateBlueStackCostChange(int slotIndex, int afterNum)
	{
		int num = 0;
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
			if (selectItem != null && IsBlueStackDisplayItem(selectItem))
			{
				num += Mathf.Max(1, selectItem.itemSelectNum);
			}
		}
		int blueStackCandidateCount = GetBlueStackCandidateCount();
		int num2 = Mathf.Clamp(afterNum, 0, blueStackCandidateCount);
		if (num2 == num)
		{
			return false;
		}
		if (num2 > num)
		{
			HashSet<int> hashSet = new HashSet<int>();
			for (int j = 0; j < m_selectItems.Count; j++)
			{
				SoulEssenceManager.SelectItem selectItem2 = m_selectItems.get_Item(j);
				if (selectItem2 != null && IsBlueStackDisplayItem(selectItem2))
				{
					hashSet.Add(selectItem2.guid);
				}
			}
			List<SoulEssenceManager.SoulessenceItem> list = BuildBlueStackCandidates();
			for (int k = 0; k < list.Count; k++)
			{
				if (num >= num2)
				{
					break;
				}
				SoulEssenceManager.SoulessenceItem soulessenceItem = list.get_Item(k);
				if (!hashSet.Contains(soulessenceItem.guid))
				{
					m_selectItems.Add(new SoulEssenceManager.SelectItem
					{
						itemType = 9,
						itemId = soulessenceItem.soulEssenceId,
						guid = soulessenceItem.guid,
						itemSelectNum = 1
					});
					num++;
				}
			}
		}
		else
		{
			RemoveLastBlueStackSelectItems(num - num2);
		}
		if (num2 <= 0)
		{
			RefreshCost();
		}
		else if (slotIndex >= 0 && slotIndex < m_costListData.Count)
		{
			CellSoulEssenceSubmitItemParams cellSoulEssenceSubmitItemParams = m_costListData.get_Item(slotIndex);
			cellSoulEssenceSubmitItemParams.itemSelectNum = num2;
			cellSoulEssenceSubmitItemParams.guidList = CollectBlueStackSelectedGuids();
			RefreshCostAfterSelectChange(slotIndex);
		}
		else
		{
			RefreshCost();
		}
		return true;
	}

	private void RemoveLastBlueStackSelectItems(int removeCount)
	{
		if (removeCount <= 0 || m_selectItems == null)
		{
			return;
		}
		for (int i = 0; i < removeCount; i++)
		{
			List<int> list = CollectBlueStackSelectedGuids();
			if (list.Count == 0)
			{
				break;
			}
			int num = list.get_Item(list.Count - 1);
			for (int num2 = m_selectItems.Count - 1; num2 >= 0; num2--)
			{
				SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(num2);
				if (selectItem != null && selectItem.guid == num && IsBlueStackDisplayItem(selectItem))
				{
					m_selectItems.RemoveAt(num2);
					break;
				}
			}
		}
	}

	private int GetBlueStackCandidateCount()
	{
		return BuildBlueStackCandidates().Count;
	}

	private bool IsBlueStackSoulGuid(int guid)
	{
		if (!m_bRQualityStackOpen || guid == 0)
		{
			return false;
		}
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(guid);
		if (soulessenceItem == null)
		{
			return false;
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		if (soulessenceItem.wearHero == 0L && !soulessenceItem.bLock && soulessenceItem.level == 1 && soulessenceItem.star == 1 && soulessenceItem.exp == 0 && data.id != 0)
		{
			return data.rarity == 2;
		}
		return false;
	}

	private List<SoulEssenceManager.SoulessenceItem> BuildBlueStackCandidates()
	{
		List<SoulEssenceManager.SoulessenceItem> list = new List<SoulEssenceManager.SoulessenceItem>();
		if (!m_bRQualityStackOpen)
		{
			return list;
		}
		Dictionary<int, SoulEssenceManager.SoulessenceItem> soulEssenceMap = AzurWorld.SoulEssenceMgr.getSoulEssenceMap();
		if (soulEssenceMap == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, SoulEssenceManager.SoulessenceItem> item in soulEssenceMap)
		{
			SoulEssenceManager.SoulessenceItem value = item.Value;
			if (value != null && value.guid != m_soulEssenceGuid && IsBlueStackSoulGuid(value.guid))
			{
				list.Add(value);
			}
		}
		list.Sort((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) =>
		{
			int num = a.getTime.CompareTo(b.getTime);
			return (num != 0) ? num : a.guid.CompareTo(b.guid);
		});
		return list;
	}

	private void RefreshFilterUI()
	{
		if (m_bfilterListActive != m_filterContentActive.Value)
		{
			AudioManager.Play(m_bfilterListActive ? "Play_SFX_System_UI_General_Drop_Open" : "Play_SFX_System_UI_General_Drop_Close");
		}
		m_filterContentActive.Value = m_bfilterListActive;
		m_activeArrow.Value = m_bfilterListActive;
		m_disactiveArrow.Value = !m_bfilterListActive;
	}

	private void OnClickFilterBtn()
	{
		m_bfilterListActive = !m_bfilterListActive;
		if (m_bfilterListActive)
		{
			RefreshOptionList();
		}
		RefreshFilterUI();
	}

	private void OnClickGamepadFilterBtn()
	{
		m_bfilterListActive = false;
		RefreshFilterUI();
	}

	private void OnClickAddCostSlot()
	{
		pageSoulEssenceMaterialOptions pageSoulEssenceMaterialOptions2 = ClassManager.Get<pageSoulEssenceMaterialOptions>();
		pageSoulEssenceMaterialOptions2.funcType = 1;
		pageSoulEssenceMaterialOptions2.selectItems = m_selectItems;
		pageSoulEssenceMaterialOptions2.soulEssenceGuid = m_soulEssenceGuid;
		pageSoulEssenceMaterialOptions2.onSelectItemChange = OnSelectItemChangeFromMaterialPage;
		pageSoulEssenceMaterialOptions2.onLevelMaterialSelectDelta = ValidateMaterialSelectChangeFromMaterialPage;
		UIManager.Open("pageSoulEssenceMaterial", pageSoulEssenceMaterialOptions2);
	}

	private bool ValidateMaterialSelectChangeFromMaterialPage(CellSoulEssenceSubmitItemParams cellData, int delta)
	{
		return ApplyLevelUpSelectChange(cellData, delta);
	}

	private bool ValidateBlueStackSelectByGuid(CellSoulEssenceSubmitItemParams cellData, int delta)
	{
		if (cellData == null || m_selectItems == null || delta == 0)
		{
			return false;
		}
		int num = FindBlueStackSelectIndexByGuid(cellData.guid);
		if (delta < 0)
		{
			if (num < 0)
			{
				return false;
			}
			m_selectItems.RemoveAt(num);
			RefreshCost();
			return true;
		}
		if (num >= 0)
		{
			return false;
		}
		SoulEssenceManager.SelectItem item = new SoulEssenceManager.SelectItem
		{
			itemType = 9,
			itemId = cellData.itemId,
			guid = cellData.guid,
			itemSelectNum = 1
		};
		if (!CanAddSoulSelectItem(item))
		{
			ShowMaterialSelectRejectMsg(SoulEssenceManager.ESoulEssenceSelectRejectReason.MaterialSlotFull);
			return false;
		}
		if (CollectBlueStackSelectedGuids().Count >= GetBlueStackCandidateCount())
		{
			return false;
		}
		if (m_soulEssenceGuid != 0 && AzurWorld.SoulEssenceMgr.IsLevelUpExpOverCapacity(m_selectItems, m_soulEssenceGuid))
		{
			string value = TDWordsTable.GetValue("ui_soulessence_exp_limit");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return false;
		}
		m_selectItems.Add(item);
		RefreshCost();
		return true;
	}

	private int FindBlueStackSelectIndexByGuid(int guid)
	{
		if (guid == 0 || m_selectItems == null)
		{
			return -1;
		}
		for (int i = 0; i < m_selectItems.Count; i++)
		{
			SoulEssenceManager.SelectItem selectItem = m_selectItems.get_Item(i);
			if (selectItem != null && selectItem.guid == guid && IsBlueStackDisplayItem(selectItem))
			{
				return i;
			}
		}
		return -1;
	}

	private void ShowMaterialSelectRejectMsg(SoulEssenceManager.ESoulEssenceSelectRejectReason reason)
	{
		string text = null;
		switch (reason)
		{
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.MaterialSlotFull:
			text = "ui_soulessence_material_num_limit";
			break;
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.SoulLocked:
			text = "ui_soulessence_lock_tip";
			break;
		case SoulEssenceManager.ESoulEssenceSelectRejectReason.ExpOverflow:
			text = "ui_soulessence_exp_limit";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue(text));
		}
	}

	private void OnSelectItemChangeFromMaterialPage(List<SoulEssenceManager.SelectItem> selectItems)
	{
		m_selectItems = selectItems ?? new List<SoulEssenceManager.SelectItem>();
		RefreshCost();
	}

	private (int addExp, int needCost) CalculateExp()
	{
		if (m_soulEssenceGuid == 0)
		{
			m_reachLevelCap = false;
			m_currencyEnough = true;
			return (addExp: 0, needCost: 0);
		}
		Tuple<int, int, bool, int> levelUpSelectItemExp = AzurWorld.SoulEssenceMgr.getLevelUpSelectItemExp(m_selectItems, m_soulEssenceGuid);
		m_reachLevelCap = levelUpSelectItemExp.Item4 >= 0;
		int item = levelUpSelectItemExp.Item2;
		long num = (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(2);
		m_currencyEnough = item <= num;
		return (addExp: levelUpSelectItemExp.Item1, needCost: item);
	}

	private void SetExpDisplay(int exp, int needExp, ref float barTo, bool preview)
	{
		needExp = Mathf.Max(1, needExp);
		exp = Mathf.Max(0, exp);
		bool flag = exp >= needExp;
		string text = (flag ? needExp : Mathf.FloorToInt(exp)).ToString();
		m_txtExp.Value = (preview ? GameUtil.FillColor(text, "#02a0e9") : text);
		m_txtNextexp.Value = (flag ? "Max" : needExp.ToString());
		barTo = Mathf.Clamp01((float)exp / (float)needExp);
	}

	private static void GetCurrentLevelExp(SoulEssenceManager.SoulessenceItem currSpData, int quality, out int curExp, out int curNeedExp)
	{
		curExp = (int)(currSpData?.exp ?? 0);
		TDSoulessenceLevel tplById = TDSoulessenceLevelTable.GetTplById(currSpData?.level ?? 1, quality);
		curNeedExp = ((tplById.id == 0) ? 1 : Mathf.Max(1, TDSoulessenceLevelTable.GetExp(tplById)));
		curExp = Mathf.Clamp(curExp, 0, curNeedExp);
	}

	private void DotweenMoveExp(float from, float to, float time)
	{
		m_expTween?.Kill();
		if (Mathf.Approximately(from, to))
		{
			m_currentExpBar.Value = to;
			return;
		}
		float value = from;
		m_currentExpBar.Value = from;
		m_expTween = DOTween.To(() => value, (float v) =>
		{
			value = v;
			m_currentExpBar.Value = v;
		}, to, time).SetEase(Ease.OutQuad);
	}

	private void DotweenMoveExpCrossLevel(float from, float edge, float resetTo, float to)
	{
		m_expTween?.Kill();
		float duration = 0.15f;
		float value = from;
		m_currentExpBar.Value = from;
		Sequence sequence = DOTween.Sequence();
		sequence.Append(DOTween.To(() => value, (float v) =>
		{
			value = v;
			m_currentExpBar.Value = v;
		}, edge, duration).SetEase(Ease.OutQuad));
		sequence.AppendCallback(() =>
		{
			value = resetTo;
			m_currentExpBar.Value = resetTo;
		});
		sequence.Append(DOTween.To(() => value, (float v) =>
		{
			value = v;
			m_currentExpBar.Value = v;
		}, to, duration).SetEase(Ease.OutQuad));
		m_expTween = sequence;
	}

	private void OnClickLevelUp()
	{
		if (m_isInBreak || m_isMaxLevel)
		{
			return;
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1014).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		Tuple<List<SoulEssenceAddLvCost>, List<int>> advancedSelectItem = AzurWorld.SoulEssenceMgr.getAdvancedSelectItem(m_selectItems);
		if ((advancedSelectItem.Item1 == null || advancedSelectItem.Item1.Count == 0) && (advancedSelectItem.Item2 == null || advancedSelectItem.Item2.Count == 0))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_hero_chooseLevelItem"));
			return;
		}
		CalculateExp();
		if (!m_currencyEnough)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_common_lackGold"));
			return;
		}
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		if (soulessenceItem == null || soulessenceItem.level < AzurWorld.SoulEssenceMgr.getMaxLevelByGuid(m_soulEssenceGuid))
		{
			ShowLevelUpConsumeConfirmTip();
		}
	}

	private void ShowLevelUpConsumeConfirmTip()
	{
		SoulEssenceManager.SoulEssenceCostWarnCollectResult warnCollect = AzurWorld.SoulEssenceMgr.CollectWarnSoulEssencesInCost(m_selectItems, m_soulEssenceGuid);
		if (warnCollect.Result == null || warnCollect.Result.Count <= 0)
		{
			SoulEssenceLvUpProcess();
			return;
		}
		string txtContent = BuildLvUpConsumeConfirmContent(warnCollect);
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
		pageSoulEssenceTipUIOptions2.confirmCallback = SoulEssenceLvUpProcess;
		UIManager.Open("pageSoulEssenceTip", pageSoulEssenceTipUIOptions2);
	}

	private string BuildLvUpConsumeConfirmContent(SoulEssenceManager.SoulEssenceCostWarnCollectResult warnCollect)
	{
		List<string> list = new List<string>(4);
		if (warnCollect.WarnHighRarity)
		{
			list.Add(TDWordsTable.Get("soul_essence_level_up_high_rarity"));
		}
		if (warnCollect.WarnStarred)
		{
			list.Add(TDWordsTable.Get("soul_essence_level_up_already_starred"));
		}
		if (warnCollect.WarnStrengthened)
		{
			list.Add(TDWordsTable.Get("soul_essence_level_up_already_enhanced"));
		}
		if (warnCollect.WarnOverLv)
		{
			list.Add(TDWordsTable.Get("soul_essence_level_up_exp_overflow"));
		}
		string text = ((list.Count > 0) ? list.get_Item(0) : string.Empty);
		string text2 = ((list.Count > 1) ? ("、" + list.get_Item(1)) : string.Empty);
		string text3 = ((list.Count > 2) ? ("、" + list.get_Item(2)) : string.Empty);
		string text4 = ((list.Count > 3) ? ("、" + list.get_Item(3)) : string.Empty);
		return string.Format(TDWordsTable.GetValue("ui_soulessence_consume_second_check_notice"), text, text2, text3, text4);
	}

	private void SoulEssenceLvUpProcess()
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		int lastLv = soulessenceItem.level;
		Tuple<List<SoulEssenceAddLvCost>, List<int>> advancedSelectItem = AzurWorld.SoulEssenceMgr.getAdvancedSelectItem(m_selectItems);
		CSComposeSoulEssence cSComposeSoulEssence = ProtoFactory.Get<CSComposeSoulEssence>();
		cSComposeSoulEssence.SetGuid((uint)m_soulEssenceGuid);
		if (advancedSelectItem.Item2 != null && advancedSelectItem.Item2.Count > 0)
		{
			cSComposeSoulEssence.costs = advancedSelectItem.Item2.Select((int g) => (uint)g).ToArray();
		}
		if (advancedSelectItem.Item1 != null)
		{
			for (int num = 0; num < advancedSelectItem.Item1.Count; num++)
			{
				SoulEssenceAddLvCost soulEssenceAddLvCost = advancedSelectItem.Item1.get_Item(num);
				SoulEssenceAddLvCost soulEssenceAddLvCost2 = ProtoFactory.Get<SoulEssenceAddLvCost>();
				soulEssenceAddLvCost2.SetId(soulEssenceAddLvCost.id);
				soulEssenceAddLvCost2.SetNum(soulEssenceAddLvCost.num);
				cSComposeSoulEssence.costItems.Add(soulEssenceAddLvCost2);
			}
		}
		Dictionary<int, int> lastProp = AzurWorld.SoulEssenceMgr.getConfigAttList(soulessenceItem.soulEssenceId, soulessenceItem.level, soulessenceItem.rank);
		PageSoulEssenceUpgrade page = UIManager.GetPage("pageSoulEssenceUpgrade") as PageSoulEssenceUpgrade;
		page?.SetWaitingLevelUpResult(isWaiting: true);
		AzurWorld.SoulEssenceMgr.req_composeSoulEssence(cSComposeSoulEssence, (int errorCode, object msgData) =>
		{
			bool flag = false;
			RewardShowBundle rewardShowBundle = null;
			if (errorCode == 0)
			{
				m_MaterialIsLock = false;
				SoulEssenceManager.SoulessenceItem soulessenceItem2 = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
				flag = soulessenceItem2 != null && soulessenceItem2.level != lastLv;
				if (msgData is Rewards { rewards: not null } rewards && rewards.rewards.Count > 0)
				{
					string value = TDWordsTable.GetValue("notice_soulessenceStore");
					rewardShowBundle = RewardShowBundle.Create(rewards.rewards, (int)rewards.src, forceShow: false, value, ignoreQueueCheck: false, DataConst.rewardShowType.full);
				}
			}
			m_isUp = true;
			m_selectItems?.Clear();
			RefreshAfterCompose(flag);
			if (flag)
			{
				RewardShowBundle capturedRewardBundle = rewardShowBundle;
				m_timer.AddTimerOnce("lvupsuccess", (float _) =>
				{
					SoulEssenceManager.SoulessenceItem soulessenceItem3 = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
					Dictionary<int, float> dictionary = new Dictionary<int, float>();
					if (lastProp != null)
					{
						foreach (KeyValuePair<int, int> item in lastProp)
						{
							dictionary.set_Item(item.Key, (float)item.Value);
						}
					}
					Dictionary<int, int> configAttList = AzurWorld.SoulEssenceMgr.getConfigAttList(soulessenceItem3.soulEssenceId, soulessenceItem3.level, soulessenceItem3.rank);
					Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
					if (configAttList != null)
					{
						foreach (KeyValuePair<int, int> item2 in configAttList)
						{
							dictionary2.set_Item(item2.Key, (float)item2.Value);
						}
					}
					List<int> list = new List<int>(dictionary.Keys);
					foreach (int key in dictionary2.Keys)
					{
						if (!dictionary.ContainsKey(key))
						{
							list.Add(key);
						}
					}
					UIManager.Open<PageUiStarGiftPop>(new PageAttUpgradePopOptions
					{
						txtTitle = "Lv",
						txtSubTitle = soulessenceItem3.level.ToString(),
						oldAttDic = dictionary,
						newAttDic = dictionary2,
						displayAttIds = list,
						isNumTop = true,
						callback = () =>
						{
							(UIManager.GetPage("pageSoulEssenceUpgrade") as PageSoulEssenceUpgrade)?.SetWaitingLevelUpResult(isWaiting: false);
							if (capturedRewardBundle != null)
							{
								AzurWorld.RewardManager.ShowReward(capturedRewardBundle, isOne: false, null);
							}
						}
					});
				}, 1.6f);
			}
			else
			{
				page?.SetWaitingLevelUpResult(isWaiting: false);
				if (rewardShowBundle != null)
				{
					AzurWorld.RewardManager.ShowReward(rewardShowBundle, isOne: false, null);
				}
			}
		});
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
		RefreshBottomCutsGroupByCell(m_currentSelectCostCell);
	}

	private void OnCostCellDeselect(CellSoulEssenceSubmitItem cell)
	{
		if (m_currentSelectCostCell == cell)
		{
			m_currentSelectCostCell = null;
			RefreshBottomCutsGroupByCell(m_currentSelectCostCell);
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

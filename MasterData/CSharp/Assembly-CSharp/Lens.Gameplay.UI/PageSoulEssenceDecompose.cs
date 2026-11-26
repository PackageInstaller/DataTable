using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssenceDecompose")]
public class PageSoulEssenceDecompose : Page
{
	protected const string ACTIVE_UNSELECT_TIP = "active_unselect_tip";

	protected const string ACTIVE_INFO_TIP = "active_info_tip";

	protected const string TEXT_SELECT_COUNT = "text_select_count";

	protected const string COLOR_SELECT_COUNT = "color_select_count";

	protected const string TEXT_MAX_SELECT_COUNT = "text_max_select_count";

	protected const string ON_CLICK_LOCK_OP = "on_click_lock_op";

	protected const string ON_CLICK_SELECT_ALL = "on_click_select_all";

	protected const string ON_CLICK_DECOMPOSE = "on_click_decompose";

	protected const string ACTIVE_BTN_DECO = "active_btnDeco";

	protected const string ACTIVE_BTN_NO_DECO = "active_btnNoDeco";

	protected const string ACTIVE_DECOMPOSE_TEXT = "active_decomposeText";

	protected GameObjectBinderWrapBool m_activeUnselectTip;

	protected GameObjectBinderWrapBool m_activeInfoTip;

	protected LTextMeshProUGUIBinderWrap<string> m_textSelectCount;

	protected LTextMeshProUGUIBinderWrapColor m_colorSelectCount;

	protected LTextMeshProUGUIBinderWrap<string> m_textMaxSelectCount;

	protected LButtonBinderWrap<UnityAction> m_onClickLockOp;

	protected LToggleBinderWrap<UnityAction<bool>> m_onClickSelectAll;

	protected LButtonBinderWrap<UnityAction> m_onClickDecompose;

	protected GameObjectBinderWrapBool m_activeBtnDeco;

	protected GameObjectBinderWrapBool m_activeBtnNoDeco;

	protected GameObjectBinderWrapBool m_activeDecomposeText;

	protected const string GRID_VIEW_SOUL_ESSENCE = "gridView_soulEssence";

	protected const string TRAN_ITEM_TIP = "tran_itemTip";

	protected const string TRAN_FILTER = "tran_filter";

	protected const string TABLE_VIEW_REWARDS = "tableView_rewards";

	protected const string TOGGLE_SELECT_ALL = "toggle_selectAll";

	protected const string RECT_VIEWPORT = "rect_viewport";

	protected const string RECT_MASK_VIEW_PORT = "rectMask_viewPort";

	protected const string HOR_VIEW_PORT = "hor_viewPort";

	protected const string RECT_TABLE = "rect_table";

	protected const string HOR_TABLE = "hor_table";

	protected const string LAYOUT_ELMENT_TABLE = "layoutElment_table";

	protected const string SCROLL_TABLE = "scroll_table";

	protected const string RECT_CONTENT = "rect_content";

	protected const string HOR_CONTENT = "hor_content";

	protected LGridView m_gridViewSoulEssence;

	protected RectTransform m_tranItemTip;

	protected RectTransform m_tranFilter;

	protected LList m_tableViewRewards;

	protected LToggle m_toggleSelectAll;

	protected RectTransform m_rectViewport;

	protected RectMask2D m_rectMaskViewPort;

	protected HorizontalLayoutGroup m_horViewPort;

	protected RectTransform m_rectTable;

	protected HorizontalLayoutGroup m_horTable;

	protected LayoutElement m_layoutElmentTable;

	protected LScrollView m_scrollTable;

	protected RectTransform m_rectContent;

	protected HorizontalLayoutGroup m_horContent;

	private const int PROFESSION_SORT_INDEX = 3;

	private const string DROP_DOWN_NAME_FORMAT = "ui_soulessence_filter_btn_{0}";

	private const int DEFAULT_PROFESSION = 6;

	private CellSoulEssenceDecomposeItem m_currentSelectCell;

	private TableComponent<CellSoulEssenceDecomposeItem> m_itemTable;

	private TableComponent<CellIconBag> m_rewardTable;

	private ModuleSortFilterCSharp m_moduleSortFilter;

	private ModuleFilterSortParams m_filterParams;

	private ModuleItemTip m_moduleItemTip;

	private List<int> m_sortValueOrder;

	private bool m_isAscending;

	private List<SoulEssenceDecomposeData> m_dataList;

	private Dictionary<int, int> m_guidToIndex;

	private int m_maxComposeCount;

	private int m_waitComposeCount;

	private HashSet<SoulEssenceDecomposeData> m_selectedSoulEssences;

	private SoulEssenceDecomposeData m_selectData;

	private List<RewardData> m_decomposeRewards = new List<RewardData>();

	private Dictionary<int, Dictionary<int, int>> m_rewardsCount;

	private bool m_decomposeDirty;

	private bool m_selectAll;

	private readonly string WaitComposeCountColor = "FFF297";

	private readonly string MaxComposeCountColor = "FF7070";

	private readonly float maxContentWidth = 526.56f;

	private readonly RectOffset adaptivedPadding = new RectOffset(25, -7, 0, 0);

	private readonly RectOffset normalPadding = new RectOffset(25, 30, 0, 0);

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewSoulEssence = bind.GetComponent<LGridView>("gridView_soulEssence");
		m_tranItemTip = bind.GetComponent<RectTransform>("tran_itemTip");
		m_tranFilter = bind.GetComponent<RectTransform>("tran_filter");
		m_tableViewRewards = bind.GetComponent<LList>("tableView_rewards");
		m_toggleSelectAll = bind.GetComponent<LToggle>("toggle_selectAll");
		m_rectViewport = bind.GetComponent<RectTransform>("rect_viewport");
		m_rectMaskViewPort = bind.GetComponent<RectMask2D>("rectMask_viewPort");
		m_horViewPort = bind.GetComponent<HorizontalLayoutGroup>("hor_viewPort");
		m_rectTable = bind.GetComponent<RectTransform>("rect_table");
		m_horTable = bind.GetComponent<HorizontalLayoutGroup>("hor_table");
		m_layoutElmentTable = bind.GetComponent<LayoutElement>("layoutElment_table");
		m_scrollTable = bind.GetComponent<LScrollView>("scroll_table");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_horContent = bind.GetComponent<HorizontalLayoutGroup>("hor_content");
		m_activeUnselectTip = new GameObjectBinderWrapBool("active_unselect_tip", bind);
		m_activeInfoTip = new GameObjectBinderWrapBool("active_info_tip", bind);
		m_textSelectCount = new LTextMeshProUGUIBinderWrap<string>("text_select_count", bind);
		m_colorSelectCount = new LTextMeshProUGUIBinderWrapColor("color_select_count", bind);
		m_textMaxSelectCount = new LTextMeshProUGUIBinderWrap<string>("text_max_select_count", bind);
		m_onClickLockOp = new LButtonBinderWrap<UnityAction>("on_click_lock_op", bind);
		m_onClickSelectAll = new LToggleBinderWrap<UnityAction<bool>>("on_click_select_all", bind);
		m_onClickDecompose = new LButtonBinderWrap<UnityAction>("on_click_decompose", bind);
		m_activeBtnDeco = new GameObjectBinderWrapBool("active_btnDeco", bind);
		m_activeBtnNoDeco = new GameObjectBinderWrapBool("active_btnNoDeco", bind);
		m_activeDecomposeText = new GameObjectBinderWrapBool("active_decomposeText", bind);
	}

	public override void Created()
	{
		m_itemTable = AddComponent<TableComponent<CellSoulEssenceDecomposeItem>>();
		m_rewardTable = AddComponent<TableComponent<CellIconBag>>();
		m_moduleSortFilter = AddModule<ModuleSortFilterCSharp, GameObject>(this, m_tranFilter.gameObject);
		m_moduleItemTip = AddModule<ModuleItemTip, GameObject>(this, m_tranItemTip.gameObject);
		m_isAscending = true;
		m_sortValueOrder = new List<int> { 0, 3, 1, 2 };
		m_waitComposeCount = 0;
		m_maxComposeCount = TDGameTable.GetData("SOULESSENCE_DECOMPOSE_SELECT_COUNT_LIMIT").intVal;
		m_textMaxSelectCount.Value = m_maxComposeCount.ToString();
		_InitSoulEssenceData();
		_InitFilter();
		_InitTableViewVisible();
		_RefreshSoulEssenceInfo(null);
		_RefreshDecomposeCount();
		_RefreshDecomposeBtn();
		LGridView gridViewSoulEssence = m_gridViewSoulEssence;
		gridViewSoulEssence.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewSoulEssence.cellOnUseDelegate, new CellOnUseDelegate(_OnGridViewAddCell));
		LList tableViewRewards = m_tableViewRewards;
		tableViewRewards.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(tableViewRewards.onAddHandler, new Action<GameObject, int, bool>(_OnTableViewAddCell));
		m_onClickLockOp.Add = _OnClickLockOp;
		m_onClickDecompose.Add = _OnClickDecompose;
		m_onClickSelectAll.Add = _OnClickToggle;
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceLockStatusChange, _OnSoulEssenceLockStateChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceDecomposeLockOp, _OnLockOp);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceDecomposeSuccess, _OnDecomposeSuccess);
	}

	public override void OnClose()
	{
		LGridView gridViewSoulEssence = m_gridViewSoulEssence;
		gridViewSoulEssence.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewSoulEssence.cellOnUseDelegate, new CellOnUseDelegate(_OnGridViewAddCell));
		LList tableViewRewards = m_tableViewRewards;
		tableViewRewards.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(tableViewRewards.onAddHandler, new Action<GameObject, int, bool>(_OnTableViewAddCell));
		m_onClickLockOp.Remove = _OnClickLockOp;
		m_onClickDecompose.Remove = _OnClickDecompose;
		m_onClickSelectAll.Remove = _OnClickToggle;
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceLockStatusChange, _OnSoulEssenceLockStateChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceDecomposeLockOp, _OnLockOp);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceDecomposeSuccess, _OnDecomposeSuccess);
		base.OnClose();
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (m_decomposeDirty)
		{
			m_decomposeDirty = false;
			_InitSoulEssenceData();
			_RebuildRewardList();
			_RefreshDecomposeRewardList();
			_CancelToggleSelectAll();
			_RefreshDecomposeCount();
			_RefreshDecomposeBtn();
		}
	}

	private void _InitFilter()
	{
		List<SortOptionData> list = new List<SortOptionData>(3);
		for (int i = 0; i < 3; i++)
		{
			list.Add(new SortOptionData
			{
				key = i,
				name = TDWordsTable.GetData(StringTool.Format("ui_soulessence_filter_btn_{0}", i + 1)).words.value,
				isDefaultSelected = (i == 0)
			});
		}
		ModuleFilterSortParams data = new ModuleFilterSortParams
		{
			bShowDropDown = true,
			bShowReverseButton = true,
			sortDropdownOptions = list,
			onSortRulesChanged = _OnSortRulesChange,
			selectedAscending = m_isAscending,
			style = EModuleFilterSortStyle.Black
		};
		m_moduleSortFilter.SetData(data);
	}

	private void _RefreshDecomposeBtn()
	{
		int num = m_selectedSoulEssences?.Count ?? 0;
		m_activeBtnDeco.Value = num > 0;
		m_activeBtnNoDeco.Value = num == 0;
		m_activeDecomposeText.Value = num > 0;
	}

	private void OnCellSelect(CellSoulEssenceDecomposeItem cell)
	{
		m_currentSelectCell = cell;
		if (InputManager.IsEnableGamePad)
		{
			RefreshBottomCutsGroupByCell(cell);
			_RefreshSoulEssenceInfo(cell?.Data);
		}
	}

	private void OnCellDeselect(CellSoulEssenceDecomposeItem cell)
	{
		if (m_currentSelectCell == cell)
		{
			m_currentSelectCell = null;
			RefreshBottomCutsGroupByCell(null);
		}
	}

	private void RefreshBottomCutsGroupByCell(CellSoulEssenceDecomposeItem cell)
	{
		if (inputActionBinding != null)
		{
			SoulEssenceDecomposeData soulEssenceDecomposeData = cell?.Data;
			string groupName = ((soulEssenceDecomposeData != null && soulEssenceDecomposeData.waitDecompose) ? "SelectedGroup" : "UnselectedGroup");
			inputActionBinding.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
	}

	private void _InitSoulEssenceData()
	{
		if (m_dataList == null)
		{
			m_dataList = new List<SoulEssenceDecomposeData>();
		}
		if (m_guidToIndex == null)
		{
			m_guidToIndex = new Dictionary<int, int>();
		}
		m_dataList.Clear();
		m_guidToIndex.Clear();
		List<SoulEssenceManager.SoulessenceItem> soulEssenceList = AzurWorld.SoulEssenceMgr.getSoulEssenceList();
		int itemType = 9;
		for (int i = 0; i < soulEssenceList.Count; i++)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = soulEssenceList.get_Item(i);
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
			if (soulessenceItem.wearHero == 0L && soulessenceItem.level == 1 && soulessenceItem.star == 1 && data.rarity != 4)
			{
				string[] icon = data.icon;
				string icon2 = ((icon != null && icon.Length > 0) ? data.icon[0] : string.Empty);
				m_dataList.Add(new SoulEssenceDecomposeData
				{
					guid = soulessenceItem.guid,
					itemType = itemType,
					itemId = soulessenceItem.soulEssenceId,
					bLock = soulessenceItem.bLock,
					icon = icon2,
					quality = data.rarity,
					level = soulessenceItem.level,
					star = soulessenceItem.star,
					sortValue = new List<int> { data.rarity, soulessenceItem.soulEssenceId, soulessenceItem.getTime, data.validProfession },
					bSelected = false,
					waitDecompose = false
				});
			}
		}
		_ResortSoulEssenceData();
	}

	private void _ResortSoulEssenceData()
	{
		m_dataList.Sort(_OnDataListSort);
		m_guidToIndex.Clear();
		for (int i = 0; i < m_dataList.Count; i++)
		{
			m_guidToIndex.set_Item(m_dataList.get_Item(i).guid, i);
		}
		m_gridViewSoulEssence.totalCount = m_dataList.Count;
		m_gridViewSoulEssence.ReloadData();
	}

	private int _OnDataListSort(SoulEssenceDecomposeData a, SoulEssenceDecomposeData b)
	{
		if (a.bLock != b.bLock)
		{
			if (!a.bLock)
			{
				return -1;
			}
			return 1;
		}
		for (int i = 0; i < m_sortValueOrder.Count; i++)
		{
			int num = m_sortValueOrder.get_Item(i);
			if (num > 3)
			{
				continue;
			}
			int num2 = a.sortValue.get_Item(num);
			int num3 = b.sortValue.get_Item(num);
			if (num2 != num3)
			{
				if (!m_isAscending && i == 0 && !a.bLock)
				{
					return num3 - num2;
				}
				return num2 - num3;
			}
		}
		return b.guid - a.guid;
	}

	private void _RefreshSoulEssenceInfo(SoulEssenceDecomposeData data)
	{
		if (data == null)
		{
			m_activeInfoTip.Value = false;
			m_activeUnselectTip.Value = true;
			return;
		}
		m_activeInfoTip.Value = true;
		m_activeUnselectTip.Value = false;
		ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
		moduleItemTipParams.OnReset();
		moduleItemTipParams.itemType = 9;
		moduleItemTipParams.itemId = data.itemId;
		moduleItemTipParams.guid = (ulong)data.guid;
		moduleItemTipParams.bHideFuncBtn = true;
		m_moduleItemTip.InitModule(moduleItemTipParams);
	}

	private void _RefreshDecomposeCount()
	{
		m_textSelectCount.Value = m_waitComposeCount.ToString();
		string hex = ((m_waitComposeCount < m_maxComposeCount) ? WaitComposeCountColor : MaxComposeCountColor);
		m_colorSelectCount.Value = UColor.HEXtoColor(hex);
	}

	private void _RefreshWaitDecompose(SoulEssenceDecomposeData data, bool needRefresh = true)
	{
		if (!data.waitDecompose && m_waitComposeCount >= m_maxComposeCount)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetData("soulessence_decompose_select_count_limit_notice").words.value);
			return;
		}
		data.waitDecompose = !data.waitDecompose;
		if (m_selectedSoulEssences == null)
		{
			m_selectedSoulEssences = new HashSet<SoulEssenceDecomposeData>();
		}
		if (data.waitDecompose)
		{
			m_waitComposeCount++;
			m_selectedSoulEssences.Add(data);
		}
		else
		{
			m_waitComposeCount--;
			m_selectedSoulEssences.Remove(data);
		}
		m_waitComposeCount = math.clamp(m_waitComposeCount, 0, m_maxComposeCount);
		_RefreshDecomposeBtn();
		if (m_currentSelectCell != null)
		{
			RefreshBottomCutsGroupByCell(m_currentSelectCell);
		}
		if (m_selectedSoulEssences.Count <= 0 && m_selectAll)
		{
			_CancelToggleSelectAll();
		}
		if (needRefresh)
		{
			_RefreshDecomposeCount();
		}
		_RefreshDecomposeRewards(data, needRefresh);
	}

	private void _CancelToggleSelectAll()
	{
		m_toggleSelectAll.SetIsOnWithoutNotify(value: false);
		m_selectAll = false;
	}

	private void _RefreshDecomposeRewards(SoulEssenceDecomposeData data, bool rebuildList = true)
	{
		if (m_rewardsCount == null)
		{
			m_rewardsCount = new Dictionary<int, Dictionary<int, int>>();
		}
		bool waitDecompose = data.waitDecompose;
		TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId);
		if (data2 == null || string.IsNullOrEmpty(data2.decomposed))
		{
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data2.decomposed);
		if (list == null || list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (waitDecompose)
			{
				_AddReward(list.get_Item(i));
			}
			else
			{
				_RemoveReward(list.get_Item(i));
			}
		}
		if (rebuildList)
		{
			_RebuildRewardList();
			_RefreshDecomposeRewardList();
		}
	}

	private void _AddReward(RewardData reward)
	{
		if (!m_rewardsCount.TryGetValue(reward.itemType, out var value))
		{
			value = new Dictionary<int, int>();
			m_rewardsCount.Add(reward.itemType, value);
		}
		value.TryAdd(reward.itemId, 0);
		value.get_Item(reward.itemId) += reward.itemNum;
	}

	private void _RemoveReward(RewardData reward)
	{
		if (m_rewardsCount.TryGetValue(reward.itemType, out var value) && value.ContainsKey(reward.itemId))
		{
			value.get_Item(reward.itemId) -= reward.itemNum;
			if (value.get_Item(reward.itemId) <= 0)
			{
				value.Remove(reward.itemId);
			}
			if (value.Count == 0)
			{
				m_rewardsCount.Remove(reward.itemType);
			}
		}
	}

	private void _RebuildRewardList()
	{
		if (m_decomposeRewards == null)
		{
			m_decomposeRewards = new List<RewardData>();
		}
		m_decomposeRewards.Clear();
		if (m_rewardsCount == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<int, int>> item in m_rewardsCount)
		{
			foreach (KeyValuePair<int, int> item2 in item.Value)
			{
				if (item2.Value > 0)
				{
					m_decomposeRewards.Add(new RewardData
					{
						itemType = item.Key,
						itemId = item2.Key,
						itemNum = item2.Value
					});
				}
			}
		}
		m_decomposeRewards.Sort((RewardData a, RewardData b) =>
		{
			int quality = AzurWorld.ItemMgr.getItemConfig(a.itemType, a.itemId).quality;
			int quality2 = AzurWorld.ItemMgr.getItemConfig(b.itemType, b.itemId).quality;
			return (quality != quality2) ? quality2.CompareTo(quality) : b.itemId.CompareTo(a.itemId);
		});
	}

	private void _RefreshDecomposeRewardList()
	{
		m_tableViewRewards.totalCount = m_decomposeRewards.Count;
		m_tableViewRewards.ReloadData();
	}

	private void _OnGridViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_dataList.Count)
		{
			SoulEssenceDecomposeData soulEssenceDecomposeData = m_dataList.get_Item(id);
			soulEssenceDecomposeData.OnCellSelectCallback = OnCellSelect;
			soulEssenceDecomposeData.OnCellDeselectCallback = OnCellDeselect;
			m_itemTable.Spawn(cell.gameObject, id)?.SetData(m_dataList.get_Item(id), id, _OnSoulEssenceItemSelect);
		}
	}

	private void _OnTableViewAddCell(GameObject cell, int index, bool anim)
	{
		if (index >= 0 && index < m_decomposeRewards.Count)
		{
			RewardData rewardData = m_decomposeRewards.get_Item(index);
			m_rewardTable.Spawn(cell).SetGeneralContentWithNoAccess(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
			_AdaptiveTableView();
		}
	}

	private void _OnSoulEssenceItemSelect(int index)
	{
		if (index < 0 || index >= m_dataList.Count)
		{
			return;
		}
		SoulEssenceDecomposeData soulEssenceDecomposeData = m_dataList.get_Item(index);
		int num = ((m_selectData != null) ? m_guidToIndex.get_Item(m_selectData.guid) : (-1));
		if (index == num)
		{
			if (soulEssenceDecomposeData.bLock)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_soulessence_locked"));
				return;
			}
			_RefreshWaitDecompose(soulEssenceDecomposeData);
		}
		else
		{
			if (num >= 0 && num < m_dataList.Count)
			{
				m_dataList.get_Item(num).bSelected = false;
				if (m_itemTable.TryGetCell(num, out var cell))
				{
					cell.RefreshSelectStatus();
				}
			}
			soulEssenceDecomposeData.bSelected = true;
			m_selectData = soulEssenceDecomposeData;
			_RefreshSoulEssenceInfo(soulEssenceDecomposeData);
			if (!soulEssenceDecomposeData.bLock)
			{
				_RefreshWaitDecompose(soulEssenceDecomposeData);
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_soulessence_locked"));
			}
		}
		m_itemTable.GetCellByIndex(index)?.RefreshSelectStatus();
	}

	private void _OnSortRulesChange(List<FilterSortRuleData> sortRules)
	{
		if (sortRules.get_Item(0).key == m_sortValueOrder.get_Item(0) && sortRules.get_Item(0).isAscending == m_isAscending)
		{
			return;
		}
		int key = sortRules.get_Item(0).key;
		m_isAscending = sortRules.get_Item(0).isAscending;
		m_sortValueOrder.Clear();
		m_sortValueOrder.Add(key);
		m_sortValueOrder.Add(3);
		for (int i = 0; i < 4; i++)
		{
			if (i != key && i != 3)
			{
				m_sortValueOrder.Add(i);
			}
		}
		_ResortSoulEssenceData();
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnClickLockOp()
	{
		UIManager.Open<PageSoulEssenceDecomposeLockOp>();
	}

	private void _OnClickDecompose()
	{
		PageSoulEssenceDecomposeConfirmParams pageSoulEssenceDecomposeConfirmParams = ClassManager.Get<PageSoulEssenceDecomposeConfirmParams>();
		pageSoulEssenceDecomposeConfirmParams.OnReset();
		List<SoulEssenceDecomposeData> list = new List<SoulEssenceDecomposeData>(m_selectedSoulEssences.Count);
		foreach (SoulEssenceDecomposeData selectedSoulEssence in m_selectedSoulEssences)
		{
			list.Add(selectedSoulEssence);
		}
		list.Sort((SoulEssenceDecomposeData a, SoulEssenceDecomposeData b) =>
		{
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(a.itemId);
			TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(b.itemId);
			int rarity = data.rarity;
			int rarity2 = data2.rarity;
			if (rarity != rarity2)
			{
				return rarity2.CompareTo(rarity);
			}
			if (data.id != data2.id)
			{
				return data2.id.CompareTo(data.id);
			}
			int num = a.sortValue.get_Item(2);
			int num2 = b.sortValue.get_Item(2);
			return (num != num2) ? num2.CompareTo(num) : a.guid.CompareTo(b.guid);
		});
		pageSoulEssenceDecomposeConfirmParams.soulEssenceList = list;
		pageSoulEssenceDecomposeConfirmParams.rewards = m_decomposeRewards;
		UIManager.Open<PageSoulEssenceDecomposeConfirm>(pageSoulEssenceDecomposeConfirmParams);
	}

	private void _OnClickToggle(bool value)
	{
		if (!value)
		{
			foreach (SoulEssenceDecomposeData selectedSoulEssence in m_selectedSoulEssences)
			{
				selectedSoulEssence.waitDecompose = false;
				selectedSoulEssence.bSelected = false;
			}
			m_selectedSoulEssences.Clear();
			m_waitComposeCount = 0;
			m_selectData = null;
			m_rewardsCount.Clear();
			m_selectAll = false;
			_RefreshDecomposeBtn();
		}
		else
		{
			if (m_selectedSoulEssences == null)
			{
				m_selectedSoulEssences = new HashSet<SoulEssenceDecomposeData>();
			}
			for (int i = 0; i < m_dataList.Count; i++)
			{
				SoulEssenceDecomposeData soulEssenceDecomposeData = m_dataList.get_Item(i);
				if (!soulEssenceDecomposeData.bLock && !soulEssenceDecomposeData.waitDecompose)
				{
					if (m_waitComposeCount >= m_maxComposeCount)
					{
						break;
					}
					_RefreshWaitDecompose(soulEssenceDecomposeData, needRefresh: false);
				}
			}
			m_selectAll = true;
		}
		_RefreshDecomposeCount();
		_RebuildRewardList();
		_RefreshDecomposeRewardList();
		AzurWorld.SoulEssenceMgr.DispatchEvent(EBagEvent.SoulEssenceDecomposeAllSelect);
	}

	private void _OnSoulEssenceLockStateChange(EBagEvent eType, VarList varList)
	{
		int key = varList.GetInt(0);
		bool flag = varList.GetBool(1);
		int valueOrDefault = m_guidToIndex.GetValueOrDefault(key, -1);
		if (valueOrDefault < 0)
		{
			return;
		}
		SoulEssenceDecomposeData soulEssenceDecomposeData = m_dataList.get_Item(m_guidToIndex.get_Item(key));
		if (soulEssenceDecomposeData != null)
		{
			soulEssenceDecomposeData.bLock = flag;
			if (flag && m_selectedSoulEssences.Contains(soulEssenceDecomposeData))
			{
				_RefreshWaitDecompose(soulEssenceDecomposeData);
			}
			m_itemTable.GetCellByIndex(valueOrDefault)?.SetData(soulEssenceDecomposeData, valueOrDefault, _OnSoulEssenceItemSelect);
		}
	}

	private void _OnLockOp(EBagEvent eType, VarList varList)
	{
		List<uint> lockOperationCache = AzurWorld.SoulEssenceMgr.GetLockOperationCache();
		if (lockOperationCache == null || lockOperationCache.Count <= 0)
		{
			return;
		}
		bool flag = varList.GetBool(0);
		for (int i = 0; i < lockOperationCache.Count; i++)
		{
			int key = (int)lockOperationCache.get_Item(i);
			if (m_guidToIndex.TryGetValue(key, out var value))
			{
				SoulEssenceDecomposeData soulEssenceDecomposeData = m_dataList.get_Item(value);
				soulEssenceDecomposeData.bLock = flag;
				if (flag && soulEssenceDecomposeData.waitDecompose)
				{
					_RefreshWaitDecompose(soulEssenceDecomposeData, needRefresh: false);
				}
			}
		}
		_RebuildRewardList();
		_RefreshDecomposeRewardList();
		_RefreshDecomposeCount();
		_ResortSoulEssenceData();
	}

	private void _OnDecomposeSuccess(EBagEvent eType, VarList varList)
	{
		m_selectData = null;
		_RefreshSoulEssenceInfo(null);
		m_selectedSoulEssences.Clear();
		m_waitComposeCount = 0;
		m_rewardsCount.Clear();
		if (bShow)
		{
			_InitSoulEssenceData();
			_RebuildRewardList();
			_RefreshDecomposeRewardList();
			_CancelToggleSelectAll();
			_RefreshDecomposeCount();
			_RefreshDecomposeBtn();
		}
		else
		{
			m_decomposeDirty = true;
		}
	}

	private void _InitTableViewVisible()
	{
		m_horContent.padding = adaptivedPadding;
		m_layoutElmentTable.enabled = false;
		m_horTable.enabled = true;
		m_horViewPort.enabled = true;
		m_rectMaskViewPort.enabled = false;
		m_scrollTable.enabled = false;
	}

	private void _AdaptiveTableView()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectContent);
		float width = m_rectTable.rect.width;
		if (maxContentWidth > width)
		{
			m_horContent.padding = adaptivedPadding;
			m_layoutElmentTable.enabled = false;
			m_horTable.enabled = true;
			m_horViewPort.enabled = true;
			m_rectMaskViewPort.enabled = false;
			m_scrollTable.enabled = false;
		}
		else
		{
			m_horContent.padding = normalPadding;
			m_layoutElmentTable.enabled = true;
			m_horTable.enabled = false;
			m_horViewPort.enabled = false;
			m_rectMaskViewPort.enabled = true;
			m_rectViewport.anchorMin = Vector2.zero;
			m_rectViewport.anchorMax = Vector2.one;
			m_rectViewport.sizeDelta = Vector2.zero;
			m_scrollTable.enabled = true;
		}
	}
}

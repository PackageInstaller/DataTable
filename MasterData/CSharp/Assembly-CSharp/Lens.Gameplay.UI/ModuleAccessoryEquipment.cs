using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryEquipment : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_SCROLLVIEW = "active_scrollview";

	protected const string LIST_CONTENT = "list_content";

	protected const string SCROLLVIEW_CONTENT = "scrollview_content";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeScrollview;

	protected LGridViewBinderModuleWrap<CellBasicItem> m_listContent;

	protected LGridViewBinderWrapFloat m_scrollviewContent;

	private ulong m_heroGuid;

	private int m_accessoryType;

	private ulong m_selectGuid;

	private int m_selectIdx;

	private List<CellBasicItemParams> m_filterList;

	private List<CellBasicItemParams> m_dataList;

	private List<CellBasicItemParams> m_recommendDataList;

	private readonly List<CellBasicItemParams> m_displayDataList = new List<CellBasicItemParams>();

	private List<CellBasicItemParams> m_filteredDataList;

	private HashSet<int> m_subSkillIdSet;

	private List<int> m_subSkillRecommendList;

	private Action<ulong> m_onSelect;

	private Action<CellBasicItemParams> m_onListItemClicked;

	private CellBasicItem m_curSelectItem;

	private bool m_isRecommend;

	private Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>> _DefaultSelectedAccessoryMap;

	private EAccessorySoulEssenceSortOrder m_currentSortOrder = EAccessorySoulEssenceSortOrder.recommend;

	private bool m_sortReverse;

	private HashSet<long> m_filterGuids;

	private CellBasicItemParams m_emptyCell;

	private int ROW_NUM
	{
		get
		{
			if (!AppConfigManager.IsMobilePlatformForUI)
			{
				return 4;
			}
			return 3;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeScrollview = new GameObjectBinderWrapBool("active_scrollview", bind);
		m_listContent = new LGridViewBinderModuleWrap<CellBasicItem>("list_content", bind, this);
		m_scrollviewContent = new LGridViewBinderWrapFloat("scrollview_content", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listContent.Dispose();
	}

	public override void Created()
	{
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessorySubSkillRecommendChange, onEvent_refreshBagBySubSkill);
		m_onListItemClicked = OnListItemClicked;
		m_listContent.SetOnAddAction(OnListCellAdd);
		LGridView lGridView = m_listContent.bindData.obj as LGridView;
		if (lGridView != null)
		{
			lGridView.gridContentConstraint = ROW_NUM;
			lGridView.CheckLayout();
			lGridView.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(lGridView.refreshCellsFinish, new RefreshCellsFinish(OnListCellsRefreshFinish));
			lGridView.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(lGridView.refreshCellsFinish, new RefreshCellsFinish(OnListCellsRefreshFinish));
		}
	}

	private void OnListCellsRefreshFinish()
	{
		if (IsPageInDefaultNavArea())
		{
			UINavigationBinding uINavigationBinding = navigationBinding;
			if (!(uINavigationBinding == null))
			{
				uINavigationBinding.navigationEnabled = true;
				uINavigationBinding.ResetCurrentArea(0, 0);
				uINavigationBinding.SetSelectedIndex(0, 0);
			}
		}
	}

	private bool IsPageInDefaultNavArea()
	{
		Page parentPage = GetParentPage();
		if (parentPage == null)
		{
			return false;
		}
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == parentPage.name)
		{
			return pageAreaState.areaName == "Default";
		}
		return false;
	}

	public override void OnClose()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessorySubSkillRecommendChange, onEvent_refreshBagBySubSkill);
		m_listContent.SetOnAddAction(null);
		m_filterList = null;
		LGridView lGridView = m_listContent.bindData.obj as LGridView;
		if (lGridView != null)
		{
			lGridView.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(lGridView.refreshCellsFinish, new RefreshCellsFinish(OnListCellsRefreshFinish));
		}
	}

	public void RegiserOnSelect(Action<ulong> action)
	{
		m_onSelect = action;
	}

	public void SetRefreshSelectedGuid(ulong guid)
	{
		m_selectGuid = guid;
	}

	public void RefreshAccessoryCell(ulong guid)
	{
		foreach (KeyValuePair<GameObject, CellBasicItem> cell in m_listContent.GetCells())
		{
			CellBasicItem value = cell.Value;
			if (value != null && value.GetCellGuid() == guid)
			{
				value.ReloadDataContent();
				break;
			}
		}
	}

	public void SetSortOrder(EAccessorySoulEssenceSortOrder sortOrder)
	{
		if (m_currentSortOrder != sortOrder)
		{
			m_currentSortOrder = sortOrder;
			RefreshAccessoryMoudle(m_heroGuid, m_accessoryType, initFullBag: true);
		}
	}

	public void SetSortReverse()
	{
		m_sortReverse = !m_sortReverse;
		RefreshAccessoryMoudle(m_heroGuid, m_accessoryType, initFullBag: true);
	}

	public void SetFilter(HashSet<long> filter)
	{
		m_filterGuids = filter;
		RefreshAccessoryMoudle(m_heroGuid, m_accessoryType, initFullBag: true);
	}

	internal void RestoreFilterState(HashSet<long> filter)
	{
		m_filterGuids = filter;
	}

	public void RefreshAccessoryList()
	{
		List<CellBasicItemParams> filteredDataList = GetFilteredDataList();
		if (m_isRecommend)
		{
			ApplyRecommendFilter(filteredDataList);
		}
		else
		{
			RefreshDisplayedList(filteredDataList);
		}
	}

	private void RefreshDisplayedList(List<CellBasicItemParams> dataList)
	{
		m_displayDataList.Clear();
		m_displayDataList.AddRange(dataList);
		m_curSelectItem = null;
		RefreshDisplayedSelection();
		m_activeEmpty.Value = m_displayDataList.Count == 0;
		m_activeScrollview.Value = m_displayDataList.Count != 0;
		m_listContent.Count = GetPaddedCount(m_displayDataList.Count);
		m_onSelect?.Invoke(m_selectGuid);
	}

	private void RefreshDisplayedSelection()
	{
		m_selectIdx = 0;
		for (int i = 0; i < m_displayDataList.Count; i++)
		{
			if (m_displayDataList.get_Item(i).guid == m_selectGuid)
			{
				m_selectIdx = i;
				break;
			}
		}
		m_selectGuid = ((m_displayDataList.Count == 0) ? 0 : m_displayDataList.get_Item(m_selectIdx).guid);
		RefreshSelectState();
	}

	private void RefreshSelectState()
	{
		if (m_dataList != null)
		{
			foreach (CellBasicItemParams data in m_dataList)
			{
				data.bSel = data.guid == m_selectGuid;
			}
		}
		if (m_recommendDataList == null)
		{
			return;
		}
		foreach (CellBasicItemParams recommendData in m_recommendDataList)
		{
			recommendData.bSel = recommendData.guid == m_selectGuid;
		}
	}

	public void RefreshAccessoryMoudle(ulong heroGuid, int accessoryType, bool initFullBag = false, bool resetFilter = true, bool resetSel = true)
	{
		if (AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid) == null)
		{
			return;
		}
		if (resetSel)
		{
			m_selectGuid = 0uL;
			m_selectIdx = 0;
			m_curSelectItem = null;
		}
		m_heroGuid = heroGuid;
		m_accessoryType = accessoryType;
		m_txtTitle.Value = TDWordsTable.GetValue($"ui_accessory_page_tab{accessoryType}");
		if (initFullBag)
		{
			if (m_dataList == null)
			{
				m_dataList = new List<CellBasicItemParams>();
			}
			if (m_recommendDataList == null)
			{
				m_recommendDataList = new List<CellBasicItemParams>();
			}
			if (m_subSkillRecommendList == null)
			{
				m_subSkillRecommendList = new List<int>();
			}
			if (resetFilter)
			{
				_DefaultSelectedAccessoryMap = new Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>>();
				m_isRecommend = false;
				m_filterList = null;
			}
			else if (_DefaultSelectedAccessoryMap == null)
			{
				_DefaultSelectedAccessoryMap = new Dictionary<ModuleAccessorySmeltingSortFilter.EFilterType, List<int>>();
			}
			m_dataList.Clear();
			m_recommendDataList.Clear();
			List<AccessoryManager.AccessoryItem> list = AzurWorld.AccessoryMgr.getHeroAccessory().Values.Where(ShouldIncludeAccessory).ToList();
			foreach (AccessoryManager.AccessoryItem item in _SortAccessoryList(list))
			{
				m_dataList.Add(new CellBasicItemParams
				{
					itemType = 15,
					itemId = item.accessoryId,
					guid = (ulong)item.guid,
					noTip = true,
					bshowProfessionDiff = true,
					compareHeroGuid = m_heroGuid,
					isCompareHeroPos = true,
					reddotKey = AzurWorld.AccessoryMgr.GetAccessoryEquipListRedDotKey(item.guid)
				});
			}
			if (!resetFilter && _DefaultSelectedAccessoryMap.Count > 0)
			{
				ApplyFilterAndRefresh();
			}
			else
			{
				RefreshAccessoryList();
			}
			if (m_selectIdx == 0)
			{
				m_scrollviewContent.Value = 1f;
			}
			else
			{
				(m_listContent.bindData.obj as LGridView)?.ScrollToCellImmediate(m_selectIdx - m_selectIdx % ROW_NUM);
			}
		}
		else
		{
			RefreshBagList();
		}
	}

	private bool ShouldIncludeAccessory(AccessoryManager.AccessoryItem accessory)
	{
		if (accessory == null)
		{
			return false;
		}
		if (m_filterGuids != null && !m_filterGuids.Contains(accessory.guid) && accessory.wearHero != m_heroGuid)
		{
			return false;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
		if (data == null)
		{
			return false;
		}
		return data.type == m_accessoryType;
	}

	private List<AccessoryManager.AccessoryItem> _SortAccessoryList(List<AccessoryManager.AccessoryItem> list)
	{
		int configId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid).configId;
		TDHero heroData = TDBaseTable<TDHeroTable, TDHero, int>.GetData(configId);
		List<TDAccessoryRecommend> dataByHeroConfigId = TDAccessoryRecommendTable.GetDataByHeroConfigId(configId);
		Dictionary<int, int> recommendPriority = BuildRecommendPriorityMap(dataByHeroConfigId);
		IOrderedEnumerable<AccessoryManager.AccessoryItem> orderedEnumerable = list.OrderByDescending((AccessoryManager.AccessoryItem accessoryItem) => accessoryItem.wearHero == m_heroGuid);
		List<EAccessorySoulEssenceSortOrder> list2 = new List<EAccessorySoulEssenceSortOrder>
		{
			EAccessorySoulEssenceSortOrder.rarity,
			EAccessorySoulEssenceSortOrder.none,
			EAccessorySoulEssenceSortOrder.level,
			EAccessorySoulEssenceSortOrder.grade,
			EAccessorySoulEssenceSortOrder.quality
		};
		if (m_currentSortOrder == EAccessorySoulEssenceSortOrder.recommend)
		{
			list2.Insert(1, m_currentSortOrder);
		}
		else
		{
			list2.Remove(m_currentSortOrder);
			list2.Insert(0, m_currentSortOrder);
		}
		foreach (EAccessorySoulEssenceSortOrder item in list2)
		{
			switch (item)
			{
			case EAccessorySoulEssenceSortOrder.rarity:
				orderedEnumerable = _ApplySort(orderedEnumerable, item, (AccessoryManager.AccessoryItem accessoryItem) => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryItem.accessoryId).rarity);
				break;
			case EAccessorySoulEssenceSortOrder.recommend:
				orderedEnumerable = _ApplySort(orderedEnumerable, item, (AccessoryManager.AccessoryItem accessoryItem) => QueryRecommendPriority(accessoryItem.accessoryId, recommendPriority), reverse: true);
				break;
			case EAccessorySoulEssenceSortOrder.none:
				orderedEnumerable = orderedEnumerable.ThenByDescending((AccessoryManager.AccessoryItem accessoryItem) => accessoryItem.wearHero != 0).ThenByDescending((AccessoryManager.AccessoryItem accessoryItem) => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryItem.accessoryId).position == heroData.position).ThenByDescending((AccessoryManager.AccessoryItem accessoryItem) =>
				{
					int battleInfoByGroupId = TDAccessoryMainTable.GetBattleInfoByGroupId(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryItem.accessoryId).elementAttr);
					int num = ((battleInfoByGroupId > 0) ? TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoByGroupId).elementType : 0);
					if (num == heroData.element)
					{
						return 2;
					}
					return (num == heroData.subElement) ? 1 : 0;
				});
				break;
			case EAccessorySoulEssenceSortOrder.level:
				orderedEnumerable = _ApplySort(orderedEnumerable, item, (AccessoryManager.AccessoryItem accessoryItem) => accessoryItem.level);
				break;
			case EAccessorySoulEssenceSortOrder.grade:
				orderedEnumerable = _ApplySort(orderedEnumerable, item, (AccessoryManager.AccessoryItem accessoryItem) => accessoryItem.grade);
				break;
			case EAccessorySoulEssenceSortOrder.quality:
				orderedEnumerable = _ApplySort(orderedEnumerable, item, (AccessoryManager.AccessoryItem accessoryItem) => accessoryItem.quality);
				break;
			}
		}
		orderedEnumerable = orderedEnumerable.ThenByDescending((AccessoryManager.AccessoryItem accessoryItem) => accessoryItem.accessoryId);
		return orderedEnumerable.ToList();
	}

	private IOrderedEnumerable<AccessoryManager.AccessoryItem> _ApplySort<TKey>(IOrderedEnumerable<AccessoryManager.AccessoryItem> query, EAccessorySoulEssenceSortOrder rule, Func<AccessoryManager.AccessoryItem, TKey> keySelector, bool reverse = false)
	{
		bool flag = rule == m_currentSortOrder && m_sortReverse;
		if (reverse)
		{
			flag = !flag;
		}
		if (!flag)
		{
			return query.ThenByDescending(keySelector);
		}
		return query.ThenBy(keySelector);
	}

	private Dictionary<int, int> BuildRecommendPriorityMap(List<TDAccessoryRecommend> list)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		list.Sort((TDAccessoryRecommend x, TDAccessoryRecommend y) => y.lv.CompareTo(x.lv));
		foreach (TDAccessoryRecommend item in list)
		{
			switch (m_accessoryType)
			{
			case 1:
				if (!dictionary.ContainsKey(item.recommend1))
				{
					dictionary.set_Item(item.recommend1, num);
				}
				num++;
				break;
			case 2:
				if (!dictionary.ContainsKey(item.recommend2))
				{
					dictionary.set_Item(item.recommend2, num);
				}
				num++;
				break;
			case 3:
				if (!dictionary.ContainsKey(item.recommend3))
				{
					dictionary.set_Item(item.recommend3, num);
				}
				num++;
				break;
			case 4:
				if (!dictionary.ContainsKey(item.recommend4))
				{
					dictionary.set_Item(item.recommend4, num);
				}
				num++;
				break;
			case 5:
				if (!dictionary.ContainsKey(item.recommend5))
				{
					dictionary.set_Item(item.recommend5, num);
				}
				num++;
				break;
			}
		}
		return dictionary;
	}

	private int QueryRecommendPriority(int value, Dictionary<int, int> priorityMap)
	{
		if (!priorityMap.TryGetValue(value, out var value2))
		{
			return int.MaxValue;
		}
		return value2;
	}

	private void OnListCellAdd(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (cell == null || index < 0 || index >= m_listContent.Count)
		{
			return;
		}
		if (index >= m_displayDataList.Count)
		{
			if (m_emptyCell == null)
			{
				m_emptyCell = new CellBasicItemParams();
			}
			cell.SetDataContent(m_emptyCell, index);
			return;
		}
		CellBasicItemParams cellBasicItemParams = m_displayDataList.get_Item(index);
		cellBasicItemParams.index = index;
		cellBasicItemParams.callback = m_onListItemClicked;
		AzurWorld.AccessoryMgr.EnsureAccessoryEquipListRedDot((int)cellBasicItemParams.guid);
		cell.SetDataContent(cellBasicItemParams, index);
		if (cellBasicItemParams.guid == m_selectGuid)
		{
			m_curSelectItem = cell;
			m_curSelectItem.setSel(active: true);
			m_onSelect?.Invoke(m_selectGuid);
		}
	}

	private void OnListItemClicked(CellBasicItemParams param)
	{
		foreach (KeyValuePair<GameObject, CellBasicItem> cell in m_listContent.GetCells())
		{
			CellBasicItem value = cell.Value;
			if (value != null && value.GetCellGuid() == param.guid)
			{
				_OnSelectItem(param, value);
				break;
			}
		}
	}

	private void _OnSelectItem(CellBasicItemParams param, CellBasicItem newSelectCell)
	{
		if (m_selectGuid != param.guid)
		{
			m_selectGuid = param.guid;
			m_selectIdx = param.index;
			RefreshSelectState();
			m_curSelectItem?.setSel(active: false);
			newSelectCell.setSel(active: true);
			m_curSelectItem = newSelectCell;
			m_onSelect?.Invoke(m_selectGuid);
		}
	}

	public void OnRecommendFilterChanged(List<CellBasicItemParams> accessoryList, bool isRecommend, List<int> accessorySetList)
	{
		m_filterList = accessoryList;
		m_isRecommend = isRecommend;
		if (m_isRecommend)
		{
			_DefaultSelectedAccessoryMap.set_Item(ModuleAccessorySmeltingSortFilter.EFilterType.Set, accessorySetList);
		}
		else if (_DefaultSelectedAccessoryMap.ContainsKey(ModuleAccessorySmeltingSortFilter.EFilterType.Set))
		{
			_DefaultSelectedAccessoryMap.Remove(ModuleAccessorySmeltingSortFilter.EFilterType.Set);
		}
		RefreshAccessoryList();
	}

	internal void ClearRecommendFilterState()
	{
		m_isRecommend = false;
		m_filterList = null;
		_DefaultSelectedAccessoryMap?.Remove(ModuleAccessorySmeltingSortFilter.EFilterType.Set);
	}

	public void onEvent_refreshBagBySubSkill(EBagEvent events, VarList varList)
	{
		bool flag = varList.GetBool(0);
		int item = varList.GetInt(1);
		if (flag)
		{
			if (!m_subSkillRecommendList.Contains(item))
			{
				m_subSkillRecommendList.Add(item);
			}
		}
		else
		{
			m_subSkillRecommendList.Remove(item);
		}
		_DefaultSelectedAccessoryMap.set_Item(ModuleAccessorySmeltingSortFilter.EFilterType.SkillModifier, m_subSkillRecommendList);
		ApplyFilterAndRefresh();
	}

	private void ApplyFilterAndRefresh()
	{
		(GetParentPage() as PageAccessorySoulEssenceEquipment)?.OnSetFilterOption(new ModuleAccessorySmeltingSortFilterOption
		{
			DefaultSelectedMap = _DefaultSelectedAccessoryMap
		});
		RefreshAccessoryList();
	}

	private void RefreshBagList()
	{
		List<CellBasicItemParams> filteredDataList = GetFilteredDataList();
		if (m_isRecommend)
		{
			ApplyRecommendFilter(filteredDataList);
			return;
		}
		if (IsDisplayedListChanged(filteredDataList))
		{
			RefreshDisplayedList(filteredDataList);
			return;
		}
		ulong selectGuid = m_selectGuid;
		RefreshDisplayedSelection();
		foreach (KeyValuePair<GameObject, CellBasicItem> cell in m_listContent.GetCells())
		{
			cell.Value.ReloadDataContent();
			if (cell.Value.GetCellGuid() == m_selectGuid)
			{
				m_curSelectItem = cell.Value;
			}
		}
		if (selectGuid != m_selectGuid)
		{
			m_onSelect?.Invoke(m_selectGuid);
		}
	}

	private bool IsDisplayedListChanged(List<CellBasicItemParams> dataList)
	{
		if (m_displayDataList.Count != dataList.Count || m_listContent.Count != GetPaddedCount(dataList.Count))
		{
			return true;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (m_displayDataList.get_Item(i) != dataList.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	private List<CellBasicItemParams> GetFilteredDataList()
	{
		if (m_subSkillRecommendList.Count == 0)
		{
			return m_dataList;
		}
		if (m_subSkillIdSet == null)
		{
			m_subSkillIdSet = new HashSet<int>();
		}
		m_subSkillIdSet.Clear();
		for (int i = 0; i < m_subSkillRecommendList.Count; i++)
		{
			m_subSkillIdSet.Add(m_subSkillRecommendList.get_Item(i));
		}
		if (m_filteredDataList == null)
		{
			m_filteredDataList = new List<CellBasicItemParams>(m_dataList.Count);
		}
		m_filteredDataList.Clear();
		foreach (CellBasicItemParams data in m_dataList)
		{
			if (ItemMatchesSkillFilter(data, m_subSkillIdSet))
			{
				m_filteredDataList.Add(data);
			}
		}
		return m_filteredDataList;
	}

	private bool ItemMatchesSkillFilter(CellBasicItemParams item, HashSet<int> skillIdSet)
	{
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)item.guid);
		if (accessory == null)
		{
			return false;
		}
		foreach (AccessoryManager.SkillEntry item2 in AzurWorld.AccessoryMgr.GetSubAttByIdAndGrade(accessory.accessoryId, (int)accessory.grade))
		{
			if (!item2.bLock && skillIdSet.Contains(item2.skillEntryId))
			{
				return true;
			}
		}
		return false;
	}

	private void ApplyRecommendFilter(List<CellBasicItemParams> filteredList)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (m_filterList != null)
		{
			foreach (CellBasicItemParams filter in m_filterList)
			{
				hashSet.Add(filter.itemId);
			}
		}
		m_recommendDataList.Clear();
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid);
		int num = 0;
		if (hero != null && m_accessoryType - 1 < hero.accessoryGuidList.Count)
		{
			num = hero.accessoryGuidList.get_Item(m_accessoryType - 1);
		}
		if (num != 0)
		{
			foreach (CellBasicItemParams filtered in filteredList)
			{
				if (filtered.guid == (ulong)num)
				{
					m_recommendDataList.Add(filtered);
					break;
				}
			}
		}
		foreach (CellBasicItemParams filtered2 in filteredList)
		{
			if (hashSet.Contains(filtered2.itemId) && filtered2.guid != (ulong)num)
			{
				m_recommendDataList.Add(filtered2);
			}
		}
		RefreshDisplayedList(m_recommendDataList);
	}

	private int GetPaddedCount(int dataCount)
	{
		if (dataCount == 0)
		{
			return 0;
		}
		int num = dataCount % ROW_NUM;
		if (num != 0)
		{
			return dataCount + (ROW_NUM - num);
		}
		return dataCount;
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceEquipment : UIModule
{
	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_SCROLLVIEW = "active_scrollview";

	protected const string SCROLLVIEW_CONTENT = "scrollview_content";

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeScrollview;

	protected const string LIST_BAG = "list_bag";

	protected LTableView m_listBag;

	private ulong m_heroGuid;

	private int m_curSelectGuid;

	private List<CellBasicItemParams> m_recommendData;

	private List<CellBasicItemParams> m_normalData;

	private Action<int, int> m_onSelect;

	private CellBasicItem m_curSelectItem;

	private bool m_initSort;

	private EAccessorySoulEssenceSortOrder m_currentSortOrder = EAccessorySoulEssenceSortOrder.recommend;

	private bool m_sortReverse;

	private TableComponent<CellSoulEssenceRecommentTips> m_recommendTips;

	private TableComponent<CellSoulEssenceEquipmentRow> m_soulessenceRows;

	private bool m_skipNextRefreshCellsFinish;

	private int ROW_NUM = 4;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listBag = bind.GetComponent<LTableView>("list_bag");
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeScrollview = new GameObjectBinderWrapBool("active_scrollview", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			ROW_NUM = 3;
		}
		m_listBag.cellOnUseDelegate = _OnBagCellAdd;
		m_listBag.getCellReuseIdentifierDelegate = _GetBagCellItem;
		m_recommendTips = AddComponent<TableComponent<CellSoulEssenceRecommentTips>>();
		m_soulessenceRows = AddComponent<TableComponent<CellSoulEssenceEquipmentRow>>();
		LTableView listBag = m_listBag;
		listBag.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listBag.refreshCellsFinish, new RefreshCellsFinish(OnListCellsRefreshFinish));
		LTableView listBag2 = m_listBag;
		listBag2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(listBag2.refreshCellsFinish, new RefreshCellsFinish(OnListCellsRefreshFinish));
	}

	private void OnListCellsRefreshFinish()
	{
		if (m_skipNextRefreshCellsFinish)
		{
			m_skipNextRefreshCellsFinish = false;
		}
		else
		{
			if (!IsPageInDefaultNavArea())
			{
				return;
			}
			UINavigationBinding uINavigationBinding = navigationBinding;
			if (!(uINavigationBinding == null))
			{
				uINavigationBinding.navigationEnabled = true;
				uINavigationBinding.ResetCurrentArea(0, 0);
				if (!SelectFirstItemDirectly())
				{
					uINavigationBinding.SetSelectedIndex(0, 0);
				}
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

	private bool SelectFirstItemDirectly()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		_ScrollToSelectCell(0);
		if (!m_soulessenceRows.TryGetCell(1, out var cell))
		{
			return false;
		}
		GameObject gameObject = cell.GetListCell(0)?.GetRaycastGo();
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		EventSystem.current?.SetSelectedGameObject(gameObject);
		return true;
	}

	public override void OnClose()
	{
		LTableView listBag = m_listBag;
		listBag.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listBag.cellOnUseDelegate, new CellOnUseDelegate(_OnBagCellAdd));
		LTableView listBag2 = m_listBag;
		listBag2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listBag2.refreshCellsFinish, new RefreshCellsFinish(OnListCellsRefreshFinish));
		m_initSort = false;
	}

	public void RegiserOnSelect(Action<int, int> action)
	{
		m_onSelect = action;
	}

	public void SetSortOrder(EAccessorySoulEssenceSortOrder sortOrder)
	{
		if (m_currentSortOrder != sortOrder)
		{
			m_currentSortOrder = sortOrder;
			RefreshSoulEssenceMoudle(m_heroGuid, initSelect: true);
		}
	}

	public void SetSortReverse()
	{
		m_sortReverse = !m_sortReverse;
		RefreshSoulEssenceMoudle(m_heroGuid, initSelect: true);
	}

	public void RefreshSoulEssenceMoudle(ulong heroGuid, bool initSelect = false, int selectGuid = 0)
	{
		m_heroGuid = heroGuid;
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid);
		if (hero == null)
		{
			return;
		}
		if (initSelect)
		{
			if (m_recommendData == null)
			{
				m_recommendData = new List<CellBasicItemParams>();
			}
			if (m_normalData == null)
			{
				m_normalData = new List<CellBasicItemParams>();
			}
			m_recommendData.Clear();
			m_normalData.Clear();
			m_curSelectItem = null;
			List<SoulEssenceManager.SoulessenceItem> soulEssenceList = AzurWorld.SoulEssenceMgr.getSoulEssenceList();
			m_activeEmpty.Value = soulEssenceList.Count == 0;
			m_activeScrollview.Value = soulEssenceList.Count > 0;
			if (soulEssenceList.Count > 0)
			{
				int position = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId).position;
				soulEssenceList = _SortSoulEssenceList(soulEssenceList);
				foreach (SoulEssenceManager.SoulessenceItem item in soulEssenceList)
				{
					int validProfession = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item.soulEssenceId).validProfession;
					((validProfession == 0 || validProfession == position) ? m_recommendData : m_normalData).Add(new CellBasicItemParams
					{
						itemType = 9,
						itemId = item.soulEssenceId,
						guid = (ulong)item.guid,
						qualityLineActive = true,
						noTip = true,
						bshowProfessionDiff = true,
						isCompareHeroPos = true,
						compareHeroGuid = m_heroGuid
					});
				}
				_FillToRowMultiple(m_recommendData);
				_FillToRowMultiple(m_normalData);
				if (selectGuid != 0)
				{
					m_curSelectGuid = selectGuid;
				}
				else if (hero.soulEssenceGuid != 0)
				{
					m_curSelectGuid = hero.soulEssenceGuid;
					m_onSelect?.Invoke(m_curSelectGuid, AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_curSelectGuid).soulEssenceId);
				}
				else if (m_recommendData.Count > 0)
				{
					m_curSelectGuid = (int)m_recommendData.get_Item(0).guid;
				}
				else if (m_normalData.Count > 0)
				{
					m_curSelectGuid = (int)m_normalData.get_Item(0).guid;
				}
				if (m_recommendData.Count == 0)
				{
					for (int i = 0; i < ROW_NUM; i++)
					{
						m_recommendData.Add(new CellBasicItemParams());
					}
				}
				if (m_normalData.Count == 0)
				{
					for (int j = 0; j < ROW_NUM; j++)
					{
						m_normalData.Add(new CellBasicItemParams());
					}
				}
				_ReloadBagTableView(0);
			}
			else
			{
				m_onSelect?.Invoke(0, 0);
			}
		}
		else
		{
			_ReloadBagData();
		}
	}

	private int _GetDataRowCount(int itemCount)
	{
		if (itemCount <= 0)
		{
			return 0;
		}
		return (itemCount + ROW_NUM - 1) / ROW_NUM;
	}

	private int _GetRecommendRowCount()
	{
		return _GetDataRowCount(m_recommendData?.Count ?? 0);
	}

	private int _GetNormalRowCount()
	{
		return _GetDataRowCount(m_normalData?.Count ?? 0);
	}

	private int _GetBagTableViewTotalCount()
	{
		if (m_recommendData == null || m_normalData == null)
		{
			return 0;
		}
		return 1 + _GetRecommendRowCount() + 1 + _GetNormalRowCount();
	}

	private int _GetTableRowIndexForDataIndex(int dataIndex, bool isRecommend)
	{
		int num = dataIndex / ROW_NUM;
		if (isRecommend)
		{
			return num + 1;
		}
		return num + _GetRecommendRowCount() + 2;
	}

	private void _ReloadBagTableView(int offset)
	{
		m_listBag.totalCount = _GetBagTableViewTotalCount();
		m_listBag.ReloadData(offset, fillViewRect: true, refreshImmediately: true);
	}

	private void _ReloadBagData()
	{
		foreach (CellSoulEssenceEquipmentRow soulessenceRow in m_soulessenceRows)
		{
			soulessenceRow.RelaodData(m_curSelectGuid);
		}
	}

	public void RefreshSoulEssenceLockState(int guid, bool isLocked)
	{
		if (guid == 0)
		{
			return;
		}
		foreach (CellSoulEssenceEquipmentRow soulessenceRow in m_soulessenceRows)
		{
			for (int i = 0; i < ROW_NUM; i++)
			{
				CellBasicItem listCell = soulessenceRow.GetListCell(i);
				if (listCell?.data != null && (int)listCell.data.guid == guid)
				{
					listCell.setLockState(isLocked);
					return;
				}
			}
		}
	}

	public void SelectFirstSoulEssenceByItemId(int itemId)
	{
		if (itemId > 0 && m_recommendData != null && m_normalData != null && _TryGetTableViewSelectPosByItemId(itemId, out var selectParam, out var tableRowIndex, out var columnIndex))
		{
			if (m_curSelectGuid != (int)selectParam.guid)
			{
				_OnSelectItem(selectParam, null);
			}
			_ScrollToSelectCell(tableRowIndex);
			_SyncSelectCellVisual(tableRowIndex, columnIndex);
		}
	}

	private bool _TryGetTableViewSelectPosByItemId(int itemId, out CellBasicItemParams selectParam, out int tableRowIndex, out int columnIndex)
	{
		selectParam = null;
		tableRowIndex = -1;
		columnIndex = -1;
		for (int i = 0; i < m_recommendData.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_recommendData.get_Item(i);
			if (cellBasicItemParams.guid != 0L && cellBasicItemParams.itemId == itemId)
			{
				selectParam = cellBasicItemParams;
				tableRowIndex = _GetTableRowIndexForDataIndex(i, isRecommend: true);
				columnIndex = i % ROW_NUM;
				return true;
			}
		}
		for (int j = 0; j < m_normalData.Count; j++)
		{
			CellBasicItemParams cellBasicItemParams2 = m_normalData.get_Item(j);
			if (cellBasicItemParams2.guid != 0L && cellBasicItemParams2.itemId == itemId)
			{
				selectParam = cellBasicItemParams2;
				tableRowIndex = _GetTableRowIndexForDataIndex(j, isRecommend: false);
				columnIndex = j % ROW_NUM;
				return true;
			}
		}
		return false;
	}

	private void _SyncSelectCellVisual(int tableRowIndex, int columnIndex)
	{
		m_curSelectItem?.setSel(active: false);
		m_curSelectItem = null;
		if (m_soulessenceRows.TryGetCell(tableRowIndex, out var cell))
		{
			CellBasicItem listCell = cell.GetListCell(columnIndex);
			if (listCell != null)
			{
				listCell.setSel(active: true);
				m_curSelectItem = listCell;
			}
		}
	}

	private void _ScrollToSelectCell(int tableRowIndex)
	{
		int num = _GetBagTableViewTotalCount();
		if (num > 0)
		{
			tableRowIndex = Mathf.Clamp(tableRowIndex, 0, num - 1);
			m_skipNextRefreshCellsFinish = true;
			m_listBag.ScrollToCellImmediate(tableRowIndex, LScrollRect.SnapAlign.Start);
		}
	}

	private List<SoulEssenceManager.SoulessenceItem> _SortSoulEssenceList(List<SoulEssenceManager.SoulessenceItem> list)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid).configId);
		List<int> recommend_soulessence = data.recommend_soulessence1;
		List<int> recommend_soulessence2 = data.recommend_soulessence2;
		Dictionary<int, int> recommendOrderMap = new Dictionary<int, int>();
		for (int i = 0; i < recommend_soulessence.Count; i++)
		{
			if (!recommendOrderMap.ContainsKey(recommend_soulessence.get_Item(i)))
			{
				recommendOrderMap.set_Item(recommend_soulessence.get_Item(i), i);
			}
		}
		for (int j = 0; j < recommend_soulessence2.Count; j++)
		{
			if (!recommendOrderMap.ContainsKey(recommend_soulessence2.get_Item(j)))
			{
				recommendOrderMap.set_Item(recommend_soulessence2.get_Item(j), recommend_soulessence.Count + j);
			}
		}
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
			list2.Insert(0, m_currentSortOrder);
		}
		else
		{
			list2.Remove(m_currentSortOrder);
			list2.Insert(0, m_currentSortOrder);
		}
		List<Comparison<SoulEssenceManager.SoulessenceItem>> comparers = new List<Comparison<SoulEssenceManager.SoulessenceItem>>();
		comparers.Add((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) =>
		{
			int value = ((a.wearHero == m_heroGuid) ? 1 : 0);
			return ((b.wearHero == m_heroGuid) ? 1 : 0).CompareTo(value);
		});
		foreach (EAccessorySoulEssenceSortOrder item in list2)
		{
			switch (item)
			{
			case EAccessorySoulEssenceSortOrder.recommend:
			{
				_AddSortComparer(comparers, item, (SoulEssenceManager.SoulessenceItem soulessenceItem) => (!recommendOrderMap.TryGetValue(soulessenceItem.soulEssenceId, out var value)) ? int.MaxValue : value, reverse: true);
				break;
			}
			case EAccessorySoulEssenceSortOrder.rarity:
				_AddSortComparer(comparers, item, (SoulEssenceManager.SoulessenceItem soulessenceItem) => TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId).rarity);
				break;
			case EAccessorySoulEssenceSortOrder.none:
				comparers.Add((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) =>
				{
					int value = ((a.wearHero != 0L) ? 1 : 0);
					return ((b.wearHero != 0L) ? 1 : 0).CompareTo(value);
				});
				break;
			case EAccessorySoulEssenceSortOrder.level:
				_AddSortComparer(comparers, item, (SoulEssenceManager.SoulessenceItem soulessenceItem) => soulessenceItem.level);
				break;
			case EAccessorySoulEssenceSortOrder.grade:
				_AddSortComparer(comparers, item, (SoulEssenceManager.SoulessenceItem soulessenceItem) => soulessenceItem.star);
				break;
			}
		}
		comparers.Add((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) => b.soulEssenceId.CompareTo(a.soulEssenceId));
		comparers.Add((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) => b.getTime.CompareTo(a.getTime));
		list.Sort((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) =>
		{
			for (int k = 0; k < comparers.Count; k++)
			{
				int num = comparers.get_Item(k)(a, b);
				if (num != 0)
				{
					return num;
				}
			}
			return 0;
		});
		return list;
	}

	private void _AddSortComparer(List<Comparison<SoulEssenceManager.SoulessenceItem>> comparers, EAccessorySoulEssenceSortOrder rule, Func<SoulEssenceManager.SoulessenceItem, int> keySelector, bool reverse = false)
	{
		bool flag = rule == m_currentSortOrder && m_sortReverse;
		if (reverse)
		{
			flag = !flag;
		}
		if (flag)
		{
			comparers.Add((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) => keySelector(a).CompareTo(keySelector(b)));
		}
		else
		{
			comparers.Add((SoulEssenceManager.SoulessenceItem a, SoulEssenceManager.SoulessenceItem b) => keySelector(b).CompareTo(keySelector(a)));
		}
	}

	private void _FillToRowMultiple(List<CellBasicItemParams> list)
	{
		if (list == null)
		{
			return;
		}
		int num = list.Count % ROW_NUM;
		if (num != 0)
		{
			int num2 = ROW_NUM - num;
			for (int i = 0; i < num2; i++)
			{
				list.Add(new CellBasicItemParams());
			}
		}
	}

	private void _OnBagCellAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id == 0)
		{
			m_recommendTips.Spawn(cell.gameObject, 0).SetText(TDWordsTable.GetValue("ui_soulessence_character_match"));
			return;
		}
		if (id == _GetRecommendRowCount() + 1)
		{
			m_recommendTips.Spawn(cell.gameObject, 1).SetText(TDWordsTable.GetValue("ui_soulessence_character_not_match"));
			return;
		}
		CellSoulEssenceEquipmentRow cellSoulEssenceEquipmentRow = m_soulessenceRows.Spawn(cell.gameObject, id);
		if (id <= _GetRecommendRowCount())
		{
			cellSoulEssenceEquipmentRow.SetDataRange(m_recommendData, (id - 1) * ROW_NUM, ROW_NUM, _OnSelectItem, m_curSelectGuid);
			return;
		}
		int num = id - _GetRecommendRowCount() - 1;
		cellSoulEssenceEquipmentRow.SetDataRange(m_normalData, (num - 1) * ROW_NUM, ROW_NUM, _OnSelectItem, m_curSelectGuid);
	}

	private string _GetBagCellItem(int item)
	{
		if (item == 0 || item == _GetRecommendRowCount() + 1)
		{
			return "cellSoulEssenceRecommentTips";
		}
		return "cellSoulEssenceEquipmentRow";
	}

	private void _OnSelectItem(CellBasicItemParams param, CellBasicItem newSelectCell)
	{
		if (m_curSelectGuid != (int)param.guid || m_curSelectItem != newSelectCell)
		{
			m_curSelectGuid = (int)param.guid;
			m_curSelectItem?.setSel(active: false);
			newSelectCell?.setSel(active: true);
			m_curSelectItem = newSelectCell;
			m_onSelect?.Invoke(m_curSelectGuid, param.itemId);
		}
	}
}

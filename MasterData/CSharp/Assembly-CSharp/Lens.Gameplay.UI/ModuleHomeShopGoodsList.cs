using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeShopGoodsList : UIModule
{
	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ACTIVE_SCROLLVIEW = "active_scrollview";

	protected const string SCROLLVIEW_CONTENT = "scrollview_content";

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeScrollview;

	protected const string TABLE_GOODS = "table_goods";

	protected LTableView m_tableGoods;

	private int ROW_NUM = 6;

	private TableComponent<CellHomeShopGroupTitle> m_tableGroupTitle;

	private TableComponent<CellHomeShopGoodsRow> m_tableGoodsRow;

	private List<CellHomeShopParams> m_cellHomeShopParamsList;

	private Dictionary<int, int> m_groupToIndex;

	private Dictionary<int, int> m_tabShopDict;

	private List<(int index, int groupId)> m_groupSections = new List<(int, int)>();

	private readonly Vector3[] m_cornerCache = new Vector3[4];

	private Action<int> m_onActiveGroupChanged;

	private int m_curTopGroupId;

	private int m_curTopSection = -1;

	private int m_curSelectGoodsId;

	private int m_curSelectGroupId;

	private readonly HashSet<int> m_rowAnimPlayedHash = new HashSet<int>();

	private bool m_isRefreshType;

	private double m_goodsRefreshTime;

	private int m_countdownTimerId = -1;

	private bool m_isScrollDrag;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableGoods = bind.GetComponent<LTableView>("table_goods");
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeScrollview = new GameObjectBinderWrapBool("active_scrollview", bind);
	}

	private bool TryMarkRowAnimPlayed(int index)
	{
		return m_rowAnimPlayedHash.Add(index);
	}

	public override void Created()
	{
		m_tableGroupTitle = AddComponent<TableComponent<CellHomeShopGroupTitle>>();
		m_tableGoodsRow = AddComponent<TableComponent<CellHomeShopGoodsRow>>();
		m_tableGoods.cellOnUseDelegate = OnGoodsCellAdd;
		m_tableGoods.cellOnRefreshDelegate = OnRefreshGoodsCellRow;
		m_tableGoods.getCellReuseIdentifierDelegate = GetGoodsCellReuseIdentifier;
		m_tableGoods.onValueChanged.AddListener(_OnScrollValueChanged);
		LTableView tableGoods = m_tableGoods;
		tableGoods.rectOnBeginDrag = (Action)Delegate.Combine(tableGoods.rectOnBeginDrag, new Action(OnRectOnBeginDrag));
		LTableView tableGoods2 = m_tableGoods;
		tableGoods2.rectOnEndDrag = (Action)Delegate.Combine(tableGoods2.rectOnEndDrag, new Action(OnRectOnRndDrag));
	}

	public override void OnClose()
	{
		base.OnClose();
		StopAutoRefreshTimer();
		LTableView tableGoods = m_tableGoods;
		tableGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableGoods.cellOnUseDelegate, new CellOnUseDelegate(OnGoodsCellAdd));
		LTableView tableGoods2 = m_tableGoods;
		tableGoods2.cellOnRefreshDelegate = (Action<LTableViewCell>)Delegate.Remove(tableGoods2.cellOnRefreshDelegate, new Action<LTableViewCell>(OnRefreshGoodsCellRow));
		LTableView tableGoods3 = m_tableGoods;
		tableGoods3.getCellReuseIdentifierDelegate = (GetCellReuseIdentifierDelegate)Delegate.Remove(tableGoods3.getCellReuseIdentifierDelegate, new GetCellReuseIdentifierDelegate(GetGoodsCellReuseIdentifier));
		m_tableGoods.onValueChanged.RemoveListener(_OnScrollValueChanged);
		LTableView tableGoods4 = m_tableGoods;
		tableGoods4.rectOnBeginDrag = (Action)Delegate.Remove(tableGoods4.rectOnBeginDrag, new Action(OnRectOnBeginDrag));
		LTableView tableGoods5 = m_tableGoods;
		tableGoods5.rectOnEndDrag = (Action)Delegate.Remove(tableGoods5.rectOnEndDrag, new Action(OnRectOnRndDrag));
		m_onActiveGroupChanged = null;
	}

	private void OnRectOnBeginDrag()
	{
		m_isScrollDrag = true;
	}

	private void OnRectOnRndDrag()
	{
		m_isScrollDrag = false;
	}

	private void _OnScrollValueChanged(Vector2 value)
	{
		if (bind != null && m_isScrollDrag)
		{
			UpdateActiveGroupByScroll();
		}
	}

	public void SetOnActiveGroupChanged(Action<int> action)
	{
		m_onActiveGroupChanged = action;
	}

	private void UpdateActiveGroupByScroll()
	{
		if (m_groupSections.Count == 0)
		{
			return;
		}
		int num;
		if (IsScrolledToBottom())
		{
			num = m_groupSections.Count - 1;
		}
		else
		{
			int topVisibleCellIndex = GetTopVisibleCellIndex();
			if (topVisibleCellIndex < 0)
			{
				return;
			}
			num = GetSectionByCellIndex(topVisibleCellIndex);
			if (num < 0)
			{
				return;
			}
		}
		if (num != m_curTopSection)
		{
			m_curTopSection = num;
			int item = m_groupSections.get_Item(num).Item2;
			if (item > 0)
			{
				m_curTopGroupId = item;
				m_curSelectGroupId = item;
				m_onActiveGroupChanged?.Invoke(item);
			}
		}
	}

	private int GetSectionByCellIndex(int cellIndex)
	{
		int result = -1;
		for (int i = 0; i < m_groupSections.Count && m_groupSections.get_Item(i).Item1 <= cellIndex; i++)
		{
			result = i;
		}
		return result;
	}

	private bool IsScrolledToBottom()
	{
		if (m_tableGoods == null)
		{
			return false;
		}
		if (m_tableGoods.totalCount <= 0)
		{
			return false;
		}
		RectTransform viewport = m_tableGoods.viewport;
		if (viewport == null)
		{
			return false;
		}
		IReadOnlyList<LTableViewCell> usingCells = m_tableGoods.usingCells;
		if (usingCells == null || usingCells.Count == 0)
		{
			return false;
		}
		int num = m_tableGoods.totalCount - 1;
		LTableViewCell lTableViewCell = null;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (usingCells.get_Item(i) != null && usingCells.get_Item(i).id == num)
			{
				lTableViewCell = usingCells.get_Item(i);
				break;
			}
		}
		if (lTableViewCell == null)
		{
			return false;
		}
		RectTransform rectTransform = lTableViewCell.transform as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		Matrix4x4 worldToLocalMatrix = viewport.worldToLocalMatrix;
		rectTransform.GetWorldCorners(m_cornerCache);
		float num2 = float.MaxValue;
		for (int j = 0; j < 4; j++)
		{
			float y = worldToLocalMatrix.MultiplyPoint3x4(m_cornerCache[j]).y;
			if (y < num2)
			{
				num2 = y;
			}
		}
		return num2 >= viewport.rect.yMin - 1f;
	}

	private int GetTopVisibleCellIndex()
	{
		if (m_tableGoods == null)
		{
			return -1;
		}
		RectTransform viewport = m_tableGoods.viewport;
		if (viewport == null)
		{
			return -1;
		}
		IReadOnlyList<LTableViewCell> usingCells = m_tableGoods.usingCells;
		if (usingCells == null || usingCells.Count == 0)
		{
			return -1;
		}
		Matrix4x4 worldToLocalMatrix = viewport.worldToLocalMatrix;
		float yMax = viewport.rect.yMax;
		int num = -1;
		int result = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = usingCells.get_Item(i);
			if (lTableViewCell == null)
			{
				continue;
			}
			RectTransform rectTransform = lTableViewCell.transform as RectTransform;
			if (rectTransform == null)
			{
				continue;
			}
			rectTransform.GetWorldCorners(m_cornerCache);
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			for (int j = 0; j < 4; j++)
			{
				float y = worldToLocalMatrix.MultiplyPoint3x4(m_cornerCache[j]).y;
				if (y < num3)
				{
					num3 = y;
				}
				if (y > num4)
				{
					num4 = y;
				}
			}
			if (num4 > yMax + 2f && num3 < yMax - 2f)
			{
				if (lTableViewCell.id > num)
				{
					num = lTableViewCell.id;
				}
			}
			else if (num4 <= yMax + 2f)
			{
				float num5 = yMax - num4;
				if (num5 < num2)
				{
					num2 = num5;
					result = lTableViewCell.id;
				}
			}
		}
		if (num >= 0)
		{
			return num;
		}
		return result;
	}

	public void SetModuleData(Dictionary<int, int> tabShopDict, int selectGroupId = 0)
	{
		InitModuleData(tabShopDict, selectGroupId);
		RefreshGoodsList(isForceReload: true);
	}

	private void InitModuleData(Dictionary<int, int> tabShopDict, int selectGroupId)
	{
		m_tabShopDict = tabShopDict ?? new Dictionary<int, int>();
		m_curSelectGroupId = selectGroupId;
		UpdateHomeShopParamsList();
		m_curTopGroupId = m_curSelectGroupId;
		m_curTopSection = GetSectionByGroupId(m_curSelectGroupId);
	}

	private void UpdateHomeShopParamsList()
	{
		if (m_cellHomeShopParamsList == null)
		{
			m_cellHomeShopParamsList = new List<CellHomeShopParams>();
		}
		m_cellHomeShopParamsList.Clear();
		m_groupToIndex = new Dictionary<int, int>();
		m_groupSections.Clear();
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_tabShopDict)
		{
			List<(int, int)> shopGoodsListByShopId = GetShopGoodsListByShopId(item.Value);
			if (shopGoodsListByShopId.Count > 0)
			{
				CellHomeShopParams cellHomeShopParams = new CellHomeShopParams();
				cellHomeShopParams.isCellGroup = true;
				cellHomeShopParams.groupId = item.Key;
				cellHomeShopParams.shopId = item.Value;
				m_cellHomeShopParamsList.Add(cellHomeShopParams);
				m_groupToIndex.Add(item.Key, num);
				m_groupSections.Add((num, item.Key));
				num++;
				List<List<(int, int)>> list = SplitShopGoodsListRowList(shopGoodsListByShopId);
				for (int i = 0; i < list.Count; i++)
				{
					m_cellHomeShopParamsList.Add(new CellHomeShopParams
					{
						isCellGroup = false,
						shopId = item.Value,
						shopGoodsList = list.get_Item(i)
					});
					num++;
				}
				if (m_curSelectGroupId <= 0)
				{
					m_curSelectGroupId = item.Key;
				}
			}
		}
		InitGoodsListRefreshTimer();
	}

	private int GetSectionByGroupId(int groupId)
	{
		for (int i = 0; i < m_groupSections.Count; i++)
		{
			if (m_groupSections.get_Item(i).Item2 == groupId)
			{
				return i;
			}
		}
		return -1;
	}

	private List<(int shopId, int goodsId)> GetShopGoodsListByShopId(int _shopId)
	{
		List<(int, int)> list = new List<(int, int)>();
		List<int> homeShopShowGoodsList = m_shopStore.GetHomeShopShowGoodsList(_shopId, isSort: true);
		for (int i = 0; i < homeShopShowGoodsList.Count; i++)
		{
			list.Add((_shopId, homeShopShowGoodsList.get_Item(i)));
		}
		return list;
	}

	private void RefreshGoodsList(bool isForceReload = false)
	{
		bool flag = m_tableGoods.totalCount != m_cellHomeShopParamsList.Count;
		if (isForceReload | flag)
		{
			m_tableGoods.totalCount = m_cellHomeShopParamsList.Count;
			m_tableGoods.ReloadData(0, fillViewRect: true, refreshImmediately: true);
			return;
		}
		for (int i = 0; i < m_cellHomeShopParamsList.Count; i++)
		{
			m_tableGoods.RefreshItemByIndex(i);
		}
	}

	private List<List<(int shopId, int goodsId)>> SplitShopGoodsListRowList(List<(int shopId, int goodsId)> goodsList)
	{
		List<List<(int, int)>> list = new List<List<(int, int)>>();
		List<(int, int)> list2 = new List<(int, int)>();
		int num = 0;
		for (int i = 0; i < goodsList.Count; i++)
		{
			list2.Add(goodsList.get_Item(i));
			num++;
			if (num == ROW_NUM)
			{
				list.Add(list2);
				list2 = new List<(int, int)>();
				num = 0;
			}
		}
		if (list2.Count > 0)
		{
			list.Add(list2);
		}
		return list;
	}

	private void OnRefreshGoodsCellRow(LTableViewCell cell)
	{
		OnGoodsCellAdd(cell, isStart: false, isReload: false);
	}

	private void OnGoodsCellAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_cellHomeShopParamsList.Count)
		{
			CellHomeShopParams cellHomeShopParams = m_cellHomeShopParamsList.get_Item(id);
			if (cellHomeShopParams.isCellGroup)
			{
				m_tableGroupTitle.Spawn(cell.gameObject, id).SetCellData(cellHomeShopParams.groupId, cellHomeShopParams.shopId);
				return;
			}
			CellHomeShopGoodsRow cellHomeShopGoodsRow = m_tableGoodsRow.Spawn(cell.gameObject, id);
			bool flag = m_rowAnimPlayedHash.Contains(id);
			cellHomeShopGoodsRow.SetRefreshType(m_isRefreshType | flag);
			cellHomeShopGoodsRow.SetCellData(cellHomeShopParams.shopGoodsList, m_curSelectGoodsId, _OnSelectCellRowGoods);
			TryMarkRowAnimPlayed(id);
		}
	}

	private void _OnSelectCellRowGoods(int goodsId)
	{
		if (goodsId != m_curSelectGoodsId)
		{
			m_curSelectGoodsId = goodsId;
		}
	}

	private string GetGoodsCellReuseIdentifier(int index)
	{
		if (m_cellHomeShopParamsList.get_Item(index).isCellGroup)
		{
			return "cellHomeShopGroupTitle";
		}
		return "cellHomeShopGoodsRow";
	}

	private void ScrollToSelectGroupCell(int tableRowIndex)
	{
		int count = m_cellHomeShopParamsList.Count;
		if (count != 0)
		{
			tableRowIndex = Mathf.Clamp(tableRowIndex, 0, count - 1);
			m_tableGoods.ScrollToCellImmediate(tableRowIndex, LScrollRect.SnapAlign.Start);
		}
	}

	public void SetSelectGroup(int groupId, bool scrollToGroup = true)
	{
		m_curSelectGroupId = groupId;
		m_curTopGroupId = groupId;
		m_curTopSection = GetSectionByGroupId(groupId);
		if (scrollToGroup && m_groupToIndex != null && m_groupToIndex.TryGetValue(groupId, out var value))
		{
			ScrollToSelectGroupCell(value);
		}
	}

	public Selectable GetGroupFirstGoodsSelectable(int groupId)
	{
		if (m_groupToIndex == null || !m_groupToIndex.TryGetValue(groupId, out var value))
		{
			return null;
		}
		LTableViewCell itemByIndex = m_tableGoods.GetItemByIndex(value + 1);
		if (itemByIndex == null || !m_tableGoodsRow.GetCells().TryGetValue(itemByIndex.gameObject, out var value2))
		{
			return null;
		}
		return value2.GetListCell(0)?.gameObject.GetComponentInChildren<Selectable>();
	}

	public bool TryLocateGoods(int itemType, int itemId, out int tabId, out int locatedGoodsId)
	{
		tabId = 0;
		locatedGoodsId = 0;
		if (itemType <= 0 || itemId <= 0 || m_cellHomeShopParamsList == null)
		{
			return false;
		}
		int num = 0;
		int num2 = -1;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < m_cellHomeShopParamsList.Count; i++)
		{
			CellHomeShopParams cellHomeShopParams = m_cellHomeShopParamsList.get_Item(i);
			if (cellHomeShopParams.isCellGroup)
			{
				num = cellHomeShopParams.groupId;
			}
			else
			{
				if (cellHomeShopParams.shopGoodsList == null)
				{
					continue;
				}
				for (int j = 0; j < cellHomeShopParams.shopGoodsList.Count; j++)
				{
					var (shopId, num5) = cellHomeShopParams.shopGoodsList.get_Item(j);
					if (IsGoodsMatchItem(num5, itemType, itemId))
					{
						if (m_shopStore.GetShopItemStatus(shopId, num5) != 2)
						{
							FocusGoodsRow(i, num5);
							tabId = num;
							locatedGoodsId = num5;
							return true;
						}
						if (num2 < 0)
						{
							num2 = i;
							num3 = num5;
							num4 = num;
						}
					}
				}
			}
		}
		if (num2 < 0)
		{
			return false;
		}
		FocusGoodsRow(num2, num3);
		tabId = num4;
		locatedGoodsId = num3;
		return true;
	}

	private static bool IsGoodsMatchItem(int goodsId, int itemType, int itemId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data == null || string.IsNullOrEmpty(data.item))
		{
			return false;
		}
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(data.item);
		bool result = false;
		for (int i = 0; i < rewardDataList.Count; i++)
		{
			if (rewardDataList.get_Item(i).itemType == itemType && rewardDataList.get_Item(i).itemId == itemId)
			{
				result = true;
				break;
			}
		}
		AzurCollectionPool<List<RewardData>, RewardData>.Release(rewardDataList);
		return result;
	}

	public void FocusGoodsRow(int rowIndex, int goodsId)
	{
		m_curSelectGoodsId = goodsId;
		m_tableGoods.ScrollToCellImmediate(rowIndex, LScrollRect.SnapAlign.Start);
	}

	public bool TryTableGoodsFocusItemIndex(int goodsId, out GameObject cellObj)
	{
		cellObj = null;
		if (goodsId <= 0)
		{
			return false;
		}
		TryJumpToGoodsId(goodsId);
		CellHomeShopGoodsRow cellHomeShopGoodsRowByGoodsId = GetCellHomeShopGoodsRowByGoodsId(goodsId);
		if (cellHomeShopGoodsRowByGoodsId != null)
		{
			CellHomeShopGoods listCellByGoodsId = cellHomeShopGoodsRowByGoodsId.GetListCellByGoodsId(goodsId);
			if (listCellByGoodsId != null)
			{
				cellObj = listCellByGoodsId.gameObject;
				return true;
			}
		}
		return false;
	}

	public bool TryGetGoodsCellObject(int goodsId, out GameObject cellObj)
	{
		cellObj = null;
		if (goodsId <= 0)
		{
			return false;
		}
		CellHomeShopGoodsRow cellHomeShopGoodsRowByGoodsId = GetCellHomeShopGoodsRowByGoodsId(goodsId);
		if (cellHomeShopGoodsRowByGoodsId == null)
		{
			return false;
		}
		CellHomeShopGoods listCellByGoodsId = cellHomeShopGoodsRowByGoodsId.GetListCellByGoodsId(goodsId);
		if (listCellByGoodsId == null)
		{
			return false;
		}
		cellObj = listCellByGoodsId.gameObject;
		return true;
	}

	private bool TryJumpToGoodsId(int goodsId)
	{
		if (goodsId <= 0 || m_cellHomeShopParamsList == null)
		{
			return false;
		}
		for (int i = 0; i < m_cellHomeShopParamsList.Count; i++)
		{
			CellHomeShopParams cellHomeShopParams = m_cellHomeShopParamsList.get_Item(i);
			if (cellHomeShopParams.isCellGroup || cellHomeShopParams.shopGoodsList == null)
			{
				continue;
			}
			for (int j = 0; j < cellHomeShopParams.shopGoodsList.Count; j++)
			{
				if (cellHomeShopParams.shopGoodsList.get_Item(j).Item2 == goodsId)
				{
					ScrollToSelectGroupCell(i);
					return true;
				}
			}
		}
		return false;
	}

	private CellHomeShopGoodsRow GetCellHomeShopGoodsRowByGoodsId(int goodsId)
	{
		Dictionary<GameObject, CellHomeShopGoodsRow> cells = m_tableGoodsRow.GetCells();
		if (cells != null)
		{
			foreach (CellHomeShopGoodsRow value in cells.Values)
			{
				if (value?.GetIndexByGoodsId(goodsId) >= 0)
				{
					return value;
				}
			}
		}
		return null;
	}

	public void SetRefreshType(bool isRefreshType)
	{
		m_isRefreshType = isRefreshType;
		m_tableGoods.IsRefreshType = isRefreshType;
	}

	public void OnScGetGoodsList(int shopId, int goodsId)
	{
		if (CheckContainsShop(shopId))
		{
			UpdateHomeShopParamsList();
			RefreshGoodsList();
		}
	}

	public void OnBuyGoods(int shopId, int goodsId)
	{
		if (m_shopStore.GetShopItemStockNum(shopId, goodsId) <= 0 && CheckContainsShop(shopId))
		{
			UpdateHomeShopParamsList();
			RefreshGoodsListkeepScrollPos();
		}
	}

	private void RefreshGoodsListkeepScrollPos()
	{
		if (m_tableGoods.totalCount != m_cellHomeShopParamsList.Count)
		{
			float cachedPos = m_tableGoods.verticalNormalizedPosition;
			m_tableGoods.totalCount = m_cellHomeShopParamsList.Count;
			m_tableGoods.RefreshCells();
			TimerMgr.instance.Once((float _) =>
			{
				if (m_tableGoods != null)
				{
					m_tableGoods.verticalNormalizedPosition = cachedPos;
				}
			}, 0.1f);
		}
		else
		{
			for (int num = 0; num < m_cellHomeShopParamsList.Count; num++)
			{
				m_tableGoods.RefreshItemByIndex(num);
			}
		}
	}

	private bool CheckContainsShop(int shopId)
	{
		if (m_tabShopDict == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in m_tabShopDict)
		{
			if (item.Value == shopId)
			{
				return true;
			}
		}
		return false;
	}

	private void InitGoodsListRefreshTimer()
	{
		m_goodsRefreshTime = 0.0;
		foreach (KeyValuePair<int, int> item in m_tabShopDict)
		{
			List<int> homeShopShowGoodsList = m_shopStore.GetHomeShopShowGoodsList(item.Value, isSort: true);
			if (homeShopShowGoodsList.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < homeShopShowGoodsList.Count; i++)
			{
				double num = _GetGoodsLatestTime(item.Value, homeShopShowGoodsList.get_Item(i));
				if (num > 0.0)
				{
					if (m_goodsRefreshTime == 0.0)
					{
						m_goodsRefreshTime = num;
					}
					else
					{
						m_goodsRefreshTime = ((num < m_goodsRefreshTime) ? num : m_goodsRefreshTime);
					}
				}
			}
		}
		if (m_goodsRefreshTime > 0.0 && m_goodsRefreshTime >= TimeUtility.NowServer)
		{
			StartAutoRefreshTimer();
		}
		else
		{
			StopAutoRefreshTimer();
		}
	}

	private double _GetGoodsLatestTime(int shopId, int goodsId)
	{
		ulong shopItemEndTime = m_shopStore.GetShopItemEndTime(shopId, goodsId);
		ulong shopItemDeadTime = m_shopStore.GetShopItemDeadTime(shopId, goodsId);
		if (shopItemEndTime != 0)
		{
			if (shopItemDeadTime != 0)
			{
				return math.min(shopItemEndTime, shopItemDeadTime);
			}
			return shopItemEndTime;
		}
		return shopItemDeadTime;
	}

	private void StartAutoRefreshTimer()
	{
		StopAutoRefreshTimer();
		m_countdownTimerId = TimerMgr.instance.Repeat(OnTimerRefreshTick, 1f);
	}

	private void OnTimerRefreshTick(float _)
	{
		double nowServer = TimeUtility.NowServer;
		if (m_goodsRefreshTime <= nowServer)
		{
			StopAutoRefreshTimer();
			OnTriggerAutoRefresh();
		}
	}

	private void OnTriggerAutoRefresh()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_common_refresh"));
		UpdateHomeShopParamsList();
		RefreshGoodsList();
	}

	public void OnDayChange()
	{
		UpdateHomeShopParamsList();
		RefreshGoodsList();
	}

	public void StopAutoRefreshTimer()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}
}

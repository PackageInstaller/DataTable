using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleIllustrateLibraryBook : UIModule
{
	private struct BagCellData
	{
		public bool IsEmpty { get; set; }

		public int SeriesId { get; set; }
	}

	protected const string MODULE_SORT_FILTER = "module_sortFilter";

	protected const string MODULE_SUB_TAB_LIST = "module_subTabList";

	protected const string MODULE_LIBRARY_BOOK = "module_libraryBook";

	protected const string TXT_PROGRESS = "txtProgress";

	protected const string MODULE_SCROLL_LIST_BAG = "moduleScrollListBag";

	protected const string TFM_BOOK_INFO = "tfmBookInfo";

	protected const string TXT_MAX = "txtMax";

	protected const string TFM_BOOK_INFO_EMPTY = "tfmBookInfoEmpty";

	protected UIBindingBinderWrap<ModuleSortFilterCSharp> m_moduleSortFilter;

	protected UIBindingBinderWrap<moduleLibraryBookTab> m_moduleSubTabList;

	protected UIBindingBinderWrap<moduleLibraryBookInfo> m_moduleLibraryBook;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgress;

	protected LGridViewBinderModuleWrap<cellIconLibraryBook> m_moduleScrollListBag;

	protected GameObjectBinderWrapBool m_tfmBookInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMax;

	protected GameObjectBinderWrapBool m_tfmBookInfoEmpty;

	protected const string VER_GRID_VIEW_BAG = "verGridView_bag";

	protected const string RECT_VIEWPORT = "rectViewport";

	protected const string RECT_CELL_ICON_LIBRARY = "rectCellIconLibrary";

	protected LGridView m_verGridViewBag;

	protected RectTransform m_rectViewport;

	protected RectTransform m_rectCellIconLibrary;

	private const string HostPageName = "pageIllustratedbookMain";

	private LibraryBookStore m_store;

	private SortFilterInstance<int> m_sortFilter;

	private bool m_isListening;

	private bool m_isTabKeyListening;

	private int m_selectSubType;

	private int m_selectedItemGuid;

	private List<int> m_totalFilteredData = new List<int>();

	private readonly List<BagCellData> m_listDatas = new List<BagCellData>();

	private int m_curSelectedIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_verGridViewBag = bind.GetComponent<LGridView>("verGridView_bag");
		m_rectViewport = bind.GetComponent<RectTransform>("rectViewport");
		m_rectCellIconLibrary = bind.GetComponent<RectTransform>("rectCellIconLibrary");
		m_moduleSortFilter = new UIBindingBinderWrap<ModuleSortFilterCSharp>("module_sortFilter", bind, this);
		m_moduleSubTabList = new UIBindingBinderWrap<moduleLibraryBookTab>("module_subTabList", bind, this);
		m_moduleLibraryBook = new UIBindingBinderWrap<moduleLibraryBookInfo>("module_libraryBook", bind, this);
		m_txtProgress = new LTextMeshProUGUIBinderWrap<string>("txtProgress", bind);
		m_moduleScrollListBag = new LGridViewBinderModuleWrap<cellIconLibraryBook>("moduleScrollListBag", bind, this);
		m_tfmBookInfo = new GameObjectBinderWrapBool("tfmBookInfo", bind);
		m_txtMax = new LTextMeshProUGUIBinderWrap<string>("txtMax", bind);
		m_tfmBookInfoEmpty = new GameObjectBinderWrapBool("tfmBookInfoEmpty", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleSortFilter.Dispose();
		m_moduleSubTabList.Dispose();
		m_moduleLibraryBook.Dispose();
		m_moduleScrollListBag.Dispose();
	}

	public static moduleIllustrateLibraryBook AttachForLua(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		Page page = UIManager.GetPage("pageIllustratedbookMain");
		if (page == null)
		{
			MJLog.LogError("moduleIllustrateLibraryBook.AttachForLua 找不到宿主页面 {0}", "pageIllustratedbookMain");
			return null;
		}
		moduleIllustrateLibraryBook module = page.GetModule<moduleIllustrateLibraryBook>();
		if (module != null && module.gameObject != go)
		{
			page.RemoveModule<moduleIllustrateLibraryBook>();
		}
		return page.AddModule<moduleIllustrateLibraryBook, GameObject>(page, go);
	}

	public void InitPageForLua()
	{
		m_store = LibraryBookStore.GetStore();
		if (!m_isListening)
		{
			EventAdapter<ELibraryBookStoreEvent>.instance?.Listen(ELibraryBookStoreEvent.LibraryBookChange, OnLibraryBookChange);
			m_isListening = true;
		}
		InitSortFilterModule();
		ResetSortFilter();
		InitData();
		RefreshData(m_selectSubType, 0);
		RefreshAll();
		ListenTabKeys();
	}

	private void ListenTabKeys()
	{
		if (!m_isTabKeyListening)
		{
			string parentPageName = GetParentPageName();
			UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "areaForModule", EInputKeyType.ECommonPrevTab, OnSelectPrevTab);
			UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "areaForModule", EInputKeyType.ECommonNextTab, OnSelectNextTab);
			m_isTabKeyListening = true;
		}
	}

	private void CancelTabKeyListen()
	{
		if (m_isTabKeyListening)
		{
			string parentPageName = GetParentPageName();
			UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "areaForModule", EInputKeyType.ECommonPrevTab, OnSelectPrevTab);
			UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "areaForModule", EInputKeyType.ECommonNextTab, OnSelectNextTab);
			m_isTabKeyListening = false;
		}
	}

	private void OnSelectPrevTab(bool isPressed)
	{
		if (!isPressed)
		{
			return;
		}
		List<int> branchIdList = TDLibraryBranchTable.GetBranchIdList();
		if (branchIdList.Count > 0)
		{
			int num = GetCurTabIndex();
			if (num == 0)
			{
				num += branchIdList.Count;
			}
			num = (num - 1) % branchIdList.Count;
			m_selectSubType = branchIdList.get_Item(num);
			RefreshData(m_selectSubType, 0);
			RefreshAll();
		}
	}

	private void OnSelectNextTab(bool isPressed)
	{
		if (isPressed)
		{
			List<int> branchIdList = TDLibraryBranchTable.GetBranchIdList();
			if (branchIdList.Count > 0)
			{
				int curTabIndex = GetCurTabIndex();
				curTabIndex = (curTabIndex + 1) % branchIdList.Count;
				m_selectSubType = branchIdList.get_Item(curTabIndex);
				RefreshData(m_selectSubType, 0);
				RefreshAll();
			}
		}
	}

	public void OnLuaShellClose()
	{
		CancelTabKeyListen();
		CancelStoreListen();
	}

	private void CancelStoreListen()
	{
		if (m_isListening)
		{
			EventAdapter<ELibraryBookStoreEvent>.instance?.Cancel(ELibraryBookStoreEvent.LibraryBookChange, OnLibraryBookChange);
			m_isListening = false;
		}
	}

	public override void Created()
	{
		m_store = LibraryBookStore.GetStore();
		m_moduleScrollListBag.SetOnAddAction(OnAddBagCell);
	}

	public override void OnClose()
	{
		OnLuaShellClose();
		base.OnClose();
	}

	private void InitSortFilterModule()
	{
		if (m_sortFilter == null)
		{
			Action action = () =>
			{
				RefreshData(m_selectSubType, 0);
				RefreshAll();
			};
			m_sortFilter = SortFilterManager.Instance.CreateInstance(1201, (int seriesId) => new SortFilterIdentity(15, seriesId, seriesId), action, action);
		}
	}

	private void ResetSortFilter()
	{
		if (m_sortFilter != null && m_moduleSortFilter.Value != null)
		{
			m_sortFilter.ResetSortFilter(m_moduleSortFilter.Value);
		}
	}

	private void InitData()
	{
		List<int> branchIdList = TDLibraryBranchTable.GetBranchIdList();
		m_selectSubType = ((branchIdList.Count > 0) ? branchIdList.get_Item(0) : 0);
		m_totalFilteredData = GetScrollViewData();
		m_selectedItemGuid = GetDefaultSelectGuid();
	}

	private void RefreshData(int subTypeId, int seriesId)
	{
		m_selectSubType = subTypeId;
		m_totalFilteredData = GetScrollViewData();
		m_selectedItemGuid = ((seriesId == 0) ? GetDefaultSelectGuid() : seriesId);
	}

	private int GetDefaultSelectGuid()
	{
		if (m_totalFilteredData.Count <= 0)
		{
			return 0;
		}
		return m_totalFilteredData.get_Item(0);
	}

	private List<int> GetScrollViewData()
	{
		TDLibraryBranch data = TDBaseTable<TDLibraryBranchTable, TDLibraryBranch, int>.GetData(m_selectSubType);
		List<int> list = new List<int>();
		if (data != null && data.seriesId != null)
		{
			foreach (int item in data.seriesId)
			{
				if (TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(item) != null)
				{
					list.Add(item);
				}
			}
		}
		List<int> list2 = ((m_sortFilter != null) ? new List<int>(m_sortFilter.Execute(list)) : list);
		list2.Sort((int a, int b) =>
		{
			bool flag = m_store.IsSeriesAnyCollected(a);
			bool flag2 = m_store.IsSeriesAnyCollected(b);
			return (flag != flag2) ? ((!flag) ? 1 : (-1)) : a.CompareTo(b);
		});
		return list2;
	}

	private void OnLibraryBookChange(ELibraryBookStoreEvent id, VarList args)
	{
		TableComponent<cellIconLibraryBook> moduleTable = m_moduleScrollListBag.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_listDatas.Count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				cell.RefreshDataChange();
			}
		}
	}

	private void RefreshAll()
	{
		InitSubTabModule();
		RefreshBookGroupList();
		RefreshComInfo();
		RefreshBookGroupInfo(isFirst: true);
		bool playSelectAnim = m_curSelectedIndex != 1;
		RefreshCellSelected(playSelectAnim);
		RefreshTabCellSelected();
	}

	private void RefreshComInfo()
	{
		m_store.GetBranchCollectProcess(m_selectSubType, out var collectedNum, out var totalNum);
		bind.SetString("txtProgress", collectedNum.ToString());
		bind.SetString("txtMax", "/" + totalNum);
	}

	private void RefreshBookGroupInfo(bool isFirst)
	{
		bool flag = m_totalFilteredData != null && m_totalFilteredData.Count > 0;
		bind.SetBool("tfmBookInfo", flag);
		bind.SetBool("tfmBookInfoEmpty", !flag);
		m_moduleLibraryBook.Value?.RefreshDisplay(m_selectedItemGuid, isFirst);
	}

	private void RefreshBookGroupList()
	{
		int num = (AppConfigManager.IsPcPlatformForUI ? 6 : 5);
		m_listDatas.Clear();
		foreach (int totalFilteredDatum in m_totalFilteredData)
		{
			m_listDatas.Add(new BagCellData
			{
				IsEmpty = false,
				SeriesId = totalFilteredDatum
			});
		}
		int count = m_listDatas.Count;
		int num2 = count % num;
		int num3 = count / num + ((num2 > 0) ? 1 : 0);
		int num4 = ((num3 < 3) ? (3 - num3) : 0);
		int num5 = ((num2 != 0) ? (num - num2) : 0) + num4 * num;
		for (int i = 0; i < num5; i++)
		{
			m_listDatas.Add(new BagCellData
			{
				IsEmpty = true,
				SeriesId = 0
			});
		}
		m_moduleScrollListBag.Count = 0;
		m_moduleScrollListBag.Count = m_listDatas.Count;
		DelayReloadGridView().Forget();
	}

	private async UniTaskVoid DelayReloadGridView()
	{
		await UniTask.DelayFrame(1);
		if (m_verGridViewBag != null)
		{
			m_verGridViewBag.ReloadData();
		}
	}

	private void OnAddBagCell(GameObject go, int index, bool isReload, cellIconLibraryBook cell)
	{
		BagCellData bagCellData = m_listDatas.get_Item(index);
		cell.SetData(bagCellData.IsEmpty, bagCellData.SeriesId, OnBagCellClick);
		cell.SetSelected(!bagCellData.IsEmpty && bagCellData.SeriesId == m_selectedItemGuid, playSelectedAnim: false);
	}

	private void OnBagCellClick(cellIconLibraryBook cell)
	{
		if (cell != null && !cell.IsEmpty && cell.SeriesId != m_selectedItemGuid)
		{
			RefreshData(m_selectSubType, cell.SeriesId);
			m_store.ReqBookReadBySeriesId(cell.SeriesId);
			RefreshBookGroupInfo(isFirst: false);
			RefreshCellSelected(playSelectAnim: true);
		}
	}

	private void RefreshCellSelected(bool playSelectAnim)
	{
		TableComponent<cellIconLibraryBook> moduleTable = m_moduleScrollListBag.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_listDatas.Count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				bool flag = !m_listDatas.get_Item(i).IsEmpty && m_selectedItemGuid == m_listDatas.get_Item(i).SeriesId;
				if (flag)
				{
					m_curSelectedIndex = i + 1;
				}
				cell.SetSelected(flag, playSelectAnim);
			}
		}
	}

	private void InitSubTabModule()
	{
		List<int> branchIdList = TDLibraryBranchTable.GetBranchIdList();
		m_moduleSubTabList.Value?.SetData(branchIdList, OnSubTabCellClick, m_selectSubType);
	}

	private void OnSubTabCellClick(cellLibraryTabItem cell)
	{
		if (m_selectSubType != cell.Id)
		{
			RefreshData(cell.Id, 0);
			RefreshAll();
		}
	}

	private int GetCurTabIndex()
	{
		List<int> branchIdList = TDLibraryBranchTable.GetBranchIdList();
		for (int i = 0; i < branchIdList.Count; i++)
		{
			if (branchIdList.get_Item(i) == m_selectSubType)
			{
				return i;
			}
		}
		return 0;
	}

	private void RefreshTabCellSelected()
	{
		m_moduleSubTabList.Value?.SetSelected(m_selectSubType);
	}
}

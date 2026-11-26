using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageWildCollectionEffectsDetail")]
public class PageWildCollectionEffectsDetail : Page, ICheckable
{
	protected const string CUR_SELECTED_TAB_ITEM_ID = "curSelectedTabItemId";

	protected const string ON_SELECT_TAB_ID = "onSelectTabId";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string TXT_TITLE = "txtTitle";

	protected const string ACTIVE_LIST_INFO = "activeListInfo";

	protected const string ACTIVE_SINGLE_INFO = "activeSingleInfo";

	protected const string TXT_SINGLE_TYPE_NAME = "txtSingleTypeName";

	protected LTabGroupBinderWrapInt m_curSelectedTabItemId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabId;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_activeListInfo;

	protected GameObjectBinderWrapBool m_activeSingleInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSingleTypeName;

	protected const string LIST_SINGLE2 = "list_single2";

	protected const string LIST_SINGLE1 = "list_single1";

	protected const string SCROLLRECT_BUILD_TYPE = "scrollrect_buildType";

	protected const string LIST_BUILD_TYPE = "listBuildType";

	protected const string LIST_MAP_TAB = "listMapTab";

	protected LList m_listSingle2;

	protected LList m_listSingle1;

	protected ScrollRect m_scrollrectBuildType;

	protected LList m_listBuildType;

	protected LList m_listMapTab;

	private readonly List<int> m_cacheMapTabList = new List<int>();

	private TableComponent<CellWildCollectionEffectMapTab> m_tableMapTab;

	private TableComponent<CellWildCollectionEffectBuildType> m_tableBuildType;

	private TableComponent<CellWildCollectionEffectSingleBuilding> m_tableSingleBuilding;

	private TableComponent<CellWildCollectionEffectSingleBuilding> m_tableSingleBuilding2;

	private readonly List<int> m_cacheSingleCollectWorldIdList = new List<int>();

	private int wildCollectionType;

	private int homeCollectionId;

	private int m_selectedAreaId = -1;

	private Dictionary<int, List<int>> cacheAreaWildType2CollectWorldIdListDict = new Dictionary<int, List<int>>();

	private List<int> cacheValidWildTypeList = new List<int>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listSingle2 = bind.GetComponent<LList>("list_single2");
		m_listSingle1 = bind.GetComponent<LList>("list_single1");
		m_scrollrectBuildType = bind.GetComponent<ScrollRect>("scrollrect_buildType");
		m_listBuildType = bind.GetComponent<LList>("listBuildType");
		m_listMapTab = bind.GetComponent<LList>("listMapTab");
		m_curSelectedTabItemId = new LTabGroupBinderWrapInt("curSelectedTabItemId", bind);
		m_onSelectTabId = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTabId", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_activeListInfo = new GameObjectBinderWrapBool("activeListInfo", bind);
		m_activeSingleInfo = new GameObjectBinderWrapBool("activeSingleInfo", bind);
		m_txtSingleTypeName = new LTextMeshProUGUIBinderWrap<string>("txtSingleTypeName", bind);
	}

	public override void Created()
	{
		m_tableMapTab = AddComponent<TableComponent<CellWildCollectionEffectMapTab>>();
		LList listMapTab = m_listMapTab;
		listMapTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listMapTab.onAddHandler, new Action<GameObject, int, bool>(OnAddMapTab));
		LList listMapTab2 = m_listMapTab;
		listMapTab2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listMapTab2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteMapTab));
		m_tableBuildType = AddComponent<TableComponent<CellWildCollectionEffectBuildType>>();
		LList listBuildType = m_listBuildType;
		listBuildType.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listBuildType.onAddHandler, new Action<GameObject, int, bool>(OnAddBuildType));
		LList listBuildType2 = m_listBuildType;
		listBuildType2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listBuildType2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteBuildType));
		m_tableSingleBuilding = AddComponent<TableComponent<CellWildCollectionEffectSingleBuilding>>();
		m_tableSingleBuilding2 = AddComponent<TableComponent<CellWildCollectionEffectSingleBuilding>>();
		LList listSingle = m_listSingle1;
		listSingle.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listSingle.onAddHandler, new Action<GameObject, int, bool>(OnAddSingle1));
		LList listSingle2 = m_listSingle1;
		listSingle2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listSingle2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteSingle1));
		LList listSingle3 = m_listSingle2;
		listSingle3.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listSingle3.onAddHandler, new Action<GameObject, int, bool>(OnAddSingle2));
		LList listSingle4 = m_listSingle2;
		listSingle4.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listSingle4.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteSingle2));
		m_onSelectTabId.Add = OnMapTabSelected;
		m_onClickClose.Add = OnClickClose;
		m_txtTitle.Value = TDWordsTable.Get("ui_home_collection_14");
	}

	public bool Check(UIOptions options)
	{
		return options is WildCollectionEffectsDetailOptions;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is WildCollectionEffectsDetailOptions wildCollectionEffectsDetailOptions)
		{
			wildCollectionType = wildCollectionEffectsDetailOptions.wildCollectionType;
			homeCollectionId = wildCollectionEffectsDetailOptions.homeCollectionId;
		}
		RefreshView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		base.OnClose();
	}

	private void RefreshView()
	{
		m_cacheMapTabList.Clear();
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
		{
			TDHomeCollectionWorld value = item.Value;
			if (value.collectionType != wildCollectionType)
			{
				continue;
			}
			TDDomain data = TDBaseTable<TDDomainTable, TDDomain, int>.GetData(value.domainId);
			if (data.domainId != 0)
			{
				int areaId = data.areaId;
				if (!hashSet.Contains(areaId) && store.WorldCollectModule.IsAreaUnlocked(areaId))
				{
					hashSet.Add(areaId);
					m_cacheMapTabList.Add(areaId);
				}
			}
		}
		m_cacheMapTabList.Sort();
		RefreshMapTabList(m_cacheMapTabList.Count);
		if (m_cacheMapTabList.Count > 0)
		{
			m_curSelectedTabItemId.Value = m_cacheMapTabList.get_Item(0);
		}
	}

	private void RegisterEvents()
	{
	}

	private void UnRegisterEvents()
	{
	}

	public void OnMapTabSelected(int areaId)
	{
		if (m_selectedAreaId != areaId)
		{
			m_selectedAreaId = areaId;
			RefreshBuildTypeByArea(areaId);
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void RefreshBuildTypeByArea(int areaId)
	{
		if (areaId == 0)
		{
			RefreshBuildInfos(0);
			return;
		}
		List<int> collectiontype = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionId).collectiontype;
		cacheAreaWildType2CollectWorldIdListDict.Clear();
		cacheValidWildTypeList.Clear();
		HomeStore store = StoreManager.GetStore<HomeStore>();
		for (int i = 0; i < collectiontype.Count; i++)
		{
			int num = collectiontype.get_Item(i);
			List<int> allWildCollectionIdByType = store.WorldCollectModule.GetAllWildCollectionIdByType(num);
			for (int j = 0; j < allWildCollectionIdByType.Count; j++)
			{
				int num2 = allWildCollectionIdByType.get_Item(j);
				if (TDBaseTable<TDDomainTable, TDDomain, int>.GetData(TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(num2).domainId).areaId == areaId)
				{
					if (!cacheAreaWildType2CollectWorldIdListDict.TryGetValue(num, out var value))
					{
						value = new List<int>();
						cacheAreaWildType2CollectWorldIdListDict.set_Item(num, value);
						cacheValidWildTypeList.Add(num);
					}
					value.Add(num2);
				}
			}
		}
		RefreshBuildInfos(cacheValidWildTypeList.Count);
	}

	private void OnAddMapTab(GameObject go, int index, bool isAnim)
	{
		CellWildCollectionEffectMapTab cellWildCollectionEffectMapTab = m_tableMapTab.Spawn(go, index);
		m_listMapTab.SetTableComponent(bAdd: true, index, cellWildCollectionEffectMapTab);
		if (index >= 0 && index < m_cacheMapTabList.Count)
		{
			bool isEndIndex = index == m_cacheMapTabList.Count - 1;
			cellWildCollectionEffectMapTab.SetData(index, m_cacheMapTabList.get_Item(index), isEndIndex);
		}
	}

	private void OnDeleteMapTab(GameObject go, int index, bool isAnim)
	{
		m_tableMapTab.Despawn(index);
	}

	private void OnAddBuildType(GameObject go, int index, bool isAnim)
	{
		CellWildCollectionEffectBuildType cellWildCollectionEffectBuildType = m_tableBuildType.Spawn(go, index);
		m_listBuildType.SetTableComponent(bAdd: true, index, cellWildCollectionEffectBuildType);
		if (index >= 0 && index < cacheValidWildTypeList.Count)
		{
			int num = cacheValidWildTypeList.get_Item(index);
			List<int> collectionWorldIdList = cacheAreaWildType2CollectWorldIdListDict.get_Item(num);
			cellWildCollectionEffectBuildType.SetData(index, m_selectedAreaId, num, collectionWorldIdList);
		}
	}

	private void OnDeleteBuildType(GameObject go, int index, bool isAnim)
	{
		m_tableBuildType.Despawn(index);
	}

	private void RefreshMapTabList(int count)
	{
		m_listMapTab.totalCount = count;
		m_listMapTab.ReloadData();
	}

	private void RefreshBuildInfos(int count)
	{
		if (count > 0)
		{
			bool flag = count == 1;
			m_activeListInfo.Value = !flag;
			m_activeSingleInfo.Value = flag;
			if (flag)
			{
				RefreshSingleInfo();
				return;
			}
			bool horizontal = count > 2;
			m_scrollrectBuildType.horizontal = horizontal;
			RefreshListInfo(count);
		}
	}

	private void RefreshSingleInfo()
	{
		int key = cacheValidWildTypeList.get_Item(0);
		List<int> list = cacheAreaWildType2CollectWorldIdListDict.get_Item(key);
		TDHomeBuildingCollectionType data = TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>.GetData(key);
		m_txtSingleTypeName.Value = data.name.value;
		m_cacheSingleCollectWorldIdList.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			m_cacheSingleCollectWorldIdList.Add(list.get_Item(i));
		}
		HomeStoreModule_WorldCollect worldCollectModule = StoreManager.GetStore<HomeStore>().WorldCollectModule;
		m_cacheSingleCollectWorldIdList.Sort((int a, int b) =>
		{
			bool flag = worldCollectModule.OnGetDataByCollectBuildId(a) != null;
			bool flag2 = worldCollectModule.OnGetDataByCollectBuildId(b) != null;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			int sort = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(a).sort;
			int sort2 = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(b).sort;
			return sort.CompareTo(sort2);
		});
		m_listSingle1.totalCount = (m_cacheSingleCollectWorldIdList.Count + 1) / 2;
		m_listSingle1.ReloadData();
		m_listSingle2.totalCount = m_cacheSingleCollectWorldIdList.Count / 2;
		m_listSingle2.ReloadData();
	}

	private void OnAddSingle1(GameObject go, int index, bool isAnim)
	{
		CellWildCollectionEffectSingleBuilding cellWildCollectionEffectSingleBuilding = m_tableSingleBuilding.Spawn(go, index);
		m_listSingle1.SetTableComponent(bAdd: true, index, cellWildCollectionEffectSingleBuilding);
		int num = index * 2;
		if (num >= 0 && num < m_cacheSingleCollectWorldIdList.Count)
		{
			cellWildCollectionEffectSingleBuilding.SetData(num, m_cacheSingleCollectWorldIdList.get_Item(num));
		}
	}

	private void OnDeleteSingle1(GameObject go, int index, bool isAnim)
	{
		m_tableSingleBuilding.Despawn(index);
	}

	private void OnAddSingle2(GameObject go, int index, bool isAnim)
	{
		CellWildCollectionEffectSingleBuilding cellWildCollectionEffectSingleBuilding = m_tableSingleBuilding2.Spawn(go, index);
		m_listSingle2.SetTableComponent(bAdd: true, index, cellWildCollectionEffectSingleBuilding);
		int num = index * 2 + 1;
		if (num >= 0 && num < m_cacheSingleCollectWorldIdList.Count)
		{
			cellWildCollectionEffectSingleBuilding.SetData(num, m_cacheSingleCollectWorldIdList.get_Item(num));
		}
	}

	private void OnDeleteSingle2(GameObject go, int index, bool isAnim)
	{
		m_tableSingleBuilding2.Despawn(index);
	}

	private void RefreshListInfo(int count)
	{
		m_listBuildType.totalCount = count;
		m_listBuildType.ReloadData();
	}
}

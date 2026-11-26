using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageMultiTeamHubNestCoopSortFilter")]
public class PageMultiTeamHubNestCoopSortFilter : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private const string TXT_NEST_COOP_GROUP_TITLE = "txt_NestCoopGroupTitle";

	private LTextMeshProUGUIBinderWrap<string> m_txtNestCoopGroupTitle;

	private const string SCROLL_VIEW_GROUP = "scrollView_group";

	private const string RECT_CONTENT = "rect_Content";

	private const string LIST_GROUP = "list_group";

	private const string MODULE_COMMON_TIP_LARGE = "moduleCommonTipLarge";

	private const string LIST_NEST_COOP_OPTIONS = "list_NestCoopOptions";

	private const string RECT_NEST_COOP_BOSS_GROUP = "rect_nestCoopBossGroup";

	private LScrollView m_scrollViewGroup;

	private RectTransform m_rectContent;

	private LList m_listGroup;

	private RectTransform m_moduleCommonTipLarge;

	private LList m_listNestCoopOptions;

	private RectTransform m_rectNestCoopBossGroup;

	private ModuleCommonTip moduleCommonTip;

	private LList listGroup;

	private TableComponent<CellMultiTeamHubSortFilterGroup> m_TableHubFilterGroup;

	private LList listNestCoopOptions;

	private TableComponent<CellMultiTeamHubNestCoopBossSortFilterOption> m_TableNestCoopOptions;

	private List<int> cacheBossIdList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollViewGroup = bind.GetComponent<LScrollView>("scrollView_group");
		m_rectContent = bind.GetComponent<RectTransform>("rect_Content");
		m_listGroup = bind.GetComponent<LList>("list_group");
		m_moduleCommonTipLarge = bind.GetComponent<RectTransform>("moduleCommonTipLarge");
		m_listNestCoopOptions = bind.GetComponent<LList>("list_NestCoopOptions");
		m_rectNestCoopBossGroup = bind.GetComponent<RectTransform>("rect_nestCoopBossGroup");
		m_txtNestCoopGroupTitle = new LTextMeshProUGUIBinderWrap<string>("txt_NestCoopGroupTitle", bind);
	}

	public override void Created()
	{
		m_TableHubFilterGroup = AddComponent<TableComponent<CellMultiTeamHubSortFilterGroup>>();
		m_TableNestCoopOptions = AddComponent<TableComponent<CellMultiTeamHubNestCoopBossSortFilterOption>>();
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTipLarge.gameObject);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_1");
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_7");
		moduleCommonTip.InitModule(pageCommonTipParams);
		listGroup = m_listGroup;
		listGroup.onAddHandler = OnAddListGroupInfo;
		listNestCoopOptions = m_listNestCoopOptions;
		listNestCoopOptions.onAddHandler = OnAddNestCoopOptions;
		m_txtNestCoopGroupTitle.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_2");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		StoreManager.GetStore<MultiTeamHubStore>().NestCoop_CopyActualFilterToTemp();
		RefreshAllInfo();
	}

	public override void OnShow()
	{
		base.OnShow();
		StoreManager.GetStore<MultiTeamHubStore>().NestCoop_ReqTeamNumStatus();
	}

	private void RefreshAllInfo()
	{
		listGroup.totalCount = 1;
		listGroup.ReloadData();
		UpdateBossIdList();
	}

	public void OnAddListGroupInfo(GameObject go, int index, bool isAnim)
	{
		CellMultiTeamHubSortFilterGroup cellMultiTeamHubSortFilterGroup = m_TableHubFilterGroup.Spawn(go, index);
		cellMultiTeamHubSortFilterGroup.RefreshInfo(MultiTeamHubFilterType.NestCoop_Diff_Filter, index);
		cellMultiTeamHubSortFilterGroup.SetFilterOptionClickHandler(OnClickDiffFilter);
	}

	public void OnAddNestCoopOptions(GameObject go, int index, bool isAnim)
	{
		CellMultiTeamHubNestCoopBossSortFilterOption cellMultiTeamHubNestCoopBossSortFilterOption = m_TableNestCoopOptions.Spawn(go, index);
		if (cacheBossIdList != null)
		{
			int num = cacheBossIdList.get_Item(index);
			cellMultiTeamHubNestCoopBossSortFilterOption.RefreshInfo(num, OnClickNestCoopBossFilter);
			bool active = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_GetIsBossTempFilterSelected(num);
			cellMultiTeamHubNestCoopBossSortFilterOption.SetActive(active);
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnClick_Confirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnClick_Cancel();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClick_Close();
			break;
		}
	}

	private void OnClick_Confirm()
	{
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		store.NestCoop_ApplyTempFilterToActual();
		if (!store.NestCoop_ReqRefresh(enableCacheInfoShuffle: false))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("multiteamhub_nestcoop_ui_filter_3"));
		}
		UIManager.Close(name);
	}

	private void OnClick_Cancel()
	{
		StoreManager.GetStore<MultiTeamHubStore>().ResetTempFilters();
		RefreshAllInfo();
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	public void UpdateBossIdList()
	{
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		List<int> diffIds = store.NestCoop_GetCurDiffTempFilterIds();
		HashSet<int> hashSet = store.NestCoop_GetSelectableBossIdsByDiffIds(diffIds);
		foreach (int item in store.NestCoop_GetCurBossTempFilterIds())
		{
			if (!hashSet.Contains(item))
			{
				store.NestCoop_TempFilterRemoveBossId(item);
			}
		}
		cacheBossIdList = hashSet.ToList();
		SortCacheBossIdList();
		m_listNestCoopOptions.totalCount = hashSet.Count;
		m_listNestCoopOptions.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectNestCoopBossGroup);
	}

	public void OnClickDiffFilter(int diffId, bool isSelected)
	{
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		if (isSelected)
		{
			store.NestCoop_TempFilterAddDiffId(diffId);
		}
		else
		{
			store.NestCoop_TempFilterRemoveDiffId(diffId);
		}
		UpdateBossIdList();
	}

	public void OnClickNestCoopBossFilter(int enemyId, bool isSelected)
	{
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		if (isSelected)
		{
			store.NestCoop_TempFilterAddBossId(enemyId);
		}
		else
		{
			store.NestCoop_TempFilterRemoveBossId(enemyId);
		}
	}

	private void SortCacheBossIdList()
	{
		if (cacheBossIdList == null)
		{
			return;
		}
		MultiTeamHubStore store = StoreManager.GetStore<MultiTeamHubStore>();
		cacheBossIdList.Sort((int idA, int idB) =>
		{
			List<KeyValuePair<int, int>> list = store.NestCoop_GetLevelDiffInfoListByBossId(idA);
			List<KeyValuePair<int, int>> list2 = store.NestCoop_GetLevelDiffInfoListByBossId(idB);
			if (list != null && list.Count > 0 && list2 != null && list2.Count > 0)
			{
				int key = list.get_Item(0).Key;
				int key2 = list2.get_Item(0).Key;
				TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(key);
				TDNestcoopLevel data2 = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(key2);
				bool flag = store.NestCoop_IsFulfillTierCondition(data.starTier);
				bool flag2 = store.NestCoop_IsFulfillTierCondition(data2.starTier);
				if (!flag & flag2)
				{
					return 1;
				}
				if (flag && !flag2)
				{
					return -1;
				}
			}
			return 0;
		});
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeCollectionTypeSelect")]
public class PageHomeCollectionTypeSelect : Page, ICheckable
{
	protected const string TXT_TIP = "txtTip";

	protected const string ON_CLICK_CONFIRM = "onClickConfirm";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string TXT_TITLE = "txtTitle";

	protected const string TXT_CONFIRM = "txtConfirm";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTip;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtConfirm;

	protected const string RECT_VIEWPORT = "rectViewport";

	protected const string CONTENT_LAYOUT_ELEMENT = "contentLayoutElement";

	protected const string LIST_TYPE_REWARD_PREVIEW = "listTypeRewardPreview";

	protected RectTransform m_rectViewport;

	protected LayoutElement m_contentLayoutElement;

	protected LList m_listTypeRewardPreview;

	private uint cacheBuildGuid;

	private ModuleCommonTip moduleCommonTip;

	private int cacheSelectPlan;

	private TableComponent<CellHomeCollectionTypeRewardPreview> m_tableTypeRewardPreview;

	private List<int> m_cacheTypeList = new List<int>();

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectViewport = bind.GetComponent<RectTransform>("rectViewport");
		m_contentLayoutElement = bind.GetComponent<LayoutElement>("contentLayoutElement");
		m_listTypeRewardPreview = bind.GetComponent<LList>("listTypeRewardPreview");
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txtTip", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClickConfirm", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_txtConfirm = new LTextMeshProUGUIBinderWrap<string>("txtConfirm", bind);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.HomeMgr != null && AzurWorld.HomeMgr.isInHome)
		{
			return options is PageHomeCollectionTypeSelectOptions;
		}
		return false;
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClick_Close;
		m_onClickConfirm.Add = OnClick_Confirm;
		m_tableTypeRewardPreview = AddComponent<TableComponent<CellHomeCollectionTypeRewardPreview>>();
		LList listTypeRewardPreview = m_listTypeRewardPreview;
		listTypeRewardPreview.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTypeRewardPreview.onAddHandler, new Action<GameObject, int, bool>(OnList_AddTypeRewardPreview));
		LList listTypeRewardPreview2 = m_listTypeRewardPreview;
		listTypeRewardPreview2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTypeRewardPreview2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteTypeRewardPreview));
		m_txtTip.Value = TDWordsTable.GetValue("ui_home_collection_plan_desc");
		m_txtTitle.Value = TDWordsTable.GetValue("ui_home_collection_plan_title");
		m_txtConfirm.Value = TDWordsTable.GetValue("common_window_1");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_contentLayoutElement.minWidth = m_rectViewport.rect.width;
		PageHomeCollectionTypeSelectOptions pageHomeCollectionTypeSelectOptions = options as PageHomeCollectionTypeSelectOptions;
		cacheBuildGuid = pageHomeCollectionTypeSelectOptions.buildGuid;
		RefreshData();
	}

	public void RefreshData()
	{
		if (cacheBuildGuid == 0)
		{
			return;
		}
		HomeCollectBuildData dataByBuildGuid = store.HomeCollectModule.GetDataByBuildGuid(cacheBuildGuid);
		if (dataByBuildGuid != null)
		{
			TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(dataByBuildGuid.HomeCollectionId);
			m_cacheTypeList.Clear();
			TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(dataByBuildGuid.HomeCollectionId);
			if (data.id != 0 && data.planID != null)
			{
				m_cacheTypeList.AddRange(data.planID);
			}
			cacheSelectPlan = (int)dataByBuildGuid.PlanId;
			m_listTypeRewardPreview.totalCount = m_cacheTypeList.Count;
			m_listTypeRewardPreview.ReloadData();
		}
	}

	private void OnList_AddTypeRewardPreview(GameObject go, int index, bool isAnim)
	{
		CellHomeCollectionTypeRewardPreview cellHomeCollectionTypeRewardPreview = m_tableTypeRewardPreview.Spawn(go, index);
		m_listTypeRewardPreview.SetTableComponent(bAdd: true, index, cellHomeCollectionTypeRewardPreview);
		cellHomeCollectionTypeRewardPreview.SetData(cacheBuildGuid, m_cacheTypeList.get_Item(index), cacheSelectPlan);
		cellHomeCollectionTypeRewardPreview.SetSelectCallback(OnSelectPlan);
	}

	private void OnList_DeleteTypeRewardPreview(GameObject go, int index, bool isAnim)
	{
		m_tableTypeRewardPreview.Despawn(index);
	}

	private void OnSelectPlan(int selectPlanId)
	{
		cacheSelectPlan = selectPlanId;
		if (m_tableTypeRewardPreview == null)
		{
			return;
		}
		foreach (CellHomeCollectionTypeRewardPreview item in m_tableTypeRewardPreview)
		{
			item.RefreshCurrentSelectPlan(cacheSelectPlan);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		LList listTypeRewardPreview = m_listTypeRewardPreview;
		listTypeRewardPreview.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTypeRewardPreview.onAddHandler, new Action<GameObject, int, bool>(OnList_AddTypeRewardPreview));
		LList listTypeRewardPreview2 = m_listTypeRewardPreview;
		listTypeRewardPreview2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTypeRewardPreview2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteTypeRewardPreview));
		m_cacheTypeList.Clear();
		cacheBuildGuid = 0u;
		cacheSelectPlan = 0;
	}

	public void OnClick_Confirm()
	{
		if (cacheSelectPlan == 0)
		{
			UIManager.Close(name);
			return;
		}
		HomeCollectBuildData dataByBuildGuid = store.HomeCollectModule.GetDataByBuildGuid(cacheBuildGuid);
		if (dataByBuildGuid != null && cacheSelectPlan == (int)dataByBuildGuid.PlanId)
		{
			UIManager.Close(name);
			return;
		}
		store.HomeCollectModule.ReqSwitchProduct(cacheBuildGuid, (uint)cacheSelectPlan, (int errorCode, object msgObj) =>
		{
			if (errorCode == 0)
			{
				UIManager.Close(name);
			}
		});
	}

	public void OnClick_Close()
	{
		UIManager.Close(name);
	}
}

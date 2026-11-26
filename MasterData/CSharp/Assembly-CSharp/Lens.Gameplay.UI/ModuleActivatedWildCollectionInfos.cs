using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleActivatedWildCollectionInfos : UIModule
{
	protected const string TXT_TTILE = "txtTtile";

	protected const string ON_CLICK_INFO = "onClickInfo";

	protected const string ACTIVE_INFO_NODE = "activeInfoNode";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTtile;

	protected LButtonBinderWrap<UnityAction> m_onClickInfo;

	protected GameObjectBinderWrapBool m_activeInfoNode;

	protected const string RECT_INFO_BTN = "rect_infoBtn";

	protected const string LIST_WILD_COLLECTION = "listWildCollection";

	protected RectTransform m_rectInfoBtn;

	protected LList m_listWildCollection;

	private int cacheHomeCollectionId;

	private readonly List<int> m_cacheDataList = new List<int>();

	private TableComponent<CellActivatedWildCollectionInfo> m_tableWildCollection;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectInfoBtn = bind.GetComponent<RectTransform>("rect_infoBtn");
		m_listWildCollection = bind.GetComponent<LList>("listWildCollection");
		m_txtTtile = new LTextMeshProUGUIBinderWrap<string>("txtTtile", bind);
		m_onClickInfo = new LButtonBinderWrap<UnityAction>("onClickInfo", bind);
		m_activeInfoNode = new GameObjectBinderWrapBool("activeInfoNode", bind);
	}

	public override void Created()
	{
		m_tableWildCollection = AddComponent<TableComponent<CellActivatedWildCollectionInfo>>();
		LList listWildCollection = m_listWildCollection;
		listWildCollection.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listWildCollection.onAddHandler, new Action<GameObject, int, bool>(OnAddWildCollection));
		LList listWildCollection2 = m_listWildCollection;
		listWildCollection2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listWildCollection2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteWildCollection));
		m_onClickInfo.Add = OnClickInfo;
		m_txtTtile.Value = TDWordsTable.Get("ui_home_collection_9");
	}

	public void SetData(int homeCollectionId)
	{
		cacheHomeCollectionId = homeCollectionId;
		m_cacheDataList.Clear();
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionId);
		if (data.id == 0 || data.collectiontype == null)
		{
			RefreshWildCollectionList(m_cacheDataList.Count);
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		foreach (int item in data.collectiontype)
		{
			if (store.WorldCollectModule.GetTotalCountByType(item) > 0)
			{
				m_cacheDataList.Add(item);
			}
		}
		m_activeInfoNode.Value = m_cacheDataList.Count > 0;
		RefreshWildCollectionList(m_cacheDataList.Count);
	}

	public override void OnClose()
	{
		m_cacheDataList.Clear();
		base.OnClose();
	}

	private void OnClickInfo()
	{
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.prefabPath = "UI/CommonModules/moduleCommonTipBubbleText.prefab";
		uITipBubbleParams.moduleType = typeof(ModuleCommonTipBubbleText);
		uITipBubbleParams.trans = m_rectInfoBtn;
		uITipBubbleParams.pointTo = 1;
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.borderDistance = new Vector2(20f, 20f);
		uITipBubbleParams.transSize = new Vector2(0f, -10f);
		uITipBubbleParams.posOffset = new Vector3(0f, 30f, 0f);
		uITipBubbleParams.bHideArrow = true;
		CommonTipBubbleTextParams commonTipBubbleTextParams = ClassManager.Get<CommonTipBubbleTextParams>();
		commonTipBubbleTextParams.txtDesc = TDWordsTable.Get("ui_home_collection_3");
		commonTipBubbleTextParams.width = 500;
		uITipBubbleParams.moduleOptions = commonTipBubbleTextParams;
		UIManager.Open("pageTipBubbleNew", uITipBubbleParams);
	}

	private void RefreshWildCollectionList(int count)
	{
		m_listWildCollection.totalCount = count;
		m_listWildCollection.ReloadData();
	}

	private void OnAddWildCollection(GameObject go, int index, bool isAnim)
	{
		CellActivatedWildCollectionInfo cellActivatedWildCollectionInfo = m_tableWildCollection.Spawn(go, index);
		m_listWildCollection.SetTableComponent(bAdd: true, index, cellActivatedWildCollectionInfo);
		if (index >= 0 && index < m_cacheDataList.Count)
		{
			cellActivatedWildCollectionInfo.SetData(index, cacheHomeCollectionId, m_cacheDataList.get_Item(index));
		}
	}

	private void OnDeleteWildCollection(GameObject go, int index, bool isAnim)
	{
		m_tableWildCollection.Despawn(index);
	}
}

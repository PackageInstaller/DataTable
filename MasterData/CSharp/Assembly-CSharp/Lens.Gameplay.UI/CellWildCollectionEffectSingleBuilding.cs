using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellWildCollectionEffectSingleBuilding : UIModule
{
	protected const string TXT_NAME = "txtName";

	protected const string TXT_DESC = "txtDesc";

	protected const string ON_CLICK_NAV = "onClickNav";

	protected const string IMG_ICON = "imgIcon";

	protected const string BTN_MAP_NAV_FOR_GAME_PAD = "btnMapNavForGamePad";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickNav;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LButtonBinderWrap<UnityAction> m_btnMapNavForGamePad;

	protected const string CONTENT_SIZE_FILTER_ITEM = "contentSizeFilterItem";

	protected const string LAYOUT_ELEMENT_ITEM = "layoutElementItem";

	protected const string RECT_ITEM = "rectItem";

	protected const string L_STATUSCTRL = "lStatusCtrl";

	private const string MAT_REPLACER = "matReplacer";

	protected ContentSizeFitter m_contentSizeFilterItem;

	protected LayoutElement m_layoutElementItem;

	protected RectTransform m_rectItem;

	protected LStatusCtrl m_ctrlState;

	protected LImageMaterialReplacer m_matReplacer;

	private int m_worldCollectionId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_contentSizeFilterItem = bind.GetComponent<ContentSizeFitter>("contentSizeFilterItem");
		m_layoutElementItem = bind.GetComponent<LayoutElement>("layoutElementItem");
		m_rectItem = bind.GetComponent<RectTransform>("rectItem");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_onClickNav = new LButtonBinderWrap<UnityAction>("onClickNav", bind);
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_ctrlState = bind.GetComponent<LStatusCtrl>("lStatusCtrl");
		m_matReplacer = bind.GetComponent<LImageMaterialReplacer>("matReplacer");
		m_btnMapNavForGamePad = new LButtonBinderWrap<UnityAction>("btnMapNavForGamePad", bind);
	}

	public override void Created()
	{
		m_onClickNav.Add = OnClickNav;
		m_btnMapNavForGamePad.Add = OnClickNav;
	}

	public void SetData(int index, int collectionWorldId)
	{
		m_worldCollectionId = collectionWorldId;
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_worldCollectionId);
		if (data.id == 0)
		{
			return;
		}
		string value = data.localName.value + data.name.value;
		m_txtName.Value = value;
		HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = StoreManager.GetStore<HomeStore>()?.WorldCollectModule;
		WorldCollectBuildData worldCollectBuildData = homeStoreModule_WorldCollect.OnGetDataByCollectBuildId(m_worldCollectionId);
		TDHomeBuildingCollection tDHomeBuildingCollection = ((worldCollectBuildData == null) ? TDHomeBuildingCollectionTable.OnGetConfigByCollectBuildId(m_worldCollectionId, 1) : TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(worldCollectBuildData.BuildCollectionId));
		string value2 = "";
		if (m_worldCollectionId != 0)
		{
			TDWorldmap tDWorldmap = TDWorldmapTable.GetData(cityId: TDBaseTable<TDDomainTable, TDDomain, int>.GetData(data.domainId).sceneId, worldMapId: data.worldMapObjectUnfixed);
			if (tDWorldmap.id != 0)
			{
				TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(tDWorldmap.filterMark);
				if (data2.id != 0)
				{
					value2 = data2.iconBg.GetValueOrDefault(0, "");
				}
			}
		}
		m_imgIcon.Value = value2;
		string text = homeStoreModule_WorldCollect.GetBuffDesc(tDHomeBuildingCollection.id);
		if (worldCollectBuildData == null)
		{
			m_matReplacer.SetMaterialByIndex(0);
			m_ctrlState.ChangeStatus(1);
			text = text.Replace("#ef903d", "#7E7E7E");
		}
		else
		{
			m_matReplacer.SetDefaultMaterial();
			m_ctrlState.ChangeStatus(0);
		}
		m_txtDesc.Value = text;
		m_layoutElementItem.preferredHeight = -1f;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectItem);
		m_layoutElementItem.preferredHeight = m_rectItem.rect.height;
	}

	public void OnRecycle()
	{
		m_ctrlState.ChangeStatus(0);
		m_matReplacer.SetDefaultMaterial();
	}

	private void OnClickNav()
	{
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_worldCollectionId);
		if (data.id == 0)
		{
			return;
		}
		TDDomain data2 = TDBaseTable<TDDomainTable, TDDomain, int>.GetData(data.domainId);
		if (data2.domainId == 0)
		{
			return;
		}
		int sceneId = data2.sceneId;
		int worldMapObjectUnfixed = data.worldMapObjectUnfixed;
		TDWorldmap data3 = TDWorldmapTable.GetData(worldMapObjectUnfixed, sceneId);
		if (data3.id != 0)
		{
			TDWorldFilterMark data4 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(data3.filterMark);
			if (data4.id != 0)
			{
				PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
				List<string> list = new List<string>();
				list.Add(1.ToString());
				list.Add(data4.id.ToString());
				pageBigMapOptions.jumpParams = list;
				UIManager.Open("pageBigMap", pageBigMapOptions);
			}
			else
			{
				MJLog.LogError("TDWorldFilterMarkTable找不到对应的filterMark {0},homeCollectionWorldId {1}", data3.filterMark, m_worldCollectionId, ELogModule.Home);
			}
		}
		else
		{
			MJLog.LogError("TDWorldmapTable找不到对应的worldMapId {0},sceneId {1},homeCollectionWorldId {2}", worldMapObjectUnfixed, sceneId, m_worldCollectionId, ELogModule.Home);
		}
	}
}

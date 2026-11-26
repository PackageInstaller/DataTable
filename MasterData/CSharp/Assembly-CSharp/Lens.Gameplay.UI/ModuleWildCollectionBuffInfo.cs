using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleWildCollectionBuffInfo : UIModule
{
	protected const string TXT_BUFF_DESC = "txt_buffDesc";

	protected const string TXT_TITLE = "txt_Title";

	protected const string TXT_HOME_COLLECTION_TITLE = "txt_HomeCollectionTitle";

	protected const string ON_CLICK_INFO_BTN = "onClickInfoBtn";

	protected const string COLOR_BUFF_DESC = "color_buffDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuffDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHomeCollectionTitle;

	protected LButtonBinderWrap<UnityAction> m_onClickInfoBtn;

	protected LTextMeshProUGUIBinderWrapColor m_colorBuffDesc;

	protected const string RECT_INFO_BTN = "rect_infoBtn";

	protected const string LIST_AFFECT_BUILDING = "list_affectBuilding";

	protected RectTransform m_rectInfoBtn;

	protected LList m_listAffectBuilding;

	private readonly List<AffectedHomeBuildingData> m_buildingDataList = new List<AffectedHomeBuildingData>();

	private TableComponent<CellAffectedHomeCollectionBuilding> m_tableAffectBuilding;

	private TDHomeBuildingCollection m_buildingTpl;

	private bool bIsUnlocked;

	private bool m_isInfoBtnClickable = true;

	public bool IsInfoBtnClickable
	{
		get
		{
			return m_isInfoBtnClickable;
		}
		set
		{
			m_isInfoBtnClickable = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectInfoBtn = bind.GetComponent<RectTransform>("rect_infoBtn");
		m_listAffectBuilding = bind.GetComponent<LList>("list_affectBuilding");
		m_txtBuffDesc = new LTextMeshProUGUIBinderWrap<string>("txt_buffDesc", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_txtHomeCollectionTitle = new LTextMeshProUGUIBinderWrap<string>("txt_HomeCollectionTitle", bind);
		m_onClickInfoBtn = new LButtonBinderWrap<UnityAction>("onClickInfoBtn", bind);
		m_colorBuffDesc = new LTextMeshProUGUIBinderWrapColor("color_buffDesc", bind);
	}

	public override void Created()
	{
		m_tableAffectBuilding = AddComponent<TableComponent<CellAffectedHomeCollectionBuilding>>();
		LList listAffectBuilding = m_listAffectBuilding;
		listAffectBuilding.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listAffectBuilding.onAddHandler, new Action<GameObject, int, bool>(OnAddAffectedBuilding));
		LList listAffectBuilding2 = m_listAffectBuilding;
		listAffectBuilding2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listAffectBuilding2.onDeleteHandler, new Action<GameObject, int, bool>(OnDeleteAffectedBuilding));
		m_onClickInfoBtn.Add = OnClickInfoBtn;
		m_txtTitle.Value = TDWordsTable.Get("ui_home_collection_1");
		m_txtHomeCollectionTitle.Value = TDWordsTable.Get("ui_home_collection_2");
	}

	public void SetData(int worldCollectionId, bool isUnlocked = false)
	{
		m_buildingTpl = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(worldCollectionId);
		if (m_buildingTpl.id == 0)
		{
			bIsUnlocked = false;
			m_txtBuffDesc.Value = string.Empty;
			m_buildingDataList.Clear();
			m_listAffectBuilding.totalCount = 0;
			m_listAffectBuilding.ReloadData();
		}
		else
		{
			bIsUnlocked = isUnlocked;
			RefreshBuffDesc();
			RefreshAffectedBuildingList();
		}
	}

	public override void OnClose()
	{
		m_buildingDataList.Clear();
		m_buildingTpl = default;
		base.OnClose();
	}

	private void RefreshBuffDesc()
	{
		string buffDesc = StoreManager.GetStore<HomeStore>().WorldCollectModule.GetBuffDesc(m_buildingTpl.id);
		m_txtBuffDesc.Value = buffDesc;
	}

	private void RefreshAffectedBuildingList()
	{
		m_buildingDataList.Clear();
		List<AffectedHomeBuildingData> list = StoreManager.GetStore<HomeStore>()?.WorldCollectModule?.GetAffectedHomeCollectionBuildingList(m_buildingTpl.id);
		if (list != null)
		{
			m_buildingDataList.AddRange(list);
		}
		m_listAffectBuilding.totalCount = m_buildingDataList.Count;
		m_listAffectBuilding.ReloadData();
	}

	private void OnClickInfoBtn()
	{
		if ((!InputManager.IsEnableGamePad || IsInfoBtnClickable) && m_buildingTpl.id != 0)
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
			uITipBubbleParams.bubbleOffset = new Vector2(-205f, 0f);
			uITipBubbleParams.bHideArrow = true;
			CommonTipBubbleTextParams commonTipBubbleTextParams = ClassManager.Get<CommonTipBubbleTextParams>();
			commonTipBubbleTextParams.txtDesc = TDWordsTable.Get("ui_home_collection_3");
			commonTipBubbleTextParams.width = 500;
			uITipBubbleParams.moduleOptions = commonTipBubbleTextParams;
			UIManager.Open("pageTipBubbleNew", uITipBubbleParams);
		}
	}

	public void ToggleInfoBtn()
	{
		if (UIManager.IsPageShowed("pageTipBubbleNew"))
		{
			UIManager.Close("pageTipBubbleNew");
		}
		else
		{
			OnClickInfoBtn();
		}
	}

	private void OnAddAffectedBuilding(GameObject go, int index, bool isAnim)
	{
		CellAffectedHomeCollectionBuilding cellAffectedHomeCollectionBuilding = m_tableAffectBuilding.Spawn(go, index);
		m_listAffectBuilding.SetTableComponent(bAdd: true, index, cellAffectedHomeCollectionBuilding);
		if (index >= 0 && index < m_buildingDataList.Count)
		{
			int num = m_buildingDataList.Count - 1;
			cellAffectedHomeCollectionBuilding.SetData(index, m_buildingDataList.get_Item(index), index == num);
		}
	}

	private void OnDeleteAffectedBuilding(GameObject go, int index, bool isAnim)
	{
		m_tableAffectBuilding.Despawn(index);
	}
}

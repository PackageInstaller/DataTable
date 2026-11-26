using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleHomeBuildingProduction : UIModule
{
	protected const string LIST_CELL_FREE_WORK_PRODUCTION = "list_cellFreeWorkProduction";

	protected const string ENABLE_SCROLL_VIEW = "enable_scrollView";

	protected const string ACTIVE_NO_BUILDING_PART = "active_noBuildingPart";

	protected LGridViewBinderModuleWrap<CellFreeWorkProduction> m_listCellFreeWorkProduction;

	protected LGridViewBinderWrapBool m_enableScrollView;

	protected GameObjectBinderWrapBool m_activeNoBuildingPart;

	protected const string GRID_CELL_FREE_WORK_PRODUCTION = "grid_cellFreeWorkProduction";

	protected const string ANIM_MODULE = "anim_module";

	protected LGridView m_gridCellFreeWorkProduction;

	protected Animation m_animModule;

	public ModuleHomeBuildingProductionData m_UIData;

	private bool m_DragRegisterState;

	private bool m_DragStart;

	private int m_DragIndex;

	private int m_DragEdge;

	private CellFreeWorkProduction m_DragCell;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridCellFreeWorkProduction = bind.GetComponent<LGridView>("grid_cellFreeWorkProduction");
		m_animModule = bind.GetComponent<Animation>("anim_module");
		m_listCellFreeWorkProduction = new LGridViewBinderModuleWrap<CellFreeWorkProduction>("list_cellFreeWorkProduction", bind, this);
		m_enableScrollView = new LGridViewBinderWrapBool("enable_scrollView", bind);
		m_activeNoBuildingPart = new GameObjectBinderWrapBool("active_noBuildingPart", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCellFreeWorkProduction.Dispose();
	}

	public override void Created()
	{
		m_listCellFreeWorkProduction.SetOnAddAction(OnFreeWorkProductionAdd);
		m_gridCellFreeWorkProduction.cellOnRefreshDelegate = OnFreeWorkProductionRefresh;
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeHubSync);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeHubSync);
	}

	private void OnHomeHubSync(EHomeStoreEvent id, VarList args)
	{
		RefreshData();
		RefreshView();
	}

	private void OnFreeWorkProductionRefresh(LTableViewCell obj)
	{
		CellFreeWorkProduction cellByObject = m_listCellFreeWorkProduction.ModuleTable.GetCellByObject(obj.gameObject);
		OnFreeWorkProductionAdd(obj.gameObject, cellByObject.m_Index, arg2: false, cellByObject);
	}

	private void OnFreeWorkProductionAdd(GameObject go, int idx, bool arg2, CellFreeWorkProduction cell)
	{
		cell.RefreshData(m_UIData.buildingInfoList.get_Item(idx), idx);
		cell.RefreshView();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnShow()
	{
		ChangeDragRegister(register: true);
		RefreshData();
		RefreshView();
	}

	public override void OnHide()
	{
		ChangeDragRegister(register: false);
	}

	public override void OnClose()
	{
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeHubSync);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeHubSync);
	}

	public void RefreshData()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		m_UIData.buildingInfoList = store.GetHomeHubWorkingBuildingInfoListByTabType(HomeHubTabType.HhttProduct);
	}

	public void RefreshView()
	{
		if (m_UIData.buildingInfoList == null)
		{
			m_listCellFreeWorkProduction.Count = 0;
			return;
		}
		if (m_listCellFreeWorkProduction.Count != m_UIData.buildingInfoList.Count)
		{
			m_listCellFreeWorkProduction.Count = m_UIData.buildingInfoList.Count;
			return;
		}
		for (int i = 0; i < m_UIData.buildingInfoList.Count; i++)
		{
			m_gridCellFreeWorkProduction.RefreshItemByIndex(i);
		}
	}

	private void ChangeVisibility(bool visible)
	{
		ChangeDragRegister(visible);
	}

	private void ChangeDragRegister(bool register)
	{
		if (m_DragRegisterState != register)
		{
			m_DragRegisterState = register;
			ConfigDrag(register);
		}
	}

	private void ConfigDrag(bool register)
	{
		if (register)
		{
			ScreenTouch.OnUI_LongTapStart += OnTouch;
			ScreenTouch.OnUI_LongTap += OnDrag;
			ScreenTouch.OnUI_LongTapEnd += OnTouchEnd;
			ScreenTouch.OnUI_Drag += OnDrag;
			ScreenTouch.OnUI_DragEnd += OnDragEnd;
		}
		else
		{
			ScreenTouch.OnUI_LongTapStart -= OnTouch;
			ScreenTouch.OnUI_LongTap -= OnDrag;
			ScreenTouch.OnUI_LongTapEnd -= OnTouchEnd;
			ScreenTouch.OnUI_Drag -= OnDrag;
			ScreenTouch.OnUI_DragEnd -= OnDragEnd;
		}
	}

	private void EndDrag()
	{
		if (m_DragIndex >= 0)
		{
			m_DragStart = false;
			m_DragIndex = -1;
			StopTimer("timerDrag");
			m_DragCell?.ActiveDragBtn();
			m_enableScrollView.Value = true;
			m_DragCell = null;
		}
	}

	private void OnDragTimer(float _)
	{
		if (m_DragEdge != 0)
		{
			int dragEdge = m_DragEdge;
			float unscaledDeltaTime = Time.unscaledDeltaTime;
		}
	}

	private bool GetDragCellViewIndexAndCls(GameObject go, out CellFreeWorkProduction cell)
	{
		foreach (CellFreeWorkProduction item in m_listCellFreeWorkProduction.ModuleTable)
		{
			if (!(item.gameObject != go))
			{
				cell = item;
				return true;
			}
		}
		cell = null;
		return false;
	}

	private void OnTouch(Gesture gesture)
	{
	}

	private void OnTouchEnd(Gesture gesture)
	{
	}

	private void OnDrag(Gesture gesture)
	{
	}

	private void OnDragEnd(Gesture gesture)
	{
	}

	private void ChangeIndex(int oldIdx, int targetIdx)
	{
		if (oldIdx != targetIdx && Mathf.Max(oldIdx, targetIdx) < m_UIData.buildingInfoList.Count)
		{
			StoreManager.GetStore<HomeStore>().ReqChangeHomeHubBuildingPos(HomeHubTabType.HhttProduct, m_UIData.buildingInfoList.get_Item(oldIdx).index, m_UIData.buildingInfoList.get_Item(targetIdx).index);
		}
	}
}

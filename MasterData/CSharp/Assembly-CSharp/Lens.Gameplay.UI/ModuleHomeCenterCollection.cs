using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace Lens.Gameplay.UI;

public class ModuleHomeCenterCollection : UIModule, IModuleEventSystem<ModuleHomeCenterCollection.E_Event, int>, IUISystem
{
	public enum E_Event
	{
		ClickCell
	}

	private const string LIST_TOGGLE = "listToggle";

	private const string COLLECTION_LIST = "collectionList";

	private const string BTN_BLANK = "btn_blank";

	private const string ON_CLICK_CLOSE_BLANK = "onClick_closeBlank";

	private const string ENABLED_SCROLL_BAG = "enabled_scrollBag";

	private const string DRAG_COLLECTION = "dragCollection";

	private LToggleBinderWrapBool m_listToggle;

	private LGridViewBinderModuleWrap<CellHomeCenterCollection> m_collectionList;

	private GameObjectBinderWrapBool m_btnBlank;

	private LButtonBinderWrap<UnityAction> m_onClickCloseBlank;

	private LGridViewBinderWrapBool m_enabledScrollBag;

	private UIBindingBinderWrap<CellHomeCenterCollection> m_dragCollection;

	private const string ANIM_MODULE = "anim_module";

	private const string COLLECTION_VIEW = "collectionView";

	private const string RECT_BOARD = "rect_board";

	private const string INFO_TRANS = "infoTrans";

	private const string GRID_VIEW = "gridView";

	private Animation m_animModule;

	private LGridView m_collectionView;

	private RectTransform m_rectBoard;

	private Component m_infoTrans;

	private Component m_gridView;

	public ModuleHomeCenterCollectionData m_UIData;

	private bool m_DragRegisterState;

	private bool m_DragStart;

	private int m_DragIndex;

	private int m_DragEdge;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animModule = bind.GetComponent<Animation>("anim_module");
		m_collectionView = bind.GetComponent<LGridView>("collectionView");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_infoTrans = bind.GetComponent<Component>("infoTrans");
		m_gridView = bind.GetComponent<Component>("gridView");
		m_listToggle = new LToggleBinderWrapBool("listToggle", bind);
		m_collectionList = new LGridViewBinderModuleWrap<CellHomeCenterCollection>("collectionList", bind, this);
		m_btnBlank = new GameObjectBinderWrapBool("btn_blank", bind);
		m_onClickCloseBlank = new LButtonBinderWrap<UnityAction>("onClick_closeBlank", bind);
		m_enabledScrollBag = new LGridViewBinderWrapBool("enabled_scrollBag", bind);
		m_dragCollection = new UIBindingBinderWrap<CellHomeCenterCollection>("dragCollection", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_collectionList.Dispose();
		m_dragCollection.Dispose();
	}

	public override void Created()
	{
		m_UIData.BuildingMap = CollectionPool<Dictionary<ulong, HomeHubWorkingBuildingInfo>, KeyValuePair<ulong, HomeHubWorkingBuildingInfo>>.Get();
		m_UIData.SortedList = CollectionPool<List<ModuleHomeCenterCollectionSortData>, ModuleHomeCenterCollectionSortData>.Get();
		m_UIData.SortedBuildPos = CollectionPool<List<uint>, uint>.Get();
		m_collectionList.SetOnAddAction(OnCollectionAdd);
		m_DragIndex = -1;
	}

	private void OnCollectionAdd(GameObject go, int idx, bool arg2, CellHomeCenterCollection cell)
	{
		cell.RefreshView(m_UIData.SortedList.get_Item(idx), idx);
	}

	public override void OnClose()
	{
		CollectionPool<Dictionary<ulong, HomeHubWorkingBuildingInfo>, KeyValuePair<ulong, HomeHubWorkingBuildingInfo>>.Release(m_UIData.BuildingMap);
		CollectionPool<List<ModuleHomeCenterCollectionSortData>, ModuleHomeCenterCollectionSortData>.Release(m_UIData.SortedList);
		CollectionPool<List<uint>, uint>.Release(m_UIData.SortedBuildPos);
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

	public void RefreshData()
	{
		RefreshBuildingData();
		RefreshMenuType(refresh: true);
	}

	private void RefreshBuildingData()
	{
		m_UIData.BuildingMap.Clear();
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<HomeHubWorkingBuildingInfo> homeHubWorkingBuildingInfoListByTabType = store.GetHomeHubWorkingBuildingInfoListByTabType(HomeHubTabType.HhttCollect);
		if (homeHubWorkingBuildingInfoListByTabType == null)
		{
			return;
		}
		foreach (HomeHubWorkingBuildingInfo item in homeHubWorkingBuildingInfoListByTabType)
		{
			WorldCollectBuildData worldCollectBuildData = store.WorldCollectModule.OnGetDataByBuildId((int)item.guid);
			if (worldCollectBuildData != null)
			{
				m_UIData.BuildingMap.set_Item((ulong)worldCollectBuildData.Guid, item);
			}
		}
	}

	public void RefreshView()
	{
		RefreshSelectStatus(isSetFalse: true);
	}

	public void RefreshMenuType(bool refresh)
	{
		if (refresh)
		{
			HomeStore store = StoreManager.GetStore<HomeStore>();
			m_UIData.SortedList.Clear();
			int num = 0;
			foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
			{
				if (item.Value.type != 2)
				{
					ulong num2 = (ulong)item.Value.id;
					uint buildPos = uint.MaxValue;
					if (m_UIData.BuildingMap.ContainsKey(num2))
					{
						buildPos = m_UIData.BuildingMap.get_Item(num2).index;
					}
					num++;
					m_UIData.SortedList.Add(new ModuleHomeCenterCollectionSortData
					{
						Cfg = item.Value,
						BuildPos = buildPos,
						DefaultIndex = num,
						CollectionGuid = num2,
						Opacity = ((num != m_DragIndex) ? 1 : 0),
						ServerData = store.WorldCollectModule.OnGetDataByCollectBuildId((int)num2),
						IsChoose = false,
						TagName = item.Value.name.value
					});
				}
			}
			m_UIData.SortedList.Sort((ModuleHomeCenterCollectionSortData a, ModuleHomeCenterCollectionSortData b) =>
			{
				if (a.ServerData == null != (b.ServerData == null))
				{
					if (a.ServerData == null)
					{
						return 1;
					}
					return -1;
				}
				if (a.BuildPos != b.BuildPos)
				{
					if (a.BuildPos >= b.BuildPos)
					{
						return 1;
					}
					return -1;
				}
				return (a.DefaultIndex != b.DefaultIndex) ? ((a.DefaultIndex >= b.DefaultIndex) ? 1 : (-1)) : 0;
			});
			m_UIData.SortedBuildPos.Clear();
			foreach (ModuleHomeCenterCollectionSortData sorted in m_UIData.SortedList)
			{
				m_UIData.SortedBuildPos.Add(sorted.BuildPos);
			}
		}
		if (m_UIData.SortedList.Count > 0)
		{
			if (m_UIData.CollectionGuid == 0L)
			{
				m_UIData.CollectionGuid = m_UIData.SortedList.get_Item(0).CollectionGuid;
			}
			m_listToggle.Value = true;
		}
		else
		{
			m_listToggle.Value = false;
		}
		if (refresh)
		{
			m_collectionList.Count = m_UIData.SortedList.Count;
			return;
		}
		foreach (KeyValuePair<GameObject, CellHomeCenterCollection> cell in m_collectionList.GetCells())
		{
			cell.Value.RefreshView(m_UIData.SortedList.get_Item(cell.Value.m_Index), cell.Value.m_Index);
			cell.Value.RefreshOpacity((cell.Value.m_Index != m_DragIndex) ? 1 : 0);
		}
	}

	public void RefreshSelectStatus(bool isSetFalse)
	{
		foreach (KeyValuePair<GameObject, CellHomeCenterCollection> cell in m_collectionList.GetCells())
		{
			cell.Value.RefreshSelectStatus(m_UIData.CollectionGuid, isSetFalse);
		}
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, int idx)
	{
		if (eve != E_Event.ClickCell || m_DragStart || idx < 0 || idx >= m_UIData.SortedList.Count)
		{
			return;
		}
		ModuleHomeCenterCollectionSortData moduleHomeCenterCollectionSortData = m_UIData.SortedList.get_Item(idx);
		if (moduleHomeCenterCollectionSortData.ServerData == null)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", StringTool.Format(TDWordsTable.GetValue("notice_moduleHomeCenterCollection_02"), moduleHomeCenterCollectionSortData.TagName));
			return;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("guid", moduleHomeCenterCollectionSortData.CollectionGuid);
		UIManager.Open("pageCollection", luaOptions, (bool _) =>
		{
			RefreshView();
		});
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
			RefreshMenuType(refresh: false);
			StopTimer("timerDrag");
			m_dragCollection.Value.GetRaycastGo().ActiveTrans(isActive: false);
			m_enabledScrollBag.Value = true;
		}
	}

	private void OnDragTimer(float _)
	{
		if (m_DragEdge != 0)
		{
			float value = (float)m_DragEdge * Time.unscaledDeltaTime * 500f;
			m_collectionView.ScrollByDistance(value);
		}
	}

	private bool GetDragCellViewIndexAndCls(GameObject go, out CellHomeCenterCollection cell)
	{
		foreach (KeyValuePair<GameObject, CellHomeCenterCollection> cell2 in m_collectionList.GetCells())
		{
			if (cell2.Value.m_UIData.ServerData != null && !(cell2.Key != go))
			{
				cell = cell2.Value;
				return true;
			}
		}
		cell = null;
		return false;
	}

	private void OnTouch(Gesture gesture)
	{
		if (m_DragStart)
		{
			return;
		}
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		if (!GetDragCellViewIndexAndCls(currentFirstPickedUIElement, out var cell))
		{
			return;
		}
		m_DragIndex = cell.m_Index;
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_rectBoard, gesture.position.x, gesture.position.y, out var x, out var y);
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.5f, () =>
		{
			if (m_DragIndex >= 0)
			{
				m_dragCollection.Value.RefreshView(m_UIData.SortedList.get_Item(m_DragIndex), m_DragIndex);
				m_dragCollection.Value.GetRaycastGo().ActiveTrans(isActive: true);
				m_enabledScrollBag.Value = false;
				m_dragCollection.Value.GetRaycastGoRectTransform()?.SetAnchoredPosition(x, y);
				RefreshMenuType(refresh: false);
				m_DragStart = true;
				m_DragEdge = 0;
				NewOrResetTimer("timerDrag", OnDragTimer, 0f, -1);
			}
		});
	}

	private void OnTouchEnd(Gesture gesture)
	{
		EndDrag();
	}

	private void OnDrag(Gesture gesture)
	{
		if (m_DragStart)
		{
			CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_rectBoard, gesture.position.x, gesture.position.y, out var x, out var y);
			m_dragCollection.Value.GetRaycastGoRectTransform()?.SetAnchoredPosition(x, y);
			Rect rect = m_rectBoard.rect;
			if (y > rect.y + rect.height * 0.9f)
			{
				m_DragEdge = -1;
			}
			else if (y < rect.y + rect.height * 0.2f)
			{
				m_DragEdge = 1;
			}
			else
			{
				m_DragEdge = 0;
			}
		}
	}

	private void OnDragEnd(Gesture gesture)
	{
		if (m_DragStart)
		{
			GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
			if (GetDragCellViewIndexAndCls(currentFirstPickedUIElement, out var cell) && cell.m_Index != m_DragIndex)
			{
				ChangeIndex(m_DragIndex, cell.m_Index);
			}
			EndDrag();
		}
	}

	private void ChangeIndex(int oldIdx, int targetIdx)
	{
		if (oldIdx == targetIdx)
		{
			return;
		}
		if (Mathf.Max(oldIdx, targetIdx) < m_UIData.SortedBuildPos.Count)
		{
			StoreManager.GetStore<HomeStore>().ReqChangeHomeHubBuildingPos(HomeHubTabType.HhttCollect, m_UIData.SortedBuildPos.get_Item(oldIdx), m_UIData.SortedBuildPos.get_Item(targetIdx));
		}
		ModuleHomeCenterCollectionSortData item = m_UIData.SortedList.get_Item(oldIdx);
		m_UIData.SortedList.RemoveAt(oldIdx);
		m_UIData.SortedList.Insert(targetIdx, item);
		for (int i = 0; i < m_UIData.SortedList.Count; i++)
		{
			ulong collectionGuid = m_UIData.SortedList.get_Item(i).CollectionGuid;
			if (m_UIData.BuildingMap.TryGetValue(collectionGuid, out var value))
			{
				value.index = m_UIData.SortedBuildPos.get_Item(i);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Map;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI.Module;

public class ModuleMapPoint : UIModule
{
	private sealed class PointItemData
	{
		public bool Obj;

		public bool Bg;

		public bool RingBg = true;

		public string Icon = string.Empty;

		public int Id;

		public uint Guid;

		public Vector3 Pos;

		public string Notes = string.Empty;

		public bool SureGroup;

		public bool DeletedGroup;

		public bool BShowTrace;

		public Vector3 Scale = Vector3.one;

		public bool Raycast = true;

		public bool BAnim;

		public bool BNew;

		public Transform RectSafeLd;

		public Transform RectSafeRu;
	}

	private sealed class MarkItemData
	{
		public int Id;

		public string Icon = string.Empty;

		public bool Mask;
	}

	private const string CELL_POINT_ITEM = "cellPointItem";

	private const string CELL_MARK_ITEM = "cellMarkItem";

	private const string OBJ_PANEL = "objPanel";

	private const string COUNT = "count";

	private const string ON_CLICK_INPUT = "onClick_input";

	private const string MARK_PANEL = "markPanel";

	private const string MARK_PANEL_RECT_LOCAL_POS = "markPanelRectLocalPos";

	private const string MARK_PANEL_SCALE = "markPanelScale";

	private const string ON_CLICK_CLOSE_PANEL = "onClick_closePanel";

	private const string ONCLICK_BG_EMPTY = "onclick_bgEmpty";

	private const string INPUT = "input";

	private const string ON_CLICK_SURE = "onClick_sure";

	private const string SURE_BTN = "sureBtn";

	private const string GROUP = "group";

	private const string B_TRACE_BTN_ACTIVE = "bTraceBtnActive";

	private const string B_UN_TRACE_BTN_ACTIVE = "bUnTraceBtnActive";

	private const string TXT_LITTLE_WINDOW_TITLE = "txtLittleWindowTitle";

	private const string ONCLICK_DELETE = "onclick_delete";

	private const string ONCLICK_TRACE = "onclick_trace";

	private const string ONCLICK_UNTRACE = "onclick_untrace";

	private LListBinderModuleWrap<CellPointItem> m_cellPointItem;

	private LGridViewBinderModuleWrap<CellMarkItem> m_cellMarkItem;

	private GameObjectBinderWrapBool m_objPanel;

	private LTextMeshProUGUIBinderWrap<string> m_count;

	private LInputFieldBinderWrap<UnityAction<string>> m_onClickInput;

	private GameObjectBinderWrapBool m_markPanel;

	private RectTransformBinderWrapVector3 m_markPanelRectLocalPos;

	private RectTransformBinderWrapVector3 m_markPanelScale;

	private LButtonBinderWrap<UnityAction> m_onClickClosePanel;

	private LButtonBinderWrap<UnityAction> m_onclickBgEmpty;

	private LInputFieldBinderWrap<string> m_input;

	private LButtonBinderWrap<UnityAction> m_onClickSure;

	private GameObjectBinderWrapBool m_sureBtn;

	private GameObjectBinderWrapBool m_group;

	private GameObjectBinderWrapBool m_bTraceBtnActive;

	private GameObjectBinderWrapBool m_bUnTraceBtnActive;

	private LTextMeshProUGUIBinderWrap<string> m_txtLittleWindowTitle;

	private LButtonBinderWrap<UnityAction> m_onclickDelete;

	private LButtonBinderWrap<UnityAction> m_onclickTrace;

	private LButtonBinderWrap<UnityAction> m_onclickUntrace;

	private const string MARK_PANEL_TRANS = "markPanelTrans";

	private const string LD = "ld";

	private const string RU = "ru";

	private const string ANIM = "anim";

	private RectTransform m_markPanelTrans;

	private RectTransform m_ld;

	private RectTransform m_ru;

	private Animation m_anim;

	private const string InitMarkPointTimer = "ModuleMapPoint_InitMarkPoint";

	private const int MapMarkLimitFallback = 100;

	private readonly List<PointItemData> m_pointItems = new List<PointItemData>();

	private readonly List<MarkItemData> m_markItems = new List<MarkItemData>();

	private MapStore m_mapStore;

	private TimerComponent m_timer;

	private PageBigMap m_page;

	private MapBuilderData m_mapData;

	private RectTransform m_rectSafeLd;

	private RectTransform m_rectSafeRu;

	private float m_parentScale = 1f;

	private bool m_objPanelShow = true;

	private bool m_zoomShow = true;

	private bool m_noClearSelection;

	private bool m_hasDraftMarkPreview;

	private int m_mapId;

	private Vector3 m_markPos;

	private Vector3 m_worldPos;

	private string m_notes = string.Empty;

	private int m_markId;

	private uint m_curGuid;

	private WorldConst.bigMapModule m_curModule = WorldConst.bigMapModule.freedom;

	public bool MarkPointVisible => m_objPanelShow;

	public override void BindComponent()
	{
		base.BindComponent();
		m_markPanelTrans = bind.GetComponent<RectTransform>("markPanelTrans");
		m_ld = bind.GetComponent<RectTransform>("ld");
		m_ru = bind.GetComponent<RectTransform>("ru");
		m_anim = bind.GetComponent<Animation>("anim");
		m_cellPointItem = new LListBinderModuleWrap<CellPointItem>("cellPointItem", bind, this);
		m_cellMarkItem = new LGridViewBinderModuleWrap<CellMarkItem>("cellMarkItem", bind, this);
		m_objPanel = new GameObjectBinderWrapBool("objPanel", bind);
		m_count = new LTextMeshProUGUIBinderWrap<string>("count", bind);
		m_onClickInput = new LInputFieldBinderWrap<UnityAction<string>>("onClick_input", bind);
		m_markPanel = new GameObjectBinderWrapBool("markPanel", bind);
		m_markPanelRectLocalPos = new RectTransformBinderWrapVector3("markPanelRectLocalPos", bind);
		m_markPanelScale = new RectTransformBinderWrapVector3("markPanelScale", bind);
		m_onClickClosePanel = new LButtonBinderWrap<UnityAction>("onClick_closePanel", bind);
		m_onclickBgEmpty = new LButtonBinderWrap<UnityAction>("onclick_bgEmpty", bind);
		m_input = new LInputFieldBinderWrap<string>("input", bind);
		m_onClickSure = new LButtonBinderWrap<UnityAction>("onClick_sure", bind);
		m_sureBtn = new GameObjectBinderWrapBool("sureBtn", bind);
		m_group = new GameObjectBinderWrapBool("group", bind);
		m_bTraceBtnActive = new GameObjectBinderWrapBool("bTraceBtnActive", bind);
		m_bUnTraceBtnActive = new GameObjectBinderWrapBool("bUnTraceBtnActive", bind);
		m_txtLittleWindowTitle = new LTextMeshProUGUIBinderWrap<string>("txtLittleWindowTitle", bind);
		m_onclickDelete = new LButtonBinderWrap<UnityAction>("onclick_delete", bind);
		m_onclickTrace = new LButtonBinderWrap<UnityAction>("onclick_trace", bind);
		m_onclickUntrace = new LButtonBinderWrap<UnityAction>("onclick_untrace", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellPointItem.Dispose();
		m_cellMarkItem.Dispose();
	}

	public override void Created()
	{
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_timer = AddComponent<TimerComponent>();
		m_page = parent as PageBigMap;
		m_onClickInput.Add = OnInputChanged;
		m_cellPointItem.SetOnAddAction(OnAddPointItem);
		m_cellMarkItem.SetOnAddAction(OnAddMarkItem);
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		RemoveTimer("ModuleMapPoint_InitMarkPoint");
		ClearData();
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		base.Destroy();
	}

	public void InitModule(int areaId, RectTransform windowLd, RectTransform windowRu, float scale, MapBuilderData mapData)
	{
		m_mapId = areaId;
		m_rectSafeLd = windowLd;
		m_rectSafeRu = windowRu;
		m_parentScale = scale;
		m_mapData = mapData;
		m_objPanelShow = true;
		m_zoomShow = true;
		m_curModule = WorldConst.bigMapModule.freedom;
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		RemoveTimer("ModuleMapPoint_InitMarkPoint");
		m_timer.AddTimerOnce("ModuleMapPoint_InitMarkPoint", (float _) =>
		{
			RebuildMarkPointList(isNew: false, 0u, m_hasDraftMarkPreview);
		}, 0.4f);
	}

	public uint GetCurGuid()
	{
		return m_curGuid;
	}

	public void SetNoClearSelection(bool noClearSelection)
	{
		m_noClearSelection = noClearSelection;
	}

	public void InitMarkPoint(bool isNew = false, uint guid = 0u, bool isAllSync = false)
	{
		RebuildMarkPointList(isNew, guid, keepDraftPreview: false);
	}

	public void SetMark(Vector2 pos, Vector3 worldPos, bool bDiffMap = false)
	{
		if (m_markId <= 0)
		{
			BuildMarkItemList();
		}
		RefreshChoosePoint();
		m_worldPos = worldPos;
		if (m_curModule == WorldConst.bigMapModule.navigation)
		{
			if (m_mapStore.GetNavPointInfo((uint)m_mapId) != null)
			{
				PointItemData pointItemData = new PointItemData
				{
					Obj = true,
					Bg = false,
					RingBg = true,
					Icon = GetMapNodeIcon(99999),
					Id = 99999,
					Guid = uint.MaxValue,
					Pos = new Vector3(pos.x, pos.y, 0f),
					SureGroup = true,
					DeletedGroup = false,
					BShowTrace = false,
					Scale = new Vector3(m_parentScale, m_parentScale, m_parentScale),
					Raycast = m_objPanelShow,
					BAnim = true,
					RectSafeLd = m_rectSafeLd,
					RectSafeRu = m_rectSafeRu
				};
				m_pointItems.Add(pointItemData);
				m_markPos = pointItemData.Pos;
				RefreshPointList();
			}
			else
			{
				RefreshPoint(0u, 99999u, new Vector3(pos.x, pos.y, 0f));
			}
		}
		else
		{
			m_markPos = new Vector3(pos.x, pos.y, 0f);
			m_notes = TDWordsTable.GetValue("ui_signPiont");
			m_curGuid = 0u;
			if (m_page != null)
			{
				LuaEnv luaEnv = LuaManager.GetLuaEnv();
				LuaTable luaTable = luaEnv.NewTable();
				LuaTable luaTable2 = luaEnv.NewTable();
				luaTable2.Set("x", pos.x);
				luaTable2.Set("y", pos.y);
				luaTable2.Set("z", 0f);
				LuaTable luaTable3 = luaEnv.NewTable();
				luaTable3.Set("x", worldPos.x);
				luaTable3.Set("y", worldPos.y);
				luaTable3.Set("z", worldPos.z);
				luaTable.Set("markPos", luaTable2);
				luaTable.Set("worldPos", luaTable3);
				m_page.SetMarkPanelPos(isNew: true, 0u, 0, luaTable);
			}
			m_hasDraftMarkPreview = true;
			RemoveDraftMarkPointItems();
			AppendNewMarkPreview(playDropAnim: true);
		}
	}

	public void RefreshAllPoints()
	{
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			m_pointItems.get_Item(i).Bg = false;
			m_pointItems.get_Item(i).BAnim = false;
		}
		RefreshVisiblePointCells();
	}

	public void RefreshMarkIconClient(int id)
	{
		m_markId = id;
		string mapNodeIcon = GetMapNodeIcon(id);
		if (string.IsNullOrEmpty(mapNodeIcon))
		{
			return;
		}
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			PointItemData pointItemData = m_pointItems.get_Item(i);
			if (pointItemData.Guid == m_curGuid)
			{
				pointItemData.Icon = mapNodeIcon;
				if (m_cellPointItem.ModuleTable.TryGetCell(i, out var cell))
				{
					ApplyPointCell(pointItemData, cell);
					cell.PlayChangeAnim();
				}
			}
		}
	}

	public void RefreshChoosePoint(uint guid = 0u, int markId = 0)
	{
		m_curGuid = guid;
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			PointItemData pointItemData = m_pointItems.get_Item(i);
			if (pointItemData.Guid == guid)
			{
				if (pointItemData.Id == 99999)
				{
					pointItemData.Bg = true;
					pointItemData.DeletedGroup = true;
					pointItemData.BShowTrace = !m_mapStore.GetTracing(guid);
					pointItemData.BAnim = false;
				}
				else
				{
					pointItemData.Bg = true;
					pointItemData.DeletedGroup = false;
					pointItemData.BAnim = false;
					m_markId = ((markId > 0) ? markId : pointItemData.Id);
				}
			}
			else
			{
				pointItemData.Bg = m_noClearSelection && pointItemData.Bg;
				pointItemData.DeletedGroup = false;
				pointItemData.BAnim = false;
			}
		}
		RefreshVisiblePointCells();
		if (guid == 0 || m_page == null || markId <= 0)
		{
			return;
		}
		int num = m_pointItems.FindIndex((PointItemData item) => item.Guid == guid);
		if (num >= 0 && m_pointItems.get_Item(num).Id != 99999 && m_cellPointItem.ModuleTable.TryGetCell(num, out var cell))
		{
			Vector2 nodeScreenPos = cell.GetNodeScreenPos(m_page.MapShowRect);
			List<InteractionCustomMark> surroundingSelfNodes = CheckSurroundingNodes(num, nodeScreenPos, m_page.MapShowRect, out var curNode);
			if (curNode != null)
			{
				m_page.CheckSelfPointSurroundingNodes(nodeScreenPos, surroundingSelfNodes, curNode);
			}
		}
	}

	public void SetChoosePoint(uint guid, bool isSelected)
	{
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			PointItemData pointItemData = m_pointItems.get_Item(i);
			if (pointItemData.Guid == guid && pointItemData.Id != 99999)
			{
				pointItemData.Bg = isSelected;
				pointItemData.DeletedGroup = false;
				pointItemData.BAnim = false;
			}
		}
		RefreshVisiblePointCells();
	}

	public LuaTable GetAreaPoints(int sceneId, int areaId)
	{
		bool flag = areaId == 0;
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		LuaTable luaTable = luaEnv.NewTable();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (PointItemData pointItem in m_pointItems)
		{
			if (pointItem.Id == 99999)
			{
				continue;
			}
			MapPointItem markByMapInfo = m_mapStore.GetMarkByMapInfo((uint)m_mapId, pointItem.Guid);
			if (markByMapInfo == null)
			{
				continue;
			}
			bool flag2 = false;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Vector3 position = new Vector3(markByMapInfo.posX, markByMapInfo.posY, markByMapInfo.posZ);
				int num = TDWorldAreaTable.CalculateBelongArea(sceneId, position, needHeightCheck: false, needMainArea: false);
				flag2 = num > 0 && ((!TDWorldAreaTable.IsFirstLevelSubArea(areaId)) ? (TDWorldAreaTable.GetRootMainAreaId(num) == areaId) : (TDWorldAreaTable.NormalizeToFirstLevelSubArea(num) == areaId));
			}
			if (flag2)
			{
				if (!luaTable.ContainsKey((int)markByMapInfo.markId))
				{
					luaTable.Set((int)markByMapInfo.markId, luaEnv.NewTable());
					dictionary.set_Item((int)markByMapInfo.markId, 0);
				}
				LuaTable luaTable2 = luaTable.Get<LuaTable>((int)markByMapInfo.markId);
				int num2 = dictionary.get_Item((int)markByMapInfo.markId) + 1;
				dictionary.set_Item((int)markByMapInfo.markId, num2);
				LuaTable luaTable3 = luaEnv.NewTable();
				luaTable3.Set("guid", (int)markByMapInfo.guid);
				luaTable3.Set("markId", (int)markByMapInfo.markId);
				luaTable3.Set("notes", markByMapInfo.notes ?? string.Empty);
				luaTable3.Set("pos_x", markByMapInfo.posX);
				luaTable3.Set("pos_y", markByMapInfo.posY);
				luaTable3.Set("pos_z", markByMapInfo.posZ);
				luaTable2.Set(num2, luaTable3);
			}
		}
		return luaTable;
	}

	public List<InteractionCustomMark> CheckStaticNodeRange(Vector2 pos, RectTransform parent)
	{
		List<InteractionCustomMark> list = new List<InteractionCustomMark>();
		if (!m_objPanelShow || parent == null)
		{
			return list;
		}
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			if (!m_cellPointItem.ModuleTable.TryGetCell(i, out var cell))
			{
				continue;
			}
			Vector2 nodeScreenPos = cell.GetNodeScreenPos(parent);
			float num = pos.x - nodeScreenPos.x;
			float num2 = pos.y - nodeScreenPos.y;
			if (!(num * num + num2 * num2 > 4225f))
			{
				PointItemData pointItemData = m_pointItems.get_Item(i);
				if (pointItemData.Obj)
				{
					list.Add(new InteractionCustomMark(pointItemData.Id, pointItemData.Guid, pointItemData.Icon, pointItemData.Notes, 13));
				}
			}
		}
		return list;
	}

	public void OnMapDrag()
	{
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			PointItemData pointItemData = m_pointItems.get_Item(i);
			if (pointItemData.Id == 99999)
			{
				MapPointItem navPointInfo = m_mapStore.GetNavPointInfo((uint)m_mapId);
				if (navPointInfo != null)
				{
					pointItemData.Pos = navPointInfo.pos;
					pointItemData.SureGroup = false;
				}
			}
		}
		RefreshVisiblePointCells();
	}

	public bool TryGetTracedMarkScreenTrans(uint guid, out RectTransform trans, out string icon)
	{
		trans = null;
		icon = null;
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			PointItemData pointItemData = m_pointItems.get_Item(i);
			if (pointItemData.Guid == guid)
			{
				if (pointItemData.Id == 99999)
				{
					return false;
				}
				if (!m_cellPointItem.ModuleTable.TryGetCell(i, out var cell) || cell == null || cell.RectSelf == null)
				{
					return false;
				}
				trans = cell.RectSelf;
				icon = pointItemData.Icon;
				return true;
			}
		}
		return false;
	}

	public void SetScale(MapBuilderData mapData)
	{
		if (mapData != null)
		{
			float num = ((mapData.imgScale > 0.0001f) ? (1f / mapData.imgScale) : 1f);
			m_zoomShow = true;
			TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(13);
			if (data.rowOffset != 0 && data.resizingShow != null && data.resizingShow.Count >= 2)
			{
				float num2 = (float)data.resizingShow.get_Item(0) / 100f;
				float num3 = (float)data.resizingShow.get_Item(1) / 100f;
				float num4 = mapData.maxScale - mapData.minScale;
				float num5 = (Mathf.Approximately(num4, 0f) ? 0f : ((mapData.imgScale - mapData.minScale) / num4));
				m_zoomShow = num5 >= num2 && num5 <= num3;
			}
			m_parentScale = num;
			for (int i = 0; i < m_pointItems.Count; i++)
			{
				m_pointItems.get_Item(i).Scale = new Vector3(num, num, num);
			}
			RefreshZoomPanelVisible();
			RefreshVisiblePointCells();
		}
	}

	public void ClearSelfNode()
	{
		m_pointItems.Clear();
		m_cellPointItem.Count = 0;
	}

	public void RefreshSelfMarkState(Dictionary<int, bool> filters, bool isReverse)
	{
		if (filters == null)
		{
			return;
		}
		foreach (PointItemData pointItem in m_pointItems)
		{
			int selfMarkFilterKey = MapBuilderData.GetSelfMarkFilterKey(pointItem.Id);
			bool flag = filters.TryGetValue(selfMarkFilterKey, out var value) & value;
			pointItem.Obj = (isReverse ? (!flag) : flag);
		}
		RefreshVisiblePointCells();
	}

	public void RefreshSelfMarkState(LuaTable filters, bool isReverse)
	{
		if (filters == null)
		{
			return;
		}
		foreach (PointItemData pointItem in m_pointItems)
		{
			int selfMarkFilterKey = MapBuilderData.GetSelfMarkFilterKey(pointItem.Id);
			bool flag = filters.ContainsKey(selfMarkFilterKey) && filters.Get<bool>(selfMarkFilterKey);
			pointItem.Obj = (isReverse ? (!flag) : flag);
		}
		RefreshVisiblePointCells();
	}

	private void OnInputChanged(string value)
	{
		m_notes = value ?? string.Empty;
	}

	private void OnSetMapMark(EMapStoreEvent id, VarList args)
	{
		bool flag = args != null && args.count > 0 && args.GetBool(0);
		uint num = ((args != null && args.count > 1) ? args.GetUint(1) : 0u);
		bool keepDraftPreview = m_hasDraftMarkPreview && (!flag || num == 0);
		RebuildMarkPointList(flag, num, keepDraftPreview);
	}

	private void OnRefreshTracing(EMapStoreEvent id, VarList args)
	{
		RefreshZoomPanelVisible();
		RefreshVisiblePointCells();
	}

	private void OnAddPointItem(GameObject go, int index, bool isReload, CellPointItem cell)
	{
		if (index < 0 || index >= m_pointItems.Count || cell == null)
		{
			return;
		}
		PointItemData data = m_pointItems.get_Item(index);
		ApplyPointCell(data, cell);
		cell.OnSureCallback = () =>
		{
			MapPointItem navPointInfo = m_mapStore.GetNavPointInfo((uint)m_mapId);
			if (navPointInfo != null)
			{
				RefreshPoint(navPointInfo.guid, navPointInfo.markId, m_markPos);
			}
		};
		cell.OnCancelCallback = () =>
		{
			InitMarkPoint();
		};
		cell.OnDeletedCallback = () =>
		{
			DeleteMark(data.Guid);
		};
		cell.OnPointCallback = (uint _, int _, Vector3 _) =>
		{
			OnClickPoint(index);
		};
		cell.OnTraceCallback = () =>
		{
			m_mapStore.ReqWorldMapMarkTracePointSet(data.Guid, () =>
			{
				InitMarkPoint();
			});
		};
	}

	private void OnAddMarkItem(GameObject go, int index, bool isReload, CellMarkItem cell)
	{
		if (index >= 0 && index < m_markItems.Count && cell != null)
		{
			MarkItemData markItemData = m_markItems.get_Item(index);
			cell.Id = markItemData.Id;
			cell.IconPath = markItemData.Icon;
			cell.Mask = markItemData.Mask;
			cell.OnChooseCallback = OnChooseMark;
		}
	}

	private void OnChooseMark(CellMarkItem cell)
	{
		if (cell == null)
		{
			return;
		}
		for (int i = 0; i < m_markItems.Count; i++)
		{
			m_markItems.get_Item(i).Mask = m_markItems.get_Item(i).Id == cell.Id;
			if (m_cellMarkItem.ModuleTable.TryGetCell(i, out var cell2))
			{
				cell2.Mask = m_markItems.get_Item(i).Mask;
			}
		}
		m_markId = cell.Id;
		RefreshMarkIconClient(cell.Id);
	}

	private void OnClickPoint(int index)
	{
		if (index < 0 || index >= m_pointItems.Count)
		{
			return;
		}
		PointItemData pointItemData = m_pointItems.get_Item(index);
		if (pointItemData.Id == 99999)
		{
			if (!pointItemData.SureGroup)
			{
				pointItemData.Bg = true;
				pointItemData.DeletedGroup = true;
				pointItemData.BShowTrace = !m_mapStore.GetTracing(pointItemData.Guid);
				RefreshVisiblePointCells();
			}
		}
		else
		{
			RefreshChoosePoint(pointItemData.Guid, pointItemData.Id);
			GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Mark_Click");
		}
	}

	private void DeleteMark(uint guid)
	{
		if (guid != 0)
		{
			m_mapStore.ReqWorldMapMarkDel(new uint[1] { guid }, m_mapId, (int code, object data) =>
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Mark_Delete");
			});
		}
	}

	private void BuildPointItemList(bool isNew, uint guid)
	{
		m_pointItems.Clear();
		Dictionary<uint, MapPointItem> markByMapId = m_mapStore.GetMarkByMapId((uint)m_mapId);
		if (markByMapId != null)
		{
			foreach (KeyValuePair<uint, MapPointItem> item in markByMapId)
			{
				MapPointItem value = item.Value;
				m_pointItems.Add(new PointItemData
				{
					Obj = IsSelfMarkVisible((int)value.markId),
					Bg = false,
					RingBg = true,
					Icon = GetMapNodeIcon((int)value.markId),
					Id = (int)value.markId,
					Guid = value.guid,
					Pos = value.pos,
					Notes = (value.notes ?? string.Empty),
					SureGroup = false,
					DeletedGroup = false,
					BShowTrace = false,
					Scale = new Vector3(m_parentScale, m_parentScale, m_parentScale),
					Raycast = m_objPanelShow,
					BAnim = false,
					BNew = (isNew && guid == value.guid),
					RectSafeLd = m_rectSafeLd,
					RectSafeRu = m_rectSafeRu
				});
			}
		}
		BuildMarkItemList();
	}

	private void RebuildMarkPointList(bool isNew, uint guid, bool keepDraftPreview)
	{
		if (!keepDraftPreview)
		{
			m_hasDraftMarkPreview = false;
		}
		BuildPointItemList(isNew, guid);
		if (keepDraftPreview && ShouldShowNewMarkPreviewOnMap())
		{
			RemoveDraftMarkPointItems();
			AppendNewMarkPreview(playDropAnim: false);
			return;
		}
		if (keepDraftPreview)
		{
			m_hasDraftMarkPreview = false;
		}
		RefreshPointList();
	}

	private bool ShouldShowNewMarkPreviewOnMap()
	{
		if (!m_hasDraftMarkPreview)
		{
			return false;
		}
		if (m_curModule != WorldConst.bigMapModule.freedom)
		{
			return false;
		}
		if (m_markId == 99999 || m_markId <= 0)
		{
			return false;
		}
		return m_curGuid == 0;
	}

	private void RemoveDraftMarkPointItems()
	{
		for (int num = m_pointItems.Count - 1; num >= 0; num--)
		{
			PointItemData pointItemData = m_pointItems.get_Item(num);
			if (pointItemData.Guid == 0 && pointItemData.Id != 99999)
			{
				m_pointItems.RemoveAt(num);
			}
		}
	}

	private void AppendNewMarkPreview(bool playDropAnim)
	{
		if (m_markId == 99999 || m_markId <= 0)
		{
			RefreshPointList();
			return;
		}
		m_pointItems.Add(new PointItemData
		{
			Obj = IsSelfMarkVisible(m_markId),
			Bg = true,
			RingBg = false,
			Icon = GetMapNodeIcon(m_markId),
			Id = m_markId,
			Guid = m_curGuid,
			Pos = m_markPos,
			Notes = string.Empty,
			SureGroup = false,
			DeletedGroup = false,
			BShowTrace = false,
			Scale = new Vector3(m_parentScale, m_parentScale, m_parentScale),
			Raycast = m_objPanelShow,
			BAnim = playDropAnim,
			RectSafeLd = m_rectSafeLd,
			RectSafeRu = m_rectSafeRu
		});
		RefreshPointList();
	}

	private void BuildMarkItemList()
	{
		m_markItems.Clear();
		foreach (KeyValuePair<int, TDMapNode> item in TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance())
		{
			TDMapNode value = item.Value;
			if (value.id != 99999)
			{
				m_markItems.Add(new MarkItemData
				{
					Id = value.id,
					Icon = GetMapNodeBigIcon(value),
					Mask = (value.id == m_markId)
				});
			}
		}
		m_markItems.Sort((MarkItemData a, MarkItemData b) => a.Id.CompareTo(b.Id));
		if (m_markId <= 0 && m_markItems.Count > 0)
		{
			m_markId = m_markItems.get_Item(0).Id;
			m_markItems.get_Item(0).Mask = true;
		}
		m_cellMarkItem.Count = m_markItems.Count;
	}

	private void RefreshPointList()
	{
		RefreshZoomPanelVisible();
		m_cellPointItem.Count = m_pointItems.Count;
	}

	private void RefreshVisiblePointCells()
	{
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			if (m_cellPointItem.ModuleTable.TryGetCell(i, out var cell))
			{
				ApplyPointCell(m_pointItems.get_Item(i), cell);
			}
		}
	}

	private bool ShouldShowPointItem(PointItemData data)
	{
		if (!data.Obj)
		{
			return false;
		}
		if (m_zoomShow)
		{
			return true;
		}
		return m_mapStore.GetTracing(data.Guid);
	}

	private void RefreshZoomPanelVisible()
	{
		bool flag = m_zoomShow;
		if (!flag)
		{
			for (int i = 0; i < m_pointItems.Count; i++)
			{
				PointItemData pointItemData = m_pointItems.get_Item(i);
				if (pointItemData.Obj && m_mapStore.GetTracing(pointItemData.Guid))
				{
					flag = true;
					break;
				}
			}
		}
		if (m_objPanelShow != flag)
		{
			m_anim?.Stop();
			m_anim?.Play(flag ? "anim_tipnode_show" : "anim_tipnode_hide");
			m_objPanelShow = flag;
		}
		for (int j = 0; j < m_pointItems.Count; j++)
		{
			m_pointItems.get_Item(j).Raycast = ShouldShowPointItem(m_pointItems.get_Item(j));
		}
	}

	private void ApplyPointCell(PointItemData data, CellPointItem cell)
	{
		bool raycast = (cell.Obj = ShouldShowPointItem(data));
		cell.Bg = data.Bg;
		cell.RingBg = data.RingBg;
		cell.Icon = data.Icon;
		cell.Pos = data.Pos;
		cell.SureGroup = data.SureGroup;
		cell.DeletedGroup = data.DeletedGroup;
		cell.BShowTrace = data.BShowTrace;
		cell.Scale = data.Scale;
		cell.Raycast = raycast;
		cell.Id = data.Id;
		cell.Guid = data.Guid;
		cell.Notes = data.Notes;
		cell.BAnim = data.BAnim;
		cell.BNew = data.BNew;
		cell.RectSafeLd = data.RectSafeLd;
		cell.RectSafeRu = data.RectSafeRu;
		cell.Refresh();
	}

	private List<InteractionCustomMark> CheckSurroundingNodes(int index, Vector2 pos, RectTransform parent, out InteractionCustomMark curNode)
	{
		List<InteractionCustomMark> list = new List<InteractionCustomMark>();
		curNode = null;
		if (m_curGuid == 0)
		{
			return list;
		}
		for (int i = 0; i < m_pointItems.Count; i++)
		{
			if (i == index || !m_cellPointItem.ModuleTable.TryGetCell(i, out var cell))
			{
				continue;
			}
			Vector2 nodeScreenPos = cell.GetNodeScreenPos(parent);
			float num = pos.x - nodeScreenPos.x;
			float num2 = pos.y - nodeScreenPos.y;
			if (!(num * num + num2 * num2 > 4225f))
			{
				PointItemData pointItemData = m_pointItems.get_Item(i);
				if (pointItemData.Obj)
				{
					list.Add(new InteractionCustomMark(pointItemData.Id, pointItemData.Guid, pointItemData.Icon, pointItemData.Notes, 13));
				}
			}
		}
		PointItemData pointItemData2 = m_pointItems.get_Item(index);
		curNode = new InteractionCustomMark(pointItemData2.Id, pointItemData2.Guid, pointItemData2.Icon, pointItemData2.Notes, 13);
		return list;
	}

	private void ClearData()
	{
		m_hasDraftMarkPreview = false;
		m_pointItems.Clear();
		m_markItems.Clear();
		m_cellPointItem.Count = 0;
		m_cellMarkItem.Count = 0;
	}

	private void RemoveTimer(string timerKey)
	{
		if (m_timer != null && m_timer.FindTimer(timerKey))
		{
			m_timer.RemoveTimer(timerKey);
		}
	}

	private bool IsSelfMarkVisible(int markId)
	{
		if (m_mapData != null)
		{
			return !m_mapData.GetFilterType(MapBuilderData.GetSelfMarkFilterKey(markId));
		}
		return true;
	}

	private static string GetMapNodeIcon(int markId)
	{
		TDMapNode data = TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetData(markId);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return ResolveMapNodePath(data.icon);
	}

	private static string GetMapNodeBigIcon(TDMapNode tpl)
	{
		if (tpl.rowOffset == 0)
		{
			return string.Empty;
		}
		string text = ResolveMapNodePath(tpl.iconBig);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return ResolveMapNodePath(tpl.icon);
	}

	private static string ResolveMapNodePath(string[] icons)
	{
		if (icons == null || icons.Length == 0)
		{
			return string.Empty;
		}
		return ResolveResourcePath(icons[0]);
	}

	private static string ResolveResourcePath(string rawPath)
	{
		if (string.IsNullOrEmpty(rawPath))
		{
			return string.Empty;
		}
		return rawPath;
	}

	private static int GetMapMarkLimit()
	{
		TDGame data = TDGameTable.GetData("MAP_MARK_LIMIT");
		if (data.rowOffset != 0 && int.TryParse(data.value, out var result))
		{
			return result;
		}
		return 100;
	}

	private static int GetTextWidth(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		int num = 0;
		byte b;
		for (int i = 0; i < bytes.Length; i += GetUtf8ByteCount(b))
		{
			b = bytes[i];
			num += ((b < 198 || b >= 234) ? 1 : 2);
		}
		return num;
	}

	private static int GetUtf8ByteCount(byte current)
	{
		if (current < 128)
		{
			return 1;
		}
		if (current >= 192 && current < 224)
		{
			return 2;
		}
		if (current >= 224 && current < 240)
		{
			return 3;
		}
		if (current >= 240 && current < 248)
		{
			return 4;
		}
		return 1;
	}

	private void RefreshPoint(uint guid, uint markId, Vector3 pos, Action<MapMarkInfo> callback = null)
	{
		if ((m_mapStore.GetMarkByMapId((uint)m_mapId)?.Count ?? 0) >= GetMapMarkLimit() && m_mapStore.GetMark((uint)m_mapId, guid) == null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notce_map_mark"));
			return;
		}
		if (GetTextWidth(m_notes ?? string.Empty) > 20)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notce_map_1"));
			return;
		}
		if (string.IsNullOrEmpty(m_notes))
		{
			m_notes = TDWordsTable.GetValue("ui_signPiont");
		}
		MapMarkInfo mapMarkInfo = ProtoFactory.Get<MapMarkInfo>();
		mapMarkInfo.mapId = (uint)TDWorldAreaTable.GetRootMainAreaId(m_mapId);
		mapMarkInfo.markId = markId;
		mapMarkInfo.guid = guid;
		mapMarkInfo.pos = $"{pos.x},{pos.y},0";
		mapMarkInfo.notes = m_notes;
		mapMarkInfo.posX = Mathf.RoundToInt(m_worldPos.x);
		mapMarkInfo.posZ = Mathf.RoundToInt(m_worldPos.z);
		mapMarkInfo.isSetPosY = false;
		TDWorldArea areaData = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_mapId);
		if (areaData != null)
		{
			float areaHeight = TDWorldAreaTable.GetAreaHeight(in areaData);
			if (NavMeshManager.VerticalSamplePositionNavmesh(new Vector3(m_worldPos.x, 0f, m_worldPos.z), areaHeight, out var hitPosition))
			{
				m_worldPos.y = hitPosition.y;
				if (areaData.sceneId == AzurWorld.Instance.CurWorldId)
				{
					mapMarkInfo.isSetPosY = true;
				}
			}
		}
		mapMarkInfo.posY = Mathf.RoundToInt(m_worldPos.y);
		m_mapStore.ReqWorldMapMarkAdd(mapMarkInfo, callback);
	}
}

using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pagePetDuelChangeMap")]
public class PagePetDuelChangeMap : Page
{
	protected const string TXT_MAP_NAME = "txt_mapName";

	protected const string IMG_MAP_DETAIL = "img_mapDetail";

	protected const string TOGGLE_RANDOM_MAP = "toggle_randomMap";

	protected const string LEFT_MAP_GRID = "leftMapGrid";

	protected const string MODULE_COMMON_TIP_LARGE = "module_commonTipLarge";

	protected const string ONCLICK_SELECT_MAP = "onclick_selectMap";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected LTextMeshProUGUIBinderWrap<string> m_txtMapName;

	protected LRawImageBinderWrap<string> m_imgMapDetail;

	protected LToggleBinderWrapBool m_toggleRandomMap;

	protected LGridViewBinderModuleWrap<CellPetDuelMap> m_leftMapGrid;

	protected UIBindingBinderWrap<ModuleCommonTipBase> m_moduleCommonTipLarge;

	protected LButtonBinderWrap<UnityAction> m_onclickSelectMap;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	private readonly List<CellPetDuelMapData> m_mapItems = new List<CellPetDuelMapData>();

	private readonly Dictionary<int, int> m_mapId2dungeonId = new Dictionary<int, int>();

	private LuaFunction m_callback;

	private LuaFunction m_closeCallback;

	private int m_gameMode;

	private int m_selectId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtMapName = new LTextMeshProUGUIBinderWrap<string>("txt_mapName", bind);
		m_imgMapDetail = new LRawImageBinderWrap<string>("img_mapDetail", bind);
		m_toggleRandomMap = new LToggleBinderWrapBool("toggle_randomMap", bind);
		m_leftMapGrid = new LGridViewBinderModuleWrap<CellPetDuelMap>("leftMapGrid", bind, this);
		m_moduleCommonTipLarge = new UIBindingBinderWrap<ModuleCommonTipBase>("module_commonTipLarge", bind, this);
		m_onclickSelectMap = new LButtonBinderWrap<UnityAction>("onclick_selectMap", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_leftMapGrid.Dispose();
		m_moduleCommonTipLarge.Dispose();
	}

	public override void Created()
	{
		m_onclickSelectMap.Add = OnClickSelectMap;
		m_onClickClose.Add = OnClickClose;
		m_leftMapGrid.SetOnAddAction(OnAddMapCell);
		m_moduleCommonTipLarge.Value?.SetGeneralCallBack(null, OnClickConfirm, OnClickClose, OnClickClose);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			m_callback = luaUIOptions.Get<LuaFunction>("callback");
			m_closeCallback = luaUIOptions.Get<LuaFunction>("close_callback");
			m_gameMode = luaUIOptions.Get<int>("gameMode");
			m_selectId = luaUIOptions.Get<int>("mapId");
		}
		InitCommonTipModule();
		m_mapId2dungeonId.Clear();
		m_mapId2dungeonId.set_Item(0, 0);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDDungeon> item in TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance())
		{
			TDDungeon value = item.Value;
			if (value.dungeonType == 401)
			{
				int gameplayID = value.gameplayID;
				if (TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().HasKey(gameplayID))
				{
					int art = TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData(gameplayID).art;
					list.Add(art);
					m_mapId2dungeonId.set_Item(art, value.id);
				}
			}
		}
		RefreshMapView(m_selectId, m_selectId == 0);
		m_mapItems.Clear();
		m_mapItems.Add(new CellPetDuelMapData
		{
			mapId = 0,
			isRandom = true,
			selectMapId = m_selectId,
			onClickSelect = OnCellClickSelect
		});
		foreach (int item2 in list)
		{
			if (TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().HasKey(item2) && TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(item2).mapMode == m_gameMode)
			{
				m_mapItems.Add(new CellPetDuelMapData
				{
					mapId = item2,
					isRandom = false,
					selectMapId = m_selectId,
					onClickSelect = OnCellClickSelect
				});
			}
		}
		m_leftMapGrid.Count = m_mapItems.Count;
	}

	private void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = ClassManager.Get<ModuleCommonTipBase.ModuleCommonTipBaseParams>();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetValue("ui_kiboDuel_90");
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = false;
		m_moduleCommonTipLarge.Value?.SetInitModule(moduleCommonTipBaseParams);
		ClassManager.Free(moduleCommonTipBaseParams);
	}

	private void RefreshMapView(int mapId, bool isRandom)
	{
		m_toggleRandomMap.Value = isRandom;
		if (!isRandom && TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetInstance().HasKey(mapId))
		{
			TDKiboDuelMap data = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(mapId);
			m_txtMapName.Value = data.name.value;
			int worldAreaId = data.worldAreaId;
			if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetInstance().HasKey(worldAreaId))
			{
				m_imgMapDetail.Value = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(worldAreaId).areaMap;
			}
		}
	}

	private void OnCellClickSelect(CellPetDuelMap cell)
	{
		if (cell == null)
		{
			return;
		}
		m_selectId = cell.MapId;
		RefreshMapView(cell.MapId, cell.IsRandom);
		for (int i = 0; i < m_mapItems.Count; i++)
		{
			CellPetDuelMapData cellPetDuelMapData = m_mapItems.get_Item(i);
			cellPetDuelMapData.selectMapId = cell.MapId;
			m_mapItems.set_Item(i, cellPetDuelMapData);
			if (m_leftMapGrid.ModuleTable != null && m_leftMapGrid.ModuleTable.TryGetCell(i, out var cell2))
			{
				cell2?.SetDataContent(cellPetDuelMapData, i);
			}
		}
	}

	private void OnClickSelectMap()
	{
		InvokeSelectCallback();
		UIManager.Close(name);
	}

	private void OnClickConfirm()
	{
		SyncFocusedMap();
		InvokeSelectCallback();
		UIManager.Close(name);
	}

	private void SyncFocusedMap()
	{
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if (gameObject == null || m_leftMapGrid.ModuleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_mapItems.Count; i++)
		{
			if (m_leftMapGrid.ModuleTable.TryGetCell(i, out var cell) && cell != null && (gameObject == cell.gameObject || gameObject.transform.IsChildOf(cell.gameObject.transform)))
			{
				OnCellClickSelect(cell);
				break;
			}
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void InvokeSelectCallback()
	{
		if (m_callback != null)
		{
			m_callback.Action(m_selectId, GetDungeonIdByMapId(m_selectId));
		}
	}

	private int GetDungeonIdByMapId(int mapId)
	{
		if (!m_mapId2dungeonId.TryGetValue(mapId, out var value))
		{
			return 0;
		}
		return value;
	}

	private void OnAddMapCell(GameObject go, int index, bool isAnim, CellPetDuelMap cell)
	{
		if (cell != null && index >= 0 && index < m_mapItems.Count)
		{
			cell.SetDataContent(m_mapItems.get_Item(index), index);
		}
	}

	public override void OnClose()
	{
		if (m_closeCallback != null)
		{
			m_closeCallback.Action();
			m_closeCallback.Dispose();
			m_closeCallback = null;
		}
		m_callback?.Dispose();
		m_callback = null;
		m_mapItems.Clear();
		m_mapId2dungeonId.Clear();
		base.OnClose();
	}

	public override void Destroy()
	{
		m_onclickSelectMap.Remove = OnClickSelectMap;
		m_onClickClose.Remove = OnClickClose;
		base.Destroy();
	}
}

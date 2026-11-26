using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMapPointPanelDelete : UIModule, IModuleEventSystem<ModuleCommonDropDown.EEvent, int>, IUISystem, IModuleEventSystem<CellMarkType.EEvent, int>
{
	private const string COUNT_TEXT = "count_text";

	private const string BOTTOM = "bottom";

	private const string AREA_DROP = "AreaDrop";

	private const string AREA_MARK = "AreaMark";

	protected BinderWrap<string> p_countText;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string DROP_DOWN = "drop_down";

	private const string GRID_VIEW = "grid_view";

	protected LGridView p_gridView;

	protected PageBigMap p_parentTable;

	protected int p_mapId;

	protected int p_mapMainArea;

	protected int p_curArea;

	protected ModuleCommonDropDown p_dropDown;

	protected List<int> p_areaList;

	protected LuaTable p_markTypeTable;

	protected HashSet<int> p_selectedNodes;

	protected int p_totalCount;

	protected ListBinderHelper<CellMarkType, MarkTypeData> p_scrollRectBinderHelper;

	private PageBigMap m_page;

	private bool m_isAreaDropdown;

	public override void BindComponent()
	{
		base.BindComponent();
		p_countText = new BinderWrap<string>("count_text", bind);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
		p_gridView = bind.GetComponent<LGridView>("grid_view");
	}

	public void OnModuleEvent(UIEntity sender, ModuleCommonDropDown.EEvent eve, int id)
	{
		if (eve == ModuleCommonDropDown.EEvent.Select && p_areaList != null && id >= 0 && id < p_areaList.Count)
		{
			ClickMapArea(p_areaList.get_Item(id));
		}
	}

	public void OnModuleEvent(UIEntity sender, CellMarkType.EEvent eve, int id)
	{
		switch (eve)
		{
		case CellMarkType.EEvent.Select:
			ClickMarkType(id, isSelect: true);
			break;
		case CellMarkType.EEvent.Deselect:
			ClickMarkType(id, isSelect: false);
			break;
		}
	}

	public override void Created()
	{
		p_dropDown = AddModule<ModuleCommonDropDown, GameObject>(this, bind.GetComponent<RectTransform>("drop_down").gameObject);
		p_scrollRectBinderHelper = new LScrollRectBinderHelper<CellMarkType, MarkTypeData>(this, p_gridView);
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = TDWordsTable.GetValue("ui_pageTemplateTip_02"),
			SecondaryText = string.Empty,
			OnClickPrimary = ClickDelete,
			OnClickSecondary = null
		});
		p_selectedNodes = new HashSet<int>();
		m_page = parent as PageBigMap;
		m_page?.AddOnGamepadEscHandler(HandleGamepadEsc);
		if (m_page != null)
		{
			m_page.isMapPointPanelDeleteChooseMode = false;
		}
	}

	public override void Destroy()
	{
		p_markTypeTable?.Dispose();
		p_areaList = null;
		base.Destroy();
		m_page?.DeleteOnGamepadEscHandler(HandleGamepadEsc);
	}

	public override void OnOpen()
	{
		List<MarkTypeData> list = new List<MarkTypeData>();
		foreach (KeyValuePair<int, TDMapNode> item2 in TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance())
		{
			MarkTypeData item = new MarkTypeData
			{
				mapPointType = item2.Key,
				mapIcon = item2.Value.iconBig[0],
				mapPointCount = 0,
				isSelected = false
			};
			list.Add(item);
		}
		list.Sort();
		ListBinderHelper<CellMarkType, MarkTypeData> listBinderHelper = p_scrollRectBinderHelper;
		IList<MarkTypeData> dataList = list;
		listBinderHelper.Refresh(in dataList);
		OnInitGamepad();
	}

	public override void OnClose()
	{
		OnCloseGamepad();
	}

	public void SetMapArea(int mapId, int mainAreaId, int markCount)
	{
		p_mapId = mapId;
		p_mapMainArea = TDWorldAreaTable.GetRootMainAreaId(mainAreaId);
		p_curArea = TDWorldAreaTable.NormalizeToFirstLevelSubArea(mainAreaId);
		p_areaList = TDWorldAreaTable.GetMarkAreaShowIds(p_mapId);
		int num = 0;
		int num2 = 0;
		foreach (int p_area in p_areaList)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(p_area);
			if (data.mainArea <= 0)
			{
				IReadOnlyList<float> mapSizeList = data.MapSizeList;
				if (mapSizeList != null && mapSizeList.Count == 2)
				{
					num2++;
					num = p_area;
				}
			}
		}
		if (num2 != 1)
		{
			num = 0;
		}
		List<string> list = new List<string>();
		int selected = -1;
		for (int i = 0; i < p_areaList.Count; i++)
		{
			int num3 = p_areaList.get_Item(i);
			if (num3 == p_curArea)
			{
				selected = i;
			}
			TDWorldArea data2 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num3);
			list.Add((num3 == num) ? TDWordsTable.Get("notice_map_mark_delete6") : data2.name.value);
		}
		p_dropDown.SetOptions(list, selected);
		p_totalCount = markCount;
		RefreshCount();
		int item = PlayerPrefsUtility.GetInt($"MapPointDelete_Area{mapId}");
		int num4 = p_areaList.IndexOf(item);
		if (num4 >= 0)
		{
			p_dropDown.ClickOption(num4);
		}
	}

	public void ToggleSeletedNode(int seleted)
	{
		if (p_selectedNodes.Contains(seleted))
		{
			p_selectedNodes.Remove(seleted);
			p_parentTable.SelectMark((uint)seleted, isSelected: false);
		}
		else
		{
			p_selectedNodes.Add(seleted);
			p_parentTable.SelectMark((uint)seleted, isSelected: true);
		}
		CheckSelect();
		RefreshCount();
	}

	public void SetMarkTypeTable(LuaTable table)
	{
		for (int i = 0; i < p_scrollRectBinderHelper.count; i++)
		{
			MarkTypeData data = p_scrollRectBinderHelper.GetData(i);
			LuaTable obj = (table.ContainsKey(data.mapPointType) ? table.Get<LuaTable>(data.mapPointType) : null);
			data.mapPointCount = obj?.Length ?? 0;
			data.isSelected = false;
			p_scrollRectBinderHelper.SetData(i, in data);
		}
		if (p_markTypeTable != null)
		{
			p_markTypeTable.Dispose();
		}
		p_markTypeTable = table;
		CheckSelect();
	}

	private void ClickMapArea(int areaId)
	{
		if (areaId != p_curArea)
		{
			p_curArea = areaId;
			PlayerPrefsUtility.SetInt($"MapPointDelete_Area{p_mapId}", areaId);
			p_parentTable.ChangeMarkArea(p_curArea);
		}
	}

	private void CheckSelect()
	{
		for (int i = 0; i < p_scrollRectBinderHelper.count; i++)
		{
			MarkTypeData data = p_scrollRectBinderHelper.GetData(i);
			if (data.mapPointCount > 0)
			{
				bool isSelected = true;
				LuaTable luaTable = p_markTypeTable.Get<LuaTable>(data.mapPointType);
				for (int j = 0; j < data.mapPointCount; j++)
				{
					int item = luaTable.Get<LuaTable>(j + 1).Get<int>("guid");
					if (!p_selectedNodes.Contains(item))
					{
						isSelected = false;
						break;
					}
				}
				data.isSelected = isSelected;
			}
			else
			{
				data.isSelected = false;
			}
			p_scrollRectBinderHelper.SetData(i, in data);
		}
	}

	private void ClickMarkType(int typeId, bool isSelect)
	{
		if (isSelect && !p_markTypeTable.ContainsKey(typeId))
		{
			WorldAdapter.ShowFlyMsg("notice_map_mark_delete1", isWordsKey: true);
			return;
		}
		LuaTable luaTable = p_markTypeTable.Get<LuaTable>(typeId);
		for (int i = 0; i < luaTable.Length; i++)
		{
			int num = luaTable.Get<LuaTable>(i + 1).Get<int>("guid");
			p_parentTable.SelectMark((uint)num, isSelect);
			if (isSelect)
			{
				p_selectedNodes.Add(num);
			}
			else
			{
				p_selectedNodes.Remove(num);
			}
		}
		if (isSelect)
		{
			WorldAdapter.ShowFlyMsg((p_selectedNodes.Count == p_totalCount) ? TDWordsTable.Get("notice_map_mark_delete3", p_totalCount) : TDWordsTable.Get("notice_map_mark_delete5", luaTable.Length));
		}
		for (int j = 0; j < p_scrollRectBinderHelper.count; j++)
		{
			MarkTypeData data = p_scrollRectBinderHelper.GetData(j);
			if (data.mapPointType == typeId)
			{
				data.isSelected = isSelect;
				p_scrollRectBinderHelper.SetData(j, in data);
			}
		}
		RefreshCount();
	}

	private void RefreshCount()
	{
		p_countText.value = $"{p_selectedNodes.Count}/{p_totalCount}";
	}

	private void ClickDelete()
	{
		int count = p_selectedNodes.Count;
		if (count == 0)
		{
			WorldAdapter.ShowFlyMsg("notice_map_mark_delete2", isWordsKey: true);
			DoClose();
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		string txtContent = TDWordsTable.Get("notice_map_mark_delete4", count);
		pageCommonTipParams.txtContent = txtContent;
		pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
		pageCommonTipParams.showNoMoreKey = "MapPointPanelDelete_confirm";
		pageCommonTipParams.confirmCallback = ConfirmDelete;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void ConfirmDelete()
	{
		uint[] array = new uint[p_selectedNodes.Count];
		int num = 0;
		foreach (int p_selectedNode in p_selectedNodes)
		{
			array[num++] = (uint)p_selectedNode;
		}
		StoreManager.GetStore<MapStore>().ReqWorldMapMarkDel(array, p_mapMainArea, CloseCallback);
	}

	private void CloseCallback(int code, object data)
	{
		DoClose();
	}

	private void DoClose()
	{
		p_parentTable.CloseBatchDelete();
		AudioManager.Play("Play_SFX_System_UI_Map_Mark_Delete");
	}

	public static ModuleMapPointPanelDelete CreateModule(PageBigMap page, Transform root)
	{
		GameObject p = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/moduleMapPointPanelDelete.prefab", EAssetOperationModule.UI, root);
		ModuleMapPointPanelDelete moduleMapPointPanelDelete = page.AddModule<ModuleMapPointPanelDelete, GameObject>(page, p);
		moduleMapPointPanelDelete.p_parentTable = page;
		UIEntityRegistry.RunBevSystem(moduleMapPointPanelDelete, EUIStatus.Opened);
		UIEntityRegistry.RunBevSystem(moduleMapPointPanelDelete, EUIStatus.Showed);
		return moduleMapPointPanelDelete;
	}

	public static void DeleteModule(Page page)
	{
		ModuleMapPointPanelDelete module = page.GetModule<ModuleMapPointPanelDelete>();
		if (module != null)
		{
			UIEntityRegistry.RunBevSystem(module, EUIStatus.Hide);
			UIEntityRegistry.RunBevSystem(module, EUIStatus.Closed);
			PrefabManager.Instance.Destroy(module.gameObject);
			page.RemoveModule<ModuleMapPointPanelDelete>();
		}
	}

	private void OnInitGamepad()
	{
		m_page?.SetIsMapPointPanelDeleteShown(isShown: true);
		if (!navigationBinding.navigationEnabled)
		{
			navigationBinding.navigationEnabled = true;
		}
		if (!inputActionBinding.inputEnabled)
		{
			inputActionBinding.inputEnabled = true;
		}
		InputManager.AddKeyListener(EInputKeyType.EModuleMapPointPanelDeleteMode, OnModuleMapPointPanelDeleteMode);
	}

	private void OnCloseGamepad()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EModuleMapPointPanelDeleteMode, OnModuleMapPointPanelDeleteMode);
		inputActionBinding.inputEnabled = false;
		m_page?.SetIsMapPointPanelDeleteShown(isShown: false);
	}

	private void OnModuleMapPointPanelDeleteMode(bool isPressed)
	{
		if (m_page != null)
		{
			m_page.isMapPointPanelDeleteChooseMode = !m_page.isMapPointPanelDeleteChooseMode;
			navigationBinding.navigationEnabled = !m_page.isMapPointPanelDeleteChooseMode;
		}
	}

	public void SetIsAreaDropdown(bool isDropdown)
	{
		if (m_isAreaDropdown != isDropdown)
		{
			AudioManager.Play(isDropdown ? "Play_SFX_System_UI_General_Drop_Open" : "Play_SFX_System_UI_General_Drop_Close");
		}
		m_isAreaDropdown = isDropdown;
		navigationBinding.AddPendingArea(isDropdown ? "AreaDrop" : "AreaMark");
	}

	private void HandleGamepadEsc()
	{
		if (m_isAreaDropdown)
		{
			p_dropDown.ClickDropDown();
		}
		else
		{
			DoClose();
		}
	}
}

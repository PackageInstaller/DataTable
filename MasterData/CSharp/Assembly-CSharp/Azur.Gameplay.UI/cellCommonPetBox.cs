using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class cellCommonPetBox : UIModule
{
	protected const string LIST_PET = "list_pet";

	protected const string POS_BOX_LIST = "pos_boxList";

	protected LGridViewBinderModuleWrap<CellPixelPetFormation> m_listPet;

	protected RectTransformBinderWrapVector2 m_posBoxList;

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected const string BOX_LIST = "boxList";

	protected UINavigationBinding m_navigationBinding;

	protected LGridView m_boxList;

	private int index;

	private ulong m_curSelectedGuid;

	private LuaTable m_dataTable;

	private Func<ulong, int> m_getTeamIndexByGuid;

	private const int PAGE_COUNT = 30;

	private LuaTable m_petData;

	private LuaTable m_sortFilter;

	private Action<LuaTable> m_setPet;

	private bool m_isOnFilter;

	private bool m_showNameReplaceLevel;

	private bool m_finishLoaded;

	private bool m_petPageNavigatable = true;

	public override void BindComponent()
	{
		base.BindComponent();
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_boxList = bind.GetComponent<LGridView>("boxList");
		m_listPet = new LGridViewBinderModuleWrap<CellPixelPetFormation>("list_pet", bind, this);
		m_posBoxList = new RectTransformBinderWrapVector2("pos_boxList", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPet.Dispose();
	}

	private LuaTable ResetDataTable()
	{
		return m_dataTable = LuaManager.GetLuaEnv().NewTable();
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
		LGridView boxList = m_boxList;
		boxList.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(boxList.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnRemovePetCell));
		LGridView boxList2 = m_boxList;
		boxList2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(boxList2.refreshCellsFinish, new RefreshCellsFinish(OnRefreshCellFinished));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_listPet.SetOnAddAction(OnAddPetCell);
		LGridView boxList = m_boxList;
		boxList.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(boxList.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnRemovePetCell));
		m_boxList.IsUseOriPivot = true;
		LGridView boxList2 = m_boxList;
		boxList2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(boxList2.refreshCellsFinish, new RefreshCellsFinish(OnRefreshCellFinished));
	}

	public void InitData(int index, LuaTable data, Action<LuaTable> onSelectPet, Func<ulong, int> getTeamIndexByGuid, LuaTable sortFilter, bool isOnFilter, bool showNameReplaceLevel)
	{
		if (data != null)
		{
			m_petData = data;
			m_showNameReplaceLevel = showNameReplaceLevel;
			m_setPet = onSelectPet;
			m_sortFilter = sortFilter;
			m_getTeamIndexByGuid = getTeamIndexByGuid;
			m_curSelectedGuid = data.SafeGet<ulong>("curSelectedGuid");
			m_isOnFilter = isOnFilter;
			this.index = index;
			if (isOnFilter)
			{
				RefreshFilterList();
			}
			else
			{
				RefreshList();
			}
			m_finishLoaded = false;
		}
	}

	public void ResetPos()
	{
		m_posBoxList.Value = Vector2.zero;
	}

	public void SetScrollEnable(bool enable)
	{
		m_boxList.disableScroll = !enable;
	}

	public void RefreshList()
	{
		ResetPos();
		int length = m_petData.Length;
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		int value = m_sortFilter.SafeGet<int>("systemId");
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		int num = 1;
		for (int i = 0; i < length; i++)
		{
			int num2 = i + 1;
			ulong num3 = m_petData.SafeGet<ulong>(num2);
			LuaTable luaTable2 = l_PetStore.DoFunc<ulong, LuaTable>("getPetItem", num3);
			if (luaTable2 != null)
			{
				LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
				luaTable3.Set("type", value);
				luaTable3.Set("itemType", 5);
				luaTable3.Set("itemId", luaTable2.SafeGet<int>("id"));
				luaTable3.Set("guid", num3);
				luaTable3.Set("callback", m_setPet);
				luaTable.Set(num, luaTable3);
				num++;
			}
		}
		m_sortFilter.DoAction("sortFilterList", luaTable);
		ResetDataTable();
		for (int j = 0; j < 30; j++)
		{
			int key = j + 1;
			LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
			luaTable4.Set("type", value);
			luaTable4.Set("itemType", 0);
			luaTable4.Set("itemId", 0);
			luaTable4.Set("guid", 0);
			m_dataTable.Set(key, luaTable4);
		}
		for (int k = 0; k < luaTable.Length; k++)
		{
			int num4 = k + 1;
			LuaTable luaTable5 = luaTable.SafeGet<LuaTable>(num4);
			if (luaTable5 != null)
			{
				ulong t = luaTable5.SafeGet<ulong>("guid");
				int key2 = l_PetStore.DoFunc<ulong, LuaTable>("getPetItem", t).Get<int>("box_id") % 100;
				m_dataTable.Set(key2, luaTable5);
			}
		}
		if (m_listPet.ModuleTable.GetCells().Values.Count != m_dataTable.Length)
		{
			m_boxList.totalCount = m_dataTable.Length;
			m_boxList.ReloadData();
			return;
		}
		for (int l = 0; l < m_dataTable.Length; l++)
		{
			if (!(m_boxList.GetCSharpItemById(l) is CellPixelPetFormation cellPixelPetFormation))
			{
				continue;
			}
			LuaTable luaTable6 = m_dataTable.SafeGet<LuaTable>(l + 1);
			if (luaTable6 != null)
			{
				int itemType = luaTable6.SafeGet<int>("itemType");
				int itemId = luaTable6.SafeGet<int>("itemId");
				ulong num5 = luaTable6.SafeGet<ulong>("guid");
				Action<LuaTable> callback = luaTable6.SafeGet<Action<LuaTable>>("callback");
				cellPixelPetFormation.SyncBindData(itemType, itemId, num5, callback);
				cellPixelPetFormation.SetPageType(3);
				(cellPixelPetFormation.scriptObject?.Get<LuaTable>("bind"))?.Set("showNameReplaceLevel", m_showNameReplaceLevel);
				cellPixelPetFormation.RefreshView();
				int num6 = -1;
				if (m_getTeamIndexByGuid != null)
				{
					num6 = m_getTeamIndexByGuid(num5);
				}
				bool isOnTeam = num6 >= 0;
				if (num5 != 0)
				{
					cellPixelPetFormation.SetOnTeamShow(isOnTeam, num6 + 1);
				}
				else
				{
					cellPixelPetFormation.SetOnTeamShow(isOnTeam: false);
				}
				OnSetPetSlectState(cellPixelPetFormation, m_curSelectedGuid);
			}
		}
	}

	private void RefreshFilterList()
	{
		ResetPos();
		ResetDataTable();
		int length = m_petData.Length;
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		int value = m_sortFilter.SafeGet<int>("systemId");
		int num = 1;
		for (int i = 0; i < length; i++)
		{
			int num2 = i + 1;
			ulong num3 = m_petData.SafeGet<ulong>(num2);
			LuaTable luaTable = l_PetStore.DoFunc<ulong, LuaTable>("getPetItem", num3);
			if (luaTable != null)
			{
				LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
				luaTable2.Set("type", value);
				luaTable2.Set("itemType", 5);
				luaTable2.Set("itemId", luaTable.SafeGet<int>("id"));
				luaTable2.Set("guid", num3);
				luaTable2.Set("callback", m_setPet);
				m_dataTable.Set(num, luaTable2);
				num++;
			}
		}
		m_sortFilter.DoAction("sortFilterList", m_dataTable);
		if (m_listPet.ModuleTable.GetCells().Values.Count != m_dataTable.Length)
		{
			m_boxList.totalCount = m_dataTable.Length;
			m_boxList.ReloadData();
			return;
		}
		for (int j = 0; j < m_dataTable.Length; j++)
		{
			if (!(m_boxList.GetCSharpItemById(j) is CellPixelPetFormation cellPixelPetFormation))
			{
				continue;
			}
			LuaTable luaTable3 = m_dataTable.SafeGet<LuaTable>(j + 1);
			if (luaTable3 != null)
			{
				int itemType = luaTable3.SafeGet<int>("itemType");
				int itemId = luaTable3.SafeGet<int>("itemId");
				ulong num4 = luaTable3.SafeGet<ulong>("guid");
				Action<LuaTable> callback = luaTable3.SafeGet<Action<LuaTable>>("callback");
				cellPixelPetFormation.SyncBindData(itemType, itemId, num4, callback);
				cellPixelPetFormation.SetPageType(3);
				(cellPixelPetFormation.scriptObject?.Get<LuaTable>("bind"))?.Set("showNameReplaceLevel", m_showNameReplaceLevel);
				cellPixelPetFormation.RefreshView();
				int num5 = -1;
				if (m_getTeamIndexByGuid != null)
				{
					num5 = m_getTeamIndexByGuid(num4);
				}
				bool isOnTeam = num5 >= 0;
				if (num4 != 0)
				{
					cellPixelPetFormation.SetOnTeamShow(isOnTeam, num5 + 1);
				}
				else
				{
					cellPixelPetFormation.SetOnTeamShow(isOnTeam: false);
				}
				OnSetPetSlectState(cellPixelPetFormation, m_curSelectedGuid);
			}
		}
	}

	private void OnAddPetCell(GameObject obj, int index, bool isAnimation, CellPixelPetFormation petCell)
	{
		SetPetCellNavigatable(obj, m_petPageNavigatable);
		LuaTable luaTable = m_dataTable.SafeGet<LuaTable>(index + 1);
		if (luaTable != null)
		{
			int itemType = luaTable.SafeGet<int>("itemType");
			int itemId = luaTable.SafeGet<int>("itemId");
			ulong num = luaTable.SafeGet<ulong>("guid");
			Action<LuaTable> callback = luaTable.SafeGet<Action<LuaTable>>("callback");
			petCell.SyncBindData(itemType, itemId, num, callback);
			petCell.SetPageType(3);
			(petCell.scriptObject?.Get<LuaTable>("bind"))?.Set("showNameReplaceLevel", m_showNameReplaceLevel);
			petCell.RefreshView();
			int num2 = -1;
			if (m_getTeamIndexByGuid != null)
			{
				num2 = m_getTeamIndexByGuid(num);
			}
			bool isOnTeam = num2 >= 0;
			if (num != 0)
			{
				petCell.SetOnTeamShow(isOnTeam, num2 + 1);
			}
			else
			{
				petCell.SetOnTeamShow(isOnTeam: false);
			}
			m_boxList.SetTableComponent(bAdd: true, index, petCell);
			OnSetPetSlectState(petCell, m_curSelectedGuid);
		}
	}

	private void OnRemovePetCell(LTableViewCell cell)
	{
		m_boxList.SetTableComponent(bAdd: false, cell.id);
	}

	public LuaTable GetPetHoldInfo(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		if (m_dataTable == null || m_dataTable.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < m_dataTable.Length; i++)
		{
			UIModule cSharpItemById = m_boxList.GetCSharpItemById(i);
			if (cSharpItemById != null && cSharpItemById.gameObject != null && go.transform.IsChildOf(cSharpItemById.gameObject.transform))
			{
				return m_dataTable.Get<LuaTable>(i + 1);
			}
		}
		return null;
	}

	public void RefreshCells(ulong curSelectedGuid)
	{
		Dictionary<GameObject, CellPixelPetFormation>.ValueCollection values = m_listPet.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellPixelPetFormation item in values)
		{
			int num = -1;
			if (m_getTeamIndexByGuid != null)
			{
				num = m_getTeamIndexByGuid(item.Guid);
			}
			bool isOnTeam = num >= 0;
			if (item.Guid != 0)
			{
				item.SetOnTeamShow(isOnTeam, num + 1);
			}
			else
			{
				item.SetOnTeamShow(isOnTeam: false);
			}
			OnSetPetSlectState(item, curSelectedGuid);
		}
	}

	public void ChangeShowNameReplaceLevel(bool showNameReplaceLevel)
	{
		m_showNameReplaceLevel = showNameReplaceLevel;
		foreach (CellPixelPetFormation value in m_listPet.ModuleTable.GetCells().Values)
		{
			value.RefreshShowNameReplaceLevel(showNameReplaceLevel);
		}
	}

	private void OnSetPetSlectState(CellPixelPetFormation cellPet, ulong curSelectedGuid)
	{
		if (curSelectedGuid == 0L)
		{
			cellPet.SetSelected(isSelected: false);
		}
		else
		{
			cellPet.SetSelected(curSelectedGuid == cellPet.Guid);
		}
	}

	private void OnRefreshCellFinished()
	{
		if (!m_finishLoaded)
		{
			m_finishLoaded = true;
			if (m_petPageNavigatable && (bool)m_navigationBinding && m_navigationBinding.navigationEnabled)
			{
				m_navigationBinding.ResetCurrentArea();
			}
		}
	}

	public bool IsNavigationEnabled()
	{
		if (m_navigationBinding == null)
		{
			return false;
		}
		return m_navigationBinding.navigationEnabled;
	}

	public void SetNavigationEnabled(bool isEnabled)
	{
		m_petPageNavigatable = isEnabled;
		SetPetCellNavigatable(m_boxList.gameObject, isEnabled);
		if ((bool)m_navigationBinding)
		{
			m_navigationBinding.navigationEnabled = isEnabled;
		}
	}

	private static void SetPetCellNavigatable(GameObject root, bool navigatable)
	{
		LSelectable[] componentsInChildren = root.GetComponentsInChildren<LSelectable>(includeInactive: true);
		foreach (LSelectable lSelectable in componentsInChildren)
		{
			lSelectable.SetShouldBeManaged(navigatable);
			if (!navigatable)
			{
				lSelectable.SetNavigation(enabled: false);
			}
		}
	}

	public void ResetNavigation()
	{
		m_navigationBinding?.ResetCurrentArea();
	}

	public void RefreshNavigation()
	{
		if (m_petPageNavigatable && (bool)m_navigationBinding && m_navigationBinding.navigationEnabled)
		{
			m_navigationBinding.ResetCurrentArea();
		}
	}
}

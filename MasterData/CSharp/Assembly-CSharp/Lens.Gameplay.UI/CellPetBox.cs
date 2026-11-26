using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPetBox : UILuaModule
{
	protected const string SCROLL_VIEW = "scrollView";

	protected const string BOX_LIST = "boxList";

	protected LScrollView m_scrollView;

	protected LGridView m_boxList;

	public Action<ulong> OnClickPetInPetBox;

	private List<ulong> m_Pets;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollView = bind.GetComponent<LScrollView>("scrollView");
		m_boxList = bind.GetComponent<LGridView>("boxList");
	}

	public override void Created()
	{
		scriptObject.Set("stopRefreshInfo", value: true);
		base.Created();
		BindComponent();
	}

	public override void OnPreOpen()
	{
	}

	public override void SetUiName()
	{
		uiName = "cellPetBox";
	}

	private void OnPetAdd(GameObject go, int index, bool arg2, CellPixelPetNew cell)
	{
		cell.RefreshUI(m_Pets.get_Item(index));
	}

	public override void OnClose()
	{
	}

	public void RefreshSinglePet(ulong guid)
	{
		scriptObject.DoAction("refreshSinglePetGuid", guid);
	}

	public void RefreshUI(List<ulong> pets, int index, int filterType)
	{
		m_Pets = pets;
		RefreshFilterList(index, filterType);
	}

	private void RefreshFilterList(int index, int filterType)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < m_Pets.Count; i++)
		{
			luaTable.Set(i + 1, m_Pets.get_Item(i));
		}
		scriptObject.DoAction("refreshFilterList", luaTable, filterType, index);
	}

	public GameObject GetGameObjectByGuid(ulong guid)
	{
		object[] array = scriptObject.Get<LuaFunction>("getGameObjectByGuid").Call(scriptObject, guid);
		if (array != null && array.Length == 2)
		{
			if (array[0] is GameObject)
			{
				m_boxList.ScrollToCell(Convert.ToInt32(array[1]), 1000f);
				return array[0] as GameObject;
			}
			m_boxList.ScrollToCell(Convert.ToInt32(array[1]), 1000f);
		}
		return null;
	}
}

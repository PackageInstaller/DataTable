using Azur.Gameplay.UI;
using UnityEngine;
using XLua;

public class CellSortFilterDropdown : UILuaModule
{
	private LuaFunction m_LuaSetActive;

	public override void SetUiName()
	{
		uiName = "cellSortFilterDropdown";
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaSetActive = scriptObject.Get<LuaFunction>("setActive");
	}

	public void SetActive(bool active)
	{
		m_LuaSetActive.Action(scriptObject, active);
	}

	public string GetName()
	{
		LuaTable luaTable = scriptObject.Get<LuaTable>("bind");
		string result = luaTable.Get<string>("txt_name");
		luaTable.Dispose();
		return result;
	}

	public void SetName(string name)
	{
		LuaTable luaTable = scriptObject.Get<LuaTable>("bind");
		luaTable.Set("txt_name", name);
		luaTable.Set("txt_name_h", name);
		luaTable.Dispose();
	}
}

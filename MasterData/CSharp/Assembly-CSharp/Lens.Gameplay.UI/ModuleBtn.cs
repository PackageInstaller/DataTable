using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleBtn : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleBtn";
	}

	public void Init(string name, Action clickAction)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtName", name);
		luaTable.Set("callback", clickAction);
		scriptObject.DoAction("setData", luaTable);
	}
}

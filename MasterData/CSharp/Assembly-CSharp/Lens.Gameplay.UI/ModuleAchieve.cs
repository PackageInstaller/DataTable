using System.Collections.Generic;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleAchieve : UILuaModule, IGamepadTaskHUDFocus
{
	public override void SetUiName()
	{
		uiName = "moduleAchieve";
	}

	public void GetNavigationSelectable(out List<LSelectable> selectables)
	{
		selectables = new List<LSelectable>();
		LuaTable luaTable = scriptObject;
		LSelectable lSelectable = ((luaTable != null) ? luaTable.DoFunc<LSelectable>("GetNavigationSelectable") : null);
		if (lSelectable != null)
		{
			selectables.Add(lSelectable);
		}
	}

	public bool CanGamepadFocus()
	{
		LuaTable luaTable = scriptObject;
		if (luaTable == null)
		{
			return false;
		}
		return luaTable.DoFunc<bool>("CanGamepadFocus");
	}
}

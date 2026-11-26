using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleShortcutGuideActiveEventArgs : BaseEventArgs
{
	public bool isLuaEvent;

	public LuaTable luaTable;

	public int tdId;

	public bool isHide;

	public override void OnReset()
	{
		base.OnReset();
		luaTable = null;
		tdId = 0;
		isHide = false;
	}
}

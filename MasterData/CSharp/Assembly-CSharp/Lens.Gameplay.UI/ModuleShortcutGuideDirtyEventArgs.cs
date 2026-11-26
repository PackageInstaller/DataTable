using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleShortcutGuideDirtyEventArgs : BaseEventArgs
{
	public bool isLuaEvent;

	public LuaTable luaTable;

	public bool isDirty;

	public override void OnReset()
	{
		base.OnReset();
		luaTable = null;
		isDirty = false;
	}
}

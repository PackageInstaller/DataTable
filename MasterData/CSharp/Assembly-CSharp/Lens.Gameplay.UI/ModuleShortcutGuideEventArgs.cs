using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleShortcutGuideEventArgs : BaseEventArgs
{
	public bool isLuaEvent;

	public LuaTable luaTable;

	public int tdId;

	public bool isAdd;

	public bool isGray;

	public bool isHide;

	public override void OnReset()
	{
		base.OnReset();
		isLuaEvent = false;
		luaTable = null;
		tdId = 0;
	}
}

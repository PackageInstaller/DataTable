using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class BottomGamepadCutsEventArgs : BaseEventArgs
{
	public bool isLuaEvent;

	public LuaTable luaTable;

	public string moduleOrPageName;

	public string changeGroupName;

	public bool forceShow;

	public override void OnReset()
	{
		base.OnReset();
		moduleOrPageName = null;
		luaTable = null;
		changeGroupName = null;
		forceShow = false;
	}
}

using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleTutorialEventArgs : BaseEventArgs
{
	public LuaTable luaTable;

	public override void OnReset()
	{
		base.OnReset();
		luaTable = null;
	}
}

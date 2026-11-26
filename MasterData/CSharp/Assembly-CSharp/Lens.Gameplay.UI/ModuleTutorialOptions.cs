using Azur.Gameplay.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleTutorialOptions : UIModuleOptions
{
	public LuaTable luaTable;

	public override void OnReset()
	{
		base.OnReset();
		luaTable = null;
	}
}

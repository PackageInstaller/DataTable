using Lens.Framework.Managers;
using XLua;

namespace Azur.Gameplay.UI;

public class ModuleFormationPetPropertyOptions : UIOptions
{
	public bool isShow;

	public bool arrowActive;

	public ulong guid;

	public override void OnReset()
	{
		base.OnReset();
		isShow = true;
		arrowActive = false;
		guid = 0uL;
	}

	public LuaTable ToLuaTable()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("isShow", value: true);
		luaTable.Set("arrowActive", arrowActive);
		luaTable.Set("guid", guid);
		return luaTable;
	}
}

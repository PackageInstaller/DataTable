using XLua;

namespace Azur.Gameplay.Jump;

public class JumpParamLuaShit : JumpParamBase
{
	public LuaTable luaTable;

	public JumpParamLuaShit(LuaTable luaTable)
	{
		this.luaTable = luaTable;
	}
}

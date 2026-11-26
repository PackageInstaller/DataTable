using System;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleEMountTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EMountType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EMountType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EMountType), L, null, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Kibo", EMountType.Kibo);
		Utils.RegisterObject(L, translator, -4, "Vehicle", EMountType.Vehicle);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EMountType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayPlayerModuleEMountType(L, (EMountType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Kibo"))
			{
				objectTranslator.PushAzurGameplayPlayerModuleEMountType(L, EMountType.Kibo);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Vehicle"))
			{
				objectTranslator.PushAzurGameplayPlayerModuleEMountType(L, EMountType.Vehicle);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.PlayerModule.EMountType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.PlayerModule.EMountType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

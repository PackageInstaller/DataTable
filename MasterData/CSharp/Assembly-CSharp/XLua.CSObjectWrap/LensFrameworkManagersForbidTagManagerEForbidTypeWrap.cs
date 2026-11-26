using System;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersForbidTagManagerEForbidTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ForbidTagManager.EForbidType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ForbidTagManager.EForbidType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ForbidTagManager.EForbidType), L, null, 4, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", ForbidTagManager.EForbidType.None);
		Utils.RegisterObject(L, translator, -4, "Test", ForbidTagManager.EForbidType.Test);
		Utils.RegisterObject(L, translator, -4, "AirShip", ForbidTagManager.EForbidType.AirShip);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ForbidTagManager.EForbidType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidType(L, (ForbidTagManager.EForbidType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidType(L, ForbidTagManager.EForbidType.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Test"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidType(L, ForbidTagManager.EForbidType.Test);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "AirShip"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidType(L, ForbidTagManager.EForbidType.AirShip);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Framework.Managers.ForbidTagManager.EForbidType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Framework.Managers.ForbidTagManager.EForbidType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

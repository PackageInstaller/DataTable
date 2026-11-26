using System;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersForbidTagManagerEForbidTagTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ForbidTagManager.EForbidTagType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ForbidTagManager.EForbidTagType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ForbidTagManager.EForbidTagType), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", ForbidTagManager.EForbidTagType.None);
		Utils.RegisterObject(L, translator, -4, "Test1", ForbidTagManager.EForbidTagType.Test1);
		Utils.RegisterObject(L, translator, -4, "KeyCodeQ", ForbidTagManager.EForbidTagType.KeyCodeQ);
		Utils.RegisterObject(L, translator, -4, "KeyCodeE", ForbidTagManager.EForbidTagType.KeyCodeE);
		Utils.RegisterObject(L, translator, -4, "KeyCodeR", ForbidTagManager.EForbidTagType.KeyCodeR);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ForbidTagManager.EForbidTagType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidTagType(L, (ForbidTagManager.EForbidTagType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidTagType(L, ForbidTagManager.EForbidTagType.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Test1"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidTagType(L, ForbidTagManager.EForbidTagType.Test1);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "KeyCodeQ"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidTagType(L, ForbidTagManager.EForbidTagType.KeyCodeQ);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "KeyCodeE"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidTagType(L, ForbidTagManager.EForbidTagType.KeyCodeE);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "KeyCodeR"))
			{
				objectTranslator.PushLensFrameworkManagersForbidTagManagerEForbidTagType(L, ForbidTagManager.EForbidTagType.KeyCodeR);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Framework.Managers.ForbidTagManager.EForbidTagType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Framework.Managers.ForbidTagManager.EForbidTagType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

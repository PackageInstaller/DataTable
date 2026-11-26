using System;
using Lens.Framework.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityEPlatformWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EPlatform), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EPlatform), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EPlatform), L, null, 7, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", EPlatform.None);
		Utils.RegisterObject(L, translator, -4, "Standalone", EPlatform.Standalone);
		Utils.RegisterObject(L, translator, -4, "Android", EPlatform.Android);
		Utils.RegisterObject(L, translator, -4, "iOS", EPlatform.iOS);
		Utils.RegisterObject(L, translator, -4, "PS5", EPlatform.PS5);
		Utils.RegisterObject(L, translator, -4, "Mobile", EPlatform.Mobile);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EPlatform), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensFrameworkUtilityEPlatform(L, (EPlatform)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushLensFrameworkUtilityEPlatform(L, EPlatform.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Standalone"))
			{
				objectTranslator.PushLensFrameworkUtilityEPlatform(L, EPlatform.Standalone);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Android"))
			{
				objectTranslator.PushLensFrameworkUtilityEPlatform(L, EPlatform.Android);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "iOS"))
			{
				objectTranslator.PushLensFrameworkUtilityEPlatform(L, EPlatform.iOS);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "PS5"))
			{
				objectTranslator.PushLensFrameworkUtilityEPlatform(L, EPlatform.PS5);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Mobile"))
			{
				objectTranslator.PushLensFrameworkUtilityEPlatform(L, EPlatform.Mobile);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Framework.Utility.EPlatform!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Framework.Utility.EPlatform! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

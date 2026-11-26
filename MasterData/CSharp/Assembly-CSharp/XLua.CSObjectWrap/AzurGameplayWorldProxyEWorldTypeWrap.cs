using System;
using Azur.Gameplay.World.Proxy;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayWorldProxyEWorldTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EWorldType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EWorldType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EWorldType), L, null, 28, 0, 0);
		Utils.RegisterEnumType(L, typeof(EWorldType));
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EWorldType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayWorldProxyEWorldType(L, (EWorldType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			try
			{
				objectTranslator.TranslateToEnumToTop(L, typeof(EWorldType), 1);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "cast to " + typeof(EWorldType)?.ToString() + " exception:" + ex);
			}
			break;
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.World.Proxy.EWorldType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

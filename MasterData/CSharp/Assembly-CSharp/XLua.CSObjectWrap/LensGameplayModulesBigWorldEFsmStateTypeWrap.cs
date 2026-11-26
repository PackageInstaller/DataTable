using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEFsmStateTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EFsmStateType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EFsmStateType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EFsmStateType), L, null, 151, 0, 0);
		Utils.RegisterEnumType(L, typeof(EFsmStateType));
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EFsmStateType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldEFsmStateType(L, (EFsmStateType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			try
			{
				objectTranslator.TranslateToEnumToTop(L, typeof(EFsmStateType), 1);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "cast to " + typeof(EFsmStateType)?.ToString() + " exception:" + ex);
			}
			break;
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.EFsmStateType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

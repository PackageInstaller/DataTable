using System;
using Azur.Gameplay.FunctionModuleForbid;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayFunctionModuleForbidEForbidModuleTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EForbidModuleType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EForbidModuleType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EForbidModuleType), L, null, 27, 0, 0);
		Utils.RegisterEnumType(L, typeof(EForbidModuleType));
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EForbidModuleType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayFunctionModuleForbidEForbidModuleType(L, (EForbidModuleType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			try
			{
				objectTranslator.TranslateToEnumToTop(L, typeof(EForbidModuleType), 1);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "cast to " + typeof(EForbidModuleType)?.ToString() + " exception:" + ex);
			}
			break;
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.FunctionModuleForbid.EForbidModuleType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

using System;
using Azur.Gameplay.World.Proxy;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayWorldProxyETranslateLoadingTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ETranslateLoadingType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ETranslateLoadingType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ETranslateLoadingType), L, null, 8, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Default", ETranslateLoadingType.Default);
		Utils.RegisterObject(L, translator, -4, "UIShow", ETranslateLoadingType.UIShow);
		Utils.RegisterObject(L, translator, -4, "UIBlack", ETranslateLoadingType.UIBlack);
		Utils.RegisterObject(L, translator, -4, "UIWhiteshow", ETranslateLoadingType.UIWhiteshow);
		Utils.RegisterObject(L, translator, -4, "NearNoBlack", ETranslateLoadingType.NearNoBlack);
		Utils.RegisterObject(L, translator, -4, "NewEffectTest", ETranslateLoadingType.NewEffectTest);
		Utils.RegisterObject(L, translator, -4, "BlackScreenTransfer", ETranslateLoadingType.BlackScreenTransfer);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ETranslateLoadingType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, (ETranslateLoadingType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Default"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.Default);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UIShow"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.UIShow);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UIBlack"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.UIBlack);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UIWhiteshow"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.UIWhiteshow);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "NearNoBlack"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.NearNoBlack);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "NewEffectTest"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.NewEffectTest);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "BlackScreenTransfer"))
			{
				objectTranslator.PushAzurGameplayWorldProxyETranslateLoadingType(L, ETranslateLoadingType.BlackScreenTransfer);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.World.Proxy.ETranslateLoadingType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.World.Proxy.ETranslateLoadingType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

using System;
using Azur.Gameplay.GameEvent;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayGameEventEMainCityLeftHudFocusEventWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EMainCityLeftHudFocusEvent), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EMainCityLeftHudFocusEvent), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EMainCityLeftHudFocusEvent), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", EMainCityLeftHudFocusEvent.None);
		Utils.RegisterObject(L, translator, -4, "OnFocus", EMainCityLeftHudFocusEvent.OnFocus);
		Utils.RegisterObject(L, translator, -4, "OnUnFocus", EMainCityLeftHudFocusEvent.OnUnFocus);
		Utils.RegisterObject(L, translator, -4, "Active", EMainCityLeftHudFocusEvent.Active);
		Utils.RegisterObject(L, translator, -4, "DeActive", EMainCityLeftHudFocusEvent.DeActive);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EMainCityLeftHudFocusEvent), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(L, (EMainCityLeftHudFocusEvent)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(L, EMainCityLeftHudFocusEvent.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "OnFocus"))
			{
				objectTranslator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(L, EMainCityLeftHudFocusEvent.OnFocus);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "OnUnFocus"))
			{
				objectTranslator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(L, EMainCityLeftHudFocusEvent.OnUnFocus);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Active"))
			{
				objectTranslator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(L, EMainCityLeftHudFocusEvent.Active);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "DeActive"))
			{
				objectTranslator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(L, EMainCityLeftHudFocusEvent.DeActive);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

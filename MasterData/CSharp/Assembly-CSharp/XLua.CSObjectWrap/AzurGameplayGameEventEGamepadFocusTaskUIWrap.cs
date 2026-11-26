using System;
using Azur.Gameplay.GameEvent;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayGameEventEGamepadFocusTaskUIWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EGamepadFocusTaskUI), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EGamepadFocusTaskUI), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EGamepadFocusTaskUI), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Task", EGamepadFocusTaskUI.Task);
		Utils.RegisterObject(L, translator, -4, "Achieve", EGamepadFocusTaskUI.Achieve);
		Utils.RegisterObject(L, translator, -4, "Journey", EGamepadFocusTaskUI.Journey);
		Utils.RegisterObject(L, translator, -4, "Wish", EGamepadFocusTaskUI.Wish);
		Utils.RegisterObject(L, translator, -4, "Max", EGamepadFocusTaskUI.Max);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EGamepadFocusTaskUI), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayGameEventEGamepadFocusTaskUI(L, (EGamepadFocusTaskUI)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Task"))
			{
				objectTranslator.PushAzurGameplayGameEventEGamepadFocusTaskUI(L, EGamepadFocusTaskUI.Task);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Achieve"))
			{
				objectTranslator.PushAzurGameplayGameEventEGamepadFocusTaskUI(L, EGamepadFocusTaskUI.Achieve);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Journey"))
			{
				objectTranslator.PushAzurGameplayGameEventEGamepadFocusTaskUI(L, EGamepadFocusTaskUI.Journey);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Wish"))
			{
				objectTranslator.PushAzurGameplayGameEventEGamepadFocusTaskUI(L, EGamepadFocusTaskUI.Wish);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Max"))
			{
				objectTranslator.PushAzurGameplayGameEventEGamepadFocusTaskUI(L, EGamepadFocusTaskUI.Max);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

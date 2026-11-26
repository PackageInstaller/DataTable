using System;
using Lens.Gameplay.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersEventFlymsgWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EventFlymsg), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EventFlymsg), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EventFlymsg), L, null, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "EAllEndFlymsg", EventFlymsg.EAllEndFlymsg);
		Utils.RegisterObject(L, translator, -4, "ECancelledFlymsg", EventFlymsg.ECancelledFlymsg);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EventFlymsg), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayManagersEventFlymsg(L, (EventFlymsg)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "EAllEndFlymsg"))
			{
				objectTranslator.PushLensGameplayManagersEventFlymsg(L, EventFlymsg.EAllEndFlymsg);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ECancelledFlymsg"))
			{
				objectTranslator.PushLensGameplayManagersEventFlymsg(L, EventFlymsg.ECancelledFlymsg);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Managers.EventFlymsg!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Managers.EventFlymsg! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIEDayStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EDayState), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EDayState), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EDayState), L, null, 4, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Lock", EDayState.Lock);
		Utils.RegisterObject(L, translator, -4, "UnLock", EDayState.UnLock);
		Utils.RegisterObject(L, translator, -4, "Complete", EDayState.Complete);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EDayState), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayUIEDayState(L, (EDayState)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Lock"))
			{
				objectTranslator.PushLensGameplayUIEDayState(L, EDayState.Lock);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UnLock"))
			{
				objectTranslator.PushLensGameplayUIEDayState(L, EDayState.UnLock);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Complete"))
			{
				objectTranslator.PushLensGameplayUIEDayState(L, EDayState.Complete);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.UI.EDayState!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.UI.EDayState! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

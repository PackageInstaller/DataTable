using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEPetCatchEventWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EPetCatchEvent), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EPetCatchEvent), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EPetCatchEvent), L, null, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "CatchBallChange", EPetCatchEvent.CatchBallChange);
		Utils.RegisterObject(L, translator, -4, "CatchBallChangeRealTime", EPetCatchEvent.CatchBallChangeRealTime);
		Utils.RegisterObject(L, translator, -4, "EnterRealTimeCatch", EPetCatchEvent.EnterRealTimeCatch);
		Utils.RegisterObject(L, translator, -4, "ExitRealTimeCatch", EPetCatchEvent.ExitRealTimeCatch);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EPetCatchEvent), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesBigWorldEPetCatchEvent(L, (EPetCatchEvent)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "CatchBallChange"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEPetCatchEvent(L, EPetCatchEvent.CatchBallChange);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "CatchBallChangeRealTime"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEPetCatchEvent(L, EPetCatchEvent.CatchBallChangeRealTime);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "EnterRealTimeCatch"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEPetCatchEvent(L, EPetCatchEvent.EnterRealTimeCatch);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ExitRealTimeCatch"))
			{
				objectTranslator.PushLensGameplayModulesBigWorldEPetCatchEvent(L, EPetCatchEvent.ExitRealTimeCatch);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

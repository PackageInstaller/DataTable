using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIETargetStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ETargetState), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ETargetState), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ETargetState), L, null, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Lock", ETargetState.Lock);
		Utils.RegisterObject(L, translator, -4, "Progressing", ETargetState.Progressing);
		Utils.RegisterObject(L, translator, -4, "Rewarding", ETargetState.Rewarding);
		Utils.RegisterObject(L, translator, -4, "Rewarded", ETargetState.Rewarded);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ETargetState), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayUIETargetState(L, (ETargetState)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Lock"))
			{
				objectTranslator.PushLensGameplayUIETargetState(L, ETargetState.Lock);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Progressing"))
			{
				objectTranslator.PushLensGameplayUIETargetState(L, ETargetState.Progressing);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Rewarding"))
			{
				objectTranslator.PushLensGameplayUIETargetState(L, ETargetState.Rewarding);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Rewarded"))
			{
				objectTranslator.PushLensGameplayUIETargetState(L, ETargetState.Rewarded);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.UI.ETargetState!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.UI.ETargetState! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

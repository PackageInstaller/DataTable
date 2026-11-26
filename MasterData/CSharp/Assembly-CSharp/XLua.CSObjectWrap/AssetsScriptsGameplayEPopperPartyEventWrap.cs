using System;
using Assets.Scripts.Gameplay;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AssetsScriptsGameplayEPopperPartyEventWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(EPopperPartyEvent), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(EPopperPartyEvent), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(EPopperPartyEvent), L, null, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "PopperPartyClickEsc", EPopperPartyEvent.PopperPartyClickEsc);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(EPopperPartyEvent), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAssetsScriptsGameplayEPopperPartyEvent(L, (EPopperPartyEvent)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "PopperPartyClickEsc"))
			{
				objectTranslator.PushAssetsScriptsGameplayEPopperPartyEvent(L, EPopperPartyEvent.PopperPartyClickEsc);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Assets.Scripts.Gameplay.EPopperPartyEvent!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Assets.Scripts.Gameplay.EPopperPartyEvent! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

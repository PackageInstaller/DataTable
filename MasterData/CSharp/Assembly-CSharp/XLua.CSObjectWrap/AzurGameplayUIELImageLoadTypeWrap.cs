using System;
using Azur.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIELImageLoadTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(ELImageLoadType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(ELImageLoadType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(ELImageLoadType), L, null, 4, 0, 0);
		Utils.RegisterObject(L, translator, -4, "None", ELImageLoadType.None);
		Utils.RegisterObject(L, translator, -4, "ForceSync", ELImageLoadType.ForceSync);
		Utils.RegisterObject(L, translator, -4, "ForceAsync", ELImageLoadType.ForceAsync);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(ELImageLoadType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushAzurGameplayUIELImageLoadType(L, (ELImageLoadType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "None"))
			{
				objectTranslator.PushAzurGameplayUIELImageLoadType(L, ELImageLoadType.None);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ForceSync"))
			{
				objectTranslator.PushAzurGameplayUIELImageLoadType(L, ELImageLoadType.ForceSync);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "ForceAsync"))
			{
				objectTranslator.PushAzurGameplayUIELImageLoadType(L, ELImageLoadType.ForceAsync);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Azur.Gameplay.UI.ELImageLoadType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Azur.Gameplay.UI.ELImageLoadType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

using System;
using Lens.Gameplay.Modules.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurWorldAreaEventDefineWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(WorldAreaEventDefine), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(WorldAreaEventDefine), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(WorldAreaEventDefine), L, null, 5, 0, 0);
		Utils.RegisterObject(L, translator, -4, "AreaChanged", WorldAreaEventDefine.AreaChanged);
		Utils.RegisterObject(L, translator, -4, "MapAreaChanged", WorldAreaEventDefine.MapAreaChanged);
		Utils.RegisterObject(L, translator, -4, "SubAreaChanged", WorldAreaEventDefine.SubAreaChanged);
		Utils.RegisterObject(L, translator, -4, "SceneChanged", WorldAreaEventDefine.SceneChanged);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(WorldAreaEventDefine), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushLensGameplayModulesAzurWorldAreaEventDefine(L, (WorldAreaEventDefine)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "AreaChanged"))
			{
				objectTranslator.PushLensGameplayModulesAzurWorldAreaEventDefine(L, WorldAreaEventDefine.AreaChanged);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "MapAreaChanged"))
			{
				objectTranslator.PushLensGameplayModulesAzurWorldAreaEventDefine(L, WorldAreaEventDefine.MapAreaChanged);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SubAreaChanged"))
			{
				objectTranslator.PushLensGameplayModulesAzurWorldAreaEventDefine(L, WorldAreaEventDefine.SubAreaChanged);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SceneChanged"))
			{
				objectTranslator.PushLensGameplayModulesAzurWorldAreaEventDefine(L, WorldAreaEventDefine.SceneChanged);
				break;
			}
			return Lua.luaL_error(L, "invalid string for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine!");
		default:
			return Lua.luaL_error(L, "invalid lua type for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

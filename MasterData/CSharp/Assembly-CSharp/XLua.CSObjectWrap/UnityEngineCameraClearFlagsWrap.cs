using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineCameraClearFlagsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(CameraClearFlags), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(CameraClearFlags), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(CameraClearFlags), L, null, 6, 0, 0);
		Utils.RegisterObject(L, translator, -4, "Skybox", CameraClearFlags.Skybox);
		Utils.RegisterObject(L, translator, -4, "Color", CameraClearFlags.Color);
		Utils.RegisterObject(L, translator, -4, "SolidColor", CameraClearFlags.Color);
		Utils.RegisterObject(L, translator, -4, "Depth", CameraClearFlags.Depth);
		Utils.RegisterObject(L, translator, -4, "Nothing", CameraClearFlags.Nothing);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(CameraClearFlags), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushUnityEngineCameraClearFlags(L, (CameraClearFlags)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "Skybox"))
			{
				objectTranslator.PushUnityEngineCameraClearFlags(L, CameraClearFlags.Skybox);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Color"))
			{
				objectTranslator.PushUnityEngineCameraClearFlags(L, CameraClearFlags.Color);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "SolidColor"))
			{
				objectTranslator.PushUnityEngineCameraClearFlags(L, CameraClearFlags.Color);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Depth"))
			{
				objectTranslator.PushUnityEngineCameraClearFlags(L, CameraClearFlags.Depth);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "Nothing"))
			{
				objectTranslator.PushUnityEngineCameraClearFlags(L, CameraClearFlags.Nothing);
				break;
			}
			return Lua.luaL_error(L, "invalid string for UnityEngine.CameraClearFlags!");
		default:
			return Lua.luaL_error(L, "invalid lua type for UnityEngine.CameraClearFlags! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

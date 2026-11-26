using System;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRenderingAzurCameraSourceTypeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Utils.BeginObjectRegister(typeof(CameraSourceType), L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeof(CameraSourceType), L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeof(CameraSourceType), L, null, 4, 0, 0);
		Utils.RegisterObject(L, translator, -4, "UsePipelineSettings", CameraSourceType.UsePipelineSettings);
		Utils.RegisterObject(L, translator, -4, "UseSceneSettings", CameraSourceType.UseSceneSettings);
		Utils.RegisterObject(L, translator, -4, "UseCustomSettings", CameraSourceType.UseCustomSettings);
		Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
		Utils.EndClassRegister(typeof(CameraSourceType), L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CastFrom(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		LuaTypes luaTypes = LuaRef.lua_type(L, 1);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TNUMBER:
			objectTranslator.PushUnityEngineRenderingAzurCameraSourceType(L, (CameraSourceType)LuaRef.xlua_tointeger(L, 1));
			break;
		case LuaTypes.LUA_TSTRING:
			if (Lua.xlua_is_eq_str(L, 1, "UsePipelineSettings"))
			{
				objectTranslator.PushUnityEngineRenderingAzurCameraSourceType(L, CameraSourceType.UsePipelineSettings);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UseSceneSettings"))
			{
				objectTranslator.PushUnityEngineRenderingAzurCameraSourceType(L, CameraSourceType.UseSceneSettings);
				break;
			}
			if (Lua.xlua_is_eq_str(L, 1, "UseCustomSettings"))
			{
				objectTranslator.PushUnityEngineRenderingAzurCameraSourceType(L, CameraSourceType.UseCustomSettings);
				break;
			}
			return Lua.luaL_error(L, "invalid string for UnityEngine.Rendering.Azur.CameraSourceType!");
		default:
			return Lua.luaL_error(L, "invalid lua type for UnityEngine.Rendering.Azur.CameraSourceType! Expect number or string, got + " + luaTypes);
		}
		return 1;
	}
}

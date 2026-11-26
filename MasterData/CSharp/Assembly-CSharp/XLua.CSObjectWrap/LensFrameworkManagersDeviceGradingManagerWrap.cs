using System;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersDeviceGradingManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DeviceGradingManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 12, 6, 1);
		Utils.RegisterFunc(L, -4, "SetQualityLevel", _m_SetQualityLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsRetileParamsAvailable", _m_IsRetileParamsAvailable_xlua_st_);
		Utils.RegisterFunc(L, -4, "ApplyQualityRetileParams", _m_ApplyQualityRetileParams_xlua_st_);
		Utils.RegisterFunc(L, -4, "ApplyQualityRenderParams", _m_ApplyQualityRenderParams_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshQualityRender", _m_RefreshQualityRender_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetQualityValue", _m_GetQualityValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetQualityValue", _m_SetQualityValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateSceneSpecificQuality", _m_UpdateSceneSpecificQuality_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogCurQualityInfo", _m_LogCurQualityInfo_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "g_QualityRenderConfigPath", "Scene/Common/ast_scene_render_quality.asset");
		Utils.RegisterFunc(L, -2, "deviceGrade", _g_get_deviceGrade);
		Utils.RegisterFunc(L, -2, "deviceScore", _g_get_deviceScore);
		Utils.RegisterFunc(L, -2, "PipelineQuality", _g_get_PipelineQuality);
		Utils.RegisterFunc(L, -2, "m_configPath", _g_get_m_configPath);
		Utils.RegisterFunc(L, -2, "m_qualityConfigPath", _g_get_m_qualityConfigPath);
		Utils.RegisterFunc(L, -2, "GraphicsQualityLevel", _g_get_GraphicsQualityLevel);
		Utils.RegisterFunc(L, -1, "GraphicsQualityLevel", _s_set_GraphicsQualityLevel);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				DeviceGradingManager o = new DeviceGradingManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.DeviceGradingManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DeviceGradingManager deviceGradingManager = (DeviceGradingManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<DeviceGradingManager>.Options>(L, 2))
			{
				Singleton<DeviceGradingManager>.Options options = (Singleton<DeviceGradingManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<DeviceGradingManager>.Options));
				deviceGradingManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				deviceGradingManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.DeviceGradingManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetQualityLevel_xlua_st_(IntPtr L)
	{
		try
		{
			DeviceGradingManager.SetQualityLevel(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRetileParamsAvailable_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = DeviceGradingManager.IsRetileParamsAvailable(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyQualityRetileParams_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = DeviceGradingManager.ApplyQualityRetileParams(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyQualityRenderParams_xlua_st_(IntPtr L)
	{
		try
		{
			DeviceGradingManager.ApplyQualityRenderParams(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshQualityRender_xlua_st_(IntPtr L)
	{
		try
		{
			DeviceGradingManager.RefreshQualityRender(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetQualityValue_xlua_st_(IntPtr L)
	{
		try
		{
			string qualityValue = DeviceGradingManager.GetQualityValue(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, qualityValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetQualityValue_xlua_st_(IntPtr L)
	{
		try
		{
			string key = Lua.lua_tostring(L, 1);
			string value = Lua.lua_tostring(L, 2);
			DeviceGradingManager.SetQualityValue(key, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateSceneSpecificQuality_xlua_st_(IntPtr L)
	{
		try
		{
			DeviceGradingManager.UpdateSceneSpecificQuality();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogCurQualityInfo_xlua_st_(IntPtr L)
	{
		try
		{
			DeviceGradingManager.LogCurQualityInfo();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deviceGrade(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, DeviceGradingManager.deviceGrade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deviceScore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, DeviceGradingManager.deviceScore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PipelineQuality(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, DeviceGradingManager.PipelineQuality);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_configPath(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, DeviceGradingManager.ConfigPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_qualityConfigPath(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, DeviceGradingManager.QualityConfigPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GraphicsQualityLevel(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, DeviceGradingManager.GraphicsQualityLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GraphicsQualityLevel(IntPtr L)
	{
		try
		{
			DeviceGradingManager.GraphicsQualityLevel = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

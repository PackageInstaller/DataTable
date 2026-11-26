using System;
using Lens.Gameplay.Internal;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRenderingAzurRealWeatherControllerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RealWeatherController);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 28, 23);
		Utils.RegisterFunc(L, -3, "SetWeather", _m_SetWeather);
		Utils.RegisterFunc(L, -3, "WeatherModuleResetTheme", _m_WeatherModuleResetTheme);
		Utils.RegisterFunc(L, -3, "Tick", _m_Tick);
		Utils.RegisterFunc(L, -3, "TickWeatherTime", _m_TickWeatherTime);
		Utils.RegisterFunc(L, -3, "TickWeatherModules", _m_TickWeatherModules);
		Utils.RegisterFunc(L, -3, "AddModule", _m_AddModule);
		Utils.RegisterFunc(L, -3, "RemoveModule", _m_RemoveModule);
		Utils.RegisterFunc(L, -3, "SetTime", _m_SetTime);
		Utils.RegisterFunc(L, -2, "curWeatherName", _g_get_curWeatherName);
		Utils.RegisterFunc(L, -2, "lastWeatherName", _g_get_lastWeatherName);
		Utils.RegisterFunc(L, -2, "autoUpdate", _g_get_autoUpdate);
		Utils.RegisterFunc(L, -2, "lerpPercent", _g_get_lerpPercent);
		Utils.RegisterFunc(L, -2, "StackTop", _g_get_StackTop);
		Utils.RegisterFunc(L, -2, "AnimTime", _g_get_AnimTime);
		Utils.RegisterFunc(L, -2, "Active", _g_get_Active);
		Utils.RegisterFunc(L, -2, "ThemeCount", _g_get_ThemeCount);
		Utils.RegisterFunc(L, -2, "AllThemeNames", _g_get_AllThemeNames);
		Utils.RegisterFunc(L, -2, "AllWeatherModules", _g_get_AllWeatherModules);
		Utils.RegisterFunc(L, -2, "groupType", _g_get_groupType);
		Utils.RegisterFunc(L, -2, "sceneType", _g_get_sceneType);
		Utils.RegisterFunc(L, -2, "WeatherSettings", _g_get_WeatherSettings);
		Utils.RegisterFunc(L, -2, "ModuleUpdateBatchIndex", _g_get_ModuleUpdateBatchIndex);
		Utils.RegisterFunc(L, -2, "timeOfDay", _g_get_timeOfDay);
		Utils.RegisterFunc(L, -2, "seasonOfYear", _g_get_seasonOfYear);
		Utils.RegisterFunc(L, -2, "canUpdate", _g_get_canUpdate);
		Utils.RegisterFunc(L, -2, "timeTick", _g_get_timeTick);
		Utils.RegisterFunc(L, -2, "todUpdateInterval", _g_get_todUpdateInterval);
		Utils.RegisterFunc(L, -2, "timeOfDaySec", _g_get_timeOfDaySec);
		Utils.RegisterFunc(L, -2, "timeTickCoeff", _g_get_timeTickCoeff);
		Utils.RegisterFunc(L, -2, "seasonTick", _g_get_seasonTick);
		Utils.RegisterFunc(L, -2, "time", _g_get_time);
		Utils.RegisterFunc(L, -2, "season", _g_get_season);
		Utils.RegisterFunc(L, -2, "isReverseTime", _g_get_isReverseTime);
		Utils.RegisterFunc(L, -2, "isReverseSeason", _g_get_isReverseSeason);
		Utils.RegisterFunc(L, -2, "cameraTriggerFadeSpd", _g_get_cameraTriggerFadeSpd);
		Utils.RegisterFunc(L, -2, "weatherTrigger", _g_get_weatherTrigger);
		Utils.RegisterFunc(L, -1, "curWeatherName", _s_set_curWeatherName);
		Utils.RegisterFunc(L, -1, "lastWeatherName", _s_set_lastWeatherName);
		Utils.RegisterFunc(L, -1, "autoUpdate", _s_set_autoUpdate);
		Utils.RegisterFunc(L, -1, "lerpPercent", _s_set_lerpPercent);
		Utils.RegisterFunc(L, -1, "StackTop", _s_set_StackTop);
		Utils.RegisterFunc(L, -1, "groupType", _s_set_groupType);
		Utils.RegisterFunc(L, -1, "sceneType", _s_set_sceneType);
		Utils.RegisterFunc(L, -1, "WeatherSettings", _s_set_WeatherSettings);
		Utils.RegisterFunc(L, -1, "ModuleUpdateBatchIndex", _s_set_ModuleUpdateBatchIndex);
		Utils.RegisterFunc(L, -1, "timeOfDay", _s_set_timeOfDay);
		Utils.RegisterFunc(L, -1, "seasonOfYear", _s_set_seasonOfYear);
		Utils.RegisterFunc(L, -1, "canUpdate", _s_set_canUpdate);
		Utils.RegisterFunc(L, -1, "timeTick", _s_set_timeTick);
		Utils.RegisterFunc(L, -1, "todUpdateInterval", _s_set_todUpdateInterval);
		Utils.RegisterFunc(L, -1, "timeOfDaySec", _s_set_timeOfDaySec);
		Utils.RegisterFunc(L, -1, "timeTickCoeff", _s_set_timeTickCoeff);
		Utils.RegisterFunc(L, -1, "seasonTick", _s_set_seasonTick);
		Utils.RegisterFunc(L, -1, "time", _s_set_time);
		Utils.RegisterFunc(L, -1, "season", _s_set_season);
		Utils.RegisterFunc(L, -1, "isReverseTime", _s_set_isReverseTime);
		Utils.RegisterFunc(L, -1, "isReverseSeason", _s_set_isReverseSeason);
		Utils.RegisterFunc(L, -1, "cameraTriggerFadeSpd", _s_set_cameraTriggerFadeSpd);
		Utils.RegisterFunc(L, -1, "weatherTrigger", _s_set_weatherTrigger);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 2, 2);
		Utils.RegisterFunc(L, -4, "GetCurrentThemeIndex", _m_GetCurrentThemeIndex_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "k_MaxTimeOfDay", 2400f);
		Utils.RegisterObject(L, translator, -4, "k_MaxSeasonTime", 4f);
		Utils.RegisterObject(L, translator, -4, "k_TODCoeff", 36f);
		Utils.RegisterObject(L, translator, -4, "k_GlobalTheme", "Global");
		Utils.RegisterFunc(L, -2, "DisableWeatherMotion", _g_get_DisableWeatherMotion);
		Utils.RegisterFunc(L, -2, "DisableRenderElements", _g_get_DisableRenderElements);
		Utils.RegisterFunc(L, -1, "DisableWeatherMotion", _s_set_DisableWeatherMotion);
		Utils.RegisterFunc(L, -1, "DisableRenderElements", _s_set_DisableRenderElements);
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
				RealWeatherController o = new RealWeatherController();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeatherController constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeather(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string themeName = Lua.lua_tostring(L, 2);
			realWeatherController.SetWeather(themeName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WeatherModuleResetTheme(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				realWeatherController.WeatherModuleResetTheme(deltaTime);
				return 0;
			}
			if (num == 1)
			{
				realWeatherController.WeatherModuleResetTheme();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeatherController.WeatherModuleResetTheme!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Tick(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				bool force = LuaRef.lua_toboolean(L, 3);
				realWeatherController.Tick(deltaTime, force);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float deltaTime2 = (float)LuaRef.lua_tonumber(L, 2);
				realWeatherController.Tick(deltaTime2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeatherController.Tick!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickWeatherTime(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			realWeatherController.TickWeatherTime(deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickWeatherModules(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			realWeatherController.TickWeatherModules(deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			WeatherBaseModule module = (WeatherBaseModule)objectTranslator.GetObject(L, 2, typeof(WeatherBaseModule));
			realWeatherController.AddModule(module);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			WeatherBaseModule module = (WeatherBaseModule)objectTranslator.GetObject(L, 2, typeof(WeatherBaseModule));
			realWeatherController.RemoveModule(module);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentThemeIndex_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EWeatherGroup v);
			string themeName = Lua.lua_tostring(L, 2);
			int currentThemeIndex = RealWeatherController.GetCurrentThemeIndex(v, themeName);
			LuaRef.xlua_pushinteger(L, currentThemeIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTime(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float time = (float)LuaRef.lua_tonumber(L, 2);
				float timeTick = (float)LuaRef.lua_tonumber(L, 3);
				realWeatherController.SetTime(time, timeTick);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float time2 = (float)LuaRef.lua_tonumber(L, 2);
				realWeatherController.SetTime(time2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeatherController.SetTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curWeatherName(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, realWeatherController.curWeatherName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastWeatherName(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, realWeatherController.lastWeatherName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoUpdate(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, realWeatherController.autoUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lerpPercent(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.lerpPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StackTop(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, realWeatherController.StackTop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AnimTime(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.AnimTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Active(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, realWeatherController.Active);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ThemeCount(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, realWeatherController.ThemeCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AllThemeNames(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.AllThemeNames);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AllWeatherModules(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.AllWeatherModules);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DisableWeatherMotion(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, RealWeatherController.DisableWeatherMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DisableRenderElements(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, RealWeatherController.DisableRenderElements);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groupType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.groupType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sceneType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.sceneType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WeatherSettings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.WeatherSettings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ModuleUpdateBatchIndex(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, realWeatherController.ModuleUpdateBatchIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeOfDay(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.timeOfDay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_seasonOfYear(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.seasonOfYear);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canUpdate(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, realWeatherController.canUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeTick(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.timeTick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_todUpdateInterval(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.todUpdateInterval);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeOfDaySec(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.timeOfDaySec);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeTickCoeff(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.timeTickCoeff);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_seasonTick(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.seasonTick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_time(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.time);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_season(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.season);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isReverseTime(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, realWeatherController.isReverseTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isReverseSeason(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, realWeatherController.isReverseSeason);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraTriggerFadeSpd(IntPtr L)
	{
		try
		{
			RealWeatherController realWeatherController = (RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, realWeatherController.cameraTriggerFadeSpd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weatherTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, realWeatherController.weatherTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_curWeatherName(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).curWeatherName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastWeatherName(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastWeatherName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoUpdate(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoUpdate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lerpPercent(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lerpPercent = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_StackTop(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StackTop = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DisableWeatherMotion(IntPtr L)
	{
		try
		{
			RealWeatherController.DisableWeatherMotion = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DisableRenderElements(IntPtr L)
	{
		try
		{
			RealWeatherController.DisableRenderElements = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groupType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EWeatherGroup v);
			realWeatherController.groupType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sceneType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController realWeatherController = (RealWeatherController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PipelineAssetConstant.SceneType v);
			realWeatherController.sceneType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_WeatherSettings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RealWeatherController)objectTranslator.FastGetCSObj(L, 1)).WeatherSettings = (AzurWeatherSettings)objectTranslator.GetObject(L, 2, typeof(AzurWeatherSettings));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ModuleUpdateBatchIndex(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ModuleUpdateBatchIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeOfDay(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeOfDay = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_seasonOfYear(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).seasonOfYear = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_canUpdate(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).canUpdate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeTick(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeTick = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_todUpdateInterval(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).todUpdateInterval = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeOfDaySec(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeOfDaySec = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeTickCoeff(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeTickCoeff = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_seasonTick(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).seasonTick = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_time(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RealWeatherController)objectTranslator.FastGetCSObj(L, 1)).time = (WeatherTimes)objectTranslator.GetObject(L, 2, typeof(WeatherTimes));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_season(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RealWeatherController)objectTranslator.FastGetCSObj(L, 1)).season = (WeatherSeason)objectTranslator.GetObject(L, 2, typeof(WeatherSeason));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isReverseTime(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isReverseTime = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isReverseSeason(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isReverseSeason = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cameraTriggerFadeSpd(IntPtr L)
	{
		try
		{
			((RealWeatherController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cameraTriggerFadeSpd = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_weatherTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((RealWeatherController)objectTranslator.FastGetCSObj(L, 1)).weatherTrigger = (WeatherTrigger)objectTranslator.GetObject(L, 2, typeof(WeatherTrigger));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

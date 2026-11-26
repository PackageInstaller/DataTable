using System;
using System.Collections.Generic;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRenderingAzurRealWeatherWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RealWeather);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 34, 1, 0);
		Utils.RegisterFunc(L, -4, "getCurrentWeatherController", _m_getCurrentWeatherController_xlua_st_);
		Utils.RegisterFunc(L, -4, "Change", _m_Change_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeByGroup", _m_SetTimeByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeTickByGroup", _m_SetTimeTickByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWeatherControllerByGroup", _m_GetWeatherControllerByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "Register", _m_Register_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegister", _m_UnRegister_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForceFreshCurWeather", _m_ForceFreshCurWeather_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTime", _m_SetTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeTick", _m_SetTimeTick_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTimeTick", _m_GetTimeTick_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTimeOfDay", _m_GetTimeOfDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDayOrNight", _m_GetDayOrNight_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWeatherList", _m_GetWeatherList_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWeather", _m_SetWeather_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurWeather", _m_GetCurWeather_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurWeatherName", _m_GetCurWeatherName_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWeatherByGroup", _m_SetWeatherByGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUpdate", _m_SetUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAnimTime", _m_GetAnimTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeWeather", _m_ChangeWeather_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeWeatherVolume", _m_ChangeWeatherVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeTickVolume", _m_ChangeTickVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeTimeVolume", _m_ChangeTimeVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWeatherWind", _m_GetWeatherWind_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeCameraTiggerFadeSpd", _m_ChangeCameraTiggerFadeSpd_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPower", _m_SetPower_xlua_st_);
		Utils.RegisterFunc(L, -4, "StorySetUpdateBatch", _m_StorySetUpdateBatch_xlua_st_);
		Utils.RegisterFunc(L, -4, "UISetUpdateBatchEnable", _m_UISetUpdateBatchEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "UISetUpdateBatchDisable", _m_UISetUpdateBatchDisable_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUpdateBatchEnable", _m_SetUpdateBatchEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshUpdateBatch", _m_RefreshUpdateBatch_xlua_st_);
		Utils.RegisterFunc(L, -4, "MarkWeatherDirty", _m_MarkWeatherDirty_xlua_st_);
		Utils.RegisterFunc(L, -2, "IsWeatherActive", _g_get_IsWeatherActive);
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
				RealWeather o = new RealWeather();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeather constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurrentWeatherController_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
			objectTranslator.Push(L, currentWeatherController);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Change_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EWeatherType v);
			RealWeather.Change(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			float timeOfDay = (float)LuaRef.lua_tonumber(L, 1);
			objectTranslator.Get(L, 2, out EWeatherGroup v);
			RealWeather.SetTimeByGroup(timeOfDay, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeTickByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			float tick = (float)LuaRef.lua_tonumber(L, 1);
			objectTranslator.Get(L, 2, out EWeatherGroup v);
			RealWeather.SetTimeTickByGroup(tick, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeatherControllerByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EWeatherGroup v);
			RealWeatherController weatherControllerByGroup = RealWeather.GetWeatherControllerByGroup(v);
			objectTranslator.Push(L, weatherControllerByGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Register_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController controller = (RealWeatherController)objectTranslator.GetObject(L, 1, typeof(RealWeatherController));
			objectTranslator.Get(L, 2, out EWeatherGroup v);
			RealWeather.Register(controller, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegister_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController controller = (RealWeatherController)objectTranslator.GetObject(L, 1, typeof(RealWeatherController));
			objectTranslator.Get(L, 2, out EWeatherGroup v);
			RealWeather.UnRegister(controller, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceFreshCurWeather_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.ForceFreshCurWeather();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTime_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.SetTime((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeTick_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.SetTimeTick((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimeTick_xlua_st_(IntPtr L)
	{
		try
		{
			float timeTick = RealWeather.GetTimeTick();
			LuaRef.lua_pushnumber(L, timeTick);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimeOfDay_xlua_st_(IntPtr L)
	{
		try
		{
			float timeOfDay = RealWeather.GetTimeOfDay();
			LuaRef.lua_pushnumber(L, timeOfDay);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDayOrNight_xlua_st_(IntPtr L)
	{
		try
		{
			bool dayOrNight = RealWeather.GetDayOrNight(out var IsDayOrNight);
			LuaRef.lua_pushboolean(L, dayOrNight);
			LuaRef.lua_pushboolean(L, IsDayOrNight);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeatherList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> weatherList = RealWeather.GetWeatherList();
			objectTranslator.Push(L, weatherList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeather_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				RealWeather.SetWeather(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				RealWeather.SetWeather(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeather.SetWeather!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurWeather_xlua_st_(IntPtr L)
	{
		try
		{
			int curWeather = RealWeather.GetCurWeather();
			LuaRef.xlua_pushinteger(L, curWeather);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurWeatherName_xlua_st_(IntPtr L)
	{
		try
		{
			string curWeatherName = RealWeather.GetCurWeatherName();
			Lua.lua_pushstring(L, curWeatherName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeatherByGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EWeatherGroup>(L, 2))
			{
				string weatherName = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out EWeatherGroup v);
				RealWeather.SetWeatherByGroup(weatherName, v);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				RealWeather.SetWeatherByGroup(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeather.SetWeatherByGroup!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.SetUpdate(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimTime_xlua_st_(IntPtr L)
	{
		try
		{
			float animTime = RealWeather.GetAnimTime();
			LuaRef.lua_pushnumber(L, animTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeWeather_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 1);
				float timeOfDay = (float)LuaRef.lua_tonumber(L, 2);
				float tick = (float)LuaRef.lua_tonumber(L, 3);
				RealWeather.ChangeWeather(index, timeOfDay, tick);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string index2 = Lua.lua_tostring(L, 1);
				float timeOfDay2 = (float)LuaRef.lua_tonumber(L, 2);
				float tick2 = (float)LuaRef.lua_tonumber(L, 3);
				RealWeather.ChangeWeather(index2, timeOfDay2, tick2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeather.ChangeWeather!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeWeatherVolume_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				RealWeather.ChangeWeatherVolume(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				RealWeather.ChangeWeatherVolume(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.RealWeather.ChangeWeatherVolume!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeTickVolume_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.ChangeTickVolume((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeTimeVolume_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.ChangeTimeVolume((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeatherWind_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WeatherWind weatherWind = RealWeather.GetWeatherWind();
			objectTranslator.Push(L, weatherWind);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeCameraTiggerFadeSpd_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.ChangeCameraTiggerFadeSpd((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPower_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.SetPower((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StorySetUpdateBatch_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.StorySetUpdateBatch(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UISetUpdateBatchEnable_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.UISetUpdateBatchEnable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UISetUpdateBatchDisable_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.UISetUpdateBatchDisable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpdateBatchEnable_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool state = LuaRef.lua_toboolean(L, 1);
			objectTranslator.Get(L, 2, out RealWeather.ERealWeatherModType v);
			RealWeather.SetUpdateBatchEnable(state, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshUpdateBatch_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.RefreshUpdateBatch();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkWeatherDirty_xlua_st_(IntPtr L)
	{
		try
		{
			RealWeather.MarkWeatherDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsWeatherActive(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, RealWeather.IsWeatherActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

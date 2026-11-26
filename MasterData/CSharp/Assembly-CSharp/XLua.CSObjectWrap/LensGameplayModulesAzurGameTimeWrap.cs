using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurGameTimeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GameTime);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 42, 1, 0);
		Utils.RegisterFunc(L, -4, "Start", _m_Start_xlua_st_);
		Utils.RegisterFunc(L, -4, "Reset", _m_Reset_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddListener", _m_AddListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveListener", _m_RemoveListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSceneRealWeatherController", _m_GetSceneRealWeatherController_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnEnterScene", _m_OnEnterScene_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnServerSyncPlayerData", _m_OnServerSyncPlayerData_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInTimeSkip", _m_IsInTimeSkip_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogicUpdate", _m_LogicUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "RenderUpdate", _m_RenderUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshSceneTime", _m_RefreshSceneTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeOfDay", _m_SetTimeOfDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeOfDayBlend", _m_SetTimeOfDayBlend_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshHourAndDay", _m_RefreshHourAndDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTimeOfDayTickFactor", _m_SetTimeOfDayTickFactor_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTimeOfDayTickFactor", _m_GetTimeOfDayTickFactor_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSceneTimeOfDay", _m_GetSceneTimeOfDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurPeriod", _m_GetCurPeriod_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNowHour", _m_GetNowHour_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNowDay", _m_GetNowDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldHour", _m_GetWorldHour_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldDay", _m_GetWorldDay_xlua_st_);
		Utils.RegisterFunc(L, -4, "ActiveTimeAgent", _m_ActiveTimeAgent_xlua_st_);
		Utils.RegisterFunc(L, -4, "InactiveTimeAgent", _m_InactiveTimeAgent_xlua_st_);
		Utils.RegisterFunc(L, -4, "ActiveUITimeAgent", _m_ActiveUITimeAgent_xlua_st_);
		Utils.RegisterFunc(L, -4, "InactiveUITimeAgent", _m_InactiveUITimeAgent_xlua_st_);
		Utils.RegisterFunc(L, -4, "ActiveStoryTimeAgent", _m_ActiveStoryTimeAgent_xlua_st_);
		Utils.RegisterFunc(L, -4, "InactiveStoryTimeAgent", _m_InactiveStoryTimeAgent_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirTimeWithHour", _m_SetVirTimeWithHour_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirTimeWithMinute", _m_SetVirTimeWithMinute_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirTimeWithSecond", _m_SetVirTimeWithSecond_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirTime", _m_SetVirTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetVirMinute", _m_GetVirMinute_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetVirSecond", _m_GetVirSecond_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckEventTimePeriod", _m_CheckEventTimePeriod_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetServerPeriod", _m_GetServerPeriod_xlua_st_);
		Utils.RegisterFunc(L, -4, "TickServerTimePeroidSync", _m_TickServerTimePeroidSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "ServerSyncTimePeriod", _m_ServerSyncTimePeriod_xlua_st_);
		Utils.RegisterFunc(L, -4, "TickServerTODSync", _m_TickServerTODSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoWorldTimeSync", _m_DoWorldTimeSync_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateAudioSystemTime", _m_UpdateAudioSystemTime_xlua_st_);
		Utils.RegisterFunc(L, -2, "DeltaTime", _g_get_DeltaTime);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.Azur.GameTime does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Start_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.Start();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddListener_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.AddListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveListener_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.RemoveListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSceneRealWeatherController_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RealWeatherController sceneRealWeatherController = GameTime.GetSceneRealWeatherController();
			objectTranslator.Push(L, sceneRealWeatherController);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnterScene_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.OnEnterScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnServerSyncPlayerData_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.OnServerSyncPlayerData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInTimeSkip_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameTime.IsInTimeSkip();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogicUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.LogicUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RenderUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.RenderUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshSceneTime_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.RefreshSceneTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeOfDay_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.SetTimeOfDay((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeOfDayBlend_xlua_st_(IntPtr L)
	{
		try
		{
			float start = (float)LuaRef.lua_tonumber(L, 1);
			float end = (float)LuaRef.lua_tonumber(L, 2);
			float normalized = (float)LuaRef.lua_tonumber(L, 3);
			GameTime.SetTimeOfDayBlend(start, end, normalized);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshHourAndDay_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.RefreshHourAndDay();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeOfDayTickFactor_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.SetTimeOfDayTickFactor((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimeOfDayTickFactor_xlua_st_(IntPtr L)
	{
		try
		{
			float timeOfDayTickFactor = GameTime.GetTimeOfDayTickFactor();
			LuaRef.lua_pushnumber(L, timeOfDayTickFactor);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSceneTimeOfDay_xlua_st_(IntPtr L)
	{
		try
		{
			float sceneTimeOfDay = GameTime.GetSceneTimeOfDay();
			LuaRef.lua_pushnumber(L, sceneTimeOfDay);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurPeriod_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ETimePeriod curPeriod = GameTime.GetCurPeriod();
			objectTranslator.Push(L, curPeriod);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNowHour_xlua_st_(IntPtr L)
	{
		try
		{
			int nowHour = GameTime.GetNowHour();
			LuaRef.xlua_pushinteger(L, nowHour);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNowDay_xlua_st_(IntPtr L)
	{
		try
		{
			int nowDay = GameTime.GetNowDay();
			LuaRef.xlua_pushinteger(L, nowDay);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldHour_xlua_st_(IntPtr L)
	{
		try
		{
			int worldHour = GameTime.GetWorldHour();
			LuaRef.xlua_pushinteger(L, worldHour);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldDay_xlua_st_(IntPtr L)
	{
		try
		{
			int worldDay = GameTime.GetWorldDay();
			LuaRef.xlua_pushinteger(L, worldDay);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveTimeAgent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EWorldTimeType>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out EWorldTimeType v);
				bool defaultSetTime = LuaRef.lua_toboolean(L, 2);
				GameTime.ActiveTimeAgent(v, defaultSetTime);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EWorldTimeType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EWorldTimeType v2);
				GameTime.ActiveTimeAgent(v2);
				return 0;
			}
			if (num == 0)
			{
				GameTime.ActiveTimeAgent();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.GameTime.ActiveTimeAgent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InactiveTimeAgent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EWorldTimeType v);
			GameTime.InactiveTimeAgent(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveUITimeAgent_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.ActiveUITimeAgent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InactiveUITimeAgent_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.InactiveUITimeAgent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveStoryTimeAgent_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.ActiveStoryTimeAgent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InactiveStoryTimeAgent_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.InactiveStoryTimeAgent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirTimeWithHour_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.SetVirTimeWithHour((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirTimeWithMinute_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.SetVirTimeWithMinute((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirTimeWithSecond_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.SetVirTimeWithSecond((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirTime_xlua_st_(IntPtr L)
	{
		try
		{
			int hour = LuaRef.xlua_tointeger(L, 1);
			int min = LuaRef.xlua_tointeger(L, 2);
			int sec = LuaRef.xlua_tointeger(L, 3);
			GameTime.SetVirTime(hour, min, sec);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVirMinute_xlua_st_(IntPtr L)
	{
		try
		{
			float virMinute = GameTime.GetVirMinute();
			LuaRef.lua_pushnumber(L, virMinute);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVirSecond_xlua_st_(IntPtr L)
	{
		try
		{
			float virSecond = GameTime.GetVirSecond();
			LuaRef.lua_pushnumber(L, virSecond);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckEventTimePeriod_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.CheckEventTimePeriod();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetServerPeriod_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ETimePeriod serverPeriod = GameTime.GetServerPeriod();
			objectTranslator.Push(L, serverPeriod);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickServerTimePeroidSync_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				bool force = LuaRef.lua_toboolean(L, 1);
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				GameTime.TickServerTimePeroidSync(force, deltaTime);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				GameTime.TickServerTimePeroidSync(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
			if (num == 0)
			{
				GameTime.TickServerTimePeroidSync();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.GameTime.TickServerTimePeroidSync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ServerSyncTimePeriod_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ETimePeriod v);
			GameTime.ServerSyncTimePeriod(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickServerTODSync_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.TickServerTODSync((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoWorldTimeSync_xlua_st_(IntPtr L)
	{
		try
		{
			GameTime.DoWorldTimeSync();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateAudioSystemTime_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				bool force = LuaRef.lua_toboolean(L, 1);
				float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
				GameTime.UpdateAudioSystemTime(force, deltaTime);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				GameTime.UpdateAudioSystemTime(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
			if (num == 0)
			{
				GameTime.UpdateAudioSystemTime();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.GameTime.UpdateAudioSystemTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DeltaTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, GameTime.DeltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

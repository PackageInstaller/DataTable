using System;
using Azur.Gameplay.WorldElapse;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldTimeManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimeManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "OnApplicationPaused", _m_OnApplicationPaused);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "OnWorldResetCriticalTime", _m_OnWorldResetCriticalTime);
		Utils.RegisterFunc(L, -3, "SetUseCaptureTime", _m_SetUseCaptureTime);
		Utils.RegisterFunc(L, -3, "SetGlobalDeltaTime", _m_SetGlobalDeltaTime);
		Utils.RegisterFunc(L, -3, "OnWorldElapseScale", _m_OnWorldElapseScale);
		Utils.RegisterFunc(L, -3, "OnWorldElapsePause", _m_OnWorldElapsePause);
		Utils.RegisterFunc(L, -3, "OnServerPause", _m_OnServerPause);
		Utils.RegisterFunc(L, -3, "OnWorldCommonCameraScale", _m_OnWorldCommonCameraScale);
		Utils.RegisterFunc(L, -3, "OnWorldJointStrike", _m_OnWorldJointStrike);
		Utils.RegisterFunc(L, -3, "OnWorldLocalTimeScale", _m_OnWorldLocalTimeScale);
		Utils.RegisterFunc(L, -3, "OnWorldCameraTimeScale", _m_OnWorldCameraTimeScale);
		Utils.RegisterFunc(L, -3, "OnWorldStartBattleTime", _m_OnWorldStartBattleTime);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 19, 0);
		Utils.RegisterFunc(L, -4, "GetPreloadFrame", _m_GetPreloadFrame_xlua_st_);
		Utils.RegisterFunc(L, -2, "pause", _g_get_pause);
		Utils.RegisterFunc(L, -2, "serverPause", _g_get_serverPause);
		Utils.RegisterFunc(L, -2, "globalTime", _g_get_globalTime);
		Utils.RegisterFunc(L, -2, "localTime", _g_get_localTime);
		Utils.RegisterFunc(L, -2, "cameraTimeScale", _g_get_cameraTimeScale);
		Utils.RegisterFunc(L, -2, "globalTimeScale", _g_get_globalTimeScale);
		Utils.RegisterFunc(L, -2, "localTimeScale", _g_get_localTimeScale);
		Utils.RegisterFunc(L, -2, "timelineTimeScale", _g_get_timelineTimeScale);
		Utils.RegisterFunc(L, -2, "globalDeltaTime", _g_get_globalDeltaTime);
		Utils.RegisterFunc(L, -2, "localDeltaTime", _g_get_localDeltaTime);
		Utils.RegisterFunc(L, -2, "fixedDeltaTime", _g_get_fixedDeltaTime);
		Utils.RegisterFunc(L, -2, "maxFixedUpdateFrame", _g_get_maxFixedUpdateFrame);
		Utils.RegisterFunc(L, -2, "frameCount", _g_get_frameCount);
		Utils.RegisterFunc(L, -2, "ignoreCameraScale", _g_get_ignoreCameraScale);
		Utils.RegisterFunc(L, -2, "ignoreJointStrikeSkillCameraScale", _g_get_ignoreJointStrikeSkillCameraScale);
		Utils.RegisterFunc(L, -2, "ignoreCommonCameraScale", _g_get_ignoreCommonCameraScale);
		Utils.RegisterFunc(L, -2, "startBattleTime", _g_get_startBattleTime);
		Utils.RegisterFunc(L, -2, "azurWorldTime", _g_get_azurWorldTime);
		Utils.RegisterFunc(L, -2, "realTime", _g_get_realTime);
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
				TimeManager o = new TimeManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.TimeManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreloadFrame_xlua_st_(IntPtr L)
	{
		try
		{
			int preloadFrame = TimeManager.GetPreloadFrame();
			LuaRef.xlua_pushinteger(L, preloadFrame);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimeManager timeManager = (TimeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<TimeManager>.Options>(L, 2))
			{
				Singleton<TimeManager>.Options options = (Singleton<TimeManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<TimeManager>.Options));
				timeManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				timeManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.TimeManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterGame(IntPtr L)
	{
		try
		{
			((TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnApplicationPaused(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool pause = LuaRef.lua_toboolean(L, 2);
			timeManager.OnApplicationPaused(pause);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldResetCriticalTime(IntPtr L)
	{
		try
		{
			((TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnWorldResetCriticalTime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUseCaptureTime(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool useCaptureTime = LuaRef.lua_toboolean(L, 2);
			timeManager.SetUseCaptureTime(useCaptureTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGlobalDeltaTime(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float globalDeltaTime = (float)LuaRef.lua_tonumber(L, 2);
			timeManager.SetGlobalDeltaTime(globalDeltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldElapseScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimeManager timeManager = (TimeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<ElapseSlotBase>(L, 3))
			{
				float timeScale = (float)LuaRef.lua_tonumber(L, 2);
				ElapseSlotBase slotBase = (ElapseSlotBase)objectTranslator.GetObject(L, 3, typeof(ElapseSlotBase));
				timeManager.OnWorldElapseScale(timeScale, slotBase);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float timeScale2 = (float)LuaRef.lua_tonumber(L, 2);
				timeManager.OnWorldElapseScale(timeScale2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.TimeManager.OnWorldElapseScale!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldElapsePause(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimeManager timeManager = (TimeManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<ElapseSlotBase>(L, 3))
			{
				bool ispause = LuaRef.lua_toboolean(L, 2);
				ElapseSlotBase slotBase = (ElapseSlotBase)objectTranslator.GetObject(L, 3, typeof(ElapseSlotBase));
				timeManager.OnWorldElapsePause(ispause, slotBase);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool ispause2 = LuaRef.lua_toboolean(L, 2);
				timeManager.OnWorldElapsePause(ispause2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.TimeManager.OnWorldElapsePause!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnServerPause(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ispause = LuaRef.lua_toboolean(L, 2);
			timeManager.OnServerPause(ispause);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldCommonCameraScale(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isCameraScale = LuaRef.lua_toboolean(L, 2);
			timeManager.OnWorldCommonCameraScale(isCameraScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldJointStrike(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isJointStrike = LuaRef.lua_toboolean(L, 2);
			timeManager.OnWorldJointStrike(isJointStrike);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldLocalTimeScale(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float timeScale = (float)LuaRef.lua_tonumber(L, 2);
			timeManager.OnWorldLocalTimeScale(timeScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldCameraTimeScale(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float timeScale = (float)LuaRef.lua_tonumber(L, 2);
			timeManager.OnWorldCameraTimeScale(timeScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnWorldStartBattleTime(IntPtr L)
	{
		try
		{
			TimeManager timeManager = (TimeManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float battleTime = (float)LuaRef.lua_tonumber(L, 2);
			timeManager.OnWorldStartBattleTime(battleTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pause(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TimeManager.pause);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_serverPause(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TimeManager.serverPause);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.globalTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_localTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.localTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraTimeScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.cameraTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalTimeScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.globalTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_localTimeScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.localTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineTimeScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.timelineTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalDeltaTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.globalDeltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_localDeltaTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.localDeltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fixedDeltaTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.fixedDeltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxFixedUpdateFrame(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeManager.maxFixedUpdateFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameCount(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, TimeManager.frameCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreCameraScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TimeManager.ignoreCameraScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreJointStrikeSkillCameraScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TimeManager.ignoreJointStrikeSkillCameraScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreCommonCameraScale(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TimeManager.ignoreCommonCameraScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startBattleTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.startBattleTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_azurWorldTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.azurWorldTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_realTime(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, TimeManager.realTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

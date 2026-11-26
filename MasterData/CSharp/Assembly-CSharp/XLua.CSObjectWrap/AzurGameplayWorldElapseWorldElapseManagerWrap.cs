using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayWorldElapseWorldElapseManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldElapseManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 20, 2, 0);
		Utils.RegisterFunc(L, -3, "GetWorldState", _m_GetWorldState);
		Utils.RegisterFunc(L, -3, "IsPauseState", _m_IsPauseState);
		Utils.RegisterFunc(L, -3, "PauseWorld", _m_PauseWorld);
		Utils.RegisterFunc(L, -3, "ResumeWorld", _m_ResumeWorld);
		Utils.RegisterFunc(L, -3, "ForceResumeWorld", _m_ForceResumeWorld);
		Utils.RegisterFunc(L, -3, "RequestWorldToPause", _m_RequestWorldToPause);
		Utils.RegisterFunc(L, -3, "IsPaused", _m_IsPaused);
		Utils.RegisterFunc(L, -3, "IsScaled", _m_IsScaled);
		Utils.RegisterFunc(L, -3, "CanChangeTimeOfDay", _m_CanChangeTimeOfDay);
		Utils.RegisterFunc(L, -3, "CheckHasElapseBase", _m_CheckHasElapseBase);
		Utils.RegisterFunc(L, -3, "GetHasElapseList", _m_GetHasElapseList);
		Utils.RegisterFunc(L, -3, "SetTimeManager", _m_SetTimeManager);
		Utils.RegisterFunc(L, -3, "SetGlobalTimeScale", _m_SetGlobalTimeScale);
		Utils.RegisterFunc(L, -3, "CancelGlobalTimeScale", _m_CancelGlobalTimeScale);
		Utils.RegisterFunc(L, -3, "SetGlobalDeltaTime", _m_SetGlobalDeltaTime);
		Utils.RegisterFunc(L, -3, "CommonCameraScale", _m_CommonCameraScale);
		Utils.RegisterFunc(L, -3, "CommonJointStrike", _m_CommonJointStrike);
		Utils.RegisterFunc(L, -3, "LocalTimeScale", _m_LocalTimeScale);
		Utils.RegisterFunc(L, -3, "CameraTimeScale", _m_CameraTimeScale);
		Utils.RegisterFunc(L, -3, "StartBattleTime", _m_StartBattleTime);
		Utils.RegisterFunc(L, -2, "GlobalTime", _g_get_GlobalTime);
		Utils.RegisterFunc(L, -2, "GlobalTimeScale", _g_get_GlobalTimeScale);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				WorldElapseManager o = new WorldElapseManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EWorldElapseState worldState = ((WorldElapseManager)objectTranslator.FastGetCSObj(L, 1)).GetWorldState();
			objectTranslator.Push(L, worldState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPauseState(IntPtr L)
	{
		try
		{
			bool value = ((WorldElapseManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPauseState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PauseWorld(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ETimePauseTypeFlag>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETimePauseTypeFlag v);
				worldElapseManager.PauseWorld(v);
				return 0;
			}
			if (num == 1)
			{
				worldElapseManager.PauseWorld(ETimePauseTypeFlag.All);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.PauseWorld!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeWorld(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ETimePauseTypeFlag>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETimePauseTypeFlag v);
				worldElapseManager.ResumeWorld(v);
				return 0;
			}
			if (num == 1)
			{
				worldElapseManager.ResumeWorld(ETimePauseTypeFlag.All);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.ResumeWorld!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceResumeWorld(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ETimePauseTypeFlag>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETimePauseTypeFlag v);
				worldElapseManager.ForceResumeWorld(v);
				return 0;
			}
			if (num == 1)
			{
				worldElapseManager.ForceResumeWorld(ETimePauseTypeFlag.All);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.ForceResumeWorld!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestWorldToPause(IntPtr L)
	{
		try
		{
			WorldElapseManager worldElapseManager = (WorldElapseManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong nowTime = LuaRef.lua_touint64(L, 2);
			bool isPause = LuaRef.lua_toboolean(L, 3);
			worldElapseManager.RequestWorldToPause(nowTime, isPause);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPaused(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ETimePauseFlag>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETimePauseFlag v);
				bool value = worldElapseManager.IsPaused(v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = worldElapseManager.IsPaused(ETimePauseFlag.AzurWorld);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.IsPaused!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsScaled(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ETimePauseFlag>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETimePauseFlag v);
				bool value = worldElapseManager.IsScaled(v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = worldElapseManager.IsScaled(ETimePauseFlag.AzurWorld);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.IsScaled!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanChangeTimeOfDay(IntPtr L)
	{
		try
		{
			bool value = ((WorldElapseManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanChangeTimeOfDay();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHasElapseBase(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETimePauseTypeFlag v);
			objectTranslator.Get(L, 3, out EWorldElapseState v2);
			bool value = worldElapseManager.CheckHasElapseBase(v, v2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHasElapseList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			List<ElapseTypeBox> result = (List<ElapseTypeBox>)objectTranslator.GetObject(L, 2, typeof(List<ElapseTypeBox>));
			worldElapseManager.GetHasElapseList(result);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimeManager(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			TimeManager timeManager = (TimeManager)objectTranslator.GetObject(L, 2, typeof(TimeManager));
			worldElapseManager.SetTimeManager(timeManager);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGlobalTimeScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<ETimePauseTypeFlag>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float timeScale = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
				bool isForce = LuaRef.lua_toboolean(L, 4);
				worldElapseManager.SetGlobalTimeScale(timeScale, v, isForce);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<ETimePauseTypeFlag>(L, 3))
			{
				float timeScale2 = (float)LuaRef.lua_tonumber(L, 2);
				objectTranslator.Get(L, 3, out ETimePauseTypeFlag v2);
				worldElapseManager.SetGlobalTimeScale(timeScale2, v2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float timeScale3 = (float)LuaRef.lua_tonumber(L, 2);
				worldElapseManager.SetGlobalTimeScale(timeScale3, ETimePauseTypeFlag.All);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.SetGlobalTimeScale!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelGlobalTimeScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ETimePauseTypeFlag>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETimePauseTypeFlag v);
				worldElapseManager.CancelGlobalTimeScale(v);
				return 0;
			}
			if (num == 1)
			{
				worldElapseManager.CancelGlobalTimeScale(ETimePauseTypeFlag.All);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.WorldElapse.WorldElapseManager.CancelGlobalTimeScale!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGlobalDeltaTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
			worldElapseManager.SetGlobalDeltaTime(deltaTime, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CommonCameraScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			bool cameraScale = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
			worldElapseManager.CommonCameraScale(cameraScale, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CommonJointStrike(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			bool strike = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
			worldElapseManager.CommonJointStrike(strike, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LocalTimeScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			float scale = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
			worldElapseManager.LocalTimeScale(scale, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CameraTimeScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			float scale = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
			worldElapseManager.CameraTimeScale(scale, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartBattleTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldElapseManager worldElapseManager = (WorldElapseManager)objectTranslator.FastGetCSObj(L, 1);
			float time = (float)LuaRef.lua_tonumber(L, 2);
			objectTranslator.Get(L, 3, out ETimePauseTypeFlag v);
			worldElapseManager.StartBattleTime(time, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalTime(IntPtr L)
	{
		try
		{
			WorldElapseManager worldElapseManager = (WorldElapseManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldElapseManager.GlobalTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalTimeScale(IntPtr L)
	{
		try
		{
			WorldElapseManager worldElapseManager = (WorldElapseManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldElapseManager.GlobalTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

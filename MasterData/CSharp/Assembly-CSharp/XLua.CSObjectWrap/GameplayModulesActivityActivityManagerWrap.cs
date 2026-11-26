using System;
using Gameplay.Modules.Activity;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayModulesActivityActivityManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ActivityManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "OnPageActivityNDaySignClose", _m_OnPageActivityNDaySignClose);
		Utils.RegisterFunc(L, -3, "WaiteMainCameraLocalPositionStable", _m_WaiteMainCameraLocalPositionStable);
		Utils.RegisterFunc(L, -3, "WaiteClosingTooLongUILoading", _m_WaiteClosingTooLongUILoading);
		Utils.RegisterFunc(L, -3, "OnSetIsCloseAutomaticPushWindowState", _m_OnSetIsCloseAutomaticPushWindowState);
		Utils.RegisterFunc(L, -3, "OnGetIsCloseAutomaticPushWindowState", _m_OnGetIsCloseAutomaticPushWindowState);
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
				ActivityManager o = new ActivityManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.Activity.ActivityManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPageActivityNDaySignClose(IntPtr L)
	{
		try
		{
			((ActivityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPageActivityNDaySignClose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WaiteMainCameraLocalPositionStable(IntPtr L)
	{
		try
		{
			ActivityManager activityManager = (ActivityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float d = (float)LuaRef.lua_tonumber(L, 2);
			activityManager.WaiteMainCameraLocalPositionStable(d);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WaiteClosingTooLongUILoading(IntPtr L)
	{
		try
		{
			ActivityManager activityManager = (ActivityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float deltaTime = (float)LuaRef.lua_tonumber(L, 2);
			activityManager.WaiteClosingTooLongUILoading(deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetIsCloseAutomaticPushWindowState(IntPtr L)
	{
		try
		{
			ActivityManager activityManager = (ActivityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isClose = LuaRef.lua_toboolean(L, 2);
			activityManager.OnSetIsCloseAutomaticPushWindowState(isClose);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetIsCloseAutomaticPushWindowState(IntPtr L)
	{
		try
		{
			bool value = ((ActivityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetIsCloseAutomaticPushWindowState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

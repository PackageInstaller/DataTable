using System;
using Azur.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIUIListenerMiddlewareWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIListenerMiddleware);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "InitGamePlayEvents", _m_InitGamePlayEvents);
		Utils.RegisterFunc(L, -3, "OnPreTrigger", _m_OnPreTrigger);
		Utils.RegisterFunc(L, -3, "OnPostTrigger", _m_OnPostTrigger);
		Utils.RegisterFunc(L, -3, "CheckCameraLockByGuide", _m_CheckCameraLockByGuide);
		Utils.RegisterFunc(L, -3, "ControlCameraLock", _m_ControlCameraLock);
		Utils.RegisterFunc(L, -3, "ControlTimeLock", _m_ControlTimeLock);
		Utils.RegisterFunc(L, -3, "ControlHideLock", _m_ControlHideLock);
		Utils.RegisterFunc(L, -3, "ControlInputMapLock", _m_ControlInputMapLock);
		Utils.RegisterFunc(L, -3, "TempPauseInput", _m_TempPauseInput);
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
				UIListenerMiddleware o = new UIListenerMiddleware();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIListenerMiddleware constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitGamePlayEvents(IntPtr L)
	{
		try
		{
			((UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitGamePlayEvents();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPreTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			Page p = (Page)objectTranslator.GetObject(L, 3, typeof(Page));
			uIListenerMiddleware.OnPreTrigger(v, p);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPostTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			Page p = (Page)objectTranslator.GetObject(L, 3, typeof(Page));
			uIListenerMiddleware.OnPostTrigger(v, p);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCameraLockByGuide(IntPtr L)
	{
		try
		{
			bool value = ((UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckCameraLockByGuide();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ControlCameraLock(IntPtr L)
	{
		try
		{
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			bool isLock = LuaRef.lua_toboolean(L, 3);
			uIListenerMiddleware.ControlCameraLock(key, isLock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ControlTimeLock(IntPtr L)
	{
		try
		{
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			bool isLock = LuaRef.lua_toboolean(L, 3);
			uIListenerMiddleware.ControlTimeLock(key, isLock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ControlHideLock(IntPtr L)
	{
		try
		{
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			bool isHide = LuaRef.lua_toboolean(L, 3);
			uIListenerMiddleware.ControlHideLock(key, isHide);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ControlInputMapLock(IntPtr L)
	{
		try
		{
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			bool isLock = LuaRef.lua_toboolean(L, 3);
			uIListenerMiddleware.ControlInputMapLock(key, isLock);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TempPauseInput(IntPtr L)
	{
		try
		{
			UIListenerMiddleware uIListenerMiddleware = (UIListenerMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isPause = LuaRef.lua_toboolean(L, 2);
			uIListenerMiddleware.TempPauseInput(isPause);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

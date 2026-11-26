using System;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersAppMessageFeedManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AppMessageFeedManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 3, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "InitPlatform", _m_InitPlatform);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "ActiveRight", _m_ActiveRight);
		Utils.RegisterFunc(L, -3, "GetStaminaFeedNotificationActive", _m_GetStaminaFeedNotificationActive);
		Utils.RegisterFunc(L, -3, "SetStaminaFeedDefaultLoginActive", _m_SetStaminaFeedDefaultLoginActive);
		Utils.RegisterFunc(L, -3, "SetStaminaFeedNotificationActive", _m_SetStaminaFeedNotificationActive);
		Utils.RegisterFunc(L, -3, "StaminaFeed", _m_StaminaFeed);
		Utils.RegisterFunc(L, -3, "QiBoMealEmptyFeed", _m_QiBoMealEmptyFeed);
		Utils.RegisterFunc(L, -3, "HandleFocusNotification", _m_HandleFocusNotification);
		Utils.RegisterFunc(L, -3, "GetAndroidVersion", _m_GetAndroidVersion);
		Utils.RegisterFunc(L, -2, "Mode", _g_get_Mode);
		Utils.RegisterFunc(L, -2, "AutoBadging", _g_get_AutoBadging);
		Utils.RegisterFunc(L, -2, "Initialized", _g_get_Initialized);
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
				AppMessageFeedManager o = new AppMessageFeedManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AppMessageFeedManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<AppMessageFeedManager>.Options>(L, 2))
			{
				Singleton<AppMessageFeedManager>.Options options = (Singleton<AppMessageFeedManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<AppMessageFeedManager>.Options));
				appMessageFeedManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				appMessageFeedManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.AppMessageFeedManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitPlatform(IntPtr L)
	{
		try
		{
			((AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitPlatform();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UniTask<bool> uniTask = ((AppMessageFeedManager)objectTranslator.FastGetCSObj(L, 1)).ActiveRight();
			objectTranslator.Push(L, uniTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStaminaFeedNotificationActive(IntPtr L)
	{
		try
		{
			bool staminaFeedNotificationActive = ((AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetStaminaFeedNotificationActive();
			LuaRef.lua_pushboolean(L, staminaFeedNotificationActive);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStaminaFeedDefaultLoginActive(IntPtr L)
	{
		try
		{
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool staminaFeedDefaultLoginActive = LuaRef.lua_toboolean(L, 2);
			appMessageFeedManager.SetStaminaFeedDefaultLoginActive(staminaFeedDefaultLoginActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStaminaFeedNotificationActive(IntPtr L)
	{
		try
		{
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool staminaFeedNotificationActive = LuaRef.lua_toboolean(L, 2);
			appMessageFeedManager.SetStaminaFeedNotificationActive(staminaFeedNotificationActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StaminaFeed(IntPtr L)
	{
		try
		{
			((AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StaminaFeed();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QiBoMealEmptyFeed(IntPtr L)
	{
		try
		{
			((AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).QiBoMealEmptyFeed();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleFocusNotification(IntPtr L)
	{
		try
		{
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool hasFocus = LuaRef.lua_toboolean(L, 2);
			appMessageFeedManager.HandleFocusNotification(hasFocus);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAndroidVersion(IntPtr L)
	{
		try
		{
			int androidVersion = ((AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAndroidVersion();
			LuaRef.xlua_pushinteger(L, androidVersion);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Mode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, appMessageFeedManager.Mode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AutoBadging(IntPtr L)
	{
		try
		{
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, appMessageFeedManager.AutoBadging);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Initialized(IntPtr L)
	{
		try
		{
			AppMessageFeedManager appMessageFeedManager = (AppMessageFeedManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, appMessageFeedManager.Initialized);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

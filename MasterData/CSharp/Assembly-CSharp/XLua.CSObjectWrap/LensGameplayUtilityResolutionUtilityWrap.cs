using System;
using Lens.Gameplay.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityResolutionUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ResolutionUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 3, 1);
		Utils.RegisterFunc(L, -4, "GetDC", _m_GetDC_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDeviceCaps", _m_GetDeviceCaps_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnumWindows", _m_EnumWindows_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAndRecordResolution", _m_SetAndRecordResolution_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetResolution", _m_SetResolution_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUnityWindow", _m_GetUnityWindow_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMaxResolution", _m_GetMaxResolution_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSystemResolution", _m_GetSystemResolution_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckSuperWidthScreen", _m_CheckSuperWidthScreen_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetExclusiveState", _m_SetExclusiveState_xlua_st_);
		Utils.RegisterFunc(L, -2, "s_windowMode", _g_get_s_windowMode);
		Utils.RegisterFunc(L, -2, "s_simulatedExclusive", _g_get_s_simulatedExclusive);
		Utils.RegisterFunc(L, -2, "s_suppressLosingFocus", _g_get_s_suppressLosingFocus);
		Utils.RegisterFunc(L, -1, "s_suppressLosingFocus", _s_set_s_suppressLosingFocus);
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
				ResolutionUtility o = new ResolutionUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.ResolutionUtility constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDC_xlua_st_(IntPtr L)
	{
		try
		{
			IntPtr dC = ResolutionUtility.GetDC(LuaRef.lua_touserdata(L, 1));
			LuaRef.lua_pushlightuserdata(L, dC);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDeviceCaps_xlua_st_(IntPtr L)
	{
		try
		{
			IntPtr hdc = LuaRef.lua_touserdata(L, 1);
			int nIndex = LuaRef.xlua_tointeger(L, 2);
			int deviceCaps = ResolutionUtility.GetDeviceCaps(hdc, nIndex);
			LuaRef.xlua_pushinteger(L, deviceCaps);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnumWindows_xlua_st_(IntPtr L)
	{
		try
		{
			ResolutionUtility.EnumWindowsProc enumProc = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ResolutionUtility.EnumWindowsProc>(L, 1);
			IntPtr lParam = LuaRef.lua_touserdata(L, 2);
			bool value = ResolutionUtility.EnumWindows(enumProc, lParam);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAndRecordResolution_xlua_st_(IntPtr L)
	{
		try
		{
			int width = LuaRef.xlua_tointeger(L, 1);
			int height = LuaRef.xlua_tointeger(L, 2);
			int windowMode = LuaRef.xlua_tointeger(L, 3);
			bool value = ResolutionUtility.SetAndRecordResolution(width, height, windowMode);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetResolution_xlua_st_(IntPtr L)
	{
		try
		{
			int width = LuaRef.xlua_tointeger(L, 1);
			int height = LuaRef.xlua_tointeger(L, 2);
			int windowMode = LuaRef.xlua_tointeger(L, 3);
			bool value = ResolutionUtility.SetResolution(width, height, windowMode);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUnityWindow_xlua_st_(IntPtr L)
	{
		try
		{
			IntPtr unityWindow = ResolutionUtility.GetUnityWindow();
			LuaRef.lua_pushlightuserdata(L, unityWindow);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxResolution_xlua_st_(IntPtr L)
	{
		try
		{
			ResolutionUtility.GetMaxResolution(out var width, out var height);
			LuaRef.xlua_pushinteger(L, width);
			LuaRef.xlua_pushinteger(L, height);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSystemResolution_xlua_st_(IntPtr L)
	{
		try
		{
			ResolutionUtility.GetSystemResolution(out var width, out var height);
			LuaRef.xlua_pushinteger(L, width);
			LuaRef.xlua_pushinteger(L, height);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSuperWidthScreen_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ResolutionUtility.CheckSuperWidthScreen();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetExclusiveState_xlua_st_(IntPtr L)
	{
		try
		{
			ResolutionUtility.SetExclusiveState(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_s_windowMode(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, ResolutionUtility.s_windowMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_s_simulatedExclusive(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, ResolutionUtility.s_simulatedExclusive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_s_suppressLosingFocus(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, ResolutionUtility.s_suppressLosingFocus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_s_suppressLosingFocus(IntPtr L)
	{
		try
		{
			ResolutionUtility.s_suppressLosingFocus = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

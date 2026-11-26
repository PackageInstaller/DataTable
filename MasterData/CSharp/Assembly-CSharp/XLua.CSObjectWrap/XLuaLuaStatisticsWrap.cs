using System;
using System.Collections.Generic;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class XLuaLuaStatisticsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LuaStatistics);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 3, 3);
		Utils.RegisterFunc(L, -4, "SetRequireSize", _m_SetRequireSize_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShouldCheck", _m_ShouldCheck_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRequireSize", _m_GetRequireSize_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIClassInstances", _m_GetUIClassInstances_xlua_st_);
		Utils.RegisterFunc(L, -2, "doRequireCheck", _g_get_doRequireCheck);
		Utils.RegisterFunc(L, -2, "totolRequire", _g_get_totolRequire);
		Utils.RegisterFunc(L, -2, "requireNameToSize", _g_get_requireNameToSize);
		Utils.RegisterFunc(L, -1, "doRequireCheck", _s_set_doRequireCheck);
		Utils.RegisterFunc(L, -1, "totolRequire", _s_set_totolRequire);
		Utils.RegisterFunc(L, -1, "requireNameToSize", _s_set_requireNameToSize);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "XLua.LuaStatistics does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRequireSize_xlua_st_(IntPtr L)
	{
		try
		{
			string name = Lua.lua_tostring(L, 1);
			float size = (float)LuaRef.lua_tonumber(L, 2);
			LuaStatistics.SetRequireSize(name, size);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldCheck_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = LuaStatistics.ShouldCheck(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRequireSize_xlua_st_(IntPtr L)
	{
		try
		{
			string requireSize = LuaStatistics.GetRequireSize(LuaRef.lua_toboolean(L, 1));
			Lua.lua_pushstring(L, requireSize);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIClassInstances_xlua_st_(IntPtr L)
	{
		try
		{
			string uIClassInstances = LuaStatistics.GetUIClassInstances(LuaRef.lua_toboolean(L, 1));
			Lua.lua_pushstring(L, uIClassInstances);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_doRequireCheck(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, LuaStatistics.doRequireCheck);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_totolRequire(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, LuaStatistics.totolRequire);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_requireNameToSize(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LuaStatistics.requireNameToSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_doRequireCheck(IntPtr L)
	{
		try
		{
			LuaStatistics.doRequireCheck = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_totolRequire(IntPtr L)
	{
		try
		{
			LuaStatistics.totolRequire = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_requireNameToSize(IntPtr L)
	{
		try
		{
			LuaStatistics.requireNameToSize = (Dictionary<string, float>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Dictionary<string, float>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

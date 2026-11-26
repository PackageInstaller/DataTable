using System;
using Gameplay.Tools.TimelineSplitTool;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayToolsTimelineSplitToolTimelineEventDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineEventData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 9, 9);
		Utils.RegisterFunc(L, -2, "skipCanEmit", _g_get_skipCanEmit);
		Utils.RegisterFunc(L, -2, "timelineEventType", _g_get_timelineEventType);
		Utils.RegisterFunc(L, -2, "uuid", _g_get_uuid);
		Utils.RegisterFunc(L, -2, "strParam1", _g_get_strParam1);
		Utils.RegisterFunc(L, -2, "strParam2", _g_get_strParam2);
		Utils.RegisterFunc(L, -2, "strParam3", _g_get_strParam3);
		Utils.RegisterFunc(L, -2, "intParam1", _g_get_intParam1);
		Utils.RegisterFunc(L, -2, "intParam2", _g_get_intParam2);
		Utils.RegisterFunc(L, -2, "intParam3", _g_get_intParam3);
		Utils.RegisterFunc(L, -1, "skipCanEmit", _s_set_skipCanEmit);
		Utils.RegisterFunc(L, -1, "timelineEventType", _s_set_timelineEventType);
		Utils.RegisterFunc(L, -1, "uuid", _s_set_uuid);
		Utils.RegisterFunc(L, -1, "strParam1", _s_set_strParam1);
		Utils.RegisterFunc(L, -1, "strParam2", _s_set_strParam2);
		Utils.RegisterFunc(L, -1, "strParam3", _s_set_strParam3);
		Utils.RegisterFunc(L, -1, "intParam1", _s_set_intParam1);
		Utils.RegisterFunc(L, -1, "intParam2", _s_set_intParam2);
		Utils.RegisterFunc(L, -1, "intParam3", _s_set_intParam3);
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
				TimelineEventData o = new TimelineEventData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Tools.TimelineSplitTool.TimelineEventData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skipCanEmit(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineEventData.skipCanEmit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineEventType(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineEventData.timelineEventType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uuid(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineEventData.uuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_strParam1(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineEventData.strParam1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_strParam2(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineEventData.strParam2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_strParam3(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineEventData.strParam3);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_intParam1(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineEventData.intParam1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_intParam2(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineEventData.intParam2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_intParam3(IntPtr L)
	{
		try
		{
			TimelineEventData timelineEventData = (TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineEventData.intParam3);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skipCanEmit(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).skipCanEmit = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineEventType(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timelineEventType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uuid(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).uuid = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_strParam1(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).strParam1 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_strParam2(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).strParam2 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_strParam3(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).strParam3 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_intParam1(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).intParam1 = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_intParam2(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).intParam2 = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_intParam3(IntPtr L)
	{
		try
		{
			((TimelineEventData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).intParam3 = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

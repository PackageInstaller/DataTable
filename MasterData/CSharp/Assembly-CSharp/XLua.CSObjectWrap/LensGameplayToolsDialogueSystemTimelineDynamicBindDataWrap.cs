using System;
using Lens.Gameplay.Tools.DialogueSystem;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsDialogueSystemTimelineDynamicBindDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TimelineDynamicBindData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 6, 6);
		Utils.RegisterFunc(L, -2, "path", _g_get_path);
		Utils.RegisterFunc(L, -2, "scriptType", _g_get_scriptType);
		Utils.RegisterFunc(L, -2, "actorPath", _g_get_actorPath);
		Utils.RegisterFunc(L, -2, "nodePath", _g_get_nodePath);
		Utils.RegisterFunc(L, -2, "useProxy", _g_get_useProxy);
		Utils.RegisterFunc(L, -2, "intParam1", _g_get_intParam1);
		Utils.RegisterFunc(L, -1, "path", _s_set_path);
		Utils.RegisterFunc(L, -1, "scriptType", _s_set_scriptType);
		Utils.RegisterFunc(L, -1, "actorPath", _s_set_actorPath);
		Utils.RegisterFunc(L, -1, "nodePath", _s_set_nodePath);
		Utils.RegisterFunc(L, -1, "useProxy", _s_set_useProxy);
		Utils.RegisterFunc(L, -1, "intParam1", _s_set_intParam1);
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
				TimelineDynamicBindData o = new TimelineDynamicBindData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.DialogueSystem.TimelineDynamicBindData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_path(IntPtr L)
	{
		try
		{
			TimelineDynamicBindData timelineDynamicBindData = (TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineDynamicBindData.path);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scriptType(IntPtr L)
	{
		try
		{
			TimelineDynamicBindData timelineDynamicBindData = (TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineDynamicBindData.scriptType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_actorPath(IntPtr L)
	{
		try
		{
			TimelineDynamicBindData timelineDynamicBindData = (TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineDynamicBindData.actorPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nodePath(IntPtr L)
	{
		try
		{
			TimelineDynamicBindData timelineDynamicBindData = (TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, timelineDynamicBindData.nodePath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useProxy(IntPtr L)
	{
		try
		{
			TimelineDynamicBindData timelineDynamicBindData = (TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, timelineDynamicBindData.useProxy);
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
			TimelineDynamicBindData timelineDynamicBindData = (TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, timelineDynamicBindData.intParam1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_path(IntPtr L)
	{
		try
		{
			((TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).path = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_scriptType(IntPtr L)
	{
		try
		{
			((TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scriptType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_actorPath(IntPtr L)
	{
		try
		{
			((TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).actorPath = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nodePath(IntPtr L)
	{
		try
		{
			((TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).nodePath = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useProxy(IntPtr L)
	{
		try
		{
			((TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useProxy = LuaRef.lua_toboolean(L, 2);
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
			((TimelineDynamicBindData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).intParam1 = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

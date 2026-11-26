using System;
using Lens.Gameplay.Tools.DialogueSystem;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsDialogueSystemFollowTargetDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FollowTargetData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 5, 5);
		Utils.RegisterFunc(L, -2, "path", _g_get_path);
		Utils.RegisterFunc(L, -2, "actorPath", _g_get_actorPath);
		Utils.RegisterFunc(L, -2, "nodePath", _g_get_nodePath);
		Utils.RegisterFunc(L, -2, "index", _g_get_index);
		Utils.RegisterFunc(L, -2, "followTargetType", _g_get_followTargetType);
		Utils.RegisterFunc(L, -1, "path", _s_set_path);
		Utils.RegisterFunc(L, -1, "actorPath", _s_set_actorPath);
		Utils.RegisterFunc(L, -1, "nodePath", _s_set_nodePath);
		Utils.RegisterFunc(L, -1, "index", _s_set_index);
		Utils.RegisterFunc(L, -1, "followTargetType", _s_set_followTargetType);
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
				FollowTargetData o = new FollowTargetData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.DialogueSystem.FollowTargetData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_path(IntPtr L)
	{
		try
		{
			FollowTargetData followTargetData = (FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, followTargetData.path);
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
			FollowTargetData followTargetData = (FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, followTargetData.actorPath);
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
			FollowTargetData followTargetData = (FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, followTargetData.nodePath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_index(IntPtr L)
	{
		try
		{
			FollowTargetData followTargetData = (FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, followTargetData.index);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_followTargetType(IntPtr L)
	{
		try
		{
			FollowTargetData followTargetData = (FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, followTargetData.followTargetType);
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
			((FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).path = Lua.lua_tostring(L, 2);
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
			((FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).actorPath = Lua.lua_tostring(L, 2);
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
			((FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).nodePath = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_index(IntPtr L)
	{
		try
		{
			((FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).index = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_followTargetType(IntPtr L)
	{
		try
		{
			((FollowTargetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).followTargetType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

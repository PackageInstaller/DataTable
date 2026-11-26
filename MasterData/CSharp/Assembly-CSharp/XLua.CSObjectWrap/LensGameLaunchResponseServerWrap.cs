using System;
using Lens;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameLaunchResponseServerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GameLaunchResponseServer);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 16, 16);
		Utils.RegisterFunc(L, -2, "name", _g_get_name);
		Utils.RegisterFunc(L, -2, "type", _g_get_type);
		Utils.RegisterFunc(L, -2, "addr", _g_get_addr);
		Utils.RegisterFunc(L, -2, "port", _g_get_port);
		Utils.RegisterFunc(L, -2, "bakGate", _g_get_bakGate);
		Utils.RegisterFunc(L, -2, "state", _g_get_state);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "tag", _g_get_tag);
		Utils.RegisterFunc(L, -2, "jobTag", _g_get_jobTag);
		Utils.RegisterFunc(L, -2, "tls", _g_get_tls);
		Utils.RegisterFunc(L, -2, "desc", _g_get_desc);
		Utils.RegisterFunc(L, -2, "pay", _g_get_pay);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "zoneId", _g_get_zoneId);
		Utils.RegisterFunc(L, -2, "timestamp", _g_get_timestamp);
		Utils.RegisterFunc(L, -2, "accountState", _g_get_accountState);
		Utils.RegisterFunc(L, -1, "name", _s_set_name);
		Utils.RegisterFunc(L, -1, "type", _s_set_type);
		Utils.RegisterFunc(L, -1, "addr", _s_set_addr);
		Utils.RegisterFunc(L, -1, "port", _s_set_port);
		Utils.RegisterFunc(L, -1, "bakGate", _s_set_bakGate);
		Utils.RegisterFunc(L, -1, "state", _s_set_state);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "tag", _s_set_tag);
		Utils.RegisterFunc(L, -1, "jobTag", _s_set_jobTag);
		Utils.RegisterFunc(L, -1, "tls", _s_set_tls);
		Utils.RegisterFunc(L, -1, "desc", _s_set_desc);
		Utils.RegisterFunc(L, -1, "pay", _s_set_pay);
		Utils.RegisterFunc(L, -1, "id", _s_set_id);
		Utils.RegisterFunc(L, -1, "zoneId", _s_set_zoneId);
		Utils.RegisterFunc(L, -1, "timestamp", _s_set_timestamp);
		Utils.RegisterFunc(L, -1, "accountState", _s_set_accountState);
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
				GameLaunchResponseServer o = new GameLaunchResponseServer();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.GameLaunchResponseServer constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_name(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_type(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameLaunchResponseServer.type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_addr(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.addr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_port(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameLaunchResponseServer.port);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bakGate(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.bakGate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_state(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameLaunchResponseServer.state);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tag(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.tag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jobTag(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.jobTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tls(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, gameLaunchResponseServer.tls);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_desc(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.desc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pay(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, gameLaunchResponseServer.pay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameLaunchResponseServer.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoneId(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameLaunchResponseServer.zoneId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timestamp(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, gameLaunchResponseServer.timestamp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_accountState(IntPtr L)
	{
		try
		{
			GameLaunchResponseServer gameLaunchResponseServer = (GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameLaunchResponseServer.accountState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_name(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).name = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_type(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).type = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_addr(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).addr = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_port(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).port = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bakGate(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bakGate = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_state(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).state = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tag(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tag = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_jobTag(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).jobTag = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tls(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tls = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_desc(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).desc = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pay(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pay = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_id(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).id = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoneId(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoneId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timestamp(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timestamp = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_accountState(IntPtr L)
	{
		try
		{
			((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).accountState = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

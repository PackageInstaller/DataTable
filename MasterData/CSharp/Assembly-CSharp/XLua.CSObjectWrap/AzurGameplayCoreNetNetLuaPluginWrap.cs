using System;
using Azur.Gameplay.Core.Net;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreNetNetLuaPluginWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NetLuaPlugin);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 1, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "ClearOnceListeners", _m_ClearOnceListeners);
		Utils.RegisterFunc(L, -2, "PluginType", _g_get_PluginType);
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
			if (LuaRef.lua_gettop(L) == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE))
			{
				NetLuaPlugin o = new NetLuaPlugin((LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable)));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetLuaPlugin constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetLuaPlugin netLuaPlugin = (NetLuaPlugin)objectTranslator.FastGetCSObj(L, 1);
			IChannel channel = (IChannel)objectTranslator.GetObject(L, 2, typeof(IChannel));
			netLuaPlugin.Initialize(channel);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearOnceListeners(IntPtr L)
	{
		try
		{
			((NetLuaPlugin)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearOnceListeners();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PluginType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetLuaPlugin netLuaPlugin = (NetLuaPlugin)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, netLuaPlugin.PluginType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

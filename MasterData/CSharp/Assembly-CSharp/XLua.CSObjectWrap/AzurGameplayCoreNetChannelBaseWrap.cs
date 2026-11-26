using System;
using Azur.Gameplay.Core.Net;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreNetChannelBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ChannelBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 14, 4, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Connect", _m_Connect);
		Utils.RegisterFunc(L, -3, "Disconnect", _m_Disconnect);
		Utils.RegisterFunc(L, -3, "Reconnect", _m_Reconnect);
		Utils.RegisterFunc(L, -3, "DisposeSocket", _m_DisposeSocket);
		Utils.RegisterFunc(L, -3, "Send", _m_Send);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "AddListenAll", _m_AddListenAll);
		Utils.RegisterFunc(L, -3, "RemoveListenAll", _m_RemoveListenAll);
		Utils.RegisterFunc(L, -3, "AddListener", _m_AddListener);
		Utils.RegisterFunc(L, -3, "RemoveListener", _m_RemoveListener);
		Utils.RegisterFunc(L, -3, "AddPlugin", _m_AddPlugin);
		Utils.RegisterFunc(L, -3, "GetPlugin", _m_GetPlugin);
		Utils.RegisterFunc(L, -2, "Name", _g_get_Name);
		Utils.RegisterFunc(L, -2, "Socket", _g_get_Socket);
		Utils.RegisterFunc(L, -2, "Connected", _g_get_Connected);
		Utils.RegisterFunc(L, -2, "SocketConnectTimeOut", _g_get_SocketConnectTimeOut);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.Core.Net.ChannelBase does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<object>(L, 2))
			{
				object param = objectTranslator.GetObject(L, 2, typeof(object));
				channelBase.Initialize(param);
				return 0;
			}
			if (num == 1)
			{
				channelBase.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.ChannelBase.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Connect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				string ipOrHost = Lua.lua_tostring(L, 2);
				int port = LuaRef.xlua_tointeger(L, 3);
				Action sucCallback = objectTranslator.GetDelegate<Action>(L, 4);
				Action failedCallback = objectTranslator.GetDelegate<Action>(L, 5);
				channelBase.Connect(ipOrHost, port, sucCallback, failedCallback);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				string ipOrHost2 = Lua.lua_tostring(L, 2);
				int port2 = LuaRef.xlua_tointeger(L, 3);
				Action sucCallback2 = objectTranslator.GetDelegate<Action>(L, 4);
				channelBase.Connect(ipOrHost2, port2, sucCallback2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string ipOrHost3 = Lua.lua_tostring(L, 2);
				int port3 = LuaRef.xlua_tointeger(L, 3);
				channelBase.Connect(ipOrHost3, port3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.ChannelBase.Connect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disconnect(IntPtr L)
	{
		try
		{
			ChannelBase channelBase = (ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isBreak = LuaRef.lua_toboolean(L, 2);
				channelBase.Disconnect(isBreak);
				return 0;
			}
			if (num == 1)
			{
				channelBase.Disconnect();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.ChannelBase.Disconnect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reconnect(IntPtr L)
	{
		try
		{
			((ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reconnect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeSocket(IntPtr L)
	{
		try
		{
			((ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeSocket();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Send(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			INetMsg msg = (INetMsg)objectTranslator.GetObject(L, 2, typeof(INetMsg));
			channelBase.Send(msg);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdate(IntPtr L)
	{
		try
		{
			((ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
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
			((ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddListenAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			OnNetMsgReceiveDelegate callback = objectTranslator.GetDelegate<OnNetMsgReceiveDelegate>(L, 2);
			channelBase.AddListenAll(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveListenAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			OnNetMsgReceiveDelegate callback = objectTranslator.GetDelegate<OnNetMsgReceiveDelegate>(L, 2);
			channelBase.RemoveListenAll(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			int msgId = LuaRef.xlua_tointeger(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			channelBase.AddListener(msgId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			int msgId = LuaRef.xlua_tointeger(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			channelBase.RemoveListener(msgId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPlugin(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			NetPluginBase plugin = (NetPluginBase)objectTranslator.GetObject(L, 2, typeof(NetPluginBase));
			channelBase.AddPlugin(plugin);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlugin(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ENetPluginType v);
			NetPluginBase plugin = channelBase.GetPlugin(v);
			objectTranslator.Push(L, plugin);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Name(IntPtr L)
	{
		try
		{
			ChannelBase channelBase = (ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, channelBase.Name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Socket(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChannelBase channelBase = (ChannelBase)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, channelBase.Socket);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Connected(IntPtr L)
	{
		try
		{
			ChannelBase channelBase = (ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, channelBase.Connected);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SocketConnectTimeOut(IntPtr L)
	{
		try
		{
			ChannelBase channelBase = (ChannelBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, channelBase.SocketConnectTimeOut);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

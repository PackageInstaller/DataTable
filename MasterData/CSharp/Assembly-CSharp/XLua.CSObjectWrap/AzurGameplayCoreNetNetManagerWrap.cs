using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.ErrCode;
using Protocal.ProtoID;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreNetNetManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NetManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 27, 9, 2);
		Utils.RegisterFunc(L, -4, "AddListener", _m_AddListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveListener", _m_RemoveListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "SendMessage", _m_SendMessage_xlua_st_);
		Utils.RegisterFunc(L, -4, "Connect", _m_Connect_xlua_st_);
		Utils.RegisterFunc(L, -4, "DisposeSocket", _m_DisposeSocket_xlua_st_);
		Utils.RegisterFunc(L, -4, "DisposeAllSocket", _m_DisposeAllSocket_xlua_st_);
		Utils.RegisterFunc(L, -4, "Disconnect", _m_Disconnect_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasSocket", _m_HasSocket_xlua_st_);
		Utils.RegisterFunc(L, -4, "DisposeChannel", _m_DisposeChannel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetChannel", _m_GetChannel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlugin", _m_GetPlugin_xlua_st_);
		Utils.RegisterFunc(L, -4, "PrintNetLog", _m_PrintNetLog_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowErrorCodeTip", _m_ShowErrorCodeTip_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterGameNetStateEvent", _m_RegisterGameNetStateEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterGameNetStateEvent", _m_UnregisterGameNetStateEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterGameConnectEvent", _m_RegisterGameConnectEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterGameConnectEvent", _m_UnregisterGameConnectEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackToLogin", _m_BackToLogin_xlua_st_);
		Utils.RegisterFunc(L, -4, "NetCommonTip", _m_NetCommonTip_xlua_st_);
		Utils.RegisterFunc(L, -4, "SendMessageLua", _m_SendMessageLua_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLuaProto", _m_AddLuaProto_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLuaProto", _m_RemoveLuaProto_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowNetMask", _m_ShowNetMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "HideNetMask", _m_HideNetMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearNetMask", _m_ClearNetMask_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "KEY_NetLogOpen_ENABLE", "KEY_NetLogOpen_ENABLE");
		Utils.RegisterFunc(L, -2, "IsOpenLog", _g_get_IsOpenLog);
		Utils.RegisterFunc(L, -2, "TcpSocketTimeout", _g_get_TcpSocketTimeout);
		Utils.RegisterFunc(L, -2, "EnableKcp", _g_get_EnableKcp);
		Utils.RegisterFunc(L, -2, "EnableSsl", _g_get_EnableSsl);
		Utils.RegisterFunc(L, -2, "SkipSslCertificateValidation", _g_get_SkipSslCertificateValidation);
		Utils.RegisterFunc(L, -2, "IsReconnecting", _g_get_IsReconnecting);
		Utils.RegisterFunc(L, -2, "PlayerID", _g_get_PlayerID);
		Utils.RegisterFunc(L, -2, "GameConnectStatus", _g_get_GameConnectStatus);
		Utils.RegisterFunc(L, -2, "EnableHeartReconnect", _g_get_EnableHeartReconnect);
		Utils.RegisterFunc(L, -1, "IsOpenLog", _s_set_IsOpenLog);
		Utils.RegisterFunc(L, -1, "EnableHeartReconnect", _s_set_EnableHeartReconnect);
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
				NetManager o = new NetManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetManager netManager = (NetManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<NetManager>.Options>(L, 2))
			{
				Singleton<NetManager>.Options options = (Singleton<NetManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<NetManager>.Options));
				netManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				netManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<OnNetMsgCallback>(L, 2) && objectTranslator.Assignable<NetChannel>(L, 3))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v);
				OnNetMsgCallback call = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				objectTranslator.Get(L, 3, out NetChannel v2);
				NetManager.AddListener(v, call, v2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v3);
				OnNetMsgCallback call2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				NetManager.AddListener(v3, call2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.AddListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<OnNetMsgCallback>(L, 2) && objectTranslator.Assignable<NetChannel>(L, 3))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v);
				OnNetMsgCallback call = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				objectTranslator.Get(L, 3, out NetChannel v2);
				NetManager.RemoveListener(v, call, v2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v3);
				OnNetMsgCallback call2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				NetManager.RemoveListener(v3, call2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.RemoveListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SendMessage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<IExtensible>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<NetChannel>(L, 5))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v);
				IExtensible data = (IExtensible)objectTranslator.GetObject(L, 2, typeof(IExtensible));
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				bool isMask = LuaRef.lua_toboolean(L, 4);
				objectTranslator.Get(L, 5, out NetChannel v2);
				NetManager.SendMessage(v, data, callback, isMask, v2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<IExtensible>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v3);
				IExtensible data2 = (IExtensible)objectTranslator.GetObject(L, 2, typeof(IExtensible));
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				bool isMask2 = LuaRef.lua_toboolean(L, 4);
				NetManager.SendMessage(v3, data2, callback2, isMask2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<IExtensible>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v4);
				IExtensible data3 = (IExtensible)objectTranslator.GetObject(L, 2, typeof(IExtensible));
				OnNetMsgCallback callback3 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				NetManager.SendMessage(v4, data3, callback3);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<IExtensible>(L, 2))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v5);
				IExtensible data4 = (IExtensible)objectTranslator.GetObject(L, 2, typeof(IExtensible));
				NetManager.SendMessage(v5, data4);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<CSProtoIDType>(L, 1))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v6);
				NetManager.SendMessage(v6);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.SendMessage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Connect_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<NetChannel>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				string ip = Lua.lua_tostring(L, 1);
				int port = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out NetChannel v);
				NetManager.Connect(sucCallback: objectTranslator.GetDelegate<Action>(L, 4), failedCallback: objectTranslator.GetDelegate<Action>(L, 5), ip: ip, port: port, channel: v);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<NetChannel>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				string ip2 = Lua.lua_tostring(L, 1);
				int port2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out NetChannel v2);
				NetManager.Connect(sucCallback: objectTranslator.GetDelegate<Action>(L, 4), ip: ip2, port: port2, channel: v2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<NetChannel>(L, 3))
			{
				string ip3 = Lua.lua_tostring(L, 1);
				int port3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out NetChannel v3);
				NetManager.Connect(ip3, port3, v3);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string ip4 = Lua.lua_tostring(L, 1);
				int port4 = LuaRef.xlua_tointeger(L, 2);
				NetManager.Connect(ip4, port4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.Connect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeSocket_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<NetChannel>(L, 1))
			{
				objectTranslator.Get(L, 1, out NetChannel v);
				NetManager.DisposeSocket(v);
				return 0;
			}
			if (num == 0)
			{
				NetManager.DisposeSocket();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.DisposeSocket!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeAllSocket_xlua_st_(IntPtr L)
	{
		try
		{
			NetManager.DisposeAllSocket();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disconnect_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<NetChannel>(L, 1))
			{
				objectTranslator.Get(L, 1, out NetChannel v);
				NetManager.Disconnect(v);
				return 0;
			}
			if (num == 0)
			{
				NetManager.Disconnect();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.Disconnect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasSocket_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<NetChannel>(L, 1))
			{
				objectTranslator.Get(L, 1, out NetChannel v);
				bool value = NetManager.HasSocket(v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 0)
			{
				bool value2 = NetManager.HasSocket();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.HasSocket!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeChannel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out NetChannel v);
			NetManager.DisposeChannel(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChannel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out NetChannel v);
			IChannel channel = NetManager.GetChannel(v);
			objectTranslator.PushAny(L, channel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlugin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out NetChannel v);
			objectTranslator.Get(L, 2, out ENetPluginType v2);
			NetPluginBase plugin = NetManager.GetPlugin(v, v2);
			objectTranslator.Push(L, plugin);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((NetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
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
			((NetManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PrintNetLog_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<CSProtoIDType>(L, 4))
			{
				Lua.lua_tostring(L, 1);
				LuaRef.xlua_tointeger(L, 2);
				objectTranslator.GetObject(L, 3, typeof(object));
				objectTranslator.Get(L, 4, out CSProtoIDType _);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				Lua.lua_tostring(L, 1);
				LuaRef.xlua_tointeger(L, 2);
				objectTranslator.GetObject(L, 3, typeof(object));
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				Lua.lua_tostring(L, 1);
				LuaRef.xlua_tointeger(L, 2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Lua.lua_tostring(L, 1);
				return 0;
			}
			if (num == 0)
			{
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.PrintNetLog!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowErrorCodeTip_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int protoId = LuaRef.xlua_tointeger(L, 1);
				int errCode = LuaRef.xlua_tointeger(L, 2);
				NetManager.ShowErrorCodeTip(protoId, errCode);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<CSProtoIDType>(L, 1) && objectTranslator.Assignable<ErrCodeType>(L, 2))
			{
				objectTranslator.Get(L, 1, out CSProtoIDType v);
				objectTranslator.Get(L, 2, out ErrCodeType v2);
				NetManager.ShowErrorCodeTip(v, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.ShowErrorCodeTip!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterGameNetStateEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EGameNetEvent v);
			IEventDispatcher<EGameNetEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EGameNetEvent>.Listener>(L, 2);
			NetManager.RegisterGameNetStateEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterGameNetStateEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EGameNetEvent v);
			IEventDispatcher<EGameNetEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EGameNetEvent>.Listener>(L, 2);
			NetManager.UnregisterGameNetStateEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterGameConnectEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EGameConnectStatus v);
			IEventDispatcher<EGameConnectStatus>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EGameConnectStatus>.Listener>(L, 2);
			NetManager.RegisterGameConnectEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterGameConnectEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EGameConnectStatus v);
			IEventDispatcher<EGameConnectStatus>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EGameConnectStatus>.Listener>(L, 2);
			NetManager.UnregisterGameConnectEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackToLogin_xlua_st_(IntPtr L)
	{
		try
		{
			NetManager.BackToLogin();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NetCommonTip_xlua_st_(IntPtr L)
	{
		try
		{
			NetManager.NetCommonTip((PageCommonTipParams)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(PageCommonTipParams)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SendMessageLua_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int protoId = LuaRef.xlua_tointeger(L, 1);
			byte[] bytes = Lua.lua_tobytes(L, 2);
			bool isMask = LuaRef.lua_toboolean(L, 3);
			bool isLogin = LuaRef.lua_toboolean(L, 4);
			objectTranslator.Get(L, 5, out NetChannel v);
			uint value = NetManager.SendMessageLua(protoId, bytes, isMask, isLogin, v);
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLuaProto_xlua_st_(IntPtr L)
	{
		try
		{
			NetManager.AddLuaProto((ushort)LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLuaProto_xlua_st_(IntPtr L)
	{
		try
		{
			NetManager.RemoveLuaProto((ushort)LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowNetMask_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				NetManager.ShowNetMask(Lua.lua_tostring(L, 1));
				return 0;
			}
			if (num == 0)
			{
				NetManager.ShowNetMask();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.ShowNetMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideNetMask_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string log = Lua.lua_tostring(L, 1);
				int num2 = LuaRef.xlua_tointeger(L, 2);
				NetManager.HideNetMask(log, num2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				NetManager.HideNetMask(Lua.lua_tostring(L, 1));
				return 0;
			}
			if (num == 0)
			{
				NetManager.HideNetMask();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Net.NetManager.HideNetMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearNetMask_xlua_st_(IntPtr L)
	{
		try
		{
			NetManager.ClearNetMask();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsOpenLog(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NetManager.IsOpenLog);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TcpSocketTimeout(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, NetManager.TcpSocketTimeout);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnableKcp(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NetManager.EnableKcp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnableSsl(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NetManager.EnableSsl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkipSslCertificateValidation(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NetManager.SkipSslCertificateValidation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsReconnecting(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NetManager.IsReconnecting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayerID(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushuint(L, NetManager.PlayerID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GameConnectStatus(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, NetManager.GameConnectStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnableHeartReconnect(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, NetManager.EnableHeartReconnect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsOpenLog(IntPtr L)
	{
		try
		{
			NetManager.IsOpenLog = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EnableHeartReconnect(IntPtr L)
	{
		try
		{
			NetManager.EnableHeartReconnect = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

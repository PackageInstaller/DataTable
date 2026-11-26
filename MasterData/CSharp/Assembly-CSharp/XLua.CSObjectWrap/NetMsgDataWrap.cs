using System;
using Azur.Gameplay.Core.Net;
using ProtoBuf;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class NetMsgDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NetMsgData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 9, 7);
		Utils.RegisterFunc(L, -3, "SetData", _m_SetData);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -2, "msgId", _g_get_msgId);
		Utils.RegisterFunc(L, -2, "callback", _g_get_callback);
		Utils.RegisterFunc(L, -2, "crc16", _g_get_crc16);
		Utils.RegisterFunc(L, -2, "errorId", _g_get_errorId);
		Utils.RegisterFunc(L, -2, "seqNo", _g_get_seqNo);
		Utils.RegisterFunc(L, -2, "bytes", _g_get_bytes);
		Utils.RegisterFunc(L, -2, "protoData", _g_get_protoData);
		Utils.RegisterFunc(L, -2, "pushSeq", _g_get_pushSeq);
		Utils.RegisterFunc(L, -2, "isMask", _g_get_isMask);
		Utils.RegisterFunc(L, -1, "crc16", _s_set_crc16);
		Utils.RegisterFunc(L, -1, "errorId", _s_set_errorId);
		Utils.RegisterFunc(L, -1, "seqNo", _s_set_seqNo);
		Utils.RegisterFunc(L, -1, "bytes", _s_set_bytes);
		Utils.RegisterFunc(L, -1, "protoData", _s_set_protoData);
		Utils.RegisterFunc(L, -1, "pushSeq", _s_set_pushSeq);
		Utils.RegisterFunc(L, -1, "isMask", _s_set_isMask);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "Get", _m_Get_xlua_st_);
		Utils.RegisterFunc(L, -4, "Return", _m_Return_xlua_st_);
		Utils.RegisterFunc(L, -4, "Count", _m_Count_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearCache", _m_ClearCache_xlua_st_);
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
				NetMsgData o = new NetMsgData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to NetMsgData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetMsgData o = NetMsgData.Get();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Return_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<NetMsgData>(L, 1) && objectTranslator.Assignable<RecycleProtoType>(L, 2))
			{
				NetMsgData obj = (NetMsgData)objectTranslator.GetObject(L, 1, typeof(NetMsgData));
				objectTranslator.Get(L, 2, out RecycleProtoType v);
				NetMsgData.Return(obj, v);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<NetMsgData>(L, 1))
			{
				NetMsgData.Return((NetMsgData)objectTranslator.GetObject(L, 1, typeof(NetMsgData)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to NetMsgData.Return!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Count_xlua_st_(IntPtr L)
	{
		try
		{
			int value = NetMsgData.Count();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCache_xlua_st_(IntPtr L)
	{
		try
		{
			NetMsgData.ClearCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetMsgData netMsgData = (NetMsgData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				ushort msgId = (ushort)LuaRef.xlua_tointeger(L, 2);
				uint seqNo = LuaRef.xlua_touint(L, 3);
				uint playerId = LuaRef.xlua_touint(L, 4);
				ushort errorId = (ushort)LuaRef.xlua_tointeger(L, 5);
				uint pushSeq = LuaRef.xlua_touint(L, 6);
				netMsgData.SetData(msgId, seqNo, playerId, errorId, pushSeq);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<IExtensible>(L, 4) && objectTranslator.Assignable<OnNetMsgCallback>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				ushort msgId2 = (ushort)LuaRef.xlua_tointeger(L, 2);
				uint playerId2 = LuaRef.xlua_touint(L, 3);
				IExtensible protoData = (IExtensible)objectTranslator.GetObject(L, 4, typeof(IExtensible));
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
				bool isMask = LuaRef.lua_toboolean(L, 6);
				netMsgData.SetData(msgId2, playerId2, protoData, callback, isMask);
				return 0;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<OnNetMsgCallback>(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				ushort msgId3 = (ushort)LuaRef.xlua_tointeger(L, 2);
				uint playerId3 = LuaRef.xlua_touint(L, 3);
				byte[] bytes = Lua.lua_tobytes(L, 4);
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
				bool isMask2 = LuaRef.lua_toboolean(L, 6);
				bool isLogin = LuaRef.lua_toboolean(L, 7);
				netMsgData.SetData(msgId3, playerId3, bytes, callback2, isMask2, isLogin);
				return 0;
			}
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && objectTranslator.Assignable<IExtensible>(L, 5) && objectTranslator.Assignable<OnNetMsgCallback>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				ushort msgId4 = (ushort)LuaRef.xlua_tointeger(L, 2);
				uint playerId4 = LuaRef.xlua_touint(L, 3);
				uint seqNo2 = LuaRef.xlua_touint(L, 4);
				IExtensible protoData2 = (IExtensible)objectTranslator.GetObject(L, 5, typeof(IExtensible));
				OnNetMsgCallback callback3 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 6);
				bool isMask3 = LuaRef.lua_toboolean(L, 7);
				netMsgData.SetData(msgId4, playerId4, seqNo2, protoData2, callback3, isMask3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to NetMsgData.SetData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_msgId(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, netMsgData.msgId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_callback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetMsgData netMsgData = (NetMsgData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, netMsgData.callback);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_crc16(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, netMsgData.crc16);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_errorId(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, netMsgData.errorId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_seqNo(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, netMsgData.seqNo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bytes(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, netMsgData.bytes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_protoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NetMsgData netMsgData = (NetMsgData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, netMsgData.protoData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pushSeq(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, netMsgData.pushSeq);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMask(IntPtr L)
	{
		try
		{
			NetMsgData netMsgData = (NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, netMsgData.isMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_crc16(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).crc16 = (ushort)LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_errorId(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).errorId = (ushort)LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_seqNo(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).seqNo = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bytes(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bytes = Lua.lua_tobytes(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_protoData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((NetMsgData)objectTranslator.FastGetCSObj(L, 1)).protoData = (IExtensible)objectTranslator.GetObject(L, 2, typeof(IExtensible));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pushSeq(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pushSeq = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isMask(IntPtr L)
	{
		try
		{
			((NetMsgData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isMask = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsMoveMsgWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MoveMsg);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 2, 1);
		Utils.RegisterFunc(L, -3, "SetMapId", _m_SetMapId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeMapId", _m_ShouldSerializeMapId);
		Utils.RegisterFunc(L, -3, "ResetMapId", _m_ResetMapId);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "moves", _g_get_moves);
		Utils.RegisterFunc(L, -2, "mapId", _g_get_mapId);
		Utils.RegisterFunc(L, -1, "mapId", _s_set_mapId);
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
				MoveMsg o = new MoveMsg();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.MoveMsg constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMapId(IntPtr L)
	{
		try
		{
			MoveMsg moveMsg = (MoveMsg)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint mapId = LuaRef.xlua_touint(L, 2);
			moveMsg.SetMapId(mapId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeMapId(IntPtr L)
	{
		try
		{
			bool value = ((MoveMsg)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeMapId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMapId(IntPtr L)
	{
		try
		{
			((MoveMsg)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMapId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((MoveMsg)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moves(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MoveMsg moveMsg = (MoveMsg)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, moveMsg.moves);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mapId(IntPtr L)
	{
		try
		{
			MoveMsg moveMsg = (MoveMsg)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, moveMsg.mapId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mapId(IntPtr L)
	{
		try
		{
			((MoveMsg)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mapId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

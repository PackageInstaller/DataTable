using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsAvatarPairWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarPair);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 2, 2);
		Utils.RegisterFunc(L, -3, "SetAvatarType", _m_SetAvatarType);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAvatarType", _m_ShouldSerializeAvatarType);
		Utils.RegisterFunc(L, -3, "ResetAvatarType", _m_ResetAvatarType);
		Utils.RegisterFunc(L, -3, "SetAvatarUrl", _m_SetAvatarUrl);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAvatarUrl", _m_ShouldSerializeAvatarUrl);
		Utils.RegisterFunc(L, -3, "ResetAvatarUrl", _m_ResetAvatarUrl);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "avatarType", _g_get_avatarType);
		Utils.RegisterFunc(L, -2, "avatarUrl", _g_get_avatarUrl);
		Utils.RegisterFunc(L, -1, "avatarType", _s_set_avatarType);
		Utils.RegisterFunc(L, -1, "avatarUrl", _s_set_avatarUrl);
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
				AvatarPair o = new AvatarPair();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.AvatarPair constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatarType(IntPtr L)
	{
		try
		{
			AvatarPair avatarPair = (AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string avatarType = Lua.lua_tostring(L, 2);
			avatarPair.SetAvatarType(avatarType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAvatarType(IntPtr L)
	{
		try
		{
			bool value = ((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAvatarType();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAvatarType(IntPtr L)
	{
		try
		{
			((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAvatarType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatarUrl(IntPtr L)
	{
		try
		{
			AvatarPair avatarPair = (AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string avatarUrl = Lua.lua_tostring(L, 2);
			avatarPair.SetAvatarUrl(avatarUrl);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAvatarUrl(IntPtr L)
	{
		try
		{
			bool value = ((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAvatarUrl();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAvatarUrl(IntPtr L)
	{
		try
		{
			((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAvatarUrl();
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
			((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarType(IntPtr L)
	{
		try
		{
			AvatarPair avatarPair = (AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarPair.avatarType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarUrl(IntPtr L)
	{
		try
		{
			AvatarPair avatarPair = (AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarPair.avatarUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatarType(IntPtr L)
	{
		try
		{
			((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).avatarType = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatarUrl(IntPtr L)
	{
		try
		{
			((AvatarPair)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).avatarUrl = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

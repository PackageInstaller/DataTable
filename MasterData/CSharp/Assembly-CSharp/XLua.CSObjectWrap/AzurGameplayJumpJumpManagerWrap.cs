using System;
using Azur.Gameplay.Jump;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayJumpJumpManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(JumpManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "JumpTo", _m_JumpTo);
		Utils.RegisterFunc(L, -3, "JumpToCs", _m_JumpToCs);
		Utils.RegisterFunc(L, -3, "CheckCanJump", _m_CheckCanJump);
		Utils.RegisterFunc(L, -3, "CheckJumpFuncOpen", _m_CheckJumpFuncOpen);
		Utils.RegisterFunc(L, -3, "LockJump", _m_LockJump);
		Utils.RegisterFunc(L, -3, "CheckMapCollectionJumpSystemUnlock", _m_CheckMapCollectionJumpSystemUnlock);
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
				JumpManager o = new JumpManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Jump.JumpManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_JumpTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JumpManager jumpManager = (JumpManager)objectTranslator.FastGetCSObj(L, 1);
			int jumpId = LuaRef.xlua_tointeger(L, 2);
			LuaTable luaTable = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			bool ignoreProxyType = LuaRef.lua_toboolean(L, 4);
			bool value = jumpManager.JumpTo(jumpId, luaTable, ignoreProxyType);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_JumpToCs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JumpManager jumpManager = (JumpManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<JumpParamBase>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int jumpId = LuaRef.xlua_tointeger(L, 2);
				JumpParamBase extraParam = (JumpParamBase)objectTranslator.GetObject(L, 3, typeof(JumpParamBase));
				bool ignoreProxyType = LuaRef.lua_toboolean(L, 4);
				bool value = jumpManager.JumpToCs(jumpId, extraParam, ignoreProxyType);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<JumpParamBase>(L, 3))
			{
				int jumpId2 = LuaRef.xlua_tointeger(L, 2);
				JumpParamBase extraParam2 = (JumpParamBase)objectTranslator.GetObject(L, 3, typeof(JumpParamBase));
				bool value2 = jumpManager.JumpToCs(jumpId2, extraParam2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int jumpId3 = LuaRef.xlua_tointeger(L, 2);
				bool value3 = jumpManager.JumpToCs(jumpId3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Jump.JumpManager.JumpToCs!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanJump(IntPtr L)
	{
		try
		{
			JumpManager jumpManager = (JumpManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int jumpId = LuaRef.xlua_tointeger(L, 2);
			bool value = jumpManager.CheckCanJump(jumpId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckJumpFuncOpen(IntPtr L)
	{
		try
		{
			JumpManager jumpManager = (JumpManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int jumpId = LuaRef.xlua_tointeger(L, 2);
			bool value = jumpManager.CheckJumpFuncOpen(jumpId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LockJump(IntPtr L)
	{
		try
		{
			JumpManager jumpManager = (JumpManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool lockState = LuaRef.lua_toboolean(L, 2);
			string tipWords = Lua.lua_tostring(L, 3);
			jumpManager.LockJump(lockState, tipWords);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMapCollectionJumpSystemUnlock(IntPtr L)
	{
		try
		{
			JumpManager jumpManager = (JumpManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int jumpId = LuaRef.xlua_tointeger(L, 2);
			bool value = jumpManager.CheckMapCollectionJumpSystemUnlock(jumpId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

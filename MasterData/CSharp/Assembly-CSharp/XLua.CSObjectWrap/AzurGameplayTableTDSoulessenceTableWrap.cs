using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSoulessenceTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSoulessenceTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "GetProperty", _m_GetProperty_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStoryLock", _m_GetStoryLock_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAvatarTexture", _m_GetAvatarTexture_xlua_st_);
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
				TDSoulessenceTable o = new TDSoulessenceTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSoulessenceTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetProperty_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int id = LuaRef.xlua_tointeger(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			int rank = LuaRef.xlua_tointeger(L, 3);
			Dictionary<int, int> property = TDSoulessenceTable.GetProperty(id, level, rank);
			objectTranslator.Push(L, property);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStoryLock_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> storyLock = TDSoulessenceTable.GetStoryLock(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, storyLock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAvatarTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessence v);
			int index = LuaRef.xlua_tointeger(L, 2);
			string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref v, index);
			Lua.lua_pushstring(L, avatarTexture);
			objectTranslator.Push(L, v);
			objectTranslator.Update(L, 1, v);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

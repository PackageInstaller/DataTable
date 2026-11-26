using System;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSoulessenceLevelTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSoulessenceLevelTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "GetTplById", _m_GetTplById_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetExp", _m_GetExp_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetExpAll", _m_GetExpAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLv", _m_GetLv_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMaxLevel", _m_GetMaxLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTplByExp", _m_GetTplByExp_xlua_st_);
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
				TDSoulessenceLevelTable o = new TDSoulessenceLevelTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSoulessenceLevelTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTplById_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int lv = LuaRef.xlua_tointeger(L, 1);
			int rarity = LuaRef.xlua_tointeger(L, 2);
			TDSoulessenceLevel tplById = TDSoulessenceLevelTable.GetTplById(lv, rarity);
			objectTranslator.Push(L, tplById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExp_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			int exp = TDSoulessenceLevelTable.GetExp(v);
			LuaRef.xlua_pushinteger(L, exp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExpAll_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			int expAll = TDSoulessenceLevelTable.GetExpAll(v);
			LuaRef.xlua_pushinteger(L, expAll);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLv_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			int lv = TDSoulessenceLevelTable.GetLv(v);
			LuaRef.xlua_pushinteger(L, lv);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			int maxLevel = TDSoulessenceLevelTable.GetMaxLevel(v);
			LuaRef.xlua_pushinteger(L, maxLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTplByExp_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int exp = LuaRef.xlua_tointeger(L, 1);
			int quality = LuaRef.xlua_tointeger(L, 2);
			TDSoulessenceLevel tplByExp = TDSoulessenceLevelTable.GetTplByExp(exp, quality);
			objectTranslator.Push(L, tplByExp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

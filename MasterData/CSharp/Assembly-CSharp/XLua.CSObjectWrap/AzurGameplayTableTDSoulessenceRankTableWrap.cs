using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSoulessenceRankTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSoulessenceRankTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "GetChildren", _m_GetChildren_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRankUpAttributeAll", _m_GetRankUpAttributeAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRankUpTableDataByIdAndRank", _m_GetRankUpTableDataByIdAndRank_xlua_st_);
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
				TDSoulessenceRankTable o = new TDSoulessenceRankTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSoulessenceRankTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChildren_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, children);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRankUpAttributeAll_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int soulessenceId = LuaRef.xlua_tointeger(L, 1);
			int rank = LuaRef.xlua_tointeger(L, 2);
			Dictionary<int, float> rankUpAttributeAll = TDSoulessenceRankTable.GetRankUpAttributeAll(soulessenceId, rank);
			objectTranslator.Push(L, rankUpAttributeAll);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRankUpTableDataByIdAndRank_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int soulessenceId = LuaRef.xlua_tointeger(L, 1);
			int rank = LuaRef.xlua_tointeger(L, 2);
			TDSoulessenceRank rankUpTableDataByIdAndRank = TDSoulessenceRankTable.GetRankUpTableDataByIdAndRank(soulessenceId, rank);
			objectTranslator.Push(L, rankUpTableDataByIdAndRank);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

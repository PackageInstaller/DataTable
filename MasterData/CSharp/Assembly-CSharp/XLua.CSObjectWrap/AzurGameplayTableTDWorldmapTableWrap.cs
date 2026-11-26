using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDWorldmapTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDWorldmapTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "GetFieldHeadIndex2", _m_GetFieldHeadIndex2);
		Utils.RegisterFunc(L, -3, "GetData_", _m_GetData_);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 12, 1, 0);
		Utils.RegisterFunc(L, -4, "GetAllData", _m_GetAllData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetInstance", _m_GetInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetData", _m_GetData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDataNullable", _m_GetDataNullable_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllDataBySpawnerId", _m_GetAllDataBySpawnerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllDataByTagId", _m_GetAllDataByTagId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldMapsByCityId", _m_GetWorldMapsByCityId_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeLoadedWorldMapTable", _m_ChangeLoadedWorldMapTable_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearSubTablesExceptLoadedCity", _m_ClearSubTablesExceptLoadedCity_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsDynamicObject", _m_IsDynamicObject_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "TABLE_NAME", "worldmap");
		Utils.RegisterFunc(L, -2, "hasAdditionalWorldMap", _g_get_hasAdditionalWorldMap);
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
				TDWorldmapTable o = new TDWorldmapTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDWorldmapTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((TDWorldmapTable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TDWorldmap> allData = TDWorldmapTable.GetAllData(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, allData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFieldHeadIndex2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<string, int> fieldHeadIndex = ((TDWorldmapTable)objectTranslator.FastGetCSObj(L, 1)).GetFieldHeadIndex2();
			objectTranslator.Push(L, fieldHeadIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SubTDWorldMapTable instance = TDWorldmapTable.GetInstance(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, instance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int worldMapId = LuaRef.xlua_tointeger(L, 1);
			int cityId = LuaRef.xlua_tointeger(L, 2);
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, cityId);
			objectTranslator.Push(L, data);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDataNullable_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int worldMapId = LuaRef.xlua_tointeger(L, 1);
			int cityId = LuaRef.xlua_tointeger(L, 2);
			TDWorldmap? dataNullable = TDWorldmapTable.GetDataNullable(worldMapId, cityId);
			objectTranslator.PushAny(L, dataNullable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetData_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDWorldmapTable tDWorldmapTable = (TDWorldmapTable)objectTranslator.FastGetCSObj(L, 1);
			int worldMapId = LuaRef.xlua_tointeger(L, 2);
			int cityId = LuaRef.xlua_tointeger(L, 3);
			TDWorldmap data_ = tDWorldmapTable.GetData_(worldMapId, cityId);
			objectTranslator.Push(L, data_);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllDataBySpawnerId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int cityId = LuaRef.xlua_tointeger(L, 1);
			int spawnerId = LuaRef.xlua_tointeger(L, 2);
			List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(cityId, spawnerId);
			objectTranslator.Push(L, allDataBySpawnerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllDataByTagId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int cityId = LuaRef.xlua_tointeger(L, 1);
			int tagId = LuaRef.xlua_tointeger(L, 2);
			List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(cityId, tagId);
			objectTranslator.Push(L, allDataByTagId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldMapsByCityId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.PushAny(L, worldMapsByCityId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeLoadedWorldMapTable_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int cityId = LuaRef.xlua_tointeger(L, 1);
				bool isAddition = LuaRef.lua_toboolean(L, 2);
				TDWorldmapTable.ChangeLoadedWorldMapTable(cityId, isAddition);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				TDWorldmapTable.ChangeLoadedWorldMapTable(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDWorldmapTable.ChangeLoadedWorldMapTable!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearSubTablesExceptLoadedCity_xlua_st_(IntPtr L)
	{
		try
		{
			TDWorldmapTable.ClearSubTablesExceptLoadedCity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsDynamicObject_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = TDWorldmapTable.IsDynamicObject(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasAdditionalWorldMap(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TDWorldmapTable.hasAdditionalWorldMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

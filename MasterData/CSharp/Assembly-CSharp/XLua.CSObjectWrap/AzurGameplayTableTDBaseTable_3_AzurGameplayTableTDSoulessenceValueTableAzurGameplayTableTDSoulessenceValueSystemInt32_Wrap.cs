using System;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDBaseTable_3_AzurGameplayTableTDSoulessenceValueTableAzurGameplayTableTDSoulessenceValueSystemInt32_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 14, 2, 0);
		Utils.RegisterFunc(L, -3, "Dump", _m_Dump);
		Utils.RegisterFunc(L, -3, "HasKey", _m_HasKey);
		Utils.RegisterFunc(L, -3, "GetRowOffset", _m_GetRowOffset);
		Utils.RegisterFunc(L, -3, "GetKeysEnumerator", _m_GetKeysEnumerator);
		Utils.RegisterFunc(L, -3, "GetEnumerator", _m_GetEnumerator);
		Utils.RegisterFunc(L, -3, "ClearDatas", _m_ClearDatas);
		Utils.RegisterFunc(L, -3, "GetInt", _m_GetInt);
		Utils.RegisterFunc(L, -3, "GetFloat", _m_GetFloat);
		Utils.RegisterFunc(L, -3, "GetBool", _m_GetBool);
		Utils.RegisterFunc(L, -3, "GetInt64", _m_GetInt64);
		Utils.RegisterFunc(L, -3, "GetVec2", _m_GetVec2);
		Utils.RegisterFunc(L, -3, "GetVec3", _m_GetVec3);
		Utils.RegisterFunc(L, -3, "GetVString", _m_GetVString);
		Utils.RegisterFunc(L, -3, "GetTableName", _m_GetTableName);
		Utils.RegisterFunc(L, -2, "metaData", _g_get_metaData);
		Utils.RegisterFunc(L, -2, "count", _g_get_count);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 1);
		Utils.RegisterFunc(L, -4, "GetInstance", _m_GetInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetData", _m_GetData_xlua_st_);
		Utils.RegisterFunc(L, -2, "UseFieldName", _g_get_UseFieldName);
		Utils.RegisterFunc(L, -1, "UseFieldName", _s_set_UseFieldName);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.Table.TDBaseTable<Azur.Gameplay.Table.TDSoulessenceValueTable, Azur.Gameplay.Table.TDSoulessenceValue, int> does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				TDSoulessenceValueTable instance = TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetInstance(LuaRef.lua_toboolean(L, 1));
				objectTranslator.Push(L, instance);
				return 1;
			}
			if (num == 0)
			{
				TDSoulessenceValueTable instance2 = TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetInstance();
				objectTranslator.Push(L, instance2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDBaseTable<Azur.Gameplay.Table.TDSoulessenceValueTable, Azur.Gameplay.Table.TDSoulessenceValue, int>.GetInstance!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dump(IntPtr L)
	{
		try
		{
			((TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dump();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasKey(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			bool value = tDBaseTable.HasKey(key);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRowOffset(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			int rowOffset = tDBaseTable.GetRowOffset(key);
			LuaRef.xlua_pushinteger(L, rowOffset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKeysEnumerator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.TableKeyEnumerator keysEnumerator = ((TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)objectTranslator.FastGetCSObj(L, 1)).GetKeysEnumerator();
			objectTranslator.Push(L, keysEnumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnumerator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.TableEnumerator enumerator = ((TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
			objectTranslator.Push(L, enumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearDatas(IntPtr L)
	{
		try
		{
			((TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearDatas();
			return 0;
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
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				TDSoulessenceValue data = TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetData(LuaRef.xlua_tointeger(L, 1));
				objectTranslator.Push(L, data);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int key = LuaRef.xlua_tointeger(L, 1);
				bool showErrorTips = LuaRef.lua_toboolean(L, 2);
				TDSoulessenceValue data2 = TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.GetData(key, showErrorTips);
				objectTranslator.Push(L, data2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDBaseTable<Azur.Gameplay.Table.TDSoulessenceValueTable, Azur.Gameplay.Table.TDSoulessenceValue, int>.GetData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInt(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			int value = tDBaseTable.GetInt(offset, index);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFloat(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			float num = tDBaseTable.GetFloat(offset, index);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBool(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			bool value = tDBaseTable.GetBool(offset, index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInt64(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			long @int = tDBaseTable.GetInt64(offset, index);
			LuaRef.lua_pushint64(L, @int);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVec2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)objectTranslator.FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			Vector2 vec = tDBaseTable.GetVec2(offset, index);
			objectTranslator.PushUnityEngineVector2(L, vec);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVec3(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)objectTranslator.FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			Vector3 vec = tDBaseTable.GetVec3(offset, index);
			objectTranslator.PushUnityEngineVector3(L, vec);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetVString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)objectTranslator.FastGetCSObj(L, 1);
			int offset = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			VString vString = tDBaseTable.GetVString(offset, index);
			objectTranslator.Push(L, vString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTableName(IntPtr L)
	{
		try
		{
			string tableName = ((TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTableName();
			Lua.lua_pushstring(L, tableName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_metaData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tDBaseTable.metaData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_count(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int> tDBaseTable = (TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tDBaseTable.count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UseFieldName(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.UseFieldName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UseFieldName(IntPtr L)
	{
		try
		{
			TDBaseTable<TDSoulessenceValueTable, TDSoulessenceValue, int>.UseFieldName = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

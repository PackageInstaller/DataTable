using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreTableTableMgrWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TableMgr);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 36, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "ClearAllLang", _m_ClearAllLang);
		Utils.RegisterFunc(L, -3, "InternalGetLangValue", _m_InternalGetLangValue);
		Utils.RegisterFunc(L, -3, "LoadPreloadTable", _m_LoadPreloadTable);
		Utils.RegisterFunc(L, -3, "LoadTable", _m_LoadTable);
		Utils.RegisterFunc(L, -3, "SyncReadEditor", _m_SyncReadEditor);
		Utils.RegisterFunc(L, -3, "ReloadLangTables", _m_ReloadLangTables);
		Utils.RegisterFunc(L, -3, "GetLangString", _m_GetLangString);
		Utils.RegisterFunc(L, -3, "TryGetObj", _m_TryGetObj);
		Utils.RegisterFunc(L, -3, "SetObj", _m_SetObj);
		Utils.RegisterFunc(L, -3, "GetListStrIntDict", _m_GetListStrIntDict);
		Utils.RegisterFunc(L, -3, "GetInt", _m_GetInt);
		Utils.RegisterFunc(L, -3, "GetFloat", _m_GetFloat);
		Utils.RegisterFunc(L, -3, "GetBool", _m_GetBool);
		Utils.RegisterFunc(L, -3, "GetVec2", _m_GetVec2);
		Utils.RegisterFunc(L, -3, "GetVec3", _m_GetVec3);
		Utils.RegisterFunc(L, -3, "GetAttrScale", _m_GetAttrScale);
		Utils.RegisterFunc(L, -3, "SetAttrScale", _m_SetAttrScale);
		Utils.RegisterFunc(L, -3, "GetIntIntDict", _m_GetIntIntDict);
		Utils.RegisterFunc(L, -3, "GetIntFloatDict", _m_GetIntFloatDict);
		Utils.RegisterFunc(L, -3, "GetFloatIntDict", _m_GetFloatIntDict);
		Utils.RegisterFunc(L, -3, "GetStrFloatDict", _m_GetStrFloatDict);
		Utils.RegisterFunc(L, -3, "GetStrStrDict", _m_GetStrStrDict);
		Utils.RegisterFunc(L, -3, "GetStrIntDict", _m_GetStrIntDict);
		Utils.RegisterFunc(L, -3, "GetStrBoolDict", _m_GetStrBoolDict);
		Utils.RegisterFunc(L, -3, "GetStrArray", _m_GetStrArray);
		Utils.RegisterFunc(L, -3, "GetListInt", _m_GetListInt);
		Utils.RegisterFunc(L, -3, "GetListFloat", _m_GetListFloat);
		Utils.RegisterFunc(L, -3, "GetListStr", _m_GetListStr);
		Utils.RegisterFunc(L, -3, "GetWorldPathNodeListVector3", _m_GetWorldPathNodeListVector3);
		Utils.RegisterFunc(L, -3, "GetListListInt", _m_GetListListInt);
		Utils.RegisterFunc(L, -3, "GetListListFloat", _m_GetListListFloat);
		Utils.RegisterFunc(L, -3, "GetListListStr", _m_GetListListStr);
		Utils.RegisterFunc(L, -3, "GetLangStr", _m_GetLangStr);
		Utils.RegisterFunc(L, -3, "GetListLangStr", _m_GetListLangStr);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 10, 2, 0);
		Utils.RegisterFunc(L, -4, "GetTableOffset", _m_GetTableOffset_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStreamReader", _m_GetStreamReader_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearAll", _m_ClearAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "TableLoadReady", _m_TableLoadReady_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLangValue", _m_GetLangValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "ProcessKoreanText", _m_ProcessKoreanText_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckLangTableLoaded", _m_CheckLangTableLoaded_xlua_st_);
		Utils.RegisterFunc(L, -4, "TestReadEditor", _m_TestReadEditor_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetXYZ", _m_GetXYZ_xlua_st_);
		Utils.RegisterFunc(L, -2, "MMapValid", _g_get_MMapValid);
		Utils.RegisterFunc(L, -2, "mmapStream", _g_get_mmapStream);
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
				TableMgr o = new TableMgr();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTableOffset_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string tableName = Lua.lua_tostring(L, 1);
				string lang = Lua.lua_tostring(L, 2);
				int tableOffset = TableMgr.GetTableOffset(tableName, lang);
				LuaRef.xlua_pushinteger(L, tableOffset);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				int tableOffset2 = TableMgr.GetTableOffset(Lua.lua_tostring(L, 1));
				LuaRef.xlua_pushinteger(L, tableOffset2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.GetTableOffset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStreamReader_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string tableName = Lua.lua_tostring(L, 1);
				string lang = Lua.lua_tostring(L, 2);
				TableMgr.GetStreamReader(tableName, lang, out var reader, out var isLoad);
				objectTranslator.PushAny(L, reader);
				LuaRef.lua_pushboolean(L, isLoad);
				return 2;
			}
			if (num == 4 && objectTranslator.Assignable<TDTableMetaData>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				TDTableMetaData metaData = (TDTableMetaData)objectTranslator.GetObject(L, 1, typeof(TDTableMetaData));
				string tableName2 = Lua.lua_tostring(L, 2);
				string lang2 = Lua.lua_tostring(L, 3);
				bool forceRead = LuaRef.lua_toboolean(L, 4);
				TableMgr.GetStreamReader(metaData, tableName2, lang2, out var reader2, forceRead);
				objectTranslator.PushAny(L, reader2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<TDTableMetaData>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				TDTableMetaData metaData2 = (TDTableMetaData)objectTranslator.GetObject(L, 1, typeof(TDTableMetaData));
				string tableName3 = Lua.lua_tostring(L, 2);
				string lang3 = Lua.lua_tostring(L, 3);
				TableMgr.GetStreamReader(metaData2, tableName3, lang3, out var reader3);
				objectTranslator.PushAny(L, reader3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.GetStreamReader!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAll_xlua_st_(IntPtr L)
	{
		try
		{
			TableMgr.ClearAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<TableMgr>.Options>(L, 2))
			{
				Singleton<TableMgr>.Options options = (Singleton<TableMgr>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<TableMgr>.Options));
				tableMgr.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				tableMgr.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((TableMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllLang(IntPtr L)
	{
		try
		{
			((TableMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllLang();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TableLoadReady_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = TableMgr.TableLoadReady();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLangValue_xlua_st_(IntPtr L)
	{
		try
		{
			string text = Lua.lua_tostring(L, 1);
			long key = LuaRef.lua_toint64(L, 2);
			string langValue = TableMgr.GetLangValue(text, key);
			Lua.lua_pushstring(L, langValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ProcessKoreanText_xlua_st_(IntPtr L)
	{
		try
		{
			string str = TableMgr.ProcessKoreanText(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InternalGetLangValue(IntPtr L)
	{
		try
		{
			TableMgr tableMgr = (TableMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string text = Lua.lua_tostring(L, 2);
			long key = LuaRef.lua_toint64(L, 3);
			string str = tableMgr.InternalGetLangValue(text, key);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadPreloadTable(IntPtr L)
	{
		try
		{
			((TableMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LoadPreloadTable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadTable(IntPtr L)
	{
		try
		{
			((TableMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LoadTable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncReadEditor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			TDTableMetaData metaData = (TDTableMetaData)objectTranslator.GetObject(L, 2, typeof(TDTableMetaData));
			tableMgr.SyncReadEditor(metaData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReloadLangTables(IntPtr L)
	{
		try
		{
			((TableMgr)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReloadLangTables();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckLangTableLoaded_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string tableName = Lua.lua_tostring(L, 1);
				bool isLoad = LuaRef.lua_toboolean(L, 2);
				bool value = TableMgr.CheckLangTableLoaded(tableName, isLoad);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				bool value2 = TableMgr.CheckLangTableLoaded(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.CheckLangTableLoaded!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLangString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			string text = Lua.lua_tostring(L, 2);
			string key = Lua.lua_tostring(L, 3);
			TDLangCommon langString = tableMgr.GetLangString(text, key);
			objectTranslator.Push(L, langString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TestReadEditor_xlua_st_(IntPtr L)
	{
		try
		{
			TableMgr.TestReadEditor((TDTableMetaData)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(TDTableMetaData)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int rowOffset = LuaRef.xlua_tointeger(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				bool value = tableMgr.TryGetObj(rowOffset, index, out var obj);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushAny(L, obj);
				return 2;
			}
			if (num == 2 && objectTranslator.Assignable<VString>(L, 2))
			{
				objectTranslator.Get(L, 2, out VString v);
				bool value2 = tableMgr.TryGetObj(v, out var obj2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushAny(L, obj2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.TryGetObj!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<object>(L, 4))
			{
				int rowOffset = LuaRef.xlua_tointeger(L, 2);
				int index = LuaRef.xlua_tointeger(L, 3);
				object obj = objectTranslator.GetObject(L, 4, typeof(object));
				tableMgr.SetObj(rowOffset, index, obj);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<VString>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				objectTranslator.Get(L, 2, out VString v);
				object obj2 = objectTranslator.GetObject(L, 3, typeof(object));
				tableMgr.SetObj(v, obj2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.SetObj!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListStrIntDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<KeyValuePair<string, KeyValuePair<string, int>>> listStrIntDict = tableMgr.GetListStrIntDict(v);
			objectTranslator.Push(L, listStrIntDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			int value = tableMgr.GetInt(v);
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
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			float num = tableMgr.GetFloat(v);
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
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			bool value = tableMgr.GetBool(v);
			LuaRef.lua_pushboolean(L, value);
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
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Vector2 vec = tableMgr.GetVec2(v);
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
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Vector3 vec = tableMgr.GetVec3(v);
			objectTranslator.PushUnityEngineVector3(L, vec);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttrScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				bool attrScale = tableMgr.GetAttrScale(id, out var dict);
				LuaRef.lua_pushboolean(L, attrScale);
				objectTranslator.Push(L, dict);
				return 2;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<VString>(L, 3))
			{
				int id2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out VString v);
				Dictionary<int, List<AttScale>> attrScale2 = tableMgr.GetAttrScale(id2, v);
				objectTranslator.Push(L, attrScale2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Table.TableMgr.GetAttrScale!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAttrScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			Dictionary<int, List<AttScale>> dict = (Dictionary<int, List<AttScale>>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, List<AttScale>>));
			tableMgr.SetAttrScale(id, dict);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIntIntDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<int, int> intIntDict = tableMgr.GetIntIntDict(v);
			objectTranslator.Push(L, intIntDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIntFloatDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<int, float> intFloatDict = tableMgr.GetIntFloatDict(v);
			objectTranslator.Push(L, intFloatDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFloatIntDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<float, int> floatIntDict = tableMgr.GetFloatIntDict(v);
			objectTranslator.Push(L, floatIntDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStrFloatDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<string, float> strFloatDict = tableMgr.GetStrFloatDict(v);
			objectTranslator.Push(L, strFloatDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStrStrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<string, string> strStrDict = tableMgr.GetStrStrDict(v);
			objectTranslator.Push(L, strStrDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStrIntDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<string, int> strIntDict = tableMgr.GetStrIntDict(v);
			objectTranslator.Push(L, strIntDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStrBoolDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			Dictionary<string, bool> strBoolDict = tableMgr.GetStrBoolDict(v);
			objectTranslator.Push(L, strBoolDict);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStrArray(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			string[] strArray = tableMgr.GetStrArray(v);
			objectTranslator.Push(L, strArray);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListInt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<int> listInt = tableMgr.GetListInt(v);
			objectTranslator.Push(L, listInt);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListFloat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<float> listFloat = tableMgr.GetListFloat(v);
			objectTranslator.Push(L, listFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<string> listStr = tableMgr.GetListStr(v);
			objectTranslator.Push(L, listStr);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldPathNodeListVector3(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<Vector3> worldPathNodeListVector = tableMgr.GetWorldPathNodeListVector3(v);
			objectTranslator.Push(L, worldPathNodeListVector);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListListInt(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<List<int>> listListInt = tableMgr.GetListListInt(v);
			objectTranslator.Push(L, listListInt);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListListFloat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<List<float>> listListFloat = tableMgr.GetListListFloat(v);
			objectTranslator.Push(L, listListFloat);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListListStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out VString v);
			List<List<string>> listListStr = tableMgr.GetListListStr(v);
			objectTranslator.Push(L, listListStr);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLangStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			string text = Lua.lua_tostring(L, 2);
			objectTranslator.Get(L, 3, out VString v);
			LangString langStr = tableMgr.GetLangStr(text, v);
			objectTranslator.Push(L, langStr);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListLangStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TableMgr tableMgr = (TableMgr)objectTranslator.FastGetCSObj(L, 1);
			string text = Lua.lua_tostring(L, 2);
			objectTranslator.Get(L, 3, out VString v);
			List<LangString> listLangStr = tableMgr.GetListLangStr(text, v);
			objectTranslator.Push(L, listLangStr);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetXYZ_xlua_st_(IntPtr L)
	{
		try
		{
			TableMgr.GetXYZ((IReadOnlyList<float>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(IReadOnlyList<float>)), out var x, out var y, out var z);
			LuaRef.lua_pushnumber(L, x);
			LuaRef.lua_pushnumber(L, y);
			LuaRef.lua_pushnumber(L, z);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MMapValid(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, TableMgr.MMapValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mmapStream(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).PushAny(L, TableMgr.mmapStream);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDGameTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDGameTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 0, 0);
		Utils.RegisterFunc(L, -4, "QueryVector2", _m_QueryVector2_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryVector3", _m_QueryVector3_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryInt", _m_QueryInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryBool", _m_QueryBool_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryFloat", _m_QueryFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryString", _m_QueryString_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryList", _m_QueryList_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryListString", _m_QueryListString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDataByDefaultInt", _m_GetDataByDefaultInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetData", _m_GetData_xlua_st_);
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
				TDGameTable o = new TDGameTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryVector2_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ConstType>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
			{
				objectTranslator.Get(L, 1, out ConstType v);
				objectTranslator.Get(L, 2, out Vector2 val);
				Vector2 val2 = TDGameTable.QueryVector2(v, val);
				objectTranslator.PushUnityEngineVector2(L, val2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ConstType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ConstType v2);
				Vector2 val3 = TDGameTable.QueryVector2(v2);
				objectTranslator.PushUnityEngineVector2(L, val3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable.QueryVector2!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryVector3_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ConstType>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 1, out ConstType v);
				objectTranslator.Get(L, 2, out Vector3 val);
				Vector3 val2 = TDGameTable.QueryVector3(v, val);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ConstType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ConstType v2);
				Vector3 val3 = TDGameTable.QueryVector3(v2);
				objectTranslator.PushUnityEngineVector3(L, val3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable.QueryVector3!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryInt_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ConstType>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out ConstType v);
				int defaultValue = LuaRef.xlua_tointeger(L, 2);
				int value = TDGameTable.QueryInt(v, defaultValue);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ConstType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ConstType v2);
				int value2 = TDGameTable.QueryInt(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable.QueryInt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryBool_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ConstType>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out ConstType v);
				bool defaultValue = LuaRef.lua_toboolean(L, 2);
				bool value = TDGameTable.QueryBool(v, defaultValue);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ConstType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ConstType v2);
				bool value2 = TDGameTable.QueryBool(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable.QueryBool!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryFloat_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ConstType>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out ConstType v);
				float defaultValue = (float)LuaRef.lua_tonumber(L, 2);
				float num2 = TDGameTable.QueryFloat(v, defaultValue);
				LuaRef.lua_pushnumber(L, num2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ConstType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ConstType v2);
				float num3 = TDGameTable.QueryFloat(v2);
				LuaRef.lua_pushnumber(L, num3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable.QueryFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ConstType>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 1, out ConstType v);
				string defaultValue = Lua.lua_tostring(L, 2);
				string str = TDGameTable.QueryString(v, defaultValue);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ConstType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ConstType v2);
				string str2 = TDGameTable.QueryString(v2);
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDGameTable.QueryString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ConstType v);
			IReadOnlyList<int> o = TDGameTable.QueryList(v);
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryListString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ConstType v);
			IReadOnlyList<string> o = TDGameTable.QueryListString(defaultStringList: (IReadOnlyList<string>)objectTranslator.GetObject(L, 2, typeof(IReadOnlyList<string>)), type: v);
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDataByDefaultInt_xlua_st_(IntPtr L)
	{
		try
		{
			string data = Lua.lua_tostring(L, 1);
			int defaultValue = LuaRef.xlua_tointeger(L, 2);
			int dataByDefaultInt = TDGameTable.GetDataByDefaultInt(data, defaultValue);
			LuaRef.xlua_pushinteger(L, dataByDefaultInt);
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
			TDGame data = TDGameTable.GetData(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, data);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

using System;
using Lens.Framework.Utility;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEnginePlayerPrefsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerPrefs);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 0, 0);
		Utils.RegisterFunc(L, -4, "SetInt", _m_SetInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetInt", _m_GetInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetFloat", _m_SetFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFloat", _m_GetFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetString", _m_SetString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetString", _m_GetString_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasKey", _m_HasKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeleteKey", _m_DeleteKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeleteAll", _m_DeleteAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "Save", _m_Save_xlua_st_);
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
				PlayerPrefs o = new PlayerPrefs();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.PlayerPrefs constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInt_xlua_st_(IntPtr L)
	{
		try
		{
			string key = Lua.lua_tostring(L, 1);
			int value = LuaRef.xlua_tointeger(L, 2);
			PlayerPrefsUtility.SetInt(key, value, forceNoEncrypt: true);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInt_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				int value = PlayerPrefsUtility.GetInt(Lua.lua_tostring(L, 1), 0, forceNoEncrypt: true);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				int defaultValue = LuaRef.xlua_tointeger(L, 2);
				int value2 = PlayerPrefsUtility.GetInt(key, defaultValue, forceNoEncrypt: true);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.PlayerPrefsUtility.GetInt!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFloat_xlua_st_(IntPtr L)
	{
		try
		{
			string key = Lua.lua_tostring(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			PlayerPrefsUtility.SetFloat(key, value, forceNoEncrypt: true);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFloat_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				float num2 = PlayerPrefsUtility.GetFloat(Lua.lua_tostring(L, 1), 0f, forceNoEncrypt: true);
				LuaRef.lua_pushnumber(L, num2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string key = Lua.lua_tostring(L, 1);
				float defaultValue = (float)LuaRef.lua_tonumber(L, 2);
				float num3 = PlayerPrefsUtility.GetFloat(key, defaultValue, forceNoEncrypt: true);
				LuaRef.lua_pushnumber(L, num3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.PlayerPrefsUtility.GetFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetString_xlua_st_(IntPtr L)
	{
		try
		{
			string key = Lua.lua_tostring(L, 1);
			string value = Lua.lua_tostring(L, 2);
			PlayerPrefsUtility.SetString(key, value, forceNoEncrypt: true);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetString_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string str = PlayerPrefsUtility.GetString(Lua.lua_tostring(L, 1), "", forceNoEncrypt: true);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string key = Lua.lua_tostring(L, 1);
				string defaultValue = Lua.lua_tostring(L, 2);
				string str2 = PlayerPrefsUtility.GetString(key, defaultValue, forceNoEncrypt: true);
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.PlayerPrefsUtility.GetString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasKey_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = PlayerPrefsUtility.HasKey(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteKey_xlua_st_(IntPtr L)
	{
		try
		{
			PlayerPrefsUtility.DeleteKey(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteAll_xlua_st_(IntPtr L)
	{
		try
		{
			PlayerPrefsUtility.DeleteAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Save_xlua_st_(IntPtr L)
	{
		try
		{
			PlayerPrefsUtility.Save();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

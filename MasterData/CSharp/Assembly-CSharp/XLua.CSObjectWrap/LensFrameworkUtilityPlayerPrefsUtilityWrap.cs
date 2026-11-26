using System;
using Lens.Framework.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityPlayerPrefsUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerPrefsUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 15, 1, 1);
		Utils.RegisterFunc(L, -4, "DeleteAll", _m_DeleteAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeleteKey", _m_DeleteKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFloat", _m_GetFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetInt", _m_GetInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUlong", _m_GetUlong_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetString", _m_GetString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBool", _m_GetBool_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetFloat", _m_SetFloat_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetInt", _m_SetInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUlong", _m_SetUlong_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBool", _m_SetBool_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetString", _m_SetString_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasKey", _m_HasKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "Save", _m_Save_xlua_st_);
		Utils.RegisterFunc(L, -2, "needEncrypt", _g_get_needEncrypt);
		Utils.RegisterFunc(L, -1, "needEncrypt", _s_set_needEncrypt);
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
				PlayerPrefsUtility o = new PlayerPrefsUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.PlayerPrefsUtility constructor!");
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
	private static int _m_GetFloat_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string key = Lua.lua_tostring(L, 1);
				float defaultValue = (float)LuaRef.lua_tonumber(L, 2);
				bool forceNoEncrypt = LuaRef.lua_toboolean(L, 3);
				float num2 = PlayerPrefsUtility.GetFloat(key, defaultValue, forceNoEncrypt);
				LuaRef.lua_pushnumber(L, num2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string key2 = Lua.lua_tostring(L, 1);
				float defaultValue2 = (float)LuaRef.lua_tonumber(L, 2);
				float num3 = PlayerPrefsUtility.GetFloat(key2, defaultValue2);
				LuaRef.lua_pushnumber(L, num3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				float num4 = PlayerPrefsUtility.GetFloat(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushnumber(L, num4);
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
	private static int _m_GetInt_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string key = Lua.lua_tostring(L, 1);
				int defaultValue = LuaRef.xlua_tointeger(L, 2);
				bool forceNoEncrypt = LuaRef.lua_toboolean(L, 3);
				int value = PlayerPrefsUtility.GetInt(key, defaultValue, forceNoEncrypt);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string key2 = Lua.lua_tostring(L, 1);
				int defaultValue2 = LuaRef.xlua_tointeger(L, 2);
				int value2 = PlayerPrefsUtility.GetInt(key2, defaultValue2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				int value3 = PlayerPrefsUtility.GetInt(Lua.lua_tostring(L, 1));
				LuaRef.xlua_pushinteger(L, value3);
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
	private static int _m_GetUlong_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string key = Lua.lua_tostring(L, 1);
				ulong defaultValue = LuaRef.lua_touint64(L, 2);
				bool forceNoEncrypt = LuaRef.lua_toboolean(L, 3);
				ulong n = PlayerPrefsUtility.GetUlong(key, defaultValue, forceNoEncrypt);
				LuaRef.lua_pushuint64(L, n);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				string key2 = Lua.lua_tostring(L, 1);
				ulong defaultValue2 = LuaRef.lua_touint64(L, 2);
				ulong n2 = PlayerPrefsUtility.GetUlong(key2, defaultValue2);
				LuaRef.lua_pushuint64(L, n2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				ulong n3 = PlayerPrefsUtility.GetUlong(Lua.lua_tostring(L, 1), 0uL);
				LuaRef.lua_pushuint64(L, n3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.PlayerPrefsUtility.GetUlong!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetString_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string key = Lua.lua_tostring(L, 1);
				string defaultValue = Lua.lua_tostring(L, 2);
				bool forceNoEncrypt = LuaRef.lua_toboolean(L, 3);
				string str = PlayerPrefsUtility.GetString(key, defaultValue, forceNoEncrypt);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string key2 = Lua.lua_tostring(L, 1);
				string defaultValue2 = Lua.lua_tostring(L, 2);
				string str2 = PlayerPrefsUtility.GetString(key2, defaultValue2);
				Lua.lua_pushstring(L, str2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string str3 = PlayerPrefsUtility.GetString(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, str3);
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
	private static int _m_GetBool_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string key = Lua.lua_tostring(L, 1);
				bool defaultValue = LuaRef.lua_toboolean(L, 2);
				bool forceNoEncrypt = LuaRef.lua_toboolean(L, 3);
				bool value = PlayerPrefsUtility.GetBool(key, defaultValue, forceNoEncrypt);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string key2 = Lua.lua_tostring(L, 1);
				bool defaultValue2 = LuaRef.lua_toboolean(L, 2);
				bool value2 = PlayerPrefsUtility.GetBool(key2, defaultValue2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				bool value3 = PlayerPrefsUtility.GetBool(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.PlayerPrefsUtility.GetBool!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFloat_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string key = Lua.lua_tostring(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			bool forceNoEncrypt = num >= 3 && LuaRef.lua_toboolean(L, 3);
			PlayerPrefsUtility.SetFloat(key, value, forceNoEncrypt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInt_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string key = Lua.lua_tostring(L, 1);
			int value = LuaRef.xlua_tointeger(L, 2);
			bool forceNoEncrypt = num >= 3 && LuaRef.lua_toboolean(L, 3);
			PlayerPrefsUtility.SetInt(key, value, forceNoEncrypt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUlong_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string key = Lua.lua_tostring(L, 1);
			ulong value = LuaRef.lua_touint64(L, 2);
			bool forceNoEncrypt = num >= 3 && LuaRef.lua_toboolean(L, 3);
			PlayerPrefsUtility.SetUlong(key, value, forceNoEncrypt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBool_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string key = Lua.lua_tostring(L, 1);
			bool state = LuaRef.lua_toboolean(L, 2);
			bool forceNoEncrypt = num >= 3 && LuaRef.lua_toboolean(L, 3);
			PlayerPrefsUtility.SetBool(key, state, forceNoEncrypt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetString_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string key = Lua.lua_tostring(L, 1);
			string value = Lua.lua_tostring(L, 2);
			bool forceNoEncrypt = num >= 3 && LuaRef.lua_toboolean(L, 3);
			PlayerPrefsUtility.SetString(key, value, forceNoEncrypt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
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

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_needEncrypt(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, PlayerPrefsUtility.needEncrypt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_needEncrypt(IntPtr L)
	{
		try
		{
			PlayerPrefsUtility.needEncrypt = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

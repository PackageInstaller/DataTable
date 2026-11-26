using System;
using Azur.Core.MMap;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurCoreMMapVStringWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(VString);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 4, 3, 0);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "CompareTo", _m_CompareTo);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -2, "key", _g_get_key);
		Utils.RegisterFunc(L, -2, "isValid", _g_get_isValid);
		Utils.RegisterFunc(L, -2, "value", _g_get_value);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 8, 1, 0);
		Utils.RegisterFunc(L, -4, "ToExistedVString", _m_ToExistedVString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetOrAdd", _m_GetOrAdd_xlua_st_);
		Utils.RegisterFunc(L, -4, "SmartToVString", _m_SmartToVString_xlua_st_);
		Utils.RegisterFunc(L, -4, "AssetPathToVString", _m_AssetPathToVString_xlua_st_);
		Utils.RegisterFunc(L, -4, "AssetPathToExistedVString", _m_AssetPathToExistedVString_xlua_st_);
		Utils.RegisterFunc(L, -4, "ToLowerExistedVString", _m_ToLowerExistedVString_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "InvalidKey", 0);
		Utils.RegisterFunc(L, -2, "Invalid", _g_get_Invalid);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int key = LuaRef.xlua_tointeger(L, 2);
				VString vString = new VString(key);
				objectTranslator.Push(L, vString);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(VString));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Core.MMap.VString constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<VString>(L, 1) && objectTranslator.Assignable<VString>(L, 2))
			{
				objectTranslator.Get(L, 1, out VString v);
				objectTranslator.Get(L, 2, out VString v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Azur.Core.MMap.VString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToExistedVString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VString vString = VString.ToExistedVString(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, vString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOrAdd_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VString orAdd = VString.GetOrAdd(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, orAdd);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SmartToVString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VString vString = VString.SmartToVString(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, vString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AssetPathToVString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VString vString = VString.AssetPathToVString(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, vString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AssetPathToExistedVString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VString vString = VString.AssetPathToExistedVString(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, vString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToLowerExistedVString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			VString vString = VString.ToLowerExistedVString(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, vString);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out VString v);
			objectTranslator.Get(L, 2, out VString v2);
			bool value = v.Equals(v2);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CompareTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out VString v);
			objectTranslator.Get(L, 2, out VString v2);
			int value = v.CompareTo(v2);
			LuaRef.xlua_pushinteger(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHashCode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out VString v);
			int hashCode = v.GetHashCode();
			LuaRef.xlua_pushinteger(L, hashCode);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out VString v);
			string str = v.ToString();
			Lua.lua_pushstring(L, str);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Invalid(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, VString.Invalid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_key(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out VString v);
			LuaRef.xlua_pushinteger(L, v.key);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isValid(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out VString v);
			LuaRef.lua_pushboolean(L, v.isValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_value(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out VString v);
			Lua.lua_pushstring(L, v.value);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace XLua.LuaDLL;

public class Lua : LuaRef
{
	public static bool lua_isfunction(IntPtr L, int stackPos)
	{
		return LuaRef.lua_type(L, stackPos) == LuaTypes.LUA_TFUNCTION;
	}

	public static bool lua_islightuserdata(IntPtr L, int stackPos)
	{
		return LuaRef.lua_type(L, stackPos) == LuaTypes.LUA_TLIGHTUSERDATA;
	}

	public static bool lua_istable(IntPtr L, int stackPos)
	{
		return LuaRef.lua_type(L, stackPos) == LuaTypes.LUA_TTABLE;
	}

	public static bool lua_isthread(IntPtr L, int stackPos)
	{
		return LuaRef.lua_type(L, stackPos) == LuaTypes.LUA_TTHREAD;
	}

	public static int luaL_error(IntPtr L, string message)
	{
		LuaRef.xlua_csharp_str_error(L, message);
		return 0;
	}

	public static void lua_newtable(IntPtr L)
	{
		LuaRef.lua_createtable(L, 0, 0);
	}

	public static void lua_pop(IntPtr L, int amount)
	{
		LuaRef.lua_settop(L, -amount - 1);
	}

	public static bool lua_isnil(IntPtr L, int index)
	{
		return LuaRef.lua_type(L, index) == LuaTypes.LUA_TNIL;
	}

	public static bool lua_isboolean(IntPtr L, int index)
	{
		return LuaRef.lua_type(L, index) == LuaTypes.LUA_TBOOLEAN;
	}

	public static int luaL_ref(IntPtr L)
	{
		return LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
	}

	public static void lua_getref(IntPtr L, int reference)
	{
		LuaRef.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, reference);
	}

	public static void lua_unref(IntPtr L, int reference)
	{
		LuaRef.luaL_unref(L, LuaIndexes.LUA_REGISTRYINDEX, reference);
	}

	public static void lua_pushstdcallcfunction(IntPtr L, lua_CSFunction function, int n = 0)
	{
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(function);
		LuaRef.xlua_push_csharp_function(L, functionPointerForDelegate, n);
	}

	public static string lua_tostring(IntPtr L, int index)
	{
		IntPtr intPtr = LuaRef.lua_tolstring(L, index, out var strLen);
		if (intPtr != IntPtr.Zero)
		{
			string orCreateString = InternalGlobals.stringsCache.GetOrCreateString(intPtr, strLen.ToInt32());
			if (orCreateString == null)
			{
				int num = strLen.ToInt32();
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				return Encoding.UTF8.GetString(array);
			}
			return orCreateString;
		}
		return null;
	}

	public static void lua_pushstring(IntPtr L, string str)
	{
		if (str == null)
		{
			LuaRef.lua_pushnil(L);
			return;
		}
		int byteCount = Encoding.UTF8.GetByteCount((ReadOnlySpan<char>)str);
		InternalGlobals.EnsureStringBuffer(byteCount);
		byteCount = Encoding.UTF8.GetBytes(str, InternalGlobals.strBuff);
		LuaRef.xlua_pushlstring(L, InternalGlobals.strBuff, byteCount);
	}

	public static void xlua_pushasciistring(IntPtr L, string str)
	{
		if (str == null)
		{
			LuaRef.lua_pushnil(L);
			return;
		}
		InternalGlobals.EnsureStringBuffer(str.Length);
		int bytes = Encoding.UTF8.GetBytes(str, InternalGlobals.strBuff);
		LuaRef.xlua_pushlstring(L, InternalGlobals.strBuff, bytes);
	}

	public static void lua_pushstring(IntPtr L, byte[] str)
	{
		if (str == null)
		{
			LuaRef.lua_pushnil(L);
		}
		else
		{
			LuaRef.xlua_pushlstring(L, str, str.Length);
		}
	}

	public static byte[] lua_tobytes(IntPtr L, int index)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TSTRING)
		{
			IntPtr intPtr = LuaRef.lua_tolstring(L, index, out var strLen);
			if (intPtr != IntPtr.Zero)
			{
				int num = strLen.ToInt32();
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				return array;
			}
		}
		return null;
	}

	public static void luaL_getmetatable(IntPtr L, string meta)
	{
		xlua_pushasciistring(L, meta);
		LuaRef.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
	}

	public static int luaL_loadbuffer(IntPtr L, string buff, string name)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(buff);
		return LuaRef.xluaL_loadbuffer(L, bytes, bytes.Length, name);
	}

	public static int lua_error(IntPtr L)
	{
		LuaRef.xlua_csharp_error(L);
		return 0;
	}

	public static bool xlua_is_eq_str(IntPtr L, int index, string str)
	{
		return LuaRef.xlua_is_eq_str(L, index, str, str.Length);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int LoadProtoBuf(IntPtr L)
	{
		return LuaRef.luaopen_protobuf_c(L);
	}
}

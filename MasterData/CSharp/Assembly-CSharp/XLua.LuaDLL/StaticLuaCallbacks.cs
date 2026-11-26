using System;
using Azur.Gameplay.Log;

namespace XLua.LuaDLL;

public class StaticLuaCallbacks
{
	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int PrintEx(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string text = string.Empty;
			if (LuaRef.xlua_getglobal(L, "tostring") != 0)
			{
				return Lua.luaL_error(L, "can not get tostring in print:");
			}
			_ = string.Empty;
			for (int i = 1; i <= num; i++)
			{
				LuaRef.lua_pushvalue(L, -1);
				LuaRef.lua_pushvalue(L, i);
				if (LuaRef.lua_pcall(L, 1, 1, 0) != 0)
				{
					return Lua.lua_error(L);
				}
				if (i == 1 && num > 1)
				{
					Lua.lua_tostring(L, -1);
				}
				else
				{
					text += Lua.lua_tostring(L, -1);
					if (i != num)
					{
						text += "\t";
					}
				}
				Lua.lua_pop(L, 1);
			}
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception in PrintEx:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int WarnEx(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string text = string.Empty;
			if (LuaRef.xlua_getglobal(L, "tostring") != 0)
			{
				return Lua.luaL_error(L, "can not get tostring in warn:");
			}
			_ = string.Empty;
			for (int i = 1; i <= num; i++)
			{
				LuaRef.lua_pushvalue(L, -1);
				LuaRef.lua_pushvalue(L, i);
				if (LuaRef.lua_pcall(L, 1, 1, 0) != 0)
				{
					return Lua.lua_error(L);
				}
				if (i == 1 && num > 1)
				{
					Lua.lua_tostring(L, -1);
				}
				else
				{
					text += Lua.lua_tostring(L, -1);
					if (i != num)
					{
						text += "\t";
					}
				}
				Lua.lua_pop(L, 1);
			}
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception in WarnEx:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int ErrorEx(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			string format = string.Empty;
			if (LuaRef.xlua_getglobal(L, "tostring") != 0)
			{
				return Lua.luaL_error(L, "can not get tostring in error:");
			}
			if (num > 0)
			{
				LuaRef.lua_pushvalue(L, -1);
				LuaRef.lua_pushvalue(L, 1);
				if (LuaRef.lua_pcall(L, 1, 1, 0) != 0)
				{
					return Lua.lua_error(L);
				}
				format = Lua.lua_tostring(L, -1);
				Lua.lua_pop(L, 1);
			}
			MJLog.LogError(format, ELogModule.Lua);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception in ErrorEx:" + ex);
		}
	}
}

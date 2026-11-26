using System;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableStoryBranchOptionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(StoryBranchOption);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 4, 4);
		Utils.RegisterFunc(L, -2, "content", _g_get_content);
		Utils.RegisterFunc(L, -2, "optionIndex", _g_get_optionIndex);
		Utils.RegisterFunc(L, -2, "nextId", _g_get_nextId);
		Utils.RegisterFunc(L, -2, "isGreyed", _g_get_isGreyed);
		Utils.RegisterFunc(L, -1, "content", _s_set_content);
		Utils.RegisterFunc(L, -1, "optionIndex", _s_set_optionIndex);
		Utils.RegisterFunc(L, -1, "nextId", _s_set_nextId);
		Utils.RegisterFunc(L, -1, "isGreyed", _s_set_isGreyed);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string c = Lua.lua_tostring(L, 2);
				int id = LuaRef.xlua_tointeger(L, 3);
				int optionIndex = LuaRef.xlua_tointeger(L, 4);
				StoryBranchOption o = new StoryBranchOption(c, id, optionIndex);
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.StoryBranchOption constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_content(IntPtr L)
	{
		try
		{
			StoryBranchOption storyBranchOption = (StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, storyBranchOption.content);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_optionIndex(IntPtr L)
	{
		try
		{
			StoryBranchOption storyBranchOption = (StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, storyBranchOption.optionIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextId(IntPtr L)
	{
		try
		{
			StoryBranchOption storyBranchOption = (StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, storyBranchOption.nextId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isGreyed(IntPtr L)
	{
		try
		{
			StoryBranchOption storyBranchOption = (StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, storyBranchOption.isGreyed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_content(IntPtr L)
	{
		try
		{
			((StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).content = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_optionIndex(IntPtr L)
	{
		try
		{
			((StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).optionIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nextId(IntPtr L)
	{
		try
		{
			((StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).nextId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isGreyed(IntPtr L)
	{
		try
		{
			((StoryBranchOption)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isGreyed = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

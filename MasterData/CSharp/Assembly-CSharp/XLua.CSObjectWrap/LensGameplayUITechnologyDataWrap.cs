using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUITechnologyDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TechnologyData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 8, 6);
		Utils.RegisterFunc(L, -2, "treeTpl", _g_get_treeTpl);
		Utils.RegisterFunc(L, -2, "NeedUnlockShow", _g_get_NeedUnlockShow);
		Utils.RegisterFunc(L, -2, "subType", _g_get_subType);
		Utils.RegisterFunc(L, -2, "subLevel", _g_get_subLevel);
		Utils.RegisterFunc(L, -2, "maxSubLevel", _g_get_maxSubLevel);
		Utils.RegisterFunc(L, -2, "lastTime", _g_get_lastTime);
		Utils.RegisterFunc(L, -2, "isOpened", _g_get_isOpened);
		Utils.RegisterFunc(L, -2, "status", _g_get_status);
		Utils.RegisterFunc(L, -1, "subType", _s_set_subType);
		Utils.RegisterFunc(L, -1, "subLevel", _s_set_subLevel);
		Utils.RegisterFunc(L, -1, "maxSubLevel", _s_set_maxSubLevel);
		Utils.RegisterFunc(L, -1, "lastTime", _s_set_lastTime);
		Utils.RegisterFunc(L, -1, "isOpened", _s_set_isOpened);
		Utils.RegisterFunc(L, -1, "status", _s_set_status);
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
			if (LuaRef.lua_gettop(L) == 1)
			{
				TechnologyData o = new TechnologyData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.TechnologyData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_treeTpl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyData technologyData = (TechnologyData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, technologyData.treeTpl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NeedUnlockShow(IntPtr L)
	{
		try
		{
			TechnologyData technologyData = (TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, technologyData.NeedUnlockShow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subType(IntPtr L)
	{
		try
		{
			TechnologyData technologyData = (TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, technologyData.subType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subLevel(IntPtr L)
	{
		try
		{
			TechnologyData technologyData = (TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, technologyData.subLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxSubLevel(IntPtr L)
	{
		try
		{
			TechnologyData technologyData = (TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, technologyData.maxSubLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastTime(IntPtr L)
	{
		try
		{
			TechnologyData technologyData = (TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, technologyData.lastTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOpened(IntPtr L)
	{
		try
		{
			TechnologyData technologyData = (TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, technologyData.isOpened);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyData technologyData = (TechnologyData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, technologyData.status);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subType(IntPtr L)
	{
		try
		{
			((TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).subType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subLevel(IntPtr L)
	{
		try
		{
			((TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).subLevel = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxSubLevel(IntPtr L)
	{
		try
		{
			((TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxSubLevel = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastTime(IntPtr L)
	{
		try
		{
			((TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastTime = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isOpened(IntPtr L)
	{
		try
		{
			((TechnologyData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isOpened = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TechnologyData technologyData = (TechnologyData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TechnologyNodeStatus v);
			technologyData.status = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

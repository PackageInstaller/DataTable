using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIModuleShortcutGuideActiveEventArgsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ModuleShortcutGuideActiveEventArgs);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 4, 4);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "isLuaEvent", _g_get_isLuaEvent);
		Utils.RegisterFunc(L, -2, "luaTable", _g_get_luaTable);
		Utils.RegisterFunc(L, -2, "tdId", _g_get_tdId);
		Utils.RegisterFunc(L, -2, "isHide", _g_get_isHide);
		Utils.RegisterFunc(L, -1, "isLuaEvent", _s_set_isLuaEvent);
		Utils.RegisterFunc(L, -1, "luaTable", _s_set_luaTable);
		Utils.RegisterFunc(L, -1, "tdId", _s_set_tdId);
		Utils.RegisterFunc(L, -1, "isHide", _s_set_isHide);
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
				ModuleShortcutGuideActiveEventArgs o = new ModuleShortcutGuideActiveEventArgs();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ModuleShortcutGuideActiveEventArgs constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLuaEvent(IntPtr L)
	{
		try
		{
			ModuleShortcutGuideActiveEventArgs e = (ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, e.isLuaEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaTable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModuleShortcutGuideActiveEventArgs e = (ModuleShortcutGuideActiveEventArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, e.luaTable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tdId(IntPtr L)
	{
		try
		{
			ModuleShortcutGuideActiveEventArgs e = (ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, e.tdId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isHide(IntPtr L)
	{
		try
		{
			ModuleShortcutGuideActiveEventArgs e = (ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, e.isHide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLuaEvent(IntPtr L)
	{
		try
		{
			((ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isLuaEvent = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_luaTable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ModuleShortcutGuideActiveEventArgs)objectTranslator.FastGetCSObj(L, 1)).luaTable = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tdId(IntPtr L)
	{
		try
		{
			((ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tdId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isHide(IntPtr L)
	{
		try
		{
			((ModuleShortcutGuideActiveEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isHide = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

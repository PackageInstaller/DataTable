using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIModuleShortcutGuidePcUiPanelEventArgsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ModuleShortcutGuidePcUiPanelEventArgs);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 3, 3);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "isLuaEvent", _g_get_isLuaEvent);
		Utils.RegisterFunc(L, -2, "luaTable", _g_get_luaTable);
		Utils.RegisterFunc(L, -2, "m_shortcutGuidePcUiPanel", _g_get_m_shortcutGuidePcUiPanel);
		Utils.RegisterFunc(L, -1, "isLuaEvent", _s_set_isLuaEvent);
		Utils.RegisterFunc(L, -1, "luaTable", _s_set_luaTable);
		Utils.RegisterFunc(L, -1, "m_shortcutGuidePcUiPanel", _s_set_m_shortcutGuidePcUiPanel);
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
				ModuleShortcutGuidePcUiPanelEventArgs o = new ModuleShortcutGuidePcUiPanelEventArgs();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ModuleShortcutGuidePcUiPanelEventArgs constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((ModuleShortcutGuidePcUiPanelEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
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
			ModuleShortcutGuidePcUiPanelEventArgs e = (ModuleShortcutGuidePcUiPanelEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
			ModuleShortcutGuidePcUiPanelEventArgs e = (ModuleShortcutGuidePcUiPanelEventArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, e.luaTable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_shortcutGuidePcUiPanel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModuleShortcutGuidePcUiPanelEventArgs e = (ModuleShortcutGuidePcUiPanelEventArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, e.m_shortcutGuidePcUiPanel);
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
			((ModuleShortcutGuidePcUiPanelEventArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isLuaEvent = LuaRef.lua_toboolean(L, 2);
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
			((ModuleShortcutGuidePcUiPanelEventArgs)objectTranslator.FastGetCSObj(L, 1)).luaTable = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_shortcutGuidePcUiPanel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ModuleShortcutGuidePcUiPanelEventArgs e = (ModuleShortcutGuidePcUiPanelEventArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ShortcutGuidePcUIPanel v);
			e.m_shortcutGuidePcUiPanel = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

using System;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineUILegacyAnimationTriggersWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LegacyAnimationTriggers);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 10, 10);
		Utils.RegisterFunc(L, -2, "normalTrigger", _g_get_normalTrigger);
		Utils.RegisterFunc(L, -2, "highlightedTrigger", _g_get_highlightedTrigger);
		Utils.RegisterFunc(L, -2, "pressedTrigger", _g_get_pressedTrigger);
		Utils.RegisterFunc(L, -2, "selectedTrigger", _g_get_selectedTrigger);
		Utils.RegisterFunc(L, -2, "disabledTrigger", _g_get_disabledTrigger);
		Utils.RegisterFunc(L, -2, "normalCrossFade", _g_get_normalCrossFade);
		Utils.RegisterFunc(L, -2, "highlightedCrossFade", _g_get_highlightedCrossFade);
		Utils.RegisterFunc(L, -2, "pressedCrossFade", _g_get_pressedCrossFade);
		Utils.RegisterFunc(L, -2, "selectedCrossFade", _g_get_selectedCrossFade);
		Utils.RegisterFunc(L, -2, "disabledCrossFade", _g_get_disabledCrossFade);
		Utils.RegisterFunc(L, -1, "normalTrigger", _s_set_normalTrigger);
		Utils.RegisterFunc(L, -1, "highlightedTrigger", _s_set_highlightedTrigger);
		Utils.RegisterFunc(L, -1, "pressedTrigger", _s_set_pressedTrigger);
		Utils.RegisterFunc(L, -1, "selectedTrigger", _s_set_selectedTrigger);
		Utils.RegisterFunc(L, -1, "disabledTrigger", _s_set_disabledTrigger);
		Utils.RegisterFunc(L, -1, "normalCrossFade", _s_set_normalCrossFade);
		Utils.RegisterFunc(L, -1, "highlightedCrossFade", _s_set_highlightedCrossFade);
		Utils.RegisterFunc(L, -1, "pressedCrossFade", _s_set_pressedCrossFade);
		Utils.RegisterFunc(L, -1, "selectedCrossFade", _s_set_selectedCrossFade);
		Utils.RegisterFunc(L, -1, "disabledCrossFade", _s_set_disabledCrossFade);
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
				LegacyAnimationTriggers o = new LegacyAnimationTriggers();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.LegacyAnimationTriggers constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalTrigger(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, legacyAnimationTriggers.normalTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_highlightedTrigger(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, legacyAnimationTriggers.highlightedTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pressedTrigger(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, legacyAnimationTriggers.pressedTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selectedTrigger(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, legacyAnimationTriggers.selectedTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_disabledTrigger(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, legacyAnimationTriggers.disabledTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_normalCrossFade(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, legacyAnimationTriggers.normalCrossFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_highlightedCrossFade(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, legacyAnimationTriggers.highlightedCrossFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pressedCrossFade(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, legacyAnimationTriggers.pressedCrossFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selectedCrossFade(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, legacyAnimationTriggers.selectedCrossFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_disabledCrossFade(IntPtr L)
	{
		try
		{
			LegacyAnimationTriggers legacyAnimationTriggers = (LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, legacyAnimationTriggers.disabledCrossFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_normalTrigger(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).normalTrigger = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_highlightedTrigger(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).highlightedTrigger = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pressedTrigger(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pressedTrigger = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selectedTrigger(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectedTrigger = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_disabledTrigger(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disabledTrigger = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_normalCrossFade(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).normalCrossFade = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_highlightedCrossFade(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).highlightedCrossFade = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pressedCrossFade(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pressedCrossFade = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selectedCrossFade(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectedCrossFade = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_disabledCrossFade(IntPtr L)
	{
		try
		{
			((LegacyAnimationTriggers)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disabledCrossFade = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

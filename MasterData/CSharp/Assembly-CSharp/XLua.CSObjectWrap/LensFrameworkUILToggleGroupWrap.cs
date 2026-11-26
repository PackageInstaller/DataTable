using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILToggleGroupWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LToggleGroup);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 5, 5);
		Utils.RegisterFunc(L, -3, "NotifyToggleOn", _m_NotifyToggleOn);
		Utils.RegisterFunc(L, -3, "UnregisterToggle", _m_UnregisterToggle);
		Utils.RegisterFunc(L, -3, "RegisterToggle", _m_RegisterToggle);
		Utils.RegisterFunc(L, -3, "EnsureValidState", _m_EnsureValidState);
		Utils.RegisterFunc(L, -3, "AnyTogglesOn", _m_AnyTogglesOn);
		Utils.RegisterFunc(L, -3, "ActiveToggles", _m_ActiveToggles);
		Utils.RegisterFunc(L, -3, "SetAllTogglesOff", _m_SetAllTogglesOff);
		Utils.RegisterFunc(L, -2, "allowSwitchOff", _g_get_allowSwitchOff);
		Utils.RegisterFunc(L, -2, "allowCreateDefualtOn", _g_get_allowCreateDefualtOn);
		Utils.RegisterFunc(L, -2, "allowUISwitchOff", _g_get_allowUISwitchOff);
		Utils.RegisterFunc(L, -2, "selected", _g_get_selected);
		Utils.RegisterFunc(L, -2, "onValueChanged", _g_get_onValueChanged);
		Utils.RegisterFunc(L, -1, "allowSwitchOff", _s_set_allowSwitchOff);
		Utils.RegisterFunc(L, -1, "allowCreateDefualtOn", _s_set_allowCreateDefualtOn);
		Utils.RegisterFunc(L, -1, "allowUISwitchOff", _s_set_allowUISwitchOff);
		Utils.RegisterFunc(L, -1, "selected", _s_set_selected);
		Utils.RegisterFunc(L, -1, "onValueChanged", _s_set_onValueChanged);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.LToggleGroup does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotifyToggleOn(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LToggleGroup lToggleGroup = (LToggleGroup)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				bool sendCallback = LuaRef.lua_toboolean(L, 3);
				lToggleGroup.NotifyToggleOn(index, sendCallback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				lToggleGroup.NotifyToggleOn(index2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<LToggle>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				LToggle toggle = (LToggle)objectTranslator.GetObject(L, 2, typeof(LToggle));
				bool sendCallback2 = LuaRef.lua_toboolean(L, 3);
				lToggleGroup.NotifyToggleOn(toggle, sendCallback2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LToggle>(L, 2))
			{
				LToggle toggle2 = (LToggle)objectTranslator.GetObject(L, 2, typeof(LToggle));
				lToggleGroup.NotifyToggleOn(toggle2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LToggleGroup.NotifyToggleOn!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterToggle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LToggleGroup lToggleGroup = (LToggleGroup)objectTranslator.FastGetCSObj(L, 1);
			LToggle toggle = (LToggle)objectTranslator.GetObject(L, 2, typeof(LToggle));
			lToggleGroup.UnregisterToggle(toggle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterToggle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LToggleGroup lToggleGroup = (LToggleGroup)objectTranslator.FastGetCSObj(L, 1);
			LToggle toggle = (LToggle)objectTranslator.GetObject(L, 2, typeof(LToggle));
			lToggleGroup.RegisterToggle(toggle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnsureValidState(IntPtr L)
	{
		try
		{
			((LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnsureValidState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AnyTogglesOn(IntPtr L)
	{
		try
		{
			bool value = ((LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AnyTogglesOn();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActiveToggles(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<LToggle> o = ((LToggleGroup)objectTranslator.FastGetCSObj(L, 1)).ActiveToggles();
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllTogglesOff(IntPtr L)
	{
		try
		{
			LToggleGroup lToggleGroup = (LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool allTogglesOff = LuaRef.lua_toboolean(L, 2);
				lToggleGroup.SetAllTogglesOff(allTogglesOff);
				return 0;
			}
			if (num == 1)
			{
				lToggleGroup.SetAllTogglesOff();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LToggleGroup.SetAllTogglesOff!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allowSwitchOff(IntPtr L)
	{
		try
		{
			LToggleGroup lToggleGroup = (LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lToggleGroup.allowSwitchOff);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allowCreateDefualtOn(IntPtr L)
	{
		try
		{
			LToggleGroup lToggleGroup = (LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lToggleGroup.allowCreateDefualtOn);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allowUISwitchOff(IntPtr L)
	{
		try
		{
			LToggleGroup lToggleGroup = (LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lToggleGroup.allowUISwitchOff);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selected(IntPtr L)
	{
		try
		{
			LToggleGroup lToggleGroup = (LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lToggleGroup.selected);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onValueChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LToggleGroup lToggleGroup = (LToggleGroup)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lToggleGroup.onValueChanged);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_allowSwitchOff(IntPtr L)
	{
		try
		{
			((LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).allowSwitchOff = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_allowCreateDefualtOn(IntPtr L)
	{
		try
		{
			((LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).allowCreateDefualtOn = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_allowUISwitchOff(IntPtr L)
	{
		try
		{
			((LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).allowUISwitchOff = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selected(IntPtr L)
	{
		try
		{
			((LToggleGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selected = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onValueChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LToggleGroup)objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (LToggleGroup.ToggleGroupEvent)objectTranslator.GetObject(L, 2, typeof(LToggleGroup.ToggleGroupEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILGraphicGroupWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LGraphicGroup);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 5, 5);
		Utils.RegisterFunc(L, -3, "Collect", _m_Collect);
		Utils.RegisterFunc(L, -3, "ApplyColor", _m_ApplyColor);
		Utils.RegisterFunc(L, -2, "color", _g_get_color);
		Utils.RegisterFunc(L, -2, "graphics", _g_get_graphics);
		Utils.RegisterFunc(L, -2, "includeInactive", _g_get_includeInactive);
		Utils.RegisterFunc(L, -2, "collectOnAwake", _g_get_collectOnAwake);
		Utils.RegisterFunc(L, -2, "collectOnEnable", _g_get_collectOnEnable);
		Utils.RegisterFunc(L, -1, "color", _s_set_color);
		Utils.RegisterFunc(L, -1, "graphics", _s_set_graphics);
		Utils.RegisterFunc(L, -1, "includeInactive", _s_set_includeInactive);
		Utils.RegisterFunc(L, -1, "collectOnAwake", _s_set_collectOnAwake);
		Utils.RegisterFunc(L, -1, "collectOnEnable", _s_set_collectOnEnable);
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
				LGraphicGroup o = new LGraphicGroup();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LGraphicGroup constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Collect(IntPtr L)
	{
		try
		{
			((LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Collect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyColor(IntPtr L)
	{
		try
		{
			((LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ApplyColor();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicGroup lGraphicGroup = (LGraphicGroup)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lGraphicGroup.color);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_graphics(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicGroup lGraphicGroup = (LGraphicGroup)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lGraphicGroup.graphics);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_includeInactive(IntPtr L)
	{
		try
		{
			LGraphicGroup lGraphicGroup = (LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGraphicGroup.includeInactive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collectOnAwake(IntPtr L)
	{
		try
		{
			LGraphicGroup lGraphicGroup = (LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGraphicGroup.collectOnAwake);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collectOnEnable(IntPtr L)
	{
		try
		{
			LGraphicGroup lGraphicGroup = (LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGraphicGroup.collectOnEnable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGraphicGroup lGraphicGroup = (LGraphicGroup)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lGraphicGroup.color = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_graphics(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LGraphicGroup)objectTranslator.FastGetCSObj(L, 1)).graphics = (List<Graphic>)objectTranslator.GetObject(L, 2, typeof(List<Graphic>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_includeInactive(IntPtr L)
	{
		try
		{
			((LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).includeInactive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_collectOnAwake(IntPtr L)
	{
		try
		{
			((LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).collectOnAwake = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_collectOnEnable(IntPtr L)
	{
		try
		{
			((LGraphicGroup)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).collectOnEnable = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

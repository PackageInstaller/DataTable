using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineUICanvasScalerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CanvasScaler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 10, 10);
		Utils.RegisterFunc(L, -2, "uiScaleMode", _g_get_uiScaleMode);
		Utils.RegisterFunc(L, -2, "referencePixelsPerUnit", _g_get_referencePixelsPerUnit);
		Utils.RegisterFunc(L, -2, "scaleFactor", _g_get_scaleFactor);
		Utils.RegisterFunc(L, -2, "referenceResolution", _g_get_referenceResolution);
		Utils.RegisterFunc(L, -2, "screenMatchMode", _g_get_screenMatchMode);
		Utils.RegisterFunc(L, -2, "matchWidthOrHeight", _g_get_matchWidthOrHeight);
		Utils.RegisterFunc(L, -2, "physicalUnit", _g_get_physicalUnit);
		Utils.RegisterFunc(L, -2, "fallbackScreenDPI", _g_get_fallbackScreenDPI);
		Utils.RegisterFunc(L, -2, "defaultSpriteDPI", _g_get_defaultSpriteDPI);
		Utils.RegisterFunc(L, -2, "dynamicPixelsPerUnit", _g_get_dynamicPixelsPerUnit);
		Utils.RegisterFunc(L, -1, "uiScaleMode", _s_set_uiScaleMode);
		Utils.RegisterFunc(L, -1, "referencePixelsPerUnit", _s_set_referencePixelsPerUnit);
		Utils.RegisterFunc(L, -1, "scaleFactor", _s_set_scaleFactor);
		Utils.RegisterFunc(L, -1, "referenceResolution", _s_set_referenceResolution);
		Utils.RegisterFunc(L, -1, "screenMatchMode", _s_set_screenMatchMode);
		Utils.RegisterFunc(L, -1, "matchWidthOrHeight", _s_set_matchWidthOrHeight);
		Utils.RegisterFunc(L, -1, "physicalUnit", _s_set_physicalUnit);
		Utils.RegisterFunc(L, -1, "fallbackScreenDPI", _s_set_fallbackScreenDPI);
		Utils.RegisterFunc(L, -1, "defaultSpriteDPI", _s_set_defaultSpriteDPI);
		Utils.RegisterFunc(L, -1, "dynamicPixelsPerUnit", _s_set_dynamicPixelsPerUnit);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.UI.CanvasScaler does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiScaleMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, canvasScaler.uiScaleMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_referencePixelsPerUnit(IntPtr L)
	{
		try
		{
			CanvasScaler canvasScaler = (CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, canvasScaler.referencePixelsPerUnit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scaleFactor(IntPtr L)
	{
		try
		{
			CanvasScaler canvasScaler = (CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, canvasScaler.scaleFactor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_referenceResolution(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, canvasScaler.referenceResolution);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_screenMatchMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, canvasScaler.screenMatchMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_matchWidthOrHeight(IntPtr L)
	{
		try
		{
			CanvasScaler canvasScaler = (CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, canvasScaler.matchWidthOrHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_physicalUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, canvasScaler.physicalUnit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallbackScreenDPI(IntPtr L)
	{
		try
		{
			CanvasScaler canvasScaler = (CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, canvasScaler.fallbackScreenDPI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultSpriteDPI(IntPtr L)
	{
		try
		{
			CanvasScaler canvasScaler = (CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, canvasScaler.defaultSpriteDPI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dynamicPixelsPerUnit(IntPtr L)
	{
		try
		{
			CanvasScaler canvasScaler = (CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, canvasScaler.dynamicPixelsPerUnit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uiScaleMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CanvasScaler.ScaleMode v);
			canvasScaler.uiScaleMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_referencePixelsPerUnit(IntPtr L)
	{
		try
		{
			((CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).referencePixelsPerUnit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_scaleFactor(IntPtr L)
	{
		try
		{
			((CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scaleFactor = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_referenceResolution(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			canvasScaler.referenceResolution = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_screenMatchMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CanvasScaler.ScreenMatchMode v);
			canvasScaler.screenMatchMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_matchWidthOrHeight(IntPtr L)
	{
		try
		{
			((CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).matchWidthOrHeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_physicalUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasScaler canvasScaler = (CanvasScaler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CanvasScaler.Unit v);
			canvasScaler.physicalUnit = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fallbackScreenDPI(IntPtr L)
	{
		try
		{
			((CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fallbackScreenDPI = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultSpriteDPI(IntPtr L)
	{
		try
		{
			((CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).defaultSpriteDPI = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dynamicPixelsPerUnit(IntPtr L)
	{
		try
		{
			((CanvasScaler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dynamicPixelsPerUnit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

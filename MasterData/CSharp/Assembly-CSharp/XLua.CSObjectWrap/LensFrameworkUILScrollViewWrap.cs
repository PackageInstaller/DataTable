using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILScrollViewWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LScrollView);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 2, 2);
		Utils.RegisterFunc(L, -3, "ScrollTo", _m_ScrollTo);
		Utils.RegisterFunc(L, -3, "Scroll2TargetCell", _m_Scroll2TargetCell);
		Utils.RegisterFunc(L, -3, "GetItemById", _m_GetItemById);
		Utils.RegisterFunc(L, -3, "GetXDeltaOffset", _m_GetXDeltaOffset);
		Utils.RegisterFunc(L, -3, "GetYDeltaOffset", _m_GetYDeltaOffset);
		Utils.RegisterFunc(L, -2, "ContentLayoutMode", _g_get_ContentLayoutMode);
		Utils.RegisterFunc(L, -2, "DragDamp", _g_get_DragDamp);
		Utils.RegisterFunc(L, -1, "ContentLayoutMode", _s_set_ContentLayoutMode);
		Utils.RegisterFunc(L, -1, "DragDamp", _s_set_DragDamp);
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
				LScrollView o = new LScrollView();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LScrollView constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			RectTransform child = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
			lScrollView.ScrollTo(child);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Scroll2TargetCell(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			RectTransform child = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
			lScrollView.Scroll2TargetCell(child);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			Transform itemById = lScrollView.GetItemById(id);
			objectTranslator.Push(L, itemById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetXDeltaOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			RectTransform child = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
			float xDeltaOffset = lScrollView.GetXDeltaOffset(child);
			LuaRef.lua_pushnumber(L, xDeltaOffset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetYDeltaOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			RectTransform child = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
			float yDeltaOffset = lScrollView.GetYDeltaOffset(child);
			LuaRef.lua_pushnumber(L, yDeltaOffset);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ContentLayoutMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lScrollView.ContentLayoutMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DragDamp(IntPtr L)
	{
		try
		{
			LScrollView lScrollView = (LScrollView)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lScrollView.DragDamp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ContentLayoutMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LScrollView lScrollView = (LScrollView)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LScrollView.ViewLayout v);
			lScrollView.ContentLayoutMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DragDamp(IntPtr L)
	{
		try
		{
			((LScrollView)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DragDamp = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

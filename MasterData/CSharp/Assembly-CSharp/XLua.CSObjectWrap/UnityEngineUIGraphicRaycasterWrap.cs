using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineUIGraphicRaycasterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GraphicRaycaster);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 6, 3);
		Utils.RegisterFunc(L, -3, "Raycast", _m_Raycast);
		Utils.RegisterFunc(L, -2, "sortOrderPriority", _g_get_sortOrderPriority);
		Utils.RegisterFunc(L, -2, "renderOrderPriority", _g_get_renderOrderPriority);
		Utils.RegisterFunc(L, -2, "ignoreReversedGraphics", _g_get_ignoreReversedGraphics);
		Utils.RegisterFunc(L, -2, "blockingObjects", _g_get_blockingObjects);
		Utils.RegisterFunc(L, -2, "blockingMask", _g_get_blockingMask);
		Utils.RegisterFunc(L, -2, "eventCamera", _g_get_eventCamera);
		Utils.RegisterFunc(L, -1, "ignoreReversedGraphics", _s_set_ignoreReversedGraphics);
		Utils.RegisterFunc(L, -1, "blockingObjects", _s_set_blockingObjects);
		Utils.RegisterFunc(L, -1, "blockingMask", _s_set_blockingMask);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.UI.GraphicRaycaster does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Raycast(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			List<RaycastResult> resultAppendList = (List<RaycastResult>)objectTranslator.GetObject(L, 3, typeof(List<RaycastResult>));
			graphicRaycaster.Raycast(eventData, resultAppendList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sortOrderPriority(IntPtr L)
	{
		try
		{
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, graphicRaycaster.sortOrderPriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderOrderPriority(IntPtr L)
	{
		try
		{
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, graphicRaycaster.renderOrderPriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreReversedGraphics(IntPtr L)
	{
		try
		{
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, graphicRaycaster.ignoreReversedGraphics);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blockingObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, graphicRaycaster.blockingObjects);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blockingMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, graphicRaycaster.blockingMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eventCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, graphicRaycaster.eventCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreReversedGraphics(IntPtr L)
	{
		try
		{
			((GraphicRaycaster)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreReversedGraphics = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blockingObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out GraphicRaycaster.BlockingObjects v);
			graphicRaycaster.blockingObjects = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blockingMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GraphicRaycaster graphicRaycaster = (GraphicRaycaster)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LayerMask v);
			graphicRaycaster.blockingMask = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

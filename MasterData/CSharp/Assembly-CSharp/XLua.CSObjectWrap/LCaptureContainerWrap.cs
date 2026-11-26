using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LCaptureContainerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LCaptureContainer);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 6, 6);
		Utils.RegisterFunc(L, -3, "GetRenderTextureRealSize", _m_GetRenderTextureRealSize);
		Utils.RegisterFunc(L, -3, "ResetCamera", _m_ResetCamera);
		Utils.RegisterFunc(L, -3, "OnlyResetRtSize", _m_OnlyResetRtSize);
		Utils.RegisterFunc(L, -3, "ResetRtSizeAndFormat", _m_ResetRtSizeAndFormat);
		Utils.RegisterFunc(L, -2, "useRectTransformSize", _g_get_useRectTransformSize);
		Utils.RegisterFunc(L, -2, "camera", _g_get_camera);
		Utils.RegisterFunc(L, -2, "rawImage", _g_get_rawImage);
		Utils.RegisterFunc(L, -2, "depthBuffer", _g_get_depthBuffer);
		Utils.RegisterFunc(L, -2, "fixChildrenWorldScale", _g_get_fixChildrenWorldScale);
		Utils.RegisterFunc(L, -2, "moveChildrenToWorld", _g_get_moveChildrenToWorld);
		Utils.RegisterFunc(L, -1, "useRectTransformSize", _s_set_useRectTransformSize);
		Utils.RegisterFunc(L, -1, "camera", _s_set_camera);
		Utils.RegisterFunc(L, -1, "rawImage", _s_set_rawImage);
		Utils.RegisterFunc(L, -1, "depthBuffer", _s_set_depthBuffer);
		Utils.RegisterFunc(L, -1, "fixChildrenWorldScale", _s_set_fixChildrenWorldScale);
		Utils.RegisterFunc(L, -1, "moveChildrenToWorld", _s_set_moveChildrenToWorld);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 0);
		Utils.RegisterFunc(L, -2, "WorldRoot", _g_get_WorldRoot);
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
				LCaptureContainer o = new LCaptureContainer();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to LCaptureContainer constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRenderTextureRealSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 renderTextureRealSize = ((LCaptureContainer)objectTranslator.FastGetCSObj(L, 1)).GetRenderTextureRealSize();
			objectTranslator.PushUnityEngineVector2(L, renderTextureRealSize);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCaptureContainer lCaptureContainer = (LCaptureContainer)objectTranslator.FastGetCSObj(L, 1);
			Camera camera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
			lCaptureContainer.ResetCamera(camera);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnlyResetRtSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCaptureContainer lCaptureContainer = (LCaptureContainer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			lCaptureContainer.OnlyResetRtSize(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetRtSizeAndFormat(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCaptureContainer lCaptureContainer = (LCaptureContainer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			objectTranslator.Get(L, 3, out RenderTextureFormat v);
			lCaptureContainer.ResetRtSizeAndFormat(val, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WorldRoot(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LCaptureContainer.WorldRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useRectTransformSize(IntPtr L)
	{
		try
		{
			LCaptureContainer lCaptureContainer = (LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lCaptureContainer.useRectTransformSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_camera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCaptureContainer lCaptureContainer = (LCaptureContainer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lCaptureContainer.camera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rawImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LCaptureContainer lCaptureContainer = (LCaptureContainer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lCaptureContainer.rawImage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_depthBuffer(IntPtr L)
	{
		try
		{
			LCaptureContainer lCaptureContainer = (LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, lCaptureContainer.depthBuffer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fixChildrenWorldScale(IntPtr L)
	{
		try
		{
			LCaptureContainer lCaptureContainer = (LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lCaptureContainer.fixChildrenWorldScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveChildrenToWorld(IntPtr L)
	{
		try
		{
			LCaptureContainer lCaptureContainer = (LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lCaptureContainer.moveChildrenToWorld);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useRectTransformSize(IntPtr L)
	{
		try
		{
			((LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useRectTransformSize = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_camera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LCaptureContainer)objectTranslator.FastGetCSObj(L, 1)).camera = (Camera)objectTranslator.GetObject(L, 2, typeof(Camera));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rawImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LCaptureContainer)objectTranslator.FastGetCSObj(L, 1)).rawImage = (LRawImage)objectTranslator.GetObject(L, 2, typeof(LRawImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_depthBuffer(IntPtr L)
	{
		try
		{
			((LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).depthBuffer = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fixChildrenWorldScale(IntPtr L)
	{
		try
		{
			((LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fixChildrenWorldScale = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moveChildrenToWorld(IntPtr L)
	{
		try
		{
			((LCaptureContainer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).moveChildrenToWorld = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

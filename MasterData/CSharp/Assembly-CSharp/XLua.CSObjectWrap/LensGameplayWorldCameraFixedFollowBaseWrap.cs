using System;
using Lens.Gameplay.World;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldCameraFixedFollowBaseWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CameraFixedFollowBase);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 5, 5);
		Utils.RegisterFunc(L, -3, "GetCanPinch", _m_GetCanPinch);
		Utils.RegisterFunc(L, -3, "SetCanPinch", _m_SetCanPinch);
		Utils.RegisterFunc(L, -3, "SetEnable", _m_SetEnable);
		Utils.RegisterFunc(L, -2, "canPinch", _g_get_canPinch);
		Utils.RegisterFunc(L, -2, "distanceMax", _g_get_distanceMax);
		Utils.RegisterFunc(L, -2, "distanceMin", _g_get_distanceMin);
		Utils.RegisterFunc(L, -2, "canDrag", _g_get_canDrag);
		Utils.RegisterFunc(L, -2, "dragSpeed", _g_get_dragSpeed);
		Utils.RegisterFunc(L, -1, "canPinch", _s_set_canPinch);
		Utils.RegisterFunc(L, -1, "distanceMax", _s_set_distanceMax);
		Utils.RegisterFunc(L, -1, "distanceMin", _s_set_distanceMin);
		Utils.RegisterFunc(L, -1, "canDrag", _s_set_canDrag);
		Utils.RegisterFunc(L, -1, "dragSpeed", _s_set_dragSpeed);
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
				CameraFixedFollowBase o = new CameraFixedFollowBase();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollowBase constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanPinch(IntPtr L)
	{
		try
		{
			bool canPinch = ((CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCanPinch();
			LuaRef.lua_pushboolean(L, canPinch);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanPinch(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canPinch = LuaRef.lua_toboolean(L, 2);
			cameraFixedFollowBase.SetCanPinch(canPinch);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnable(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			cameraFixedFollowBase.SetEnable(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canPinch(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cameraFixedFollowBase.canPinch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_distanceMax(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollowBase.distanceMax);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_distanceMin(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollowBase.distanceMin);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canDrag(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, cameraFixedFollowBase.canDrag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dragSpeed(IntPtr L)
	{
		try
		{
			CameraFixedFollowBase cameraFixedFollowBase = (CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollowBase.dragSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_canPinch(IntPtr L)
	{
		try
		{
			((CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).canPinch = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_distanceMax(IntPtr L)
	{
		try
		{
			((CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).distanceMax = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_distanceMin(IntPtr L)
	{
		try
		{
			((CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).distanceMin = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_canDrag(IntPtr L)
	{
		try
		{
			((CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).canDrag = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dragSpeed(IntPtr L)
	{
		try
		{
			((CameraFixedFollowBase)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dragSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

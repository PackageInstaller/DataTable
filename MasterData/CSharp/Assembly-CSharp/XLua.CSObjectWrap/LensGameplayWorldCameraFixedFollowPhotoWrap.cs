using System;
using Lens.Gameplay.Tools;
using Lens.Gameplay.World;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldCameraFixedFollowPhotoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CameraFixedFollowPhoto);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 2, 2);
		Utils.RegisterFunc(L, -3, "BindScreenTouch", _m_BindScreenTouch);
		Utils.RegisterFunc(L, -3, "UnBindScreenTouch", _m_UnBindScreenTouch);
		Utils.RegisterFunc(L, -3, "On_PinchHandle", _m_On_PinchHandle);
		Utils.RegisterFunc(L, -3, "On_DragHandle", _m_On_DragHandle);
		Utils.RegisterFunc(L, -3, "On_DragEndHandle", _m_On_DragEndHandle);
		Utils.RegisterFunc(L, -2, "distanceMin", _g_get_distanceMin);
		Utils.RegisterFunc(L, -2, "distanceMax", _g_get_distanceMax);
		Utils.RegisterFunc(L, -1, "distanceMin", _s_set_distanceMin);
		Utils.RegisterFunc(L, -1, "distanceMax", _s_set_distanceMax);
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
				CameraFixedFollowPhoto o = new CameraFixedFollowPhoto();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraFixedFollowPhoto constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindScreenTouch(IntPtr L)
	{
		try
		{
			((CameraFixedFollowPhoto)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BindScreenTouch();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnBindScreenTouch(IntPtr L)
	{
		try
		{
			((CameraFixedFollowPhoto)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnBindScreenTouch();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_On_PinchHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollowPhoto cameraFixedFollowPhoto = (CameraFixedFollowPhoto)objectTranslator.FastGetCSObj(L, 1);
			Gesture gesture = (Gesture)objectTranslator.GetObject(L, 2, typeof(Gesture));
			cameraFixedFollowPhoto.On_PinchHandle(gesture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_On_DragHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollowPhoto cameraFixedFollowPhoto = (CameraFixedFollowPhoto)objectTranslator.FastGetCSObj(L, 1);
			Gesture gesture = (Gesture)objectTranslator.GetObject(L, 2, typeof(Gesture));
			cameraFixedFollowPhoto.On_DragHandle(gesture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_On_DragEndHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollowPhoto cameraFixedFollowPhoto = (CameraFixedFollowPhoto)objectTranslator.FastGetCSObj(L, 1);
			Gesture gesture = (Gesture)objectTranslator.GetObject(L, 2, typeof(Gesture));
			cameraFixedFollowPhoto.On_DragEndHandle(gesture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_distanceMin(IntPtr L)
	{
		try
		{
			CameraFixedFollowPhoto cameraFixedFollowPhoto = (CameraFixedFollowPhoto)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollowPhoto.distanceMin);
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
			CameraFixedFollowPhoto cameraFixedFollowPhoto = (CameraFixedFollowPhoto)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, cameraFixedFollowPhoto.distanceMax);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_distanceMin(IntPtr L)
	{
		try
		{
			((CameraFixedFollowPhoto)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).distanceMin = (float)LuaRef.lua_tonumber(L, 2);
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
			((CameraFixedFollowPhoto)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).distanceMax = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

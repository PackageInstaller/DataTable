using System;
using Lens.Gameplay.Tools;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsScreenTouchWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ScreenTouch);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 2, 2);
		Utils.RegisterFunc(L, -2, "printEvent", _g_get_printEvent);
		Utils.RegisterFunc(L, -2, "center", _g_get_center);
		Utils.RegisterFunc(L, -1, "printEvent", _s_set_printEvent);
		Utils.RegisterFunc(L, -1, "center", _s_set_center);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 52, 2, 0);
		Utils.RegisterFunc(L, -4, "SimulateTouch", _m_SimulateTouch_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddForbidTouchType", _m_AddForbidTouchType_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveForbidTouchType", _m_RemoveForbidTouchType_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnForbidTouchType", _m_UnForbidTouchType_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsFingerOverUIElement", _m_IsFingerOverUIElement_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentPickedUIElement", _m_GetCurrentPickedUIElement_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentPickedObject", _m_GetCurrentPickedObject_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTouchCount", _m_GetTouchCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetEnabled", _m_SetEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEnabled", _m_GetEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetEnableUIDetection", _m_SetEnableUIDetection_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEnableUIDetection", _m_GetEnableUIDetection_xlua_st_);
		Utils.RegisterFunc(L, -4, "Set3DPickableLayer", _m_Set3DPickableLayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "Get3DPickableLayer", _m_Get3DPickableLayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetStationaryTolerance", _m_SetStationaryTolerance_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetStationaryTolerance", _m_GetStationaryTolerance_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLongTapTime", _m_SetLongTapTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetlongTapTime", _m_GetlongTapTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDoubleClickTime", _m_SetDoubleClickTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDoubleTapTime", _m_GetDoubleTapTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSecondeFingerSimulation", _m_GetSecondeFingerSimulation_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSecondFingerSimulation", _m_SetSecondFingerSimulation_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPointerId", _m_GetPointerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "On_Touch", _e_On_Touch);
		Utils.RegisterFunc(L, -4, "On_Click", _e_On_Click);
		Utils.RegisterFunc(L, -4, "On_DoubleClick", _e_On_DoubleClick);
		Utils.RegisterFunc(L, -4, "On_LongTapStart", _e_On_LongTapStart);
		Utils.RegisterFunc(L, -4, "On_LongTap", _e_On_LongTap);
		Utils.RegisterFunc(L, -4, "On_LongTapEnd", _e_On_LongTapEnd);
		Utils.RegisterFunc(L, -4, "On_DragStart", _e_On_DragStart);
		Utils.RegisterFunc(L, -4, "On_Drag", _e_On_Drag);
		Utils.RegisterFunc(L, -4, "On_DragEnd", _e_On_DragEnd);
		Utils.RegisterFunc(L, -4, "On_PinchStart", _e_On_PinchStart);
		Utils.RegisterFunc(L, -4, "On_Pinch", _e_On_Pinch);
		Utils.RegisterFunc(L, -4, "On_PinchEnd", _e_On_PinchEnd);
		Utils.RegisterFunc(L, -4, "OnUI_Touch", _e_OnUI_Touch);
		Utils.RegisterFunc(L, -4, "OnUI_StayEnd", _e_OnUI_StayEnd);
		Utils.RegisterFunc(L, -4, "OnUI_Click", _e_OnUI_Click);
		Utils.RegisterFunc(L, -4, "OnUI_DoubleClick", _e_OnUI_DoubleClick);
		Utils.RegisterFunc(L, -4, "OnUI_LongTapStart", _e_OnUI_LongTapStart);
		Utils.RegisterFunc(L, -4, "OnUI_LongTap", _e_OnUI_LongTap);
		Utils.RegisterFunc(L, -4, "OnUI_LongTapEnd", _e_OnUI_LongTapEnd);
		Utils.RegisterFunc(L, -4, "OnUI_SafeLongTapEnd", _e_OnUI_SafeLongTapEnd);
		Utils.RegisterFunc(L, -4, "OnUI_DragStart", _e_OnUI_DragStart);
		Utils.RegisterFunc(L, -4, "OnUI_Drag", _e_OnUI_Drag);
		Utils.RegisterFunc(L, -4, "OnUI_DragEnd", _e_OnUI_DragEnd);
		Utils.RegisterFunc(L, -4, "OnUI_PinchStart", _e_OnUI_PinchStart);
		Utils.RegisterFunc(L, -4, "OnUI_Pinch", _e_OnUI_Pinch);
		Utils.RegisterFunc(L, -4, "OnUI_PinchEnd", _e_OnUI_PinchEnd);
		Utils.RegisterFunc(L, -4, "OnUI_TouchEnd", _e_OnUI_TouchEnd);
		Utils.RegisterFunc(L, -4, "On_TouchEnd", _e_On_TouchEnd);
		Utils.RegisterFunc(L, -2, "instance", _g_get_instance);
		Utils.RegisterFunc(L, -2, "DeadZoneLongTouch", _g_get_DeadZoneLongTouch);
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
				ScreenTouch o = new ScreenTouch();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SimulateTouch_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector2 val);
			ScreenTouch.SimulateTouch(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddForbidTouchType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ScreenTouchType v);
			ScreenTouch.AddForbidTouchType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveForbidTouchType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ScreenTouchType v);
			ScreenTouch.RemoveForbidTouchType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnForbidTouchType_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.UnForbidTouchType();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFingerOverUIElement_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = ScreenTouch.IsFingerOverUIElement(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentPickedUIElement_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int fingerIndex = LuaRef.xlua_tointeger(L, 1);
			bool isTwoFinger = LuaRef.lua_toboolean(L, 2);
			GameObject currentPickedUIElement = ScreenTouch.GetCurrentPickedUIElement(fingerIndex, isTwoFinger);
			objectTranslator.Push(L, currentPickedUIElement);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentPickedObject_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int fingerIndex = LuaRef.xlua_tointeger(L, 1);
			bool isTwoFinger = LuaRef.lua_toboolean(L, 2);
			GameObject currentPickedObject = ScreenTouch.GetCurrentPickedObject(fingerIndex, isTwoFinger);
			objectTranslator.Push(L, currentPickedObject);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTouchCount_xlua_st_(IntPtr L)
	{
		try
		{
			int touchCount = ScreenTouch.GetTouchCount();
			LuaRef.xlua_pushinteger(L, touchCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.SetEnabled(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			bool enabled = ScreenTouch.GetEnabled();
			LuaRef.lua_pushboolean(L, enabled);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnableUIDetection_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.SetEnableUIDetection(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnableUIDetection_xlua_st_(IntPtr L)
	{
		try
		{
			bool enableUIDetection = ScreenTouch.GetEnableUIDetection();
			LuaRef.lua_pushboolean(L, enableUIDetection);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Set3DPickableLayer_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.Set3DPickableLayer(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get3DPickableLayer_xlua_st_(IntPtr L)
	{
		try
		{
			int value = ScreenTouch.Get3DPickableLayer();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStationaryTolerance_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.SetStationaryTolerance((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStationaryTolerance_xlua_st_(IntPtr L)
	{
		try
		{
			float stationaryTolerance = ScreenTouch.GetStationaryTolerance();
			LuaRef.lua_pushnumber(L, stationaryTolerance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLongTapTime_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.SetLongTapTime((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetlongTapTime_xlua_st_(IntPtr L)
	{
		try
		{
			float num = ScreenTouch.GetlongTapTime();
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDoubleClickTime_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.SetDoubleClickTime((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDoubleTapTime_xlua_st_(IntPtr L)
	{
		try
		{
			float doubleTapTime = ScreenTouch.GetDoubleTapTime();
			LuaRef.lua_pushnumber(L, doubleTapTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSecondeFingerSimulation_xlua_st_(IntPtr L)
	{
		try
		{
			bool secondeFingerSimulation = ScreenTouch.GetSecondeFingerSimulation();
			LuaRef.lua_pushboolean(L, secondeFingerSimulation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSecondFingerSimulation_xlua_st_(IntPtr L)
	{
		try
		{
			ScreenTouch.SetSecondFingerSimulation(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPointerId_xlua_st_(IntPtr L)
	{
		try
		{
			int pointerId = ScreenTouch.GetPointerId();
			LuaRef.xlua_pushinteger(L, pointerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, ScreenTouch.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_printEvent(IntPtr L)
	{
		try
		{
			ScreenTouch screenTouch = (ScreenTouch)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, screenTouch.printEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_center(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ScreenTouch screenTouch = (ScreenTouch)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, screenTouch.center);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_printEvent(IntPtr L)
	{
		try
		{
			((ScreenTouch)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).printEvent = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_center(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ScreenTouch)objectTranslator.FastGetCSObj(L, 1)).center = (FingerCenter)objectTranslator.GetObject(L, 2, typeof(FingerCenter));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_Touch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_Touch += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_Touch -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_Touch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_Click(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_Click += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_Click -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_Click!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_DoubleClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_DoubleClick += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_DoubleClick -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_DoubleClick!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_LongTapStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_LongTapStart += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_LongTapStart -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_LongTapStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_LongTap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_LongTap += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_LongTap -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_LongTap!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_LongTapEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_LongTapEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_LongTapEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_LongTapEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_DragStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_DragStart += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_DragStart -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_DragStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_Drag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_Drag += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_Drag -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_Drag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_DragEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_DragEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_DragEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_DragEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_PinchStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_PinchStart += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_PinchStart -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_PinchStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_Pinch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_Pinch += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_Pinch -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_Pinch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_PinchEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_PinchEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_PinchEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_PinchEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_Touch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_Touch += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_Touch -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_Touch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_StayEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_StayEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_StayEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_StayEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_Click(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_Click += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_Click -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_Click!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_DoubleClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_DoubleClick += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_DoubleClick -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_DoubleClick!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_LongTapStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_LongTapStart += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_LongTapStart -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_LongTapStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_LongTap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_LongTap += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_LongTap -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_LongTap!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_SafeLongTapEnd(IntPtr L)
	{
		try
		{
			ScreenTouch.TouchHandler touchHandler = ObjectTranslatorPool.Instance.Find(L).GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (LuaRef.lua_gettop(L) == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_SafeLongTapEnd += touchHandler;
				return 0;
			}
			if (LuaRef.lua_gettop(L) == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_SafeLongTapEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, ex.ToString());
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_SafeLongTapEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DeadZoneLongTouch(IntPtr L)
	{
		LuaRef.lua_pushnumber(L, ScreenTouch.DeadZoneLongTouch);
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_LongTapEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_LongTapEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_LongTapEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_LongTapEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_DragStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_DragStart += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_DragStart -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_DragStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_Drag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_Drag += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_Drag -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_Drag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_DragEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_DragEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_DragEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_DragEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_PinchStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_PinchStart += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_PinchStart -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_PinchStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_Pinch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_Pinch += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_Pinch -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_Pinch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_PinchEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_PinchEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_PinchEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_PinchEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnUI_TouchEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.OnUI_TouchEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.OnUI_TouchEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.OnUI_TouchEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_On_TouchEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			ScreenTouch.TouchHandler touchHandler = objectTranslator.GetDelegate<ScreenTouch.TouchHandler>(L, 2);
			if (touchHandler == null)
			{
				return Lua.luaL_error(L, "#2 need Lens.Gameplay.Tools.ScreenTouch.TouchHandler!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				ScreenTouch.On_TouchEnd += touchHandler;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				ScreenTouch.On_TouchEnd -= touchHandler;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.ScreenTouch.On_TouchEnd!");
	}
}

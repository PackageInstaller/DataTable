using System;
using Lens.Gameplay.Tools;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsGestureWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Gesture);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 2, 2);
		Utils.RegisterFunc(L, -3, "Clone", _m_Clone);
		Utils.RegisterFunc(L, -3, "GetTouchToWorldPoint", _m_GetTouchToWorldPoint);
		Utils.RegisterFunc(L, -3, "NormalizedPosition", _m_NormalizedPosition);
		Utils.RegisterFunc(L, -3, "IsOverUIElement", _m_IsOverUIElement);
		Utils.RegisterFunc(L, -3, "IsOverRectTransform", _m_IsOverRectTransform);
		Utils.RegisterFunc(L, -3, "GetCurrentFirstPickedUIElement", _m_GetCurrentFirstPickedUIElement);
		Utils.RegisterFunc(L, -3, "GetCurrentPickedObject", _m_GetCurrentPickedObject);
		Utils.RegisterFunc(L, -3, "GetPointerId", _m_GetPointerId);
		Utils.RegisterFunc(L, -3, "GetFingerId", _m_GetFingerId);
		Utils.RegisterFunc(L, -2, "deltaPinch", _g_get_deltaPinch);
		Utils.RegisterFunc(L, -2, "eventType", _g_get_eventType);
		Utils.RegisterFunc(L, -1, "deltaPinch", _s_set_deltaPinch);
		Utils.RegisterFunc(L, -1, "eventType", _s_set_eventType);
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
				Gesture o = new Gesture();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.Gesture constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object o = ((Gesture)objectTranslator.FastGetCSObj(L, 1)).Clone();
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTouchToWorldPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gesture gesture = (Gesture)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float z = (float)LuaRef.lua_tonumber(L, 2);
				Vector3 touchToWorldPoint = gesture.GetTouchToWorldPoint(z);
				objectTranslator.PushUnityEngineVector3(L, touchToWorldPoint);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Vector3 touchToWorldPoint2 = gesture.GetTouchToWorldPoint(val);
				objectTranslator.PushUnityEngineVector3(L, touchToWorldPoint2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.Gesture.GetTouchToWorldPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NormalizedPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 val = ((Gesture)objectTranslator.FastGetCSObj(L, 1)).NormalizedPosition();
			objectTranslator.PushUnityEngineVector2(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsOverUIElement(IntPtr L)
	{
		try
		{
			bool value = ((Gesture)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOverUIElement();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsOverRectTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gesture gesture = (Gesture)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<Camera>(L, 3))
			{
				RectTransform tr = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				Camera camera = (Camera)objectTranslator.GetObject(L, 3, typeof(Camera));
				bool value = gesture.IsOverRectTransform(tr, camera);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<RectTransform>(L, 2))
			{
				RectTransform tr2 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				bool value2 = gesture.IsOverRectTransform(tr2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.Gesture.IsOverRectTransform!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentFirstPickedUIElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gesture gesture = (Gesture)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isTwoFinger = LuaRef.lua_toboolean(L, 2);
				GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement(isTwoFinger);
				objectTranslator.Push(L, currentFirstPickedUIElement);
				return 1;
			}
			if (num == 1)
			{
				GameObject currentFirstPickedUIElement2 = gesture.GetCurrentFirstPickedUIElement();
				objectTranslator.Push(L, currentFirstPickedUIElement2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.Gesture.GetCurrentFirstPickedUIElement!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentPickedObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gesture gesture = (Gesture)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isTwoFinger = LuaRef.lua_toboolean(L, 2);
				GameObject currentPickedObject = gesture.GetCurrentPickedObject(isTwoFinger);
				objectTranslator.Push(L, currentPickedObject);
				return 1;
			}
			if (num == 1)
			{
				GameObject currentPickedObject2 = gesture.GetCurrentPickedObject();
				objectTranslator.Push(L, currentPickedObject2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.Gesture.GetCurrentPickedObject!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPointerId(IntPtr L)
	{
		try
		{
			int pointerId = ((Gesture)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPointerId();
			LuaRef.xlua_pushinteger(L, pointerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFingerId(IntPtr L)
	{
		try
		{
			int fingerId = ((Gesture)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFingerId();
			LuaRef.xlua_pushinteger(L, fingerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaPinch(IntPtr L)
	{
		try
		{
			Gesture gesture = (Gesture)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, gesture.deltaPinch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eventType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gesture gesture = (Gesture)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, gesture.eventType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deltaPinch(IntPtr L)
	{
		try
		{
			((Gesture)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deltaPinch = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eventType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Gesture gesture = (Gesture)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETouchEvent v);
			gesture.eventType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

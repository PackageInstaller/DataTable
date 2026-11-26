using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRectTransformUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RectTransformUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 0, 0);
		Utils.RegisterFunc(L, -4, "PixelAdjustPoint", _m_PixelAdjustPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "PixelAdjustRect", _m_PixelAdjustRect_xlua_st_);
		Utils.RegisterFunc(L, -4, "RectangleContainsScreenPoint", _m_RectangleContainsScreenPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "ScreenPointToWorldPointInRectangle", _m_ScreenPointToWorldPointInRectangle_xlua_st_);
		Utils.RegisterFunc(L, -4, "ScreenPointToLocalPointInRectangle", _m_ScreenPointToLocalPointInRectangle_xlua_st_);
		Utils.RegisterFunc(L, -4, "ScreenPointToRay", _m_ScreenPointToRay_xlua_st_);
		Utils.RegisterFunc(L, -4, "WorldToScreenPoint", _m_WorldToScreenPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "CalculateRelativeRectTransformBounds", _m_CalculateRelativeRectTransformBounds_xlua_st_);
		Utils.RegisterFunc(L, -4, "FlipLayoutOnAxis", _m_FlipLayoutOnAxis_xlua_st_);
		Utils.RegisterFunc(L, -4, "FlipLayoutAxes", _m_FlipLayoutAxes_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.RectTransformUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PixelAdjustPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector2 val);
			Vector2 val2 = RectTransformUtility.PixelAdjustPoint(elementTransform: (Transform)objectTranslator.GetObject(L, 2, typeof(Transform)), canvas: (Canvas)objectTranslator.GetObject(L, 3, typeof(Canvas)), point: val);
			objectTranslator.PushUnityEngineVector2(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PixelAdjustRect_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RectTransform rectTransform = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
			Canvas canvas = (Canvas)objectTranslator.GetObject(L, 2, typeof(Canvas));
			Rect rect = RectTransformUtility.PixelAdjustRect(rectTransform, canvas);
			objectTranslator.Push(L, rect);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RectangleContainsScreenPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<RectTransform>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
			{
				RectTransform rect = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
				objectTranslator.Get(L, 2, out Vector2 val);
				bool value = RectTransformUtility.RectangleContainsScreenPoint(rect, val);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Camera>(L, 3))
			{
				RectTransform rect2 = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
				objectTranslator.Get(L, 2, out Vector2 val2);
				bool value2 = RectTransformUtility.RectangleContainsScreenPoint(cam: (Camera)objectTranslator.GetObject(L, 3, typeof(Camera)), rect: rect2, screenPoint: val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<RectTransform>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Camera>(L, 3) && objectTranslator.Assignable<Vector4>(L, 4))
			{
				RectTransform rect3 = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
				objectTranslator.Get(L, 2, out Vector2 val3);
				Camera cam = (Camera)objectTranslator.GetObject(L, 3, typeof(Camera));
				objectTranslator.Get(L, 4, out Vector4 val4);
				bool value3 = RectTransformUtility.RectangleContainsScreenPoint(rect3, val3, cam, val4);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransformUtility.RectangleContainsScreenPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScreenPointToWorldPointInRectangle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RectTransform rect = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
			objectTranslator.Get(L, 2, out Vector2 val);
			bool value = RectTransformUtility.ScreenPointToWorldPointInRectangle(cam: (Camera)objectTranslator.GetObject(L, 3, typeof(Camera)), rect: rect, screenPoint: val, worldPoint: out var worldPoint);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector3(L, worldPoint);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScreenPointToLocalPointInRectangle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RectTransform rect = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
			objectTranslator.Get(L, 2, out Vector2 val);
			bool value = RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: (Camera)objectTranslator.GetObject(L, 3, typeof(Camera)), rect: rect, screenPoint: val, localPoint: out var localPoint);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.PushUnityEngineVector2(L, localPoint);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScreenPointToRay_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera cam = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			objectTranslator.Get(L, 2, out Vector2 val);
			Ray val2 = RectTransformUtility.ScreenPointToRay(cam, val);
			objectTranslator.PushUnityEngineRay(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WorldToScreenPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera cam = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			objectTranslator.Get(L, 2, out Vector3 val);
			Vector2 val2 = RectTransformUtility.WorldToScreenPoint(cam, val);
			objectTranslator.PushUnityEngineVector2(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateRelativeRectTransformBounds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Transform>(L, 1))
			{
				Bounds val = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)objectTranslator.GetObject(L, 1, typeof(Transform)));
				objectTranslator.PushUnityEngineBounds(L, val);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<Transform>(L, 2))
			{
				Transform root = (Transform)objectTranslator.GetObject(L, 1, typeof(Transform));
				Transform child = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				Bounds val2 = RectTransformUtility.CalculateRelativeRectTransformBounds(root, child);
				objectTranslator.PushUnityEngineBounds(L, val2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransformUtility.CalculateRelativeRectTransformBounds!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FlipLayoutOnAxis_xlua_st_(IntPtr L)
	{
		try
		{
			RectTransform rect = (RectTransform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RectTransform));
			int axis = LuaRef.xlua_tointeger(L, 2);
			bool keepPositioning = LuaRef.lua_toboolean(L, 3);
			bool recursive = LuaRef.lua_toboolean(L, 4);
			RectTransformUtility.FlipLayoutOnAxis(rect, axis, keepPositioning, recursive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FlipLayoutAxes_xlua_st_(IntPtr L)
	{
		try
		{
			RectTransform rect = (RectTransform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RectTransform));
			bool keepPositioning = LuaRef.lua_toboolean(L, 2);
			bool recursive = LuaRef.lua_toboolean(L, 3);
			RectTransformUtility.FlipLayoutAxes(rect, keepPositioning, recursive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

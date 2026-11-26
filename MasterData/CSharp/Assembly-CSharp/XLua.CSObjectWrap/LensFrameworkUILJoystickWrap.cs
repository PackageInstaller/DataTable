using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILJoystickWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LJoystick);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 19, 15);
		Utils.RegisterFunc(L, -3, "Hide", _m_Hide);
		Utils.RegisterFunc(L, -3, "OnPointerDown", _m_OnPointerDown);
		Utils.RegisterFunc(L, -3, "OnDrag", _m_OnDrag);
		Utils.RegisterFunc(L, -3, "ResetState", _m_ResetState);
		Utils.RegisterFunc(L, -3, "OnPointerUp", _m_OnPointerUp);
		Utils.RegisterFunc(L, -2, "Horizontal", _g_get_Horizontal);
		Utils.RegisterFunc(L, -2, "Vertical", _g_get_Vertical);
		Utils.RegisterFunc(L, -2, "Direction", _g_get_Direction);
		Utils.RegisterFunc(L, -2, "HandleRange", _g_get_HandleRange);
		Utils.RegisterFunc(L, -2, "DeadZone", _g_get_DeadZone);
		Utils.RegisterFunc(L, -2, "AxisOptions", _g_get_AxisOptions);
		Utils.RegisterFunc(L, -2, "SnapX", _g_get_SnapX);
		Utils.RegisterFunc(L, -2, "SnapY", _g_get_SnapY);
		Utils.RegisterFunc(L, -2, "IsDragged", _g_get_IsDragged);
		Utils.RegisterFunc(L, -2, "IsValid", _g_get_IsValid);
		Utils.RegisterFunc(L, -2, "isButton", _g_get_isButton);
		Utils.RegisterFunc(L, -2, "onPointerUpHandler", _g_get_onPointerUpHandler);
		Utils.RegisterFunc(L, -2, "onPointerDownHandler", _g_get_onPointerDownHandler);
		Utils.RegisterFunc(L, -2, "background", _g_get_background);
		Utils.RegisterFunc(L, -2, "handle", _g_get_handle);
		Utils.RegisterFunc(L, -2, "dir", _g_get_dir);
		Utils.RegisterFunc(L, -2, "dirAnimation", _g_get_dirAnimation);
		Utils.RegisterFunc(L, -2, "backGroudImage", _g_get_backGroudImage);
		Utils.RegisterFunc(L, -2, "pressImage", _g_get_pressImage);
		Utils.RegisterFunc(L, -1, "HandleRange", _s_set_HandleRange);
		Utils.RegisterFunc(L, -1, "DeadZone", _s_set_DeadZone);
		Utils.RegisterFunc(L, -1, "AxisOptions", _s_set_AxisOptions);
		Utils.RegisterFunc(L, -1, "SnapX", _s_set_SnapX);
		Utils.RegisterFunc(L, -1, "SnapY", _s_set_SnapY);
		Utils.RegisterFunc(L, -1, "IsValid", _s_set_IsValid);
		Utils.RegisterFunc(L, -1, "isButton", _s_set_isButton);
		Utils.RegisterFunc(L, -1, "onPointerUpHandler", _s_set_onPointerUpHandler);
		Utils.RegisterFunc(L, -1, "onPointerDownHandler", _s_set_onPointerDownHandler);
		Utils.RegisterFunc(L, -1, "background", _s_set_background);
		Utils.RegisterFunc(L, -1, "handle", _s_set_handle);
		Utils.RegisterFunc(L, -1, "dir", _s_set_dir);
		Utils.RegisterFunc(L, -1, "dirAnimation", _s_set_dirAnimation);
		Utils.RegisterFunc(L, -1, "backGroudImage", _s_set_backGroudImage);
		Utils.RegisterFunc(L, -1, "pressImage", _s_set_pressImage);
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
				LJoystick o = new LJoystick();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LJoystick constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Hide(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			Transform transform = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			bool hide = LuaRef.lua_toboolean(L, 3);
			lJoystick.Hide(transform, hide);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lJoystick.OnPointerDown(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDrag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lJoystick.OnDrag(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetState(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<PointerEventData>(L, 2))
			{
				PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
				lJoystick.OnPointerUp(eventData);
				return 0;
			}
			if (num == 1)
			{
				lJoystick.OnPointerUp();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LJoystick.OnPointerUp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Horizontal(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lJoystick.Horizontal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Vertical(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lJoystick.Vertical);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Direction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, lJoystick.Direction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HandleRange(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lJoystick.HandleRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DeadZone(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lJoystick.DeadZone);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AxisOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.AxisOptions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SnapX(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lJoystick.SnapX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SnapY(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lJoystick.SnapY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsDragged(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lJoystick.IsDragged);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsValid(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lJoystick.IsValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isButton(IntPtr L)
	{
		try
		{
			LJoystick lJoystick = (LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lJoystick.isButton);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPointerUpHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.onPointerUpHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPointerDownHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.onPointerDownHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_background(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.background);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.handle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dir(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.dir);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dirAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.dirAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_backGroudImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.backGroudImage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pressImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lJoystick.pressImage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HandleRange(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandleRange = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DeadZone(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DeadZone = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AxisOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LJoystick lJoystick = (LJoystick)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Lens.Framework.UI.AxisOptions v);
			lJoystick.AxisOptions = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SnapX(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SnapX = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SnapY(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SnapY = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsValid(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsValid = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isButton(IntPtr L)
	{
		try
		{
			((LJoystick)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isButton = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPointerUpHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).onPointerUpHandler = objectTranslator.GetDelegate<Action<bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPointerDownHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).onPointerDownHandler = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_background(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).background = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_handle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).handle = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dir(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).dir = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dirAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).dirAnimation = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_backGroudImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).backGroudImage = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pressImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LJoystick)objectTranslator.FastGetCSObj(L, 1)).pressImage = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

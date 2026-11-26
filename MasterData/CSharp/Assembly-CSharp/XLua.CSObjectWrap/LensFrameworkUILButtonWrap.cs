using System;
using Lens.Framework.UI;
using UnityEngine.EventSystems;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILButtonWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LButton);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 11, 11);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -3, "UpdateRawScale", _m_UpdateRawScale);
		Utils.RegisterFunc(L, -3, "UpdateRawColor", _m_UpdateRawColor);
		Utils.RegisterFunc(L, -3, "IsInteractable", _m_IsInteractable);
		Utils.RegisterFunc(L, -3, "SetNavigateHighlighted", _m_SetNavigateHighlighted);
		Utils.RegisterFunc(L, -3, "OnPointerEnter", _m_OnPointerEnter);
		Utils.RegisterFunc(L, -3, "OnPointerExit", _m_OnPointerExit);
		Utils.RegisterFunc(L, -3, "OnPointerDown", _m_OnPointerDown);
		Utils.RegisterFunc(L, -3, "OnPointerUp", _m_OnPointerUp);
		Utils.RegisterFunc(L, -3, "OnPointerClick", _m_OnPointerClick);
		Utils.RegisterFunc(L, -3, "TryPlayAudio", _m_TryPlayAudio);
		Utils.RegisterFunc(L, -3, "OnSubmit", _m_OnSubmit);
		Utils.RegisterFunc(L, -3, "SimulateClick", _m_SimulateClick);
		Utils.RegisterFunc(L, -3, "PerformClick", _m_PerformClick);
		Utils.RegisterFunc(L, -3, "OnSelect", _m_OnSelect);
		Utils.RegisterFunc(L, -3, "OnDeselect", _m_OnDeselect);
		Utils.RegisterFunc(L, -2, "onClick", _g_get_onClick);
		Utils.RegisterFunc(L, -2, "onDoubleClick", _g_get_onDoubleClick);
		Utils.RegisterFunc(L, -2, "onLongClick", _g_get_onLongClick);
		Utils.RegisterFunc(L, -2, "onLongPress", _g_get_onLongPress);
		Utils.RegisterFunc(L, -2, "onDown", _g_get_onDown);
		Utils.RegisterFunc(L, -2, "onUp", _g_get_onUp);
		Utils.RegisterFunc(L, -2, "onInteractiveChange", _g_get_onInteractiveChange);
		Utils.RegisterFunc(L, -2, "onPointerExit", _g_get_onPointerExit);
		Utils.RegisterFunc(L, -2, "onPointerEnter", _g_get_onPointerEnter);
		Utils.RegisterFunc(L, -2, "m_triggerAudioType", _g_get_m_triggerAudioType);
		Utils.RegisterFunc(L, -2, "m_ScaleTweenInfo", _g_get_m_ScaleTweenInfo);
		Utils.RegisterFunc(L, -1, "onClick", _s_set_onClick);
		Utils.RegisterFunc(L, -1, "onDoubleClick", _s_set_onDoubleClick);
		Utils.RegisterFunc(L, -1, "onLongClick", _s_set_onLongClick);
		Utils.RegisterFunc(L, -1, "onLongPress", _s_set_onLongPress);
		Utils.RegisterFunc(L, -1, "onDown", _s_set_onDown);
		Utils.RegisterFunc(L, -1, "onUp", _s_set_onUp);
		Utils.RegisterFunc(L, -1, "onInteractiveChange", _s_set_onInteractiveChange);
		Utils.RegisterFunc(L, -1, "onPointerExit", _s_set_onPointerExit);
		Utils.RegisterFunc(L, -1, "onPointerEnter", _s_set_onPointerEnter);
		Utils.RegisterFunc(L, -1, "m_triggerAudioType", _s_set_m_triggerAudioType);
		Utils.RegisterFunc(L, -1, "m_ScaleTweenInfo", _s_set_m_ScaleTweenInfo);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 4, 4);
		Utils.RegisterFunc(L, -4, "IsButtonLocked", _m_IsButtonLocked_xlua_st_);
		Utils.RegisterFunc(L, -4, "LockButton", _m_LockButton_xlua_st_);
		Utils.RegisterFunc(L, -4, "LockAllButtons", _m_LockAllButtons_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnlockButton", _m_UnlockButton_xlua_st_);
		Utils.RegisterFunc(L, -2, "GlobalLongInteractable", _g_get_GlobalLongInteractable);
		Utils.RegisterFunc(L, -2, "GlobalMutexEnabled", _g_get_GlobalMutexEnabled);
		Utils.RegisterFunc(L, -2, "GlobalMutexDuration", _g_get_GlobalMutexDuration);
		Utils.RegisterFunc(L, -2, "playAudioProvider", _g_get_playAudioProvider);
		Utils.RegisterFunc(L, -1, "GlobalLongInteractable", _s_set_GlobalLongInteractable);
		Utils.RegisterFunc(L, -1, "GlobalMutexEnabled", _s_set_GlobalMutexEnabled);
		Utils.RegisterFunc(L, -1, "GlobalMutexDuration", _s_set_GlobalMutexDuration);
		Utils.RegisterFunc(L, -1, "playAudioProvider", _s_set_playAudioProvider);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.LButton does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsButtonLocked_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = LButton.IsButtonLocked((LButton)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LButton)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LockButton_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<LButton>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				LButton sourceButton = (LButton)objectTranslator.GetObject(L, 1, typeof(LButton));
				float duration = (float)LuaRef.lua_tonumber(L, 2);
				LButton.LockButton(sourceButton, duration);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<LButton>(L, 1))
			{
				LButton.LockButton((LButton)objectTranslator.GetObject(L, 1, typeof(LButton)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LButton.LockButton!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LockAllButtons_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				LButton.LockAllButtons((float)LuaRef.lua_tonumber(L, 1));
				return 0;
			}
			if (num == 0)
			{
				LButton.LockAllButtons();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LButton.LockAllButtons!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnlockButton_xlua_st_(IntPtr L)
	{
		try
		{
			LButton.UnlockButton();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBindings(IntPtr L)
	{
		try
		{
			((LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateRawScale(IntPtr L)
	{
		try
		{
			((LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateRawScale();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateRawColor(IntPtr L)
	{
		try
		{
			((LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateRawColor();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInteractable(IntPtr L)
	{
		try
		{
			bool value = ((LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInteractable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNavigateHighlighted(IntPtr L)
	{
		try
		{
			LButton lButton = (LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool navigateHighlighted = LuaRef.lua_toboolean(L, 2);
			lButton.SetNavigateHighlighted(navigateHighlighted);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lButton.OnPointerEnter(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerExit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lButton.OnPointerExit(eventData);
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
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lButton.OnPointerDown(eventData);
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
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lButton.OnPointerUp(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lButton.OnPointerClick(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryPlayAudio(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LTriggerAudioType v);
			lButton.TryPlayAudio(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSubmit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			BaseEventData eventData = (BaseEventData)objectTranslator.GetObject(L, 2, typeof(BaseEventData));
			lButton.OnSubmit(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SimulateClick(IntPtr L)
	{
		try
		{
			((LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SimulateClick();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PerformClick(IntPtr L)
	{
		try
		{
			((LButton)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PerformClick();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSelect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			BaseEventData eventData = (BaseEventData)objectTranslator.GetObject(L, 2, typeof(BaseEventData));
			lButton.OnSelect(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDeselect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			BaseEventData eventData = (BaseEventData)objectTranslator.GetObject(L, 2, typeof(BaseEventData));
			lButton.OnDeselect(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onClick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onDoubleClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onDoubleClick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onLongClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onLongClick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onLongPress(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onLongPress);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onDown);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onUp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onInteractiveChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onInteractiveChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPointerExit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onPointerExit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onPointerEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.onPointerEnter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalLongInteractable(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, LButton.GlobalLongInteractable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalMutexEnabled(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, LButton.GlobalMutexEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GlobalMutexDuration(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, LButton.GlobalMutexDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playAudioProvider(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LButton.playAudioProvider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_triggerAudioType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.m_triggerAudioType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ScaleTweenInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lButton.m_ScaleTweenInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onClick = (LButton.ButtonClickedEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonClickedEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onDoubleClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onDoubleClick = (LButton.ButtonDoubleClickedEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonDoubleClickedEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onLongClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onLongClick = (LButton.ButtonLongClickedEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonLongClickedEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onLongPress(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onLongPress = (LButton.ButtonLongPressedEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonLongPressedEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onDown = (LButton.ButtonDownEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonDownEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onUp = (LButton.ButtonUpEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonUpEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onInteractiveChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onInteractiveChange = (LButton.ButtonInteractiveChangeEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonInteractiveChangeEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPointerExit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onPointerExit = (LButton.ButtonPointerExitEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonPointerExitEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onPointerEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LButton)objectTranslator.FastGetCSObj(L, 1)).onPointerEnter = (LButton.ButtonPointerEnterEvent)objectTranslator.GetObject(L, 2, typeof(LButton.ButtonPointerEnterEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GlobalLongInteractable(IntPtr L)
	{
		try
		{
			LButton.GlobalLongInteractable = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GlobalMutexEnabled(IntPtr L)
	{
		try
		{
			LButton.GlobalMutexEnabled = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GlobalMutexDuration(IntPtr L)
	{
		try
		{
			LButton.GlobalMutexDuration = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playAudioProvider(IntPtr L)
	{
		try
		{
			LButton.playAudioProvider = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<string, string>>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_triggerAudioType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LTriggerAudioType v);
			lButton.m_triggerAudioType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ScaleTweenInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LButton lButton = (LButton)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LButton.ScaleTweenInfo v);
			lButton.m_ScaleTweenInfo = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

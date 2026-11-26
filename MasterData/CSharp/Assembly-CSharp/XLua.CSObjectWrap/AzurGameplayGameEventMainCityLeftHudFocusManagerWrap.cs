using System;
using Azur.Gameplay.GameEvent;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayGameEventMainCityLeftHudFocusManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MainCityLeftHudFocusManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 1, 1);
		Utils.RegisterFunc(L, -3, "TryActivateFocusTaskUI", _m_TryActivateFocusTaskUI);
		Utils.RegisterFunc(L, -3, "DeactivateFocusTaskUI", _m_DeactivateFocusTaskUI);
		Utils.RegisterFunc(L, -3, "UnFocusTaskHUD", _m_UnFocusTaskHUD);
		Utils.RegisterFunc(L, -3, "SetSubmitKey", _m_SetSubmitKey);
		Utils.RegisterFunc(L, -3, "SetFocusKey", _m_SetFocusKey);
		Utils.RegisterFunc(L, -3, "InitSubmitKey", _m_InitSubmitKey);
		Utils.RegisterFunc(L, -3, "InitFocusKey", _m_InitFocusKey);
		Utils.RegisterFunc(L, -3, "ClearAllKey", _m_ClearAllKey);
		Utils.RegisterFunc(L, -2, "isNewTaskActive", _g_get_isNewTaskActive);
		Utils.RegisterFunc(L, -1, "isNewTaskActive", _s_set_isNewTaskActive);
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
				MainCityLeftHudFocusManager o = new MainCityLeftHudFocusManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameEvent.MainCityLeftHudFocusManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryActivateFocusTaskUI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EGamepadFocusTaskUI val);
			mainCityLeftHudFocusManager.TryActivateFocusTaskUI(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeactivateFocusTaskUI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EGamepadFocusTaskUI val);
			mainCityLeftHudFocusManager.DeactivateFocusTaskUI(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnFocusTaskHUD(IntPtr L)
	{
		try
		{
			((MainCityLeftHudFocusManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnFocusTaskHUD();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSubmitKey(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			bool show = LuaRef.lua_toboolean(L, 3);
			mainCityLeftHudFocusManager.SetSubmitKey(obj, show);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFocusKey(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			bool show = LuaRef.lua_toboolean(L, 3);
			mainCityLeftHudFocusManager.SetFocusKey(obj, show);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitSubmitKey(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			int anchorType = LuaRef.xlua_tointeger(L, 3);
			RectTransform rect = (RectTransform)objectTranslator.GetObject(L, 4, typeof(RectTransform));
			mainCityLeftHudFocusManager.InitSubmitKey(obj, anchorType, rect);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitFocusKey(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<RectTransform>(L, 4) && objectTranslator.Assignable<Vector2>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				object obj = objectTranslator.GetObject(L, 2, typeof(object));
				int anchorType = LuaRef.xlua_tointeger(L, 3);
				RectTransform rect = (RectTransform)objectTranslator.GetObject(L, 4, typeof(RectTransform));
				objectTranslator.Get(L, 5, out Vector2 val);
				float scale = (float)LuaRef.lua_tonumber(L, 6);
				mainCityLeftHudFocusManager.InitFocusKey(obj, anchorType, rect, val, scale);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<RectTransform>(L, 4) && objectTranslator.Assignable<Vector2>(L, 5))
			{
				object obj2 = objectTranslator.GetObject(L, 2, typeof(object));
				int anchorType2 = LuaRef.xlua_tointeger(L, 3);
				RectTransform rect2 = (RectTransform)objectTranslator.GetObject(L, 4, typeof(RectTransform));
				objectTranslator.Get(L, 5, out Vector2 val2);
				mainCityLeftHudFocusManager.InitFocusKey(obj2, anchorType2, rect2, val2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<RectTransform>(L, 4))
			{
				object obj3 = objectTranslator.GetObject(L, 2, typeof(object));
				int anchorType3 = LuaRef.xlua_tointeger(L, 3);
				RectTransform rect3 = (RectTransform)objectTranslator.GetObject(L, 4, typeof(RectTransform));
				mainCityLeftHudFocusManager.InitFocusKey(obj3, anchorType3, rect3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.GameEvent.MainCityLeftHudFocusManager.InitFocusKey!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllKey(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)objectTranslator.FastGetCSObj(L, 1);
			object obj = objectTranslator.GetObject(L, 2, typeof(object));
			mainCityLeftHudFocusManager.ClearAllKey(obj);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNewTaskActive(IntPtr L)
	{
		try
		{
			MainCityLeftHudFocusManager mainCityLeftHudFocusManager = (MainCityLeftHudFocusManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, mainCityLeftHudFocusManager.isNewTaskActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNewTaskActive(IntPtr L)
	{
		try
		{
			((MainCityLeftHudFocusManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNewTaskActive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

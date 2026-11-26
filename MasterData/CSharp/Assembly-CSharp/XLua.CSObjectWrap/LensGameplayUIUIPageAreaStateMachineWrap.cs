using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUIPageAreaStateMachineWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIPageAreaStateMachine);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 43, 5, 2);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "Push", _m_Push);
		Utils.RegisterFunc(L, -3, "Pop", _m_Pop);
		Utils.RegisterFunc(L, -3, "Insert", _m_Insert);
		Utils.RegisterFunc(L, -3, "Replace", _m_Replace);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "PushArea", _m_PushArea);
		Utils.RegisterFunc(L, -3, "ReplaceArea", _m_ReplaceArea);
		Utils.RegisterFunc(L, -3, "PopArea", _m_PopArea);
		Utils.RegisterFunc(L, -3, "PushModuleArea", _m_PushModuleArea);
		Utils.RegisterFunc(L, -3, "ReplaceModuleArea", _m_ReplaceModuleArea);
		Utils.RegisterFunc(L, -3, "PopModuleArea", _m_PopModuleArea);
		Utils.RegisterFunc(L, -3, "TryRestorePageAreaStates", _m_TryRestorePageAreaStates);
		Utils.RegisterFunc(L, -3, "PopAllPageAreas", _m_PopAllPageAreas);
		Utils.RegisterFunc(L, -3, "RequireSwitchArea", _m_RequireSwitchArea);
		Utils.RegisterFunc(L, -3, "RequireSwitchAreaByModule", _m_RequireSwitchAreaByModule);
		Utils.RegisterFunc(L, -3, "OnPageEsc", _m_OnPageEsc);
		Utils.RegisterFunc(L, -3, "HasBanDefaultESC", _m_HasBanDefaultESC);
		Utils.RegisterFunc(L, -3, "AddByInputActionBinding", _m_AddByInputActionBinding);
		Utils.RegisterFunc(L, -3, "RemoveByInputActionBinding", _m_RemoveByInputActionBinding);
		Utils.RegisterFunc(L, -3, "RemoveModuleInputFromCachedStates", _m_RemoveModuleInputFromCachedStates);
		Utils.RegisterFunc(L, -3, "RemoveModuleNavFromCachedStates", _m_RemoveModuleNavFromCachedStates);
		Utils.RegisterFunc(L, -3, "TryGetRuntimeAreaName", _m_TryGetRuntimeAreaName);
		Utils.RegisterFunc(L, -3, "FindPageAreaNamesByModule", _m_FindPageAreaNamesByModule);
		Utils.RegisterFunc(L, -3, "AddKeyListener", _m_AddKeyListener);
		Utils.RegisterFunc(L, -3, "RemoveKeyListener", _m_RemoveKeyListener);
		Utils.RegisterFunc(L, -3, "RemoveKeyListenerDeferred", _m_RemoveKeyListenerDeferred);
		Utils.RegisterFunc(L, -3, "AddTempModuleArea", _m_AddTempModuleArea);
		Utils.RegisterFunc(L, -3, "AddByNavigationBinding", _m_AddByNavigationBinding);
		Utils.RegisterFunc(L, -3, "RemoveByNavigationBinding", _m_RemoveByNavigationBinding);
		Utils.RegisterFunc(L, -3, "AddNavigationPageArea", _m_AddNavigationPageArea);
		Utils.RegisterFunc(L, -3, "GetPageAreaState", _m_GetPageAreaState);
		Utils.RegisterFunc(L, -3, "GetFirstPageAreaStateBoundToModule", _m_GetFirstPageAreaStateBoundToModule);
		Utils.RegisterFunc(L, -3, "GetPageAreaStates", _m_GetPageAreaStates);
		Utils.RegisterFunc(L, -3, "GetPageAreaStateByModuleArea", _m_GetPageAreaStateByModuleArea);
		Utils.RegisterFunc(L, -3, "IsCurrentArea", _m_IsCurrentArea);
		Utils.RegisterFunc(L, -3, "IsCurrentAreaByModule", _m_IsCurrentAreaByModule);
		Utils.RegisterFunc(L, -3, "IsBindingInCurrentArea", _m_IsBindingInCurrentArea);
		Utils.RegisterFunc(L, -3, "TrySwitchToNextArea", _m_TrySwitchToNextArea);
		Utils.RegisterFunc(L, -3, "NotifyDropdownContentActive", _m_NotifyDropdownContentActive);
		Utils.RegisterFunc(L, -3, "SetIsAllowedToSubmit", _m_SetIsAllowedToSubmit);
		Utils.RegisterFunc(L, -3, "UpdateLastActionInvokedFrame", _m_UpdateLastActionInvokedFrame);
		Utils.RegisterFunc(L, -3, "ClearPrevSelectable", _m_ClearPrevSelectable);
		Utils.RegisterFunc(L, -2, "IsAllowedToSubmit", _g_get_IsAllowedToSubmit);
		Utils.RegisterFunc(L, -2, "LastActionInvokedFrame", _g_get_LastActionInvokedFrame);
		Utils.RegisterFunc(L, -2, "IsAllowedToInvokeAction", _g_get_IsAllowedToInvokeAction);
		Utils.RegisterFunc(L, -2, "isPopping", _g_get_isPopping);
		Utils.RegisterFunc(L, -2, "isPushing", _g_get_isPushing);
		Utils.RegisterFunc(L, -1, "isPopping", _s_set_isPopping);
		Utils.RegisterFunc(L, -1, "isPushing", _s_set_isPushing);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 0);
		Utils.RegisterFunc(L, -4, "BuildModuleRuntimeAreaName", _m_BuildModuleRuntimeAreaName_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "INVOKE_ACTION_INTERVAL", 2);
		Utils.RegisterFunc(L, -2, "instance", _g_get_instance);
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
				UIPageAreaStateMachine o = new UIPageAreaStateMachine();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Push(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IState>(L, 2) && objectTranslator.Assignable<TransitionReason>(L, 3))
			{
				IState newState = (IState)objectTranslator.GetObject(L, 2, typeof(IState));
				objectTranslator.Get(L, 3, out TransitionReason v);
				uIPageAreaStateMachine.Push(newState, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<IState>(L, 2))
			{
				IState newState2 = (IState)objectTranslator.GetObject(L, 2, typeof(IState));
				uIPageAreaStateMachine.Push(newState2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.Push!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Pop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<TransitionReason>(L, 2))
			{
				objectTranslator.Get(L, 2, out TransitionReason v);
				uIPageAreaStateMachine.Pop(v);
				return 0;
			}
			if (num == 1)
			{
				uIPageAreaStateMachine.Pop();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.Pop!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Insert(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IState>(L, 3) && objectTranslator.Assignable<TransitionReason>(L, 4))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				IState newState = (IState)objectTranslator.GetObject(L, 3, typeof(IState));
				objectTranslator.Get(L, 4, out TransitionReason v);
				uIPageAreaStateMachine.Insert(index, newState, v);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IState>(L, 3))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				IState newState2 = (IState)objectTranslator.GetObject(L, 3, typeof(IState));
				uIPageAreaStateMachine.Insert(index2, newState2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.Insert!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Replace(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IState>(L, 2) && objectTranslator.Assignable<TransitionReason>(L, 3))
			{
				IState newState = (IState)objectTranslator.GetObject(L, 2, typeof(IState));
				objectTranslator.Get(L, 3, out TransitionReason v);
				uIPageAreaStateMachine.Replace(newState, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<IState>(L, 2))
			{
				IState newState2 = (IState)objectTranslator.GetObject(L, 2, typeof(IState));
				uIPageAreaStateMachine.Replace(newState2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.Replace!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<IState>(L, 2) && objectTranslator.Assignable<TransitionReason>(L, 3))
			{
				IState target = (IState)objectTranslator.GetObject(L, 2, typeof(IState));
				objectTranslator.Get(L, 3, out TransitionReason v);
				uIPageAreaStateMachine.Remove(target, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<IState>(L, 2))
			{
				IState target2 = (IState)objectTranslator.GetObject(L, 2, typeof(IState));
				uIPageAreaStateMachine.Remove(target2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.Remove!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PushArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string pageName = Lua.lua_tostring(L, 2);
				string areaName = Lua.lua_tostring(L, 3);
				int targetIndex = LuaRef.xlua_tointeger(L, 4);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 5);
				uIPageAreaStateMachine.PushArea(pageName, areaName, targetIndex, targetSubIndex);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string pageName2 = Lua.lua_tostring(L, 2);
				string areaName2 = Lua.lua_tostring(L, 3);
				int targetIndex2 = LuaRef.xlua_tointeger(L, 4);
				uIPageAreaStateMachine.PushArea(pageName2, areaName2, targetIndex2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string pageName3 = Lua.lua_tostring(L, 2);
				string areaName3 = Lua.lua_tostring(L, 3);
				uIPageAreaStateMachine.PushArea(pageName3, areaName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.PushArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReplaceArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string pageName = Lua.lua_tostring(L, 2);
				string areaName = Lua.lua_tostring(L, 3);
				int targetIndex = LuaRef.xlua_tointeger(L, 4);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 5);
				uIPageAreaStateMachine.ReplaceArea(pageName, areaName, targetIndex, targetSubIndex);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string pageName2 = Lua.lua_tostring(L, 2);
				string areaName2 = Lua.lua_tostring(L, 3);
				int targetIndex2 = LuaRef.xlua_tointeger(L, 4);
				uIPageAreaStateMachine.ReplaceArea(pageName2, areaName2, targetIndex2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string pageName3 = Lua.lua_tostring(L, 2);
				string areaName3 = Lua.lua_tostring(L, 3);
				uIPageAreaStateMachine.ReplaceArea(pageName3, areaName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.ReplaceArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PopArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string areaName = Lua.lua_tostring(L, 3);
			bool value = uIPageAreaStateMachine.PopArea(pageName, areaName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PushModuleArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string moduleName = Lua.lua_tostring(L, 2);
				string moduleAreaName = Lua.lua_tostring(L, 3);
				int targetIndex = LuaRef.xlua_tointeger(L, 4);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 5);
				bool value = uIPageAreaStateMachine.PushModuleArea(moduleName, moduleAreaName, targetIndex, targetSubIndex);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string moduleName2 = Lua.lua_tostring(L, 2);
				string moduleAreaName2 = Lua.lua_tostring(L, 3);
				int targetIndex2 = LuaRef.xlua_tointeger(L, 4);
				bool value2 = uIPageAreaStateMachine.PushModuleArea(moduleName2, moduleAreaName2, targetIndex2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string moduleName3 = Lua.lua_tostring(L, 2);
				string moduleAreaName3 = Lua.lua_tostring(L, 3);
				bool value3 = uIPageAreaStateMachine.PushModuleArea(moduleName3, moduleAreaName3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.PushModuleArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReplaceModuleArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string moduleName = Lua.lua_tostring(L, 2);
				string moduleAreaName = Lua.lua_tostring(L, 3);
				int targetIndex = LuaRef.xlua_tointeger(L, 4);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 5);
				bool value = uIPageAreaStateMachine.ReplaceModuleArea(moduleName, moduleAreaName, targetIndex, targetSubIndex);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string moduleName2 = Lua.lua_tostring(L, 2);
				string moduleAreaName2 = Lua.lua_tostring(L, 3);
				int targetIndex2 = LuaRef.xlua_tointeger(L, 4);
				bool value2 = uIPageAreaStateMachine.ReplaceModuleArea(moduleName2, moduleAreaName2, targetIndex2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string moduleName3 = Lua.lua_tostring(L, 2);
				string moduleAreaName3 = Lua.lua_tostring(L, 3);
				bool value3 = uIPageAreaStateMachine.ReplaceModuleArea(moduleName3, moduleAreaName3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.ReplaceModuleArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PopModuleArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string moduleName = Lua.lua_tostring(L, 2);
			string moduleAreaName = Lua.lua_tostring(L, 3);
			bool value = uIPageAreaStateMachine.PopModuleArea(moduleName, moduleAreaName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryRestorePageAreaStates(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			bool value = uIPageAreaStateMachine.TryRestorePageAreaStates(pageName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PopAllPageAreas(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string pageName = Lua.lua_tostring(L, 2);
				bool pushAreaCache = LuaRef.lua_toboolean(L, 3);
				uIPageAreaStateMachine.PopAllPageAreas(pageName, pushAreaCache);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string pageName2 = Lua.lua_tostring(L, 2);
				uIPageAreaStateMachine.PopAllPageAreas(pageName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.PopAllPageAreas!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequireSwitchArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AreaStateInfo>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				string pageName = Lua.lua_tostring(L, 2);
				AreaStateInfo areaInfo = (AreaStateInfo)objectTranslator.GetObject(L, 3, typeof(AreaStateInfo));
				bool isPop = LuaRef.lua_toboolean(L, 4);
				bool ignoreSwitchCheck = LuaRef.lua_toboolean(L, 5);
				bool popTargetArea = LuaRef.lua_toboolean(L, 6);
				uIPageAreaStateMachine.RequireSwitchArea(pageName, areaInfo, isPop, ignoreSwitchCheck, popTargetArea);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AreaStateInfo>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				string pageName2 = Lua.lua_tostring(L, 2);
				AreaStateInfo areaInfo2 = (AreaStateInfo)objectTranslator.GetObject(L, 3, typeof(AreaStateInfo));
				bool isPop2 = LuaRef.lua_toboolean(L, 4);
				bool ignoreSwitchCheck2 = LuaRef.lua_toboolean(L, 5);
				uIPageAreaStateMachine.RequireSwitchArea(pageName2, areaInfo2, isPop2, ignoreSwitchCheck2);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AreaStateInfo>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string pageName3 = Lua.lua_tostring(L, 2);
				AreaStateInfo areaInfo3 = (AreaStateInfo)objectTranslator.GetObject(L, 3, typeof(AreaStateInfo));
				bool isPop3 = LuaRef.lua_toboolean(L, 4);
				uIPageAreaStateMachine.RequireSwitchArea(pageName3, areaInfo3, isPop3);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<AreaStateInfo>(L, 3))
			{
				string pageName4 = Lua.lua_tostring(L, 2);
				AreaStateInfo areaInfo4 = (AreaStateInfo)objectTranslator.GetObject(L, 3, typeof(AreaStateInfo));
				uIPageAreaStateMachine.RequireSwitchArea(pageName4, areaInfo4);
				return 0;
			}
			if (num == 9 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				string pageName5 = Lua.lua_tostring(L, 2);
				string areaName = Lua.lua_tostring(L, 3);
				bool isReplace = LuaRef.lua_toboolean(L, 4);
				int targetIndex = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 6);
				bool isPop4 = LuaRef.lua_toboolean(L, 7);
				bool ignoreSwitchCheck3 = LuaRef.lua_toboolean(L, 8);
				bool popTargetArea2 = LuaRef.lua_toboolean(L, 9);
				uIPageAreaStateMachine.RequireSwitchArea(pageName5, areaName, isReplace, targetIndex, targetSubIndex, isPop4, ignoreSwitchCheck3, popTargetArea2);
				return 0;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				string pageName6 = Lua.lua_tostring(L, 2);
				string areaName2 = Lua.lua_tostring(L, 3);
				bool isReplace2 = LuaRef.lua_toboolean(L, 4);
				int targetIndex2 = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex2 = LuaRef.xlua_tointeger(L, 6);
				bool isPop5 = LuaRef.lua_toboolean(L, 7);
				bool ignoreSwitchCheck4 = LuaRef.lua_toboolean(L, 8);
				uIPageAreaStateMachine.RequireSwitchArea(pageName6, areaName2, isReplace2, targetIndex2, targetSubIndex2, isPop5, ignoreSwitchCheck4);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				string pageName7 = Lua.lua_tostring(L, 2);
				string areaName3 = Lua.lua_tostring(L, 3);
				bool isReplace3 = LuaRef.lua_toboolean(L, 4);
				int targetIndex3 = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex3 = LuaRef.xlua_tointeger(L, 6);
				bool isPop6 = LuaRef.lua_toboolean(L, 7);
				uIPageAreaStateMachine.RequireSwitchArea(pageName7, areaName3, isReplace3, targetIndex3, targetSubIndex3, isPop6);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string pageName8 = Lua.lua_tostring(L, 2);
				string areaName4 = Lua.lua_tostring(L, 3);
				bool isReplace4 = LuaRef.lua_toboolean(L, 4);
				int targetIndex4 = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex4 = LuaRef.xlua_tointeger(L, 6);
				uIPageAreaStateMachine.RequireSwitchArea(pageName8, areaName4, isReplace4, targetIndex4, targetSubIndex4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string pageName9 = Lua.lua_tostring(L, 2);
				string areaName5 = Lua.lua_tostring(L, 3);
				bool isReplace5 = LuaRef.lua_toboolean(L, 4);
				int targetIndex5 = LuaRef.xlua_tointeger(L, 5);
				uIPageAreaStateMachine.RequireSwitchArea(pageName9, areaName5, isReplace5, targetIndex5);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string pageName10 = Lua.lua_tostring(L, 2);
				string areaName6 = Lua.lua_tostring(L, 3);
				bool isReplace6 = LuaRef.lua_toboolean(L, 4);
				uIPageAreaStateMachine.RequireSwitchArea(pageName10, areaName6, isReplace6);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string pageName11 = Lua.lua_tostring(L, 2);
				string areaName7 = Lua.lua_tostring(L, 3);
				uIPageAreaStateMachine.RequireSwitchArea(pageName11, areaName7);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.RequireSwitchArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequireSwitchAreaByModule(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 9 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				string moduleName = Lua.lua_tostring(L, 2);
				string moduleAreaName = Lua.lua_tostring(L, 3);
				bool isReplace = LuaRef.lua_toboolean(L, 4);
				int targetIndex = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 6);
				bool isPop = LuaRef.lua_toboolean(L, 7);
				bool ignoreSwitchCheck = LuaRef.lua_toboolean(L, 8);
				bool popTargetArea = LuaRef.lua_toboolean(L, 9);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName, moduleAreaName, isReplace, targetIndex, targetSubIndex, isPop, ignoreSwitchCheck, popTargetArea);
				return 0;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				string moduleName2 = Lua.lua_tostring(L, 2);
				string moduleAreaName2 = Lua.lua_tostring(L, 3);
				bool isReplace2 = LuaRef.lua_toboolean(L, 4);
				int targetIndex2 = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex2 = LuaRef.xlua_tointeger(L, 6);
				bool isPop2 = LuaRef.lua_toboolean(L, 7);
				bool ignoreSwitchCheck2 = LuaRef.lua_toboolean(L, 8);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName2, moduleAreaName2, isReplace2, targetIndex2, targetSubIndex2, isPop2, ignoreSwitchCheck2);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				string moduleName3 = Lua.lua_tostring(L, 2);
				string moduleAreaName3 = Lua.lua_tostring(L, 3);
				bool isReplace3 = LuaRef.lua_toboolean(L, 4);
				int targetIndex3 = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex3 = LuaRef.xlua_tointeger(L, 6);
				bool isPop3 = LuaRef.lua_toboolean(L, 7);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName3, moduleAreaName3, isReplace3, targetIndex3, targetSubIndex3, isPop3);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				string moduleName4 = Lua.lua_tostring(L, 2);
				string moduleAreaName4 = Lua.lua_tostring(L, 3);
				bool isReplace4 = LuaRef.lua_toboolean(L, 4);
				int targetIndex4 = LuaRef.xlua_tointeger(L, 5);
				int targetSubIndex4 = LuaRef.xlua_tointeger(L, 6);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName4, moduleAreaName4, isReplace4, targetIndex4, targetSubIndex4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string moduleName5 = Lua.lua_tostring(L, 2);
				string moduleAreaName5 = Lua.lua_tostring(L, 3);
				bool isReplace5 = LuaRef.lua_toboolean(L, 4);
				int targetIndex5 = LuaRef.xlua_tointeger(L, 5);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName5, moduleAreaName5, isReplace5, targetIndex5);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string moduleName6 = Lua.lua_tostring(L, 2);
				string moduleAreaName6 = Lua.lua_tostring(L, 3);
				bool isReplace6 = LuaRef.lua_toboolean(L, 4);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName6, moduleAreaName6, isReplace6);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string moduleName7 = Lua.lua_tostring(L, 2);
				string moduleAreaName7 = Lua.lua_tostring(L, 3);
				uIPageAreaStateMachine.RequireSwitchAreaByModule(moduleName7, moduleAreaName7);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.RequireSwitchAreaByModule!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPageEsc(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			bool value = uIPageAreaStateMachine.OnPageEsc(pageName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasBanDefaultESC(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			bool value = uIPageAreaStateMachine.HasBanDefaultESC(pageName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddByInputActionBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding binding = (UIInputActionBinding)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding));
			uIPageAreaStateMachine.AddByInputActionBinding(binding);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveByInputActionBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding binding = (UIInputActionBinding)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding));
			uIPageAreaStateMachine.RemoveByInputActionBinding(binding);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveModuleInputFromCachedStates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding binding = (UIInputActionBinding)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding));
			uIPageAreaStateMachine.RemoveModuleInputFromCachedStates(binding);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveModuleNavFromCachedStates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UINavigationBinding binding = (UINavigationBinding)objectTranslator.GetObject(L, 2, typeof(UINavigationBinding));
			uIPageAreaStateMachine.RemoveModuleNavFromCachedStates(binding);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetRuntimeAreaName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding.BindAreaConfig areaConfig = (UIInputActionBinding.BindAreaConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.BindAreaConfig));
			bool value = uIPageAreaStateMachine.TryGetRuntimeAreaName(areaConfig, out var runtimeAreaName);
			LuaRef.lua_pushboolean(L, value);
			Lua.lua_pushstring(L, runtimeAreaName);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindPageAreaNamesByModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string moduleName = Lua.lua_tostring(L, 3);
			string moduleAreaName = Lua.lua_tostring(L, 4);
			List<string> o = uIPageAreaStateMachine.FindPageAreaNamesByModule(pageName, moduleName, moduleAreaName);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BuildModuleRuntimeAreaName_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string moduleName = Lua.lua_tostring(L, 1);
				string areaName = Lua.lua_tostring(L, 2);
				bool isTempModuleArea = LuaRef.lua_toboolean(L, 3);
				string str = UIPageAreaStateMachine.BuildModuleRuntimeAreaName(moduleName, areaName, isTempModuleArea);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string moduleName2 = Lua.lua_tostring(L, 1);
				string areaName2 = Lua.lua_tostring(L, 2);
				string str2 = UIPageAreaStateMachine.BuildModuleRuntimeAreaName(moduleName2, areaName2);
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.BuildModuleRuntimeAreaName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddKeyListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<UIInputActionBinding.BindAreaConfig>(L, 2) && objectTranslator.Assignable<EInputKeyType>(L, 3) && objectTranslator.Assignable<InputManager.KeyCallback>(L, 4))
			{
				UIInputActionBinding.BindAreaConfig config = (UIInputActionBinding.BindAreaConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.BindAreaConfig));
				objectTranslator.Get(L, 3, out EInputKeyType v);
				InputManager.KeyCallback keyCallback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 4);
				uIPageAreaStateMachine.AddKeyListener(config, v, keyCallback);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EInputKeyType>(L, 4) && objectTranslator.Assignable<InputManager.KeyCallback>(L, 5))
			{
				string pageName = Lua.lua_tostring(L, 2);
				string areaName = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out EInputKeyType v2);
				InputManager.KeyCallback keyCallback2 = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 5);
				uIPageAreaStateMachine.AddKeyListener(pageName, areaName, v2, keyCallback2);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EInputKeyType>(L, 5) && objectTranslator.Assignable<InputManager.KeyCallback>(L, 6))
			{
				string pageName2 = Lua.lua_tostring(L, 2);
				string moduleName = Lua.lua_tostring(L, 3);
				string moduleAreaName = Lua.lua_tostring(L, 4);
				objectTranslator.Get(L, 5, out EInputKeyType v3);
				InputManager.KeyCallback keyCallback3 = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 6);
				uIPageAreaStateMachine.AddKeyListener(pageName2, moduleName, moduleAreaName, v3, keyCallback3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.AddKeyListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveKeyListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<UIInputActionBinding.BindAreaConfig>(L, 2) && objectTranslator.Assignable<EInputKeyType>(L, 3) && objectTranslator.Assignable<InputManager.KeyCallback>(L, 4))
			{
				UIInputActionBinding.BindAreaConfig config = (UIInputActionBinding.BindAreaConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.BindAreaConfig));
				objectTranslator.Get(L, 3, out EInputKeyType v);
				InputManager.KeyCallback keyCallback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 4);
				uIPageAreaStateMachine.RemoveKeyListener(config, v, keyCallback);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EInputKeyType>(L, 4) && objectTranslator.Assignable<InputManager.KeyCallback>(L, 5))
			{
				string pageName = Lua.lua_tostring(L, 2);
				string areaName = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out EInputKeyType v2);
				InputManager.KeyCallback keyCallback2 = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 5);
				uIPageAreaStateMachine.RemoveKeyListener(pageName, areaName, v2, keyCallback2);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EInputKeyType>(L, 5) && objectTranslator.Assignable<InputManager.KeyCallback>(L, 6))
			{
				string pageName2 = Lua.lua_tostring(L, 2);
				string moduleName = Lua.lua_tostring(L, 3);
				string moduleAreaName = Lua.lua_tostring(L, 4);
				objectTranslator.Get(L, 5, out EInputKeyType v3);
				InputManager.KeyCallback keyCallback3 = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 6);
				uIPageAreaStateMachine.RemoveKeyListener(pageName2, moduleName, moduleAreaName, v3, keyCallback3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.RemoveKeyListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveKeyListenerDeferred(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string areaName = Lua.lua_tostring(L, 3);
			objectTranslator.Get(L, 4, out EInputKeyType v);
			InputManager.KeyCallback keyCallback = objectTranslator.GetDelegate<InputManager.KeyCallback>(L, 5);
			uIPageAreaStateMachine.RemoveKeyListenerDeferred(pageName, areaName, v, keyCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTempModuleArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string runtimeAreaName = Lua.lua_tostring(L, 3);
			UIInputActionBinding.BindAreaConfig areaConfig = (UIInputActionBinding.BindAreaConfig)objectTranslator.GetObject(L, 4, typeof(UIInputActionBinding.BindAreaConfig));
			UINavigationBinding.NavigationArea navigationArea = (UINavigationBinding.NavigationArea)objectTranslator.GetObject(L, 5, typeof(UINavigationBinding.NavigationArea));
			uIPageAreaStateMachine.AddTempModuleArea(pageName, runtimeAreaName, areaConfig, navigationArea);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddByNavigationBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UINavigationBinding binding = (UINavigationBinding)objectTranslator.GetObject(L, 2, typeof(UINavigationBinding));
			uIPageAreaStateMachine.AddByNavigationBinding(binding);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveByNavigationBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UINavigationBinding binding = (UINavigationBinding)objectTranslator.GetObject(L, 2, typeof(UINavigationBinding));
			uIPageAreaStateMachine.RemoveByNavigationBinding(binding);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddNavigationPageArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			UINavigationBinding.NavigationArea areaConfig = (UINavigationBinding.NavigationArea)objectTranslator.GetObject(L, 2, typeof(UINavigationBinding.NavigationArea));
			PageAreaState o = uIPageAreaStateMachine.AddNavigationPageArea(areaConfig);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageAreaState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string areaName = Lua.lua_tostring(L, 3);
			PageAreaState pageAreaState = uIPageAreaStateMachine.GetPageAreaState(pageName, areaName);
			objectTranslator.Push(L, pageAreaState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFirstPageAreaStateBoundToModule(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string moduleName = Lua.lua_tostring(L, 3);
			string moduleAreaName = Lua.lua_tostring(L, 4);
			PageAreaState firstPageAreaStateBoundToModule = uIPageAreaStateMachine.GetFirstPageAreaStateBoundToModule(pageName, moduleName, moduleAreaName);
			objectTranslator.Push(L, firstPageAreaStateBoundToModule);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageAreaStates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			List<PageAreaState> pageAreaStates = uIPageAreaStateMachine.GetPageAreaStates(pageName);
			objectTranslator.Push(L, pageAreaStates);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageAreaStateByModuleArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			string moduleName = Lua.lua_tostring(L, 2);
			string moduleAreaName = Lua.lua_tostring(L, 3);
			PageAreaState pageAreaStateByModuleArea = uIPageAreaStateMachine.GetPageAreaStateByModuleArea(moduleName, moduleAreaName);
			objectTranslator.Push(L, pageAreaStateByModuleArea);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentArea(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string areaName = Lua.lua_tostring(L, 3);
			bool value = uIPageAreaStateMachine.IsCurrentArea(pageName, areaName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentAreaByModule(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string moduleName = Lua.lua_tostring(L, 2);
			string moduleAreaName = Lua.lua_tostring(L, 3);
			bool value = uIPageAreaStateMachine.IsCurrentAreaByModule(moduleName, moduleAreaName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBindingInCurrentArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<UIInputActionBinding>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UIInputActionBinding binding = (UIInputActionBinding)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding));
				bool isPage = LuaRef.lua_toboolean(L, 3);
				bool value = uIPageAreaStateMachine.IsBindingInCurrentArea(binding, isPage);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UIInputActionBinding>(L, 2))
			{
				UIInputActionBinding binding2 = (UIInputActionBinding)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding));
				bool value2 = uIPageAreaStateMachine.IsBindingInCurrentArea(binding2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UINavigationBinding>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UINavigationBinding binding3 = (UINavigationBinding)objectTranslator.GetObject(L, 2, typeof(UINavigationBinding));
				bool isPage2 = LuaRef.lua_toboolean(L, 3);
				bool value3 = uIPageAreaStateMachine.IsBindingInCurrentArea(binding3, isPage2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UINavigationBinding>(L, 2))
			{
				UINavigationBinding binding4 = (UINavigationBinding)objectTranslator.GetObject(L, 2, typeof(UINavigationBinding));
				bool value4 = uIPageAreaStateMachine.IsBindingInCurrentArea(binding4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIPageAreaStateMachine.IsBindingInCurrentArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySwitchToNextArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MoveDirection v);
			uIPageAreaStateMachine.TrySwitchToNextArea(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotifyDropdownContentActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)objectTranslator.FastGetCSObj(L, 1);
			GameObject dropdownContent = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			bool isActive = LuaRef.lua_toboolean(L, 3);
			uIPageAreaStateMachine.NotifyDropdownContentActive(dropdownContent, isActive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsAllowedToSubmit(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isAllowedToSubmit = LuaRef.lua_toboolean(L, 2);
			uIPageAreaStateMachine.SetIsAllowedToSubmit(isAllowedToSubmit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateLastActionInvokedFrame(IntPtr L)
	{
		try
		{
			((UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateLastActionInvokedFrame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPrevSelectable(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string areaName = Lua.lua_tostring(L, 3);
			uIPageAreaStateMachine.ClearPrevSelectable(pageName, areaName);
			return 0;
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
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIPageAreaStateMachine.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAllowedToSubmit(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIPageAreaStateMachine.IsAllowedToSubmit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastActionInvokedFrame(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, uIPageAreaStateMachine.LastActionInvokedFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAllowedToInvokeAction(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIPageAreaStateMachine.IsAllowedToInvokeAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPopping(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIPageAreaStateMachine.isPopping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPushing(IntPtr L)
	{
		try
		{
			UIPageAreaStateMachine uIPageAreaStateMachine = (UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIPageAreaStateMachine.isPushing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPopping(IntPtr L)
	{
		try
		{
			((UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPopping = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPushing(IntPtr L)
	{
		try
		{
			((UIPageAreaStateMachine)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPushing = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

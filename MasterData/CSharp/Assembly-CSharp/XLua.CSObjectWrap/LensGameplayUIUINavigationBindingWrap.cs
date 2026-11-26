using System;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUINavigationBindingWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UINavigationBinding);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 18, 15);
		Utils.RegisterFunc(L, -3, "ResetData", _m_ResetData);
		Utils.RegisterFunc(L, -3, "OnModuleCreated", _m_OnModuleCreated);
		Utils.RegisterFunc(L, -3, "OnModuleDestroyed", _m_OnModuleDestroyed);
		Utils.RegisterFunc(L, -3, "SetSkipAutoSubmitOnRestoreSelected", _m_SetSkipAutoSubmitOnRestoreSelected);
		Utils.RegisterFunc(L, -3, "SelectArea", _m_SelectArea);
		Utils.RegisterFunc(L, -3, "EnableAndSelectArea", _m_EnableAndSelectArea);
		Utils.RegisterFunc(L, -3, "AddPendingArea", _m_AddPendingArea);
		Utils.RegisterFunc(L, -3, "DisableAllArea", _m_DisableAllArea);
		Utils.RegisterFunc(L, -3, "EnsurePageAreaStateRegistered", _m_EnsurePageAreaStateRegistered);
		Utils.RegisterFunc(L, -3, "ResetCurrentArea", _m_ResetCurrentArea);
		Utils.RegisterFunc(L, -3, "ResetArea", _m_ResetArea);
		Utils.RegisterFunc(L, -3, "SetSelectedIndex", _m_SetSelectedIndex);
		Utils.RegisterFunc(L, -3, "RemapCurrentSelectable", _m_RemapCurrentSelectable);
		Utils.RegisterFunc(L, -3, "FindAreaByName", _m_FindAreaByName);
		Utils.RegisterFunc(L, -3, "TrySetCurrentSelectableObj", _m_TrySetCurrentSelectableObj);
		Utils.RegisterFunc(L, -3, "SetOneShotSelectedIndex", _m_SetOneShotSelectedIndex);
		Utils.RegisterFunc(L, -3, "TrySetConfigDefaultSelectedIndex", _m_TrySetConfigDefaultSelectedIndex);
		Utils.RegisterFunc(L, -3, "ClearSelectableObj", _m_ClearSelectableObj);
		Utils.RegisterFunc(L, -3, "CheckSelectableIsManaged", _m_CheckSelectableIsManaged);
		Utils.RegisterFunc(L, -3, "ResolveHostPageName", _m_ResolveHostPageName);
		Utils.RegisterFunc(L, -3, "ApplyPageBinding", _m_ApplyPageBinding);
		Utils.RegisterFunc(L, -3, "OnNavAreaChangeDelegate", _e_OnNavAreaChangeDelegate);
		Utils.RegisterFunc(L, -3, "OnInitCompleted", _e_OnInitCompleted);
		Utils.RegisterFunc(L, -2, "IsInitialized", _g_get_IsInitialized);
		Utils.RegisterFunc(L, -2, "currentAreaName", _g_get_currentAreaName);
		Utils.RegisterFunc(L, -2, "FocusKeyIconScaleOverride", _g_get_FocusKeyIconScaleOverride);
		Utils.RegisterFunc(L, -2, "navigationEnabled", _g_get_navigationEnabled);
		Utils.RegisterFunc(L, -2, "runtimePageName", _g_get_runtimePageName);
		Utils.RegisterFunc(L, -2, "isManagedByStateMachine", _g_get_isManagedByStateMachine);
		Utils.RegisterFunc(L, -2, "OwnerPageName", _g_get_OwnerPageName);
		Utils.RegisterFunc(L, -2, "m_IsPage", _g_get_m_IsPage);
		Utils.RegisterFunc(L, -2, "m_IsDisableByOtherPageOpen", _g_get_m_IsDisableByOtherPageOpen);
		Utils.RegisterFunc(L, -2, "m_IsEnabledByDefault", _g_get_m_IsEnabledByDefault);
		Utils.RegisterFunc(L, -2, "m_ModuleName", _g_get_m_ModuleName);
		Utils.RegisterFunc(L, -2, "m_DefaultSelectedName", _g_get_m_DefaultSelectedName);
		Utils.RegisterFunc(L, -2, "m_NavigationSubmitKeyName", _g_get_m_NavigationSubmitKeyName);
		Utils.RegisterFunc(L, -2, "m_NavigationSubmitKeyType", _g_get_m_NavigationSubmitKeyType);
		Utils.RegisterFunc(L, -2, "m_NavigationAreas", _g_get_m_NavigationAreas);
		Utils.RegisterFunc(L, -2, "m_ShowFocusKeyIcon", _g_get_m_ShowFocusKeyIcon);
		Utils.RegisterFunc(L, -2, "m_UseSpecifiedHostPage", _g_get_m_UseSpecifiedHostPage);
		Utils.RegisterFunc(L, -2, "m_SpecifiedHostPageName", _g_get_m_SpecifiedHostPageName);
		Utils.RegisterFunc(L, -1, "FocusKeyIconScaleOverride", _s_set_FocusKeyIconScaleOverride);
		Utils.RegisterFunc(L, -1, "navigationEnabled", _s_set_navigationEnabled);
		Utils.RegisterFunc(L, -1, "runtimePageName", _s_set_runtimePageName);
		Utils.RegisterFunc(L, -1, "isManagedByStateMachine", _s_set_isManagedByStateMachine);
		Utils.RegisterFunc(L, -1, "m_IsPage", _s_set_m_IsPage);
		Utils.RegisterFunc(L, -1, "m_IsDisableByOtherPageOpen", _s_set_m_IsDisableByOtherPageOpen);
		Utils.RegisterFunc(L, -1, "m_IsEnabledByDefault", _s_set_m_IsEnabledByDefault);
		Utils.RegisterFunc(L, -1, "m_ModuleName", _s_set_m_ModuleName);
		Utils.RegisterFunc(L, -1, "m_DefaultSelectedName", _s_set_m_DefaultSelectedName);
		Utils.RegisterFunc(L, -1, "m_NavigationSubmitKeyName", _s_set_m_NavigationSubmitKeyName);
		Utils.RegisterFunc(L, -1, "m_NavigationSubmitKeyType", _s_set_m_NavigationSubmitKeyType);
		Utils.RegisterFunc(L, -1, "m_NavigationAreas", _s_set_m_NavigationAreas);
		Utils.RegisterFunc(L, -1, "m_ShowFocusKeyIcon", _s_set_m_ShowFocusKeyIcon);
		Utils.RegisterFunc(L, -1, "m_UseSpecifiedHostPage", _s_set_m_UseSpecifiedHostPage);
		Utils.RegisterFunc(L, -1, "m_SpecifiedHostPageName", _s_set_m_SpecifiedHostPageName);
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
				UINavigationBinding o = new UINavigationBinding();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetData(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnModuleCreated(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnModuleCreated();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnModuleDestroyed(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnModuleDestroyed();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkipAutoSubmitOnRestoreSelected(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool skipAutoSubmitOnRestoreSelected = LuaRef.lua_toboolean(L, 2);
			uINavigationBinding.SetSkipAutoSubmitOnRestoreSelected(skipAutoSubmitOnRestoreSelected);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SelectArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num >= 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string selectAreaName = Lua.lua_tostring(L, 2);
				string[] enabledAreaName = objectTranslator.GetParams<string>(L, 3);
				uINavigationBinding.SelectArea(selectAreaName, enabledAreaName);
				return 0;
			}
			if (num >= 1 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string selectAreaName2 = Lua.lua_tostring(L, 2);
				uINavigationBinding.SelectArea(selectAreaName2);
				return 0;
			}
			if (num >= 0)
			{
				uINavigationBinding.SelectArea(null);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.SelectArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableAndSelectArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num >= 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string selectAreaName = Lua.lua_tostring(L, 2);
				string[] enabledAreaName = objectTranslator.GetParams<string>(L, 3);
				uINavigationBinding.EnableAndSelectArea(selectAreaName, enabledAreaName);
				return 0;
			}
			if (num >= 1 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string selectAreaName2 = Lua.lua_tostring(L, 2);
				uINavigationBinding.EnableAndSelectArea(selectAreaName2);
				return 0;
			}
			if (num >= 0)
			{
				uINavigationBinding.EnableAndSelectArea(null);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.EnableAndSelectArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPendingArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num >= 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string selectAreaName = Lua.lua_tostring(L, 2);
				string[] enabledAreaName = objectTranslator.GetParams<string>(L, 3);
				uINavigationBinding.AddPendingArea(selectAreaName, enabledAreaName);
				return 0;
			}
			if (num >= 1 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string selectAreaName2 = Lua.lua_tostring(L, 2);
				uINavigationBinding.AddPendingArea(selectAreaName2);
				return 0;
			}
			if (num >= 0)
			{
				uINavigationBinding.AddPendingArea(null);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.AddPendingArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableAllArea(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool shouldCleanCachedSelected = LuaRef.lua_toboolean(L, 2);
				uINavigationBinding.DisableAllArea(shouldCleanCachedSelected);
				return 0;
			}
			if (num == 1)
			{
				uINavigationBinding.DisableAllArea();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.DisableAllArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnsurePageAreaStateRegistered(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnsurePageAreaStateRegistered();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetCurrentArea(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				int subIndex = LuaRef.xlua_tointeger(L, 3);
				bool ignoreRestore = LuaRef.lua_toboolean(L, 4);
				uINavigationBinding.ResetCurrentArea(index, subIndex, ignoreRestore);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				int subIndex2 = LuaRef.xlua_tointeger(L, 3);
				uINavigationBinding.ResetCurrentArea(index2, subIndex2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index3 = LuaRef.xlua_tointeger(L, 2);
				uINavigationBinding.ResetCurrentArea(index3);
				return 0;
			}
			if (num == 1)
			{
				uINavigationBinding.ResetCurrentArea();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.ResetCurrentArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetArea(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			string areaName = Lua.lua_tostring(L, 3);
			uINavigationBinding.ResetArea(pageName, areaName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSelectedIndex(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				int targetSubIndex = LuaRef.xlua_tointeger(L, 3);
				uINavigationBinding.SetSelectedIndex(index, targetSubIndex);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				uINavigationBinding.SetSelectedIndex(index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.SetSelectedIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemapCurrentSelectable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			Selectable selectable = (Selectable)objectTranslator.GetObject(L, 2, typeof(Selectable));
			Selectable to = (Selectable)objectTranslator.GetObject(L, 3, typeof(Selectable));
			uINavigationBinding.RemapCurrentSelectable(selectable, to);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindAreaByName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			string areaName = Lua.lua_tostring(L, 2);
			UINavigationBinding.NavigationArea o = uINavigationBinding.FindAreaByName(areaName);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetCurrentSelectableObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<LSelectable>(L, 2))
			{
				LSelectable selectable = (LSelectable)objectTranslator.GetObject(L, 2, typeof(LSelectable));
				uINavigationBinding.TrySetCurrentSelectableObj(selectable);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
			{
				GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				uINavigationBinding.TrySetCurrentSelectableObj(go);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.TrySetCurrentSelectableObj!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOneShotSelectedIndex(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string areaName = Lua.lua_tostring(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			uINavigationBinding.SetOneShotSelectedIndex(areaName, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetConfigDefaultSelectedIndex(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string areaName = Lua.lua_tostring(L, 2);
			int configIndex = LuaRef.xlua_tointeger(L, 3);
			int newDefaultIndex = LuaRef.xlua_tointeger(L, 4);
			uINavigationBinding.TrySetConfigDefaultSelectedIndex(areaName, configIndex, newDefaultIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearSelectableObj(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string areaName = Lua.lua_tostring(L, 2);
				uINavigationBinding.ClearSelectableObj(areaName);
				return 0;
			}
			if (num == 1)
			{
				uINavigationBinding.ClearSelectableObj();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.ClearSelectableObj!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSelectableIsManaged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			Selectable selectable = (Selectable)objectTranslator.GetObject(L, 2, typeof(Selectable));
			bool value = uINavigationBinding.CheckSelectableIsManaged(selectable);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResolveHostPageName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string defaultPageName = Lua.lua_tostring(L, 2);
			string str = uINavigationBinding.ResolveHostPageName(defaultPageName);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyPageBinding(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string ownerPageName = Lua.lua_tostring(L, 2);
			uINavigationBinding.ApplyPageBinding(ownerPageName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInitialized(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.IsInitialized);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentAreaName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.currentAreaName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FocusKeyIconScaleOverride(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, uINavigationBinding.FocusKeyIconScaleOverride);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_navigationEnabled(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.navigationEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runtimePageName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.runtimePageName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isManagedByStateMachine(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.isManagedByStateMachine);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OwnerPageName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.OwnerPageName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IsPage(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.m_IsPage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IsDisableByOtherPageOpen(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.m_IsDisableByOtherPageOpen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IsEnabledByDefault(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.m_IsEnabledByDefault);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ModuleName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.m_ModuleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_DefaultSelectedName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.m_DefaultSelectedName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_NavigationSubmitKeyName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.m_NavigationSubmitKeyName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_NavigationSubmitKeyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uINavigationBinding.m_NavigationSubmitKeyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_NavigationAreas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uINavigationBinding.m_NavigationAreas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ShowFocusKeyIcon(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.m_ShowFocusKeyIcon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_UseSpecifiedHostPage(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uINavigationBinding.m_UseSpecifiedHostPage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_SpecifiedHostPageName(IntPtr L)
	{
		try
		{
			UINavigationBinding uINavigationBinding = (UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uINavigationBinding.m_SpecifiedHostPageName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_FocusKeyIconScaleOverride(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FocusKeyIconScaleOverride = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_navigationEnabled(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).navigationEnabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_runtimePageName(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).runtimePageName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isManagedByStateMachine(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isManagedByStateMachine = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IsPage(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsPage = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IsDisableByOtherPageOpen(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsDisableByOtherPageOpen = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IsEnabledByDefault(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsEnabledByDefault = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ModuleName(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ModuleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_DefaultSelectedName(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_DefaultSelectedName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_NavigationSubmitKeyName(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_NavigationSubmitKeyName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_NavigationSubmitKeyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EInputKeyType v);
			uINavigationBinding.m_NavigationSubmitKeyType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_NavigationAreas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UINavigationBinding)objectTranslator.FastGetCSObj(L, 1)).m_NavigationAreas = (UINavigationBinding.NavigationArea[])objectTranslator.GetObject(L, 2, typeof(UINavigationBinding.NavigationArea[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ShowFocusKeyIcon(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ShowFocusKeyIcon = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_UseSpecifiedHostPage(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_UseSpecifiedHostPage = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_SpecifiedHostPageName(IntPtr L)
	{
		try
		{
			((UINavigationBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_SpecifiedHostPageName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnNavAreaChangeDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<string>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					uINavigationBinding.OnNavAreaChangeDelegate += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					uINavigationBinding.OnNavAreaChangeDelegate -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.OnNavAreaChangeDelegate!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnInitCompleted(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			UINavigationBinding uINavigationBinding = (UINavigationBinding)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					uINavigationBinding.OnInitCompleted += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					uINavigationBinding.OnInitCompleted -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UINavigationBinding.OnInitCompleted!");
		return 0;
	}
}

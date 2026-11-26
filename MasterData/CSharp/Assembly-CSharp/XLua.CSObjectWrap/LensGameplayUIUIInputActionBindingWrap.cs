using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUIInputActionBindingWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIInputActionBinding);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 23, 22);
		Utils.RegisterFunc(L, -3, "OnNavAreaChange", _m_OnNavAreaChange);
		Utils.RegisterFunc(L, -3, "ResetData", _m_ResetData);
		Utils.RegisterFunc(L, -3, "RefreshActiveControlObjects", _m_RefreshActiveControlObjects);
		Utils.RegisterFunc(L, -3, "OnModuleCreated", _m_OnModuleCreated);
		Utils.RegisterFunc(L, -3, "OnModuleDestroyed", _m_OnModuleDestroyed);
		Utils.RegisterFunc(L, -3, "FindAreaByName", _m_FindAreaByName);
		Utils.RegisterFunc(L, -3, "SetBottomCutsGroupInitName", _m_SetBottomCutsGroupInitName);
		Utils.RegisterFunc(L, -3, "RegisterLToggleCallback", _m_RegisterLToggleCallback);
		Utils.RegisterFunc(L, -3, "UnregisterLToggleCallback", _m_UnregisterLToggleCallback);
		Utils.RegisterFunc(L, -3, "RegisterLButtonCallback", _m_RegisterLButtonCallback);
		Utils.RegisterFunc(L, -3, "UnregisterLButtonCallback", _m_UnregisterLButtonCallback);
		Utils.RegisterFunc(L, -3, "ExternalLock", _m_ExternalLock);
		Utils.RegisterFunc(L, -3, "OnInitFinished", _e_OnInitFinished);
		Utils.RegisterFunc(L, -2, "hasInputBindConfigs", _g_get_hasInputBindConfigs);
		Utils.RegisterFunc(L, -2, "inputEnabled", _g_get_inputEnabled);
		Utils.RegisterFunc(L, -2, "enableRStickScroll", _g_get_enableRStickScroll);
		Utils.RegisterFunc(L, -2, "inputIconEnabled", _g_get_inputIconEnabled);
		Utils.RegisterFunc(L, -2, "runtimePageName", _g_get_runtimePageName);
		Utils.RegisterFunc(L, -2, "m_IsPage", _g_get_m_IsPage);
		Utils.RegisterFunc(L, -2, "m_IsDisableByOtherPageOpen", _g_get_m_IsDisableByOtherPageOpen);
		Utils.RegisterFunc(L, -2, "m_ModuleName", _g_get_m_ModuleName);
		Utils.RegisterFunc(L, -2, "m_IsInputBindDisabled", _g_get_m_IsInputBindDisabled);
		Utils.RegisterFunc(L, -2, "m_InputBindConfigs", _g_get_m_InputBindConfigs);
		Utils.RegisterFunc(L, -2, "m_IsInputIconBindDisabled", _g_get_m_IsInputIconBindDisabled);
		Utils.RegisterFunc(L, -2, "m_InputIconBindConfigs", _g_get_m_InputIconBindConfigs);
		Utils.RegisterFunc(L, -2, "m_IsActiveControlDisabled", _g_get_m_IsActiveControlDisabled);
		Utils.RegisterFunc(L, -2, "m_ActiveControlConfigs", _g_get_m_ActiveControlConfigs);
		Utils.RegisterFunc(L, -2, "m_FirstAreaName", _g_get_m_FirstAreaName);
		Utils.RegisterFunc(L, -2, "m_DefaultAreaName", _g_get_m_DefaultAreaName);
		Utils.RegisterFunc(L, -2, "m_ShouldPushDefaultArea", _g_get_m_ShouldPushDefaultArea);
		Utils.RegisterFunc(L, -2, "m_BindingAreaConfigs", _g_get_m_BindingAreaConfigs);
		Utils.RegisterFunc(L, -2, "m_InputAreaBindConfigs", _g_get_m_InputAreaBindConfigs);
		Utils.RegisterFunc(L, -2, "m_areaBindConfigs", _g_get_m_areaBindConfigs);
		Utils.RegisterFunc(L, -2, "m_BottomCutsGroupInitName", _g_get_m_BottomCutsGroupInitName);
		Utils.RegisterFunc(L, -2, "m_BottomCutsGroupClearName", _g_get_m_BottomCutsGroupClearName);
		Utils.RegisterFunc(L, -2, "focusConfigs", _g_get_focusConfigs);
		Utils.RegisterFunc(L, -1, "inputEnabled", _s_set_inputEnabled);
		Utils.RegisterFunc(L, -1, "enableRStickScroll", _s_set_enableRStickScroll);
		Utils.RegisterFunc(L, -1, "inputIconEnabled", _s_set_inputIconEnabled);
		Utils.RegisterFunc(L, -1, "runtimePageName", _s_set_runtimePageName);
		Utils.RegisterFunc(L, -1, "m_IsPage", _s_set_m_IsPage);
		Utils.RegisterFunc(L, -1, "m_IsDisableByOtherPageOpen", _s_set_m_IsDisableByOtherPageOpen);
		Utils.RegisterFunc(L, -1, "m_ModuleName", _s_set_m_ModuleName);
		Utils.RegisterFunc(L, -1, "m_IsInputBindDisabled", _s_set_m_IsInputBindDisabled);
		Utils.RegisterFunc(L, -1, "m_InputBindConfigs", _s_set_m_InputBindConfigs);
		Utils.RegisterFunc(L, -1, "m_IsInputIconBindDisabled", _s_set_m_IsInputIconBindDisabled);
		Utils.RegisterFunc(L, -1, "m_InputIconBindConfigs", _s_set_m_InputIconBindConfigs);
		Utils.RegisterFunc(L, -1, "m_IsActiveControlDisabled", _s_set_m_IsActiveControlDisabled);
		Utils.RegisterFunc(L, -1, "m_ActiveControlConfigs", _s_set_m_ActiveControlConfigs);
		Utils.RegisterFunc(L, -1, "m_FirstAreaName", _s_set_m_FirstAreaName);
		Utils.RegisterFunc(L, -1, "m_DefaultAreaName", _s_set_m_DefaultAreaName);
		Utils.RegisterFunc(L, -1, "m_ShouldPushDefaultArea", _s_set_m_ShouldPushDefaultArea);
		Utils.RegisterFunc(L, -1, "m_BindingAreaConfigs", _s_set_m_BindingAreaConfigs);
		Utils.RegisterFunc(L, -1, "m_InputAreaBindConfigs", _s_set_m_InputAreaBindConfigs);
		Utils.RegisterFunc(L, -1, "m_areaBindConfigs", _s_set_m_areaBindConfigs);
		Utils.RegisterFunc(L, -1, "m_BottomCutsGroupInitName", _s_set_m_BottomCutsGroupInitName);
		Utils.RegisterFunc(L, -1, "m_BottomCutsGroupClearName", _s_set_m_BottomCutsGroupClearName);
		Utils.RegisterFunc(L, -1, "focusConfigs", _s_set_focusConfigs);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "DEFAULT_AREA_NAME", "Default");
		Utils.RegisterObject(L, translator, -4, "NONE_GRP_NAME", "None");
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
				UIInputActionBinding o = new UIInputActionBinding();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIInputActionBinding constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnNavAreaChange(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnNavAreaChange();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetData(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshActiveControlObjects(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshActiveControlObjects();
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
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnModuleCreated();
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
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnModuleDestroyed();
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
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			string areaName = Lua.lua_tostring(L, 2);
			UIInputActionBinding.BindAreaConfig o = uIInputActionBinding.FindAreaByName(areaName);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBottomCutsGroupInitName(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string groupName = Lua.lua_tostring(L, 2);
				string areaName = Lua.lua_tostring(L, 3);
				bool bDispatchEvent = LuaRef.lua_toboolean(L, 4);
				uIInputActionBinding.SetBottomCutsGroupInitName(groupName, areaName, bDispatchEvent);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string groupName2 = Lua.lua_tostring(L, 2);
				string areaName2 = Lua.lua_tostring(L, 3);
				uIInputActionBinding.SetBottomCutsGroupInitName(groupName2, areaName2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string groupName3 = Lua.lua_tostring(L, 2);
				uIInputActionBinding.SetBottomCutsGroupInitName(groupName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIInputActionBinding.SetBottomCutsGroupInitName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterLToggleCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding.FocusLockConfig focusConfig = (UIInputActionBinding.FocusLockConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.FocusLockConfig));
			uIInputActionBinding.RegisterLToggleCallback(focusConfig);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterLToggleCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding.FocusLockConfig focusConfig = (UIInputActionBinding.FocusLockConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.FocusLockConfig));
			uIInputActionBinding.UnregisterLToggleCallback(focusConfig);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterLButtonCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding.FocusLockConfig focusConfig = (UIInputActionBinding.FocusLockConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.FocusLockConfig));
			uIInputActionBinding.RegisterLButtonCallback(focusConfig);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterLButtonCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			UIInputActionBinding.FocusLockConfig focusConfig = (UIInputActionBinding.FocusLockConfig)objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.FocusLockConfig));
			uIInputActionBinding.UnregisterLButtonCallback(focusConfig);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExternalLock(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExternalLock();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasInputBindConfigs(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.hasInputBindConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inputEnabled(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.inputEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableRStickScroll(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.enableRStickScroll);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inputIconEnabled(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.inputIconEnabled);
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
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIInputActionBinding.runtimePageName);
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
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.m_IsPage);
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
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.m_IsDisableByOtherPageOpen);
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
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIInputActionBinding.m_ModuleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IsInputBindDisabled(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.m_IsInputBindDisabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_InputBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.m_InputBindConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IsInputIconBindDisabled(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.m_IsInputIconBindDisabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_InputIconBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.m_InputIconBindConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_IsActiveControlDisabled(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.m_IsActiveControlDisabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ActiveControlConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.m_ActiveControlConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_FirstAreaName(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIInputActionBinding.m_FirstAreaName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_DefaultAreaName(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIInputActionBinding.m_DefaultAreaName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_ShouldPushDefaultArea(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIInputActionBinding.m_ShouldPushDefaultArea);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_BindingAreaConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.m_BindingAreaConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_InputAreaBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.m_InputAreaBindConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_areaBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.m_areaBindConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_BottomCutsGroupInitName(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIInputActionBinding.m_BottomCutsGroupInitName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_BottomCutsGroupClearName(IntPtr L)
	{
		try
		{
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, uIInputActionBinding.m_BottomCutsGroupClearName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_focusConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIInputActionBinding.focusConfigs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inputEnabled(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).inputEnabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableRStickScroll(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableRStickScroll = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inputIconEnabled(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).inputIconEnabled = LuaRef.lua_toboolean(L, 2);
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
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).runtimePageName = Lua.lua_tostring(L, 2);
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
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsPage = LuaRef.lua_toboolean(L, 2);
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
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsDisableByOtherPageOpen = LuaRef.lua_toboolean(L, 2);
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
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ModuleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IsInputBindDisabled(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsInputBindDisabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_InputBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).m_InputBindConfigs = (UIInputActionBinding.InputBindConfig[])objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.InputBindConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IsInputIconBindDisabled(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsInputIconBindDisabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_InputIconBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).m_InputIconBindConfigs = (UIInputActionBinding.InputIconBindConfig[])objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.InputIconBindConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_IsActiveControlDisabled(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_IsActiveControlDisabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ActiveControlConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).m_ActiveControlConfigs = (UIInputActionBinding.ActiveControlConfig[])objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.ActiveControlConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_FirstAreaName(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_FirstAreaName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_DefaultAreaName(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_DefaultAreaName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_ShouldPushDefaultArea(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_ShouldPushDefaultArea = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_BindingAreaConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).m_BindingAreaConfigs = (List<UIInputActionBinding.BindAreaConfig>)objectTranslator.GetObject(L, 2, typeof(List<UIInputActionBinding.BindAreaConfig>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_InputAreaBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).m_InputAreaBindConfigs = (UIInputActionBinding.InputAreaBindConfig[])objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.InputAreaBindConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_areaBindConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).m_areaBindConfigs = (AreaBindConfig[])objectTranslator.GetObject(L, 2, typeof(AreaBindConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_BottomCutsGroupInitName(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_BottomCutsGroupInitName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_BottomCutsGroupClearName(IntPtr L)
	{
		try
		{
			((UIInputActionBinding)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_BottomCutsGroupClearName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_focusConfigs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1)).focusConfigs = (UIInputActionBinding.FocusLockConfig[])objectTranslator.GetObject(L, 2, typeof(UIInputActionBinding.FocusLockConfig[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnInitFinished(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			UIInputActionBinding uIInputActionBinding = (UIInputActionBinding)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					uIInputActionBinding.OnInitFinished += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					uIInputActionBinding.OnInitFinished -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIInputActionBinding.OnInitFinished!");
		return 0;
	}
}

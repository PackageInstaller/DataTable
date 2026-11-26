using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIUIManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "OnPageOpened", _m_OnPageOpened);
		Utils.RegisterFunc(L, -3, "OnPageClose", _m_OnPageClose);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 74, 18, 4);
		Utils.RegisterFunc(L, -4, "GetPageUpdateHandlerId", _m_GetPageUpdateHandlerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResetPageUpdateHandlerId", _m_ResetPageUpdateHandlerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckPageInPriorityPageData", _m_CheckPageInPriorityPageData_xlua_st_);
		Utils.RegisterFunc(L, -4, "Enqueue", _m_Enqueue_xlua_st_);
		Utils.RegisterFunc(L, -4, "Open", _m_Open_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowOrHide", _m_ShowOrHide_xlua_st_);
		Utils.RegisterFunc(L, -4, "Close", _m_Close_xlua_st_);
		Utils.RegisterFunc(L, -4, "Dequeue", _m_Dequeue_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenRoot", _m_OpenRoot_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackAll", _m_BackAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackAllWithExclusion", _m_BackAllWithExclusion_xlua_st_);
		Utils.RegisterFunc(L, -4, "Lua_BackAllWithExclusion", _m_Lua_BackAllWithExclusion_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackAllFree", _m_BackAllFree_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackToRoot", _m_BackToRoot_xlua_st_);
		Utils.RegisterFunc(L, -4, "BackToPageBelowFirstExclusiveAboveRoot", _m_BackToPageBelowFirstExclusiveAboveRoot_xlua_st_);
		Utils.RegisterFunc(L, -4, "CleanHidePage", _m_CleanHidePage_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPageShowed", _m_IsPageShowed_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPageHidden", _m_IsPageHidden_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPageOpeningOrOpened", _m_IsPageOpeningOrOpened_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPageInStackTop", _m_IsPageInStackTop_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPageStatus", _m_GetPageStatus_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPage", _m_GetPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGroup", _m_GetGroup_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForeachGroup_Unsafe", _m_ForeachGroup_Unsafe_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTopPage", _m_GetTopPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetShowedTopPage", _m_GetShowedTopPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllPages", _m_GetAllPages_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllPagesCount", _m_GetAllPagesCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForeachPage_Unsafe", _m_ForeachPage_Unsafe_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPageCount", _m_GetPageCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRootPage", _m_GetRootPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "Find", _m_Find_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGloableMaskEnable", _m_SetGloableMaskEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "TriggerBehaviour", _m_TriggerBehaviour_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterEvent", _m_RegisterEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterEvent", _m_UnregisterEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPageConfig", _m_GetPageConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPageIsControlMove", _m_GetPageIsControlMove_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIConfigData", _m_GetUIConfigData_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryPageType", _m_QueryPageType_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterEscShortCut", _m_RegisterEscShortCut_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveEscShortCut", _m_RemoveEscShortCut_xlua_st_);
		Utils.RegisterFunc(L, -4, "changeAudioState", _m_changeAudioState_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnListenEsc", _m_OnListenEsc_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnableCubismMaskSetting", _m_EnableCubismMaskSetting_xlua_st_);
		Utils.RegisterFunc(L, -4, "pushPopUIRTStack", _m_pushPopUIRTStack_xlua_st_);
		Utils.RegisterFunc(L, -4, "popUIRTStack", _m_popUIRTStack_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenCutin", _m_OpenCutin_xlua_st_);
		Utils.RegisterFunc(L, -4, "CloseCutin", _m_CloseCutin_xlua_st_);
		Utils.RegisterFunc(L, -4, "WaitForCutin", _m_WaitForCutin_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForbidCutinOnce", _m_ForbidCutinOnce_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnLoginSuccess", _m_OnLoginSuccess_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetIsAsyncInstantiate", _m_SetIsAsyncInstantiate_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetIsAsyncLoadImage", _m_SetIsAsyncLoadImage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPreloader", _m_GetPreloader_xlua_st_);
		Utils.RegisterFunc(L, -4, "PreloadPage", _m_PreloadPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "CancelPreload", _m_CancelPreload_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPreloading", _m_IsPreloading_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPreloaded", _m_IsPreloaded_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearAllPreloadCache", _m_ClearAllPreloadCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckPageOcclusion", _m_CheckPageOcclusion_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIRootChildTransform", _m_GetUIRootChildTransform_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckPriorityQueueClean", _m_CheckPriorityQueueClean_xlua_st_);
		Utils.RegisterFunc(L, -4, "PausePriorityQueue", _m_PausePriorityQueue_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResumePriorityQueue", _m_ResumePriorityQueue_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPriorityQueueWhiteList", _m_SetPriorityQueueWhiteList_xlua_st_);
		Utils.RegisterFunc(L, -4, "CloseMidStackPages", _m_CloseMidStackPages_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterLSortingOrder", _m_RegisterLSortingOrder_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnregisterLSortingOrder", _m_UnregisterLSortingOrder_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshLSortingOrder", _m_RefreshLSortingOrder_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGamepadConfigMapUpdate", _m_SetGamepadConfigMapUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCustomSafeAreaMargin", _m_GetCustomSafeAreaMargin_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "SceneLoadDefaultPosition", UIManager.SceneLoadDefaultPosition);
		Utils.RegisterFunc(L, -2, "root", _g_get_root);
		Utils.RegisterFunc(L, -2, "pageConfigMap", _g_get_pageConfigMap);
		Utils.RegisterFunc(L, -2, "gamepadConfigMap", _g_get_gamepadConfigMap);
		Utils.RegisterFunc(L, -2, "moduleConfigMap", _g_get_moduleConfigMap);
		Utils.RegisterFunc(L, -2, "shorCutInputMap", _g_get_shorCutInputMap);
		Utils.RegisterFunc(L, -2, "loadMiddleware", _g_get_loadMiddleware);
		Utils.RegisterFunc(L, -2, "audioMiddleware", _g_get_audioMiddleware);
		Utils.RegisterFunc(L, -2, "luaMiddleware", _g_get_luaMiddleware);
		Utils.RegisterFunc(L, -2, "cameraMiddleware", _g_get_cameraMiddleware);
		Utils.RegisterFunc(L, -2, "inputMiddleware", _g_get_inputMiddleware);
		Utils.RegisterFunc(L, -2, "tagMiddleware", _g_get_tagMiddleware);
		Utils.RegisterFunc(L, -2, "uiListenerMiddleware", _g_get_uiListenerMiddleware);
		Utils.RegisterFunc(L, -2, "priorityQueueMiddleware", _g_get_priorityQueueMiddleware);
		Utils.RegisterFunc(L, -2, "uiLoader", _g_get_uiLoader);
		Utils.RegisterFunc(L, -2, "recorder", _g_get_recorder);
		Utils.RegisterFunc(L, -2, "isAsyncInstantiate", _g_get_isAsyncInstantiate);
		Utils.RegisterFunc(L, -2, "isForceSyncLoad", _g_get_isForceSyncLoad);
		Utils.RegisterFunc(L, -2, "isAsyncLoadImage", _g_get_isAsyncLoadImage);
		Utils.RegisterFunc(L, -1, "recorder", _s_set_recorder);
		Utils.RegisterFunc(L, -1, "isAsyncInstantiate", _s_set_isAsyncInstantiate);
		Utils.RegisterFunc(L, -1, "isForceSyncLoad", _s_set_isForceSyncLoad);
		Utils.RegisterFunc(L, -1, "isAsyncLoadImage", _s_set_isAsyncLoadImage);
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
				UIManager o = new UIManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageUpdateHandlerId_xlua_st_(IntPtr L)
	{
		try
		{
			int pageUpdateHandlerId = UIManager.GetPageUpdateHandlerId();
			LuaRef.xlua_pushinteger(L, pageUpdateHandlerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPageUpdateHandlerId_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.ResetPageUpdateHandlerId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPageInPriorityPageData_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.CheckPageInPriorityPageData(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIManager uIManager = (UIManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<UIManager>.Options>(L, 2))
			{
				Singleton<UIManager>.Options options = (Singleton<UIManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<UIManager>.Options));
				uIManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				uIManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPageOpened(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIManager uIManager = (UIManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			uIManager.OnPageOpened(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPageClose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIManager uIManager = (UIManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			uIManager.OnPageClose(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((UIManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Enqueue_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string pName = Lua.lua_tostring(L, 1);
			UIOptions options = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
			UIManager.Enqueue(pName, options);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Open_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string pName = Lua.lua_tostring(L, 1);
				UIOptions options = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				bool ignoreQueue = LuaRef.lua_toboolean(L, 4);
				UIManager.Open(pName, options, callback, ignoreQueue);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				string pName2 = Lua.lua_tostring(L, 1);
				UIOptions options2 = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				Action<bool> callback2 = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				UIManager.Open(pName2, options2, callback2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2))
			{
				string pName3 = Lua.lua_tostring(L, 1);
				UIOptions options3 = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				UIManager.Open(pName3, options3);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIManager.Open(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.Open!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowOrHide_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string pName = Lua.lua_tostring(L, 1);
				bool showOrHide = LuaRef.lua_toboolean(L, 2);
				bool isTransition = LuaRef.lua_toboolean(L, 3);
				UIManager.ShowOrHide(pName, showOrHide, isTransition);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string pName2 = Lua.lua_tostring(L, 1);
				bool showOrHide2 = LuaRef.lua_toboolean(L, 2);
				UIManager.ShowOrHide(pName2, showOrHide2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.ShowOrHide!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Close_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string pName = Lua.lua_tostring(L, 1);
				UIOptions options = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				bool igNoreAnim = LuaRef.lua_toboolean(L, 4);
				UIManager.Close(pName, options, callback, igNoreAnim);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				string pName2 = Lua.lua_tostring(L, 1);
				UIOptions options2 = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 3);
				UIManager.Close(pName2, options2, callback2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2))
			{
				string pName3 = Lua.lua_tostring(L, 1);
				UIOptions options3 = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				UIManager.Close(pName3, options3);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIManager.Close(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.Close!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dequeue_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.Dequeue(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenRoot_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3) && objectTranslator.Assignable<List<string>>(L, 4))
			{
				string pName = Lua.lua_tostring(L, 1);
				UIOptions options = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				List<string> exclusionList = (List<string>)objectTranslator.GetObject(L, 4, typeof(List<string>));
				UIManager.OpenRoot(pName, options, callback, exclusionList);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				string pName2 = Lua.lua_tostring(L, 1);
				UIOptions options2 = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				Action<bool> callback2 = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				UIManager.OpenRoot(pName2, options2, callback2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2))
			{
				string pName3 = Lua.lua_tostring(L, 1);
				UIOptions options3 = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				UIManager.OpenRoot(pName3, options3);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIManager.OpenRoot(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.OpenRoot!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackAll_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.BackAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackAllWithExclusion_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.BackAllWithExclusion((List<string>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<string>)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Lua_BackAllWithExclusion_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.Lua_BackAllWithExclusion((LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackAllFree_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.BackAllFree();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackToRoot_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<bool>>(L, 1))
			{
				UIManager.BackToRoot(objectTranslator.GetDelegate<Action<bool>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				UIManager.BackToRoot();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.BackToRoot!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BackToPageBelowFirstExclusiveAboveRoot_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<bool>>(L, 1))
			{
				UIManager.BackToPageBelowFirstExclusiveAboveRoot(objectTranslator.GetDelegate<Action<bool>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				UIManager.BackToPageBelowFirstExclusiveAboveRoot();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.BackToPageBelowFirstExclusiveAboveRoot!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CleanHidePage_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.CleanHidePage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPageShowed_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.IsPageShowed(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPageHidden_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.IsPageHidden(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPageOpeningOrOpened_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.IsPageOpeningOrOpened(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPageInStackTop_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.IsPageInStackTop(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageStatus_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EUIStatus pageStatus = UIManager.GetPageStatus(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, pageStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = UIManager.GetPage(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, page);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGroup_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIGroup v);
			UIGroupBase o = UIManager.GetGroup(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForeachGroup_Unsafe_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.ForeachGroup_Unsafe(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Func<EUIGroup, UIGroupBase, bool>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTopPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIGroup v);
			Page topPage = UIManager.GetTopPage(v);
			objectTranslator.Push(L, topPage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShowedTopPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIGroup v);
			Page showedTopPage = UIManager.GetShowedTopPage(v);
			objectTranslator.Push(L, showedTopPage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllPages_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIGroup v);
			List<Page> allPages = UIManager.GetAllPages(v);
			objectTranslator.Push(L, allPages);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllPagesCount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EUIGroup v);
			int allPagesCount = UIManager.GetAllPagesCount(v);
			LuaRef.xlua_pushinteger(L, allPagesCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForeachPage_Unsafe_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Predicate<Page>>(L, 1))
			{
				UIManager.ForeachPage_Unsafe(objectTranslator.GetDelegate<Predicate<Page>>(L, 1));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EUIGroup>(L, 1) && objectTranslator.Assignable<Predicate<Page>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EUIGroup v);
				Predicate<Page> walk = objectTranslator.GetDelegate<Predicate<Page>>(L, 2);
				UIManager.ForeachPage_Unsafe(v, walk);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.ForeachPage_Unsafe!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageCount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				int pageCount2 = UIManager.GetPageCount();
				LuaRef.xlua_pushinteger(L, pageCount2);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<EUIGroup>(L, 1))
				{
					objectTranslator.Get(L, 1, out EUIGroup v);
					int pageCount = UIManager.GetPageCount(v);
					LuaRef.xlua_pushinteger(L, pageCount);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.GetPageCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRootPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIGroup v);
			Page rootPage = UIManager.GetRootPage(v);
			objectTranslator.Push(L, rootPage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Find_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIGroup v);
			Page o = UIManager.Find(match: objectTranslator.GetDelegate<Predicate<Page>>(L, 2), groupType: v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGloableMaskEnable_xlua_st_(IntPtr L)
	{
		try
		{
			string pName = Lua.lua_tostring(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			UIManager.SetGloableMaskEnable(pName, enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerBehaviour_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIStatus v);
			Page page = (Page)objectTranslator.GetObject(L, 2, typeof(Page));
			UIManager.TriggerBehaviour(v, page);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIStatus v);
			IEventDispatcher<EUIStatus>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EUIStatus>.Listener>(L, 2);
			UIManager.RegisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIStatus v);
			IEventDispatcher<EUIStatus>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EUIStatus>.Listener>(L, 2);
			UIManager.UnregisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2))
			{
				string pName = Lua.lua_tostring(L, 1);
				UIOptions options = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				PageConfig pageConfig = UIManager.GetPageConfig(pName, options);
				objectTranslator.Push(L, pageConfig);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				PageConfig pageConfig2 = UIManager.GetPageConfig(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, pageConfig2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.GetPageConfig!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPageIsControlMove_xlua_st_(IntPtr L)
	{
		try
		{
			bool pageIsControlMove = UIManager.GetPageIsControlMove(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, pageIsControlMove);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIConfigData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIConfigData uIConfigData = UIManager.GetUIConfigData();
			objectTranslator.Push(L, uIConfigData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryPageType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = UIManager.QueryPageType(Lua.lua_tostring(L, 1), out var type);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, type);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEscShortCut_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.RegisterEscShortCut();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEscShortCut_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.RemoveEscShortCut();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_changeAudioState_xlua_st_(IntPtr L)
	{
		try
		{
			string pageName = Lua.lua_tostring(L, 1);
			string s = Lua.lua_tostring(L, 2);
			UIManager.changeAudioState(pageName, s);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnListenEsc_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.OnListenEsc(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableCubismMaskSetting_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.EnableCubismMaskSetting(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_pushPopUIRTStack_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.pushPopUIRTStack(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_popUIRTStack_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.popUIRTStack();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenCutin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int type = LuaRef.xlua_tointeger(L, 1);
				int tag = LuaRef.xlua_tointeger(L, 2);
				UIManager.OpenCutin(type, tag);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				UIManager.OpenCutin(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int type2 = LuaRef.xlua_tointeger(L, 1);
				bool autoClose = LuaRef.lua_toboolean(L, 2);
				int tag2 = LuaRef.xlua_tointeger(L, 3);
				UIManager.OpenCutin(type2, autoClose, tag2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int type3 = LuaRef.xlua_tointeger(L, 1);
				bool autoClose2 = LuaRef.lua_toboolean(L, 2);
				UIManager.OpenCutin(type3, autoClose2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int type4 = LuaRef.xlua_tointeger(L, 1);
				Action openDelayEndCallback = objectTranslator.GetDelegate<Action>(L, 2);
				int tag3 = LuaRef.xlua_tointeger(L, 3);
				UIManager.OpenCutin(type4, openDelayEndCallback, tag3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2))
			{
				int type5 = LuaRef.xlua_tointeger(L, 1);
				Action openDelayEndCallback2 = objectTranslator.GetDelegate<Action>(L, 2);
				UIManager.OpenCutin(type5, openDelayEndCallback2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string pageName = Lua.lua_tostring(L, 1);
				int type6 = LuaRef.xlua_tointeger(L, 2);
				int tag4 = LuaRef.xlua_tointeger(L, 3);
				UIManager.OpenCutin(pageName, type6, tag4);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string pageName2 = Lua.lua_tostring(L, 1);
				int type7 = LuaRef.xlua_tointeger(L, 2);
				UIManager.OpenCutin(pageName2, type7);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string pageName3 = Lua.lua_tostring(L, 1);
				int type8 = LuaRef.xlua_tointeger(L, 2);
				Action openDelayEndCallback3 = objectTranslator.GetDelegate<Action>(L, 3);
				bool autoClose3 = LuaRef.lua_toboolean(L, 4);
				int tag5 = LuaRef.xlua_tointeger(L, 5);
				UIManager.OpenCutin(pageName3, type8, openDelayEndCallback3, autoClose3, tag5);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string pageName4 = Lua.lua_tostring(L, 1);
				int type9 = LuaRef.xlua_tointeger(L, 2);
				Action openDelayEndCallback4 = objectTranslator.GetDelegate<Action>(L, 3);
				bool autoClose4 = LuaRef.lua_toboolean(L, 4);
				UIManager.OpenCutin(pageName4, type9, openDelayEndCallback4, autoClose4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.OpenCutin!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseCutin_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				UIManager.CloseCutin(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			switch (num)
			{
			case 0:
				UIManager.CloseCutin();
				return 0;
			case 1:
				if (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING)
				{
					UIManager.CloseCutin(Lua.lua_tostring(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.CloseCutin!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WaitForCutin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UniTask uniTask = UIManager.WaitForCutin();
			objectTranslator.Push(L, uniTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForbidCutinOnce_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.ForbidCutinOnce();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLoginSuccess_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.OnLoginSuccess();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsAsyncInstantiate_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.SetIsAsyncInstantiate(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsAsyncLoadImage_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.SetIsAsyncLoadImage(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreloader_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AssetPreloader preloader = UIManager.GetPreloader(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, preloader);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				string pageName = Lua.lua_tostring(L, 1);
				float expireTime = (float)LuaRef.lua_tonumber(L, 2);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				UIManager.PreloadPage(pageName, expireTime, callback);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string pageName2 = Lua.lua_tostring(L, 1);
				float expireTime2 = (float)LuaRef.lua_tonumber(L, 2);
				UIManager.PreloadPage(pageName2, expireTime2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIManager.PreloadPage(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.PreloadPage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelPreload_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string pageName = Lua.lua_tostring(L, 1);
				float delay = (float)LuaRef.lua_tonumber(L, 2);
				UIManager.CancelPreload(pageName, delay);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIManager.CancelPreload(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.CancelPreload!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPreloading_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.IsPreloading(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPreloaded_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.IsPreloaded(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllPreloadCache_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.ClearAllPreloadCache();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPageOcclusion_xlua_st_(IntPtr L)
	{
		try
		{
			string targetPageName = Lua.lua_tostring(L, 1);
			string checkPageName = Lua.lua_tostring(L, 2);
			bool value = UIManager.CheckPageOcclusion(targetPageName, checkPageName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIRootChildTransform_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform uIRootChildTransform = UIManager.GetUIRootChildTransform((Transform)objectTranslator.GetObject(L, 1, typeof(Transform)));
			objectTranslator.Push(L, uIRootChildTransform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPriorityQueueClean_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIManager.CheckPriorityQueueClean();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PausePriorityQueue_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.PausePriorityQueue();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumePriorityQueue_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.ResumePriorityQueue();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPriorityQueueWhiteList_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.SetPriorityQueueWhiteList((LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseMidStackPages_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIManager.CloseMidStackPages(Lua.lua_tostring(L, 1));
				return 0;
			}
			if (num == 0)
			{
				UIManager.CloseMidStackPages();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIManager.CloseMidStackPages!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterLSortingOrder_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.RegisterLSortingOrder((LSortingOrderFromCanvas)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LSortingOrderFromCanvas)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterLSortingOrder_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.UnregisterLSortingOrder((LSortingOrderFromCanvas)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LSortingOrderFromCanvas)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshLSortingOrder_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.RefreshLSortingOrder();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGamepadConfigMapUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.SetGamepadConfigMapUpdate(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCustomSafeAreaMargin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector2 customSafeAreaMargin = UIManager.GetCustomSafeAreaMargin();
			objectTranslator.PushUnityEngineVector2(L, customSafeAreaMargin);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_root(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.root);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pageConfigMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.pageConfigMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gamepadConfigMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.gamepadConfigMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moduleConfigMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.moduleConfigMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shorCutInputMap(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.shorCutInputMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.loadMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_audioMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.audioMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_luaMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.luaMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.cameraMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inputMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.inputMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tagMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.tagMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiListenerMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.uiListenerMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_priorityQueueMiddleware(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.priorityQueueMiddleware);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiLoader(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.uiLoader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_recorder(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UIManager.recorder);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAsyncInstantiate(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UIManager.isAsyncInstantiate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isForceSyncLoad(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UIManager.isForceSyncLoad);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAsyncLoadImage(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UIManager.isAsyncLoadImage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_recorder(IntPtr L)
	{
		try
		{
			UIManager.recorder = (UIRecorder)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(UIRecorder));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAsyncInstantiate(IntPtr L)
	{
		try
		{
			UIManager.isAsyncInstantiate = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isForceSyncLoad(IntPtr L)
	{
		try
		{
			UIManager.isForceSyncLoad = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAsyncLoadImage(IntPtr L)
	{
		try
		{
			UIManager.isAsyncLoadImage = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

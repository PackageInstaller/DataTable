using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersGuideManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GuideManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "TryTriggerGuideByParams", _m_TryTriggerGuideByParams);
		Utils.RegisterFunc(L, -3, "RegisterEventListeners", _m_RegisterEventListeners);
		Utils.RegisterFunc(L, -3, "UnregisterEventListeners", _m_UnregisterEventListeners);
		Utils.RegisterFunc(L, -3, "GetRegisteredConditionTypes", _m_GetRegisteredConditionTypes);
		Utils.RegisterFunc(L, -3, "TryCheckCondition", _m_TryCheckCondition);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 0, 0);
		Utils.RegisterFunc(L, -4, "CheckInRealTimePetCatchState", _m_CheckInRealTimePetCatchState_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckInShowQuickItemBarState", _m_CheckInShowQuickItemBarState_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitRealTimePetCatchState", _m_ExitRealTimePetCatchState_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitShowQuickItemBarState", _m_ExitShowQuickItemBarState_xlua_st_);
		Utils.RegisterFunc(L, -4, "InLineReviewState", _m_InLineReviewState_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckGetEndBookCptNum", _m_CheckGetEndBookCptNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckEndlessIsOpen", _m_CheckEndlessIsOpen_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryTriggerGuideByParams", _m_TryTriggerGuideByParams_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatchGuideParams", _m_DispatchGuideParams_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatchGuideById", _m_DispatchGuideById_xlua_st_);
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
				GuideManager o = new GuideManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.GuideManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryTriggerGuideByParams(IntPtr L)
	{
		try
		{
			GuideManager guideManager = (GuideManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int guideTypeId = LuaRef.xlua_tointeger(L, 2);
			int intParam = LuaRef.xlua_tointeger(L, 3);
			guideManager.TryTriggerGuideByParams(guideTypeId, intParam);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckInRealTimePetCatchState_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GuideManager.CheckInRealTimePetCatchState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckInShowQuickItemBarState_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GuideManager.CheckInShowQuickItemBarState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitRealTimePetCatchState_xlua_st_(IntPtr L)
	{
		try
		{
			GuideManager.ExitRealTimePetCatchState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitShowQuickItemBarState_xlua_st_(IntPtr L)
	{
		try
		{
			GuideManager.ExitShowQuickItemBarState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InLineReviewState_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GuideManager.InLineReviewState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckGetEndBookCptNum_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GuideManager.CheckGetEndBookCptNum(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckEndlessIsOpen_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GuideManager.CheckEndlessIsOpen(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEventListeners(IntPtr L)
	{
		try
		{
			((GuideManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterEventListeners();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterEventListeners(IntPtr L)
	{
		try
		{
			((GuideManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterEventListeners();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRegisteredConditionTypes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> registeredConditionTypes = ((GuideManager)objectTranslator.FastGetCSObj(L, 1)).GetRegisteredConditionTypes();
			objectTranslator.Push(L, registeredConditionTypes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryCheckCondition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GuideManager guideManager = (GuideManager)objectTranslator.FastGetCSObj(L, 1);
			int conditionId = LuaRef.xlua_tointeger(L, 2);
			object eventParam = objectTranslator.GetObject(L, 3, typeof(object));
			int value = guideManager.TryCheckCondition(conditionId, eventParam);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryTriggerGuideByParams_xlua_st_(IntPtr L)
	{
		try
		{
			GuideManager.TryTriggerGuideByParams((GuideTriggerParams)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GuideTriggerParams)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchGuideParams_xlua_st_(IntPtr L)
	{
		try
		{
			GuideManager.DispatchGuideParams(ObjectTranslatorPool.Instance.Find(L).GetParams<GuideParam>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchGuideById_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<Action>(L, 2))
			{
				int guideId = LuaRef.xlua_tointeger(L, 1);
				Action callBack = objectTranslator.GetDelegate<Action>(L, 2);
				GuideManager.DispatchGuideById(guideId, callBack);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				GuideManager.DispatchGuideById(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.GuideManager.DispatchGuideById!");
	}
}

using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUINDaysActivityStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NDaysActivityStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 0, 0);
		Utils.RegisterFunc(L, -3, "OnSocket_10772", _m_OnSocket_10772);
		Utils.RegisterFunc(L, -3, "ReqNDayReward", _m_ReqNDayReward);
		Utils.RegisterFunc(L, -3, "ReqTotalReward", _m_ReqTotalReward);
		Utils.RegisterFunc(L, -3, "GetDefaultGroupId", _m_GetDefaultGroupId);
		Utils.RegisterFunc(L, -3, "GetDayIds", _m_GetDayIds);
		Utils.RegisterFunc(L, -3, "GetRewardIds", _m_GetRewardIds);
		Utils.RegisterFunc(L, -3, "GetTargetByGroup", _m_GetTargetByGroup);
		Utils.RegisterFunc(L, -3, "GetDayState", _m_GetDayState);
		Utils.RegisterFunc(L, -3, "GetTargetStateByTargetId", _m_GetTargetStateByTargetId);
		Utils.RegisterFunc(L, -3, "GetRewardStateByRewardId", _m_GetRewardStateByRewardId);
		Utils.RegisterFunc(L, -3, "GetRewardGoalNum", _m_GetRewardGoalNum);
		Utils.RegisterFunc(L, -3, "TotalCompletedNum", _m_TotalCompletedNum);
		Utils.RegisterFunc(L, -3, "IsGroupComplete", _m_IsGroupComplete);
		Utils.RegisterFunc(L, -3, "GetDayByGroupId", _m_GetDayByGroupId);
		Utils.RegisterFunc(L, -3, "HasRewardByDay", _m_HasRewardByDay);
		Utils.RegisterFunc(L, -3, "HasRewardAnyDay", _m_HasRewardAnyDay);
		Utils.RegisterFunc(L, -3, "HasAllComplete", _m_HasAllComplete);
		Utils.RegisterFunc(L, -3, "GetActivitDesc", _m_GetActivitDesc);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "GetJumpId", _m_GetJumpId);
		Utils.RegisterFunc(L, -3, "GetTotalState", _m_GetTotalState);
		Utils.RegisterFunc(L, -3, "GetRewardItemData", _m_GetRewardItemData);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "GetInstance", _m_GetInstance_xlua_st_);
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
				NDaysActivityStore o = new NDaysActivityStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.NDaysActivityStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_10772(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCNDayInfoSync info = (SCNDayInfoSync)objectTranslator.GetObject(L, 3, typeof(SCNDayInfoSync));
			nDaysActivityStore.OnSocket_10772(errorCode, info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqNDayReward(IntPtr L)
	{
		try
		{
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = LuaRef.xlua_tointeger(L, 2);
			int param = LuaRef.xlua_tointeger(L, 3);
			nDaysActivityStore.ReqNDayReward(type, param);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqTotalReward(IntPtr L)
	{
		try
		{
			((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqTotalReward();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NDaysActivityStore instance = NDaysActivityStore.GetInstance();
			objectTranslator.Push(L, instance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultGroupId(IntPtr L)
	{
		try
		{
			int defaultGroupId = ((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDefaultGroupId();
			LuaRef.xlua_pushinteger(L, defaultGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDayIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> dayIds = ((NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1)).GetDayIds();
			objectTranslator.Push(L, dayIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRewardIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> rewardIds = ((NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1)).GetRewardIds();
			objectTranslator.Push(L, rewardIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetByGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			List<int> targetByGroup = nDaysActivityStore.GetTargetByGroup(groupId);
			objectTranslator.Push(L, targetByGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDayState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			EDayState dayState = nDaysActivityStore.GetDayState(groupId);
			objectTranslator.PushLensGameplayUIEDayState(L, dayState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetStateByTargetId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1);
			int targetId = LuaRef.xlua_tointeger(L, 2);
			TargetState targetStateByTargetId = nDaysActivityStore.GetTargetStateByTargetId(targetId);
			objectTranslator.Push(L, targetStateByTargetId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRewardStateByRewardId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1);
			int rewardId = LuaRef.xlua_tointeger(L, 2);
			ETotalRewardState rewardStateByRewardId = nDaysActivityStore.GetRewardStateByRewardId(rewardId);
			objectTranslator.PushLensGameplayUIETotalRewardState(L, rewardStateByRewardId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRewardGoalNum(IntPtr L)
	{
		try
		{
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int rewardId = LuaRef.xlua_tointeger(L, 2);
			int rewardGoalNum = nDaysActivityStore.GetRewardGoalNum(rewardId);
			LuaRef.xlua_pushinteger(L, rewardGoalNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TotalCompletedNum(IntPtr L)
	{
		try
		{
			int value = ((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TotalCompletedNum();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGroupComplete(IntPtr L)
	{
		try
		{
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.xlua_tointeger(L, 2);
			bool value = nDaysActivityStore.IsGroupComplete(num);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDayByGroupId(IntPtr L)
	{
		try
		{
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			int dayByGroupId = nDaysActivityStore.GetDayByGroupId(groupId);
			LuaRef.xlua_pushinteger(L, dayByGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasRewardByDay(IntPtr L)
	{
		try
		{
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.xlua_tointeger(L, 2);
			bool value = nDaysActivityStore.HasRewardByDay(num);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasRewardAnyDay(IntPtr L)
	{
		try
		{
			bool value = ((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasRewardAnyDay();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasAllComplete(IntPtr L)
	{
		try
		{
			bool value = ((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasAllComplete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActivitDesc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> activitDesc = ((NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1)).GetActivitDesc();
			objectTranslator.Push(L, activitDesc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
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
			((NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetJumpId(IntPtr L)
	{
		try
		{
			NDaysActivityStore nDaysActivityStore = (NDaysActivityStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int targetId = LuaRef.xlua_tointeger(L, 2);
			int jumpId = nDaysActivityStore.GetJumpId(targetId);
			LuaRef.xlua_pushinteger(L, jumpId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ETotalRewardState totalState = ((NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1)).GetTotalState();
			objectTranslator.PushLensGameplayUIETotalRewardState(L, totalState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRewardItemData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> rewardItemData = ((NDaysActivityStore)objectTranslator.FastGetCSObj(L, 1)).GetRewardItemData();
			objectTranslator.Push(L, rewardItemData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

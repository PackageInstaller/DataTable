using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Journey;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayJourneyJourneyManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(JourneyManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 18, 5, 0);
		Utils.RegisterFunc(L, -3, "ReqJourneySetTrace", _m_ReqJourneySetTrace);
		Utils.RegisterFunc(L, -3, "ReqJourneyTypeReward", _m_ReqJourneyTypeReward);
		Utils.RegisterFunc(L, -3, "ReqJourneySpecialReward", _m_ReqJourneySpecialReward);
		Utils.RegisterFunc(L, -3, "ReqFinishedJourneyReceiveReward", _m_ReqFinishedJourneyReceiveReward);
		Utils.RegisterFunc(L, -3, "ReqJourneyReceivePointReward", _m_ReqJourneyReceivePointReward);
		Utils.RegisterFunc(L, -3, "ReqJourneyReceiveSpecialReward", _m_ReqJourneyReceiveSpecialReward);
		Utils.RegisterFunc(L, -3, "CheckAndReplaceQiboSelectResult", _m_CheckAndReplaceQiboSelectResult);
		Utils.RegisterFunc(L, -3, "IsTracing", _m_IsTracing);
		Utils.RegisterFunc(L, -3, "TryGetCurrentTraceInfo", _m_TryGetCurrentTraceInfo);
		Utils.RegisterFunc(L, -3, "TryGetTraceInfo", _m_TryGetTraceInfo);
		Utils.RegisterFunc(L, -3, "AllRewardComplete", _m_AllRewardComplete);
		Utils.RegisterFunc(L, -3, "AllTaskAndRewardComplete", _m_AllTaskAndRewardComplete);
		Utils.RegisterFunc(L, -3, "GetBigRewardItemId", _m_GetBigRewardItemId);
		Utils.RegisterFunc(L, -3, "TryGetCurrentMainTaskJourneyCondition", _m_TryGetCurrentMainTaskJourneyCondition);
		Utils.RegisterFunc(L, -3, "IsCurrentMainTaskNeedFinishJourneyReward", _m_IsCurrentMainTaskNeedFinishJourneyReward);
		Utils.RegisterFunc(L, -3, "IsCurrentMainTaskNeedJourneyTask", _m_IsCurrentMainTaskNeedJourneyTask);
		Utils.RegisterFunc(L, -3, "JourneySyncReceived", _e_JourneySyncReceived);
		Utils.RegisterFunc(L, -3, "JourneyTypeUnlockReceived", _e_JourneyTypeUnlockReceived);
		Utils.RegisterFunc(L, -2, "NetCommands", _g_get_NetCommands);
		Utils.RegisterFunc(L, -2, "CurrentTraceJourneyTaskId", _g_get_CurrentTraceJourneyTaskId);
		Utils.RegisterFunc(L, -2, "CurrentTraceJourneyTargetId", _g_get_CurrentTraceJourneyTargetId);
		Utils.RegisterFunc(L, -2, "LastJourneySync", _g_get_LastJourneySync);
		Utils.RegisterFunc(L, -2, "LastJourneyTypeUnlock", _g_get_LastJourneyTypeUnlock);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterObject(L, translator, -4, "FinishJourneyConditionType", 12096);
		Utils.RegisterObject(L, translator, -4, "FinishJourneyRewardConditionType", 12098);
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
				JourneyManager o = new JourneyManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Journey.JourneyManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqJourneySetTrace(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			int journeyTargetId = LuaRef.xlua_tointeger(L, 2);
			bool isTrace = LuaRef.lua_toboolean(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			journeyManager.ReqJourneySetTrace(journeyTargetId, isTrace, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqJourneyTypeReward(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int journeyType = LuaRef.xlua_tointeger(L, 2);
			journeyManager.ReqJourneyTypeReward(journeyType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqJourneySpecialReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> param = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			journeyManager.ReqJourneySpecialReward(param, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqFinishedJourneyReceiveReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<IReadOnlyList<int>>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				IReadOnlyList<int> journeyIds = (IReadOnlyList<int>)objectTranslator.GetObject(L, 2, typeof(IReadOnlyList<int>));
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				bool notShowRewardPage = LuaRef.lua_toboolean(L, 4);
				journeyManager.ReqFinishedJourneyReceiveReward(journeyIds, callback, notShowRewardPage);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<IReadOnlyList<int>>(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				IReadOnlyList<int> journeyIds2 = (IReadOnlyList<int>)objectTranslator.GetObject(L, 2, typeof(IReadOnlyList<int>));
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				journeyManager.ReqFinishedJourneyReceiveReward(journeyIds2, callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Journey.JourneyManager.ReqFinishedJourneyReceiveReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqJourneyReceivePointReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
			journeyManager.ReqJourneyReceivePointReward(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqJourneyReceiveSpecialReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			IReadOnlyList<int> rewardIds = (IReadOnlyList<int>)objectTranslator.GetObject(L, 2, typeof(IReadOnlyList<int>));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			journeyManager.ReqJourneyReceiveSpecialReward(rewardIds, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckAndReplaceQiboSelectResult(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int value = journeyManager.CheckAndReplaceQiboSelectResult(itemId);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTracing(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int journeyTargetId = LuaRef.xlua_tointeger(L, 2);
			bool value = journeyManager.IsTracing(journeyTargetId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetCurrentTraceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = ((JourneyManager)objectTranslator.FastGetCSObj(L, 1)).TryGetCurrentTraceInfo(out var traceInfo);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, traceInfo);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetTraceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			int journeyTargetId = LuaRef.xlua_tointeger(L, 2);
			bool value = journeyManager.TryGetTraceInfo(journeyTargetId, out var traceInfo);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, traceInfo);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AllRewardComplete(IntPtr L)
	{
		try
		{
			bool value = ((JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AllRewardComplete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AllTaskAndRewardComplete(IntPtr L)
	{
		try
		{
			bool value = ((JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AllTaskAndRewardComplete();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBigRewardItemId(IntPtr L)
	{
		try
		{
			int bigRewardItemId = ((JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetBigRewardItemId();
			LuaRef.xlua_pushinteger(L, bigRewardItemId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetCurrentMainTaskJourneyCondition(IntPtr L)
	{
		try
		{
			bool value = ((JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryGetCurrentMainTaskJourneyCondition(out var journeyTaskId, out var conditionType);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.xlua_pushinteger(L, journeyTaskId);
			LuaRef.xlua_pushinteger(L, conditionType);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentMainTaskNeedFinishJourneyReward(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 1)
			{
				bool value = journeyManager.IsCurrentMainTaskNeedFinishJourneyReward();
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = journeyManager.IsCurrentMainTaskNeedFinishJourneyReward(out var journeyTaskId);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.xlua_pushinteger(L, journeyTaskId);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Journey.JourneyManager.IsCurrentMainTaskNeedFinishJourneyReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentMainTaskNeedJourneyTask(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 1)
			{
				bool value = journeyManager.IsCurrentMainTaskNeedJourneyTask();
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = journeyManager.IsCurrentMainTaskNeedJourneyTask(out var journeyTaskId);
				LuaRef.lua_pushboolean(L, value2);
				LuaRef.xlua_pushinteger(L, journeyTaskId);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Journey.JourneyManager.IsCurrentMainTaskNeedJourneyTask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NetCommands(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, journeyManager.NetCommands);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentTraceJourneyTaskId(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, journeyManager.CurrentTraceJourneyTaskId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurrentTraceJourneyTargetId(IntPtr L)
	{
		try
		{
			JourneyManager journeyManager = (JourneyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, journeyManager.CurrentTraceJourneyTargetId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastJourneySync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, journeyManager.LastJourneySync);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastJourneyTypeUnlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, journeyManager.LastJourneyTypeUnlock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_JourneySyncReceived(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			Action<SCJourneySync> action = objectTranslator.GetDelegate<Action<SCJourneySync>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<Protocal.Cs.SCJourneySync>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					journeyManager.JourneySyncReceived += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					journeyManager.JourneySyncReceived -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Journey.JourneyManager.JourneySyncReceived!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_JourneyTypeUnlockReceived(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			JourneyManager journeyManager = (JourneyManager)objectTranslator.FastGetCSObj(L, 1);
			Action<SCTaskJourneyTypeUnlock> action = objectTranslator.GetDelegate<Action<SCTaskJourneyTypeUnlock>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<Protocal.Cs.SCTaskJourneyTypeUnlock>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					journeyManager.JourneyTypeUnlockReceived += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					journeyManager.JourneyTypeUnlockReceived -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Journey.JourneyManager.JourneyTypeUnlockReceived!");
		return 0;
	}
}

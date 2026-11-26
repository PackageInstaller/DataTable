using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIGameEventStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GameEventStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 2, 1);
		Utils.RegisterFunc(L, -3, "OnSocket_10400", _m_OnSocket_10400);
		Utils.RegisterFunc(L, -3, "OnSocket_10442", _m_OnSocket_10442);
		Utils.RegisterFunc(L, -3, "ActivityRewardGet", _m_ActivityRewardGet);
		Utils.RegisterFunc(L, -3, "ReqActivityRewardCloseBack", _m_ReqActivityRewardCloseBack);
		Utils.RegisterFunc(L, -3, "Req_ActivityShareReward", _m_Req_ActivityShareReward);
		Utils.RegisterFunc(L, -3, "ReqActivityConditionOpen", _m_ReqActivityConditionOpen);
		Utils.RegisterFunc(L, -3, "Req_ShareFirstReward", _m_Req_ShareFirstReward);
		Utils.RegisterFunc(L, -3, "GetGameEventDataAll", _m_GetGameEventDataAll);
		Utils.RegisterFunc(L, -3, "TryGetGameEventData", _m_TryGetGameEventData);
		Utils.RegisterFunc(L, -3, "GetGameEventDataByType", _m_GetGameEventDataByType);
		Utils.RegisterFunc(L, -3, "GetGameEventRewardStateData", _m_GetGameEventRewardStateData);
		Utils.RegisterFunc(L, -3, "GetGameEventRewardState", _m_GetGameEventRewardState);
		Utils.RegisterFunc(L, -3, "GetFirstShareRewardType", _m_GetFirstShareRewardType);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ClearEventDatasDic", _m_ClearEventDatasDic);
		Utils.RegisterFunc(L, -3, "CreateGameData", _m_CreateGameData);
		Utils.RegisterFunc(L, -3, "MarkAllGameEventReddot", _m_MarkAllGameEventReddot);
		Utils.RegisterFunc(L, -3, "HaveDailyReddot", _m_HaveDailyReddot);
		Utils.RegisterFunc(L, -2, "GameEventDataDic", _g_get_GameEventDataDic);
		Utils.RegisterFunc(L, -2, "SelectAreaId", _g_get_SelectAreaId);
		Utils.RegisterFunc(L, -1, "SelectAreaId", _s_set_SelectAreaId);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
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
				GameEventStore o = new GameEventStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.GameEventStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_10400(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			ActivitySync protoData = (ActivitySync)objectTranslator.GetObject(L, 3, typeof(ActivitySync));
			gameEventStore.OnSocket_10400(errorCode, protoData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_10442(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			SCShareFirstRewardSync protoData = (SCShareFirstRewardSync)objectTranslator.GetObject(L, 3, typeof(SCShareFirstRewardSync));
			gameEventStore.OnSocket_10442(errorCode, protoData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActivityRewardGet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<uint[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4))
			{
				uint[] rewards = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
				uint activityId = LuaRef.xlua_touint(L, 3);
				Action<bool> callBack = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				gameEventStore.ActivityRewardGet(rewards, activityId, callBack);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<uint[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint[] rewards2 = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
				uint activityId2 = LuaRef.xlua_touint(L, 3);
				gameEventStore.ActivityRewardGet(rewards2, activityId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.GameEventStore.ActivityRewardGet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqActivityRewardCloseBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<uint[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				uint[] rewards = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
				uint activityId = LuaRef.xlua_touint(L, 3);
				Action rewardCloseCallback = objectTranslator.GetDelegate<Action>(L, 4);
				gameEventStore.ReqActivityRewardCloseBack(rewards, activityId, rewardCloseCallback);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<uint[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint[] rewards2 = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
				uint activityId2 = LuaRef.xlua_touint(L, 3);
				gameEventStore.ReqActivityRewardCloseBack(rewards2, activityId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.GameEventStore.ReqActivityRewardCloseBack!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_ActivityShareReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				int activityId = LuaRef.xlua_tointeger(L, 2);
				Action<bool> callBack = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				gameEventStore.Req_ActivityShareReward(activityId, callBack);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int activityId2 = LuaRef.xlua_tointeger(L, 2);
				gameEventStore.Req_ActivityShareReward(activityId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.GameEventStore.Req_ActivityShareReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqActivityConditionOpen(IntPtr L)
	{
		try
		{
			GameEventStore gameEventStore = (GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint activityId = LuaRef.xlua_touint(L, 2);
			gameEventStore.ReqActivityConditionOpen(activityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_ShareFirstReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<int, object>>(L, 3))
			{
				uint shareType = LuaRef.xlua_touint(L, 2);
				Action<int, object> callback = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				gameEventStore.Req_ShareFirstReward(shareType, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint shareType2 = LuaRef.xlua_touint(L, 2);
				gameEventStore.Req_ShareFirstReward(shareType2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.GameEventStore.Req_ShareFirstReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGameEventDataAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, GameEventData> gameEventDataAll = ((GameEventStore)objectTranslator.FastGetCSObj(L, 1)).GetGameEventDataAll();
			objectTranslator.Push(L, gameEventDataAll);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetGameEventData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			bool value = gameEventStore.TryGetGameEventData(id, out var gameEventData);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, gameEventData);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGameEventDataByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int actType = LuaRef.xlua_tointeger(L, 2);
			GameEventData gameEventDataByType = gameEventStore.GetGameEventDataByType(actType);
			objectTranslator.Push(L, gameEventDataByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGameEventRewardStateData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int actId = LuaRef.xlua_tointeger(L, 2);
			int rewardId = LuaRef.xlua_tointeger(L, 3);
			GameEventRewardState gameEventRewardStateData = gameEventStore.GetGameEventRewardStateData(actId, rewardId);
			objectTranslator.Push(L, gameEventRewardStateData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGameEventRewardState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			int actId = LuaRef.xlua_tointeger(L, 2);
			int rewardId = LuaRef.xlua_tointeger(L, 3);
			ActivityRewardState gameEventRewardState = gameEventStore.GetGameEventRewardState(actId, rewardId);
			objectTranslator.Push(L, gameEventRewardState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFirstShareRewardType(IntPtr L)
	{
		try
		{
			int firstShareRewardType = ((GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFirstShareRewardType();
			LuaRef.xlua_pushinteger(L, firstShareRewardType);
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
			((GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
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
			((GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearEventDatasDic(IntPtr L)
	{
		try
		{
			((GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEventDatasDic();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStore_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore store = GameEventStore.GetStore();
			objectTranslator.Push(L, store);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateGameData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ActivityType v);
			GameEventData o = gameEventStore.CreateGameData(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkAllGameEventReddot(IntPtr L)
	{
		try
		{
			((GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MarkAllGameEventReddot();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HaveDailyReddot(IntPtr L)
	{
		try
		{
			GameEventStore gameEventStore = (GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			bool value = gameEventStore.HaveDailyReddot(key);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GameEventDataDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameEventStore gameEventStore = (GameEventStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, gameEventStore.GameEventDataDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SelectAreaId(IntPtr L)
	{
		try
		{
			GameEventStore gameEventStore = (GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, gameEventStore.SelectAreaId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SelectAreaId(IntPtr L)
	{
		try
		{
			((GameEventStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SelectAreaId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

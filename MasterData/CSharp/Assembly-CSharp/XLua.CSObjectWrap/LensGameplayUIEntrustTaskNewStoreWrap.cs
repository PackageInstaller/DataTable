using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIEntrustTaskNewStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EntrustTaskNewStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 82, 7, 1);
		Utils.RegisterFunc(L, -3, "DoStart", _m_DoStart);
		Utils.RegisterFunc(L, -3, "req_CSProtoTeachStart", _m_req_CSProtoTeachStart);
		Utils.RegisterFunc(L, -3, "ReqCSProtoKiboDuelStart", _m_ReqCSProtoKiboDuelStart);
		Utils.RegisterFunc(L, -3, "req_enterEntrustLevel", _m_req_enterEntrustLevel);
		Utils.RegisterFunc(L, -3, "req_getEntrustReward", _m_req_getEntrustReward);
		Utils.RegisterFunc(L, -3, "rsp_entrustReward", _m_rsp_entrustReward);
		Utils.RegisterFunc(L, -3, "rsp_entrustKiboInfo", _m_rsp_entrustKiboInfo);
		Utils.RegisterFunc(L, -3, "RspSyncTrainTaskCompletedData", _m_RspSyncTrainTaskCompletedData);
		Utils.RegisterFunc(L, -3, "ReqEnterMultiCoopLevel", _m_ReqEnterMultiCoopLevel);
		Utils.RegisterFunc(L, -3, "RspMultiCoopInfo", _m_RspMultiCoopInfo);
		Utils.RegisterFunc(L, -3, "RspMultiCoopReward", _m_RspMultiCoopReward);
		Utils.RegisterFunc(L, -3, "call", _m_call);
		Utils.RegisterFunc(L, -3, "listenCallFunc", _m_listenCallFunc);
		Utils.RegisterFunc(L, -3, "unListenCallFunc", _m_unListenCallFunc);
		Utils.RegisterFunc(L, -3, "getIsTrainTaskCompleted", _m_getIsTrainTaskCompleted);
		Utils.RegisterFunc(L, -3, "GetRoleTaskRedId", _m_GetRoleTaskRedId);
		Utils.RegisterFunc(L, -3, "GetTaskType", _m_GetTaskType);
		Utils.RegisterFunc(L, -3, "HasUnlock", _m_HasUnlock);
		Utils.RegisterFunc(L, -3, "HasUnlockInHero", _m_HasUnlockInHero);
		Utils.RegisterFunc(L, -3, "IsOpenState", _m_IsOpenState);
		Utils.RegisterFunc(L, -3, "CanUseTask", _m_CanUseTask);
		Utils.RegisterFunc(L, -3, "HasAnyNewState", _m_HasAnyNewState);
		Utils.RegisterFunc(L, -3, "IsNewState", _m_IsNewState);
		Utils.RegisterFunc(L, -3, "GetIntroductoryTrainingPassLevelByGroup", _m_GetIntroductoryTrainingPassLevelByGroup);
		Utils.RegisterFunc(L, -3, "getFirstCanReceiveStarNum", _m_getFirstCanReceiveStarNum);
		Utils.RegisterFunc(L, -3, "getCanReceiveRewardIdList", _m_getCanReceiveRewardIdList);
		Utils.RegisterFunc(L, -3, "getEntrustStarNumByDifficulty", _m_getEntrustStarNumByDifficulty);
		Utils.RegisterFunc(L, -3, "getEntrustLevelStar", _m_getEntrustLevelStar);
		Utils.RegisterFunc(L, -3, "getEntrustLevelStarBit", _m_getEntrustLevelStarBit);
		Utils.RegisterFunc(L, -3, "getEntrustKiboLevelStar", _m_getEntrustKiboLevelStar);
		Utils.RegisterFunc(L, -3, "GetEntrustKiboLevelStarBit", _m_GetEntrustKiboLevelStarBit);
		Utils.RegisterFunc(L, -3, "getEntrustKiboSucTime", _m_getEntrustKiboSucTime);
		Utils.RegisterFunc(L, -3, "checkEntrustKiboBattleSuc", _m_checkEntrustKiboBattleSuc);
		Utils.RegisterFunc(L, -3, "isEntrustKiboBattleLevel", _m_isEntrustKiboBattleLevel);
		Utils.RegisterFunc(L, -3, "isActivityEntrustLevel", _m_isActivityEntrustLevel);
		Utils.RegisterFunc(L, -3, "getEntrustBuffByLevelId", _m_getEntrustBuffByLevelId);
		Utils.RegisterFunc(L, -3, "getActivityIdByDuelID", _m_getActivityIdByDuelID);
		Utils.RegisterFunc(L, -3, "CheckEntrustLevelSuc", _m_CheckEntrustLevelSuc);
		Utils.RegisterFunc(L, -3, "CheckEntrustRewardReceived", _m_CheckEntrustRewardReceived);
		Utils.RegisterFunc(L, -3, "checkEntrustLevelShow", _m_checkEntrustLevelShow);
		Utils.RegisterFunc(L, -3, "checkEntrustLevelUnlock", _m_checkEntrustLevelUnlock);
		Utils.RegisterFunc(L, -3, "getMultiCoopLevelStar", _m_getMultiCoopLevelStar);
		Utils.RegisterFunc(L, -3, "CheckMultiCoopLevelSuc", _m_CheckMultiCoopLevelSuc);
		Utils.RegisterFunc(L, -3, "CheckMultiCoopLevelUnlock", _m_CheckMultiCoopLevelUnlock);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "rsp_syncTrainTaskCompletedData", _m_rsp_syncTrainTaskCompletedData);
		Utils.RegisterFunc(L, -3, "setCurChallengeEntrustId", _m_setCurChallengeEntrustId);
		Utils.RegisterFunc(L, -3, "getCurChallengeEntrustId", _m_getCurChallengeEntrustId);
		Utils.RegisterFunc(L, -3, "setIsRuneJump", _m_setIsRuneJump);
		Utils.RegisterFunc(L, -3, "GetIsRuneJump", _m_GetIsRuneJump);
		Utils.RegisterFunc(L, -3, "setIsRuneRestore", _m_setIsRuneRestore);
		Utils.RegisterFunc(L, -3, "getIsRuneRestore", _m_getIsRuneRestore);
		Utils.RegisterFunc(L, -3, "GetRuneJumpEntrustId", _m_GetRuneJumpEntrustId);
		Utils.RegisterFunc(L, -3, "setCurLackRuneInfo", _m_setCurLackRuneInfo);
		Utils.RegisterFunc(L, -3, "getCurLackRuneId", _m_getCurLackRuneId);
		Utils.RegisterFunc(L, -3, "getRestoreCurWorldId", _m_getRestoreCurWorldId);
		Utils.RegisterFunc(L, -3, "getCurLackRuneItemId", _m_getCurLackRuneItemId);
		Utils.RegisterFunc(L, -3, "GetCurLackRuneNum", _m_GetCurLackRuneNum);
		Utils.RegisterFunc(L, -3, "setRuneComponentState", _m_setRuneComponentState);
		Utils.RegisterFunc(L, -3, "clearRuneRecord", _m_clearRuneRecord);
		Utils.RegisterFunc(L, -3, "openRuneRelatedPage", _m_openRuneRelatedPage);
		Utils.RegisterFunc(L, -3, "openPageHeroTalentInfo", _m_openPageHeroTalentInfo);
		Utils.RegisterFunc(L, -3, "openPageRuneCompose", _m_openPageRuneCompose);
		Utils.RegisterFunc(L, -3, "ShowScene", _m_ShowScene);
		Utils.RegisterFunc(L, -3, "GetShowHeroConfigId", _m_GetShowHeroConfigId);
		Utils.RegisterFunc(L, -3, "CloseScene", _m_CloseScene);
		Utils.RegisterFunc(L, -3, "OnEntrustTaskGroupFolder", _e_OnEntrustTaskGroupFolder);
		Utils.RegisterFunc(L, -3, "OnEntrustLevelSelect", _e_OnEntrustLevelSelect);
		Utils.RegisterFunc(L, -3, "OnEntrustInfoRefresh", _e_OnEntrustInfoRefresh);
		Utils.RegisterFunc(L, -3, "OnEntrustRewardRefresh", _e_OnEntrustRewardRefresh);
		Utils.RegisterFunc(L, -3, "OnEntrustTrainRefresh", _e_OnEntrustTrainRefresh);
		Utils.RegisterFunc(L, -3, "OnEntrustEnter", _e_OnEntrustEnter);
		Utils.RegisterFunc(L, -3, "OnEntrustReturnToMain", _e_OnEntrustReturnToMain);
		Utils.RegisterFunc(L, -3, "OnEntrustEnterDetail", _e_OnEntrustEnterDetail);
		Utils.RegisterFunc(L, -3, "OnEntrustKiboInfoRefresh", _e_OnEntrustKiboInfoRefresh);
		Utils.RegisterFunc(L, -3, "OnEntrustMultiCoopInfoRefresh", _e_OnEntrustMultiCoopInfoRefresh);
		Utils.RegisterFunc(L, -3, "OnEntrustMultiCoopRewardRefresh", _e_OnEntrustMultiCoopRewardRefresh);
		Utils.RegisterFunc(L, -3, "OnIntroductoryTrainingRefresh", _e_OnIntroductoryTrainingRefresh);
		Utils.RegisterFunc(L, -2, "EntrustInfo", _g_get_EntrustInfo);
		Utils.RegisterFunc(L, -2, "EntrustReward", _g_get_EntrustReward);
		Utils.RegisterFunc(L, -2, "EntrustKiboInfo", _g_get_EntrustKiboInfo);
		Utils.RegisterFunc(L, -2, "MultiCoopInfo", _g_get_MultiCoopInfo);
		Utils.RegisterFunc(L, -2, "MultiCoopReward", _g_get_MultiCoopReward);
		Utils.RegisterFunc(L, -2, "TrainTaskRecord", _g_get_TrainTaskRecord);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStore", _m_GetStore_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "RoleTaskRedStr", "EntrustTrain_{0}");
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
				EntrustTaskNewStore o = new EntrustTaskNewStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EntrustTaskNewStore.TrainTaskType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out EntrustTaskNewStore.TrainTaskType v);
				uint taskId = LuaRef.xlua_touint(L, 3);
				bool backToAct = LuaRef.lua_toboolean(L, 4);
				int actRestoreIdx = LuaRef.xlua_tointeger(L, 5);
				entrustTaskNewStore.DoStart(v, taskId, backToAct, actRestoreIdx);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<EntrustTaskNewStore.TrainTaskType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EntrustTaskNewStore.TrainTaskType v2);
				uint taskId2 = LuaRef.xlua_touint(L, 3);
				bool backToAct2 = LuaRef.lua_toboolean(L, 4);
				entrustTaskNewStore.DoStart(v2, taskId2, backToAct2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntrustTaskNewStore.TrainTaskType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntrustTaskNewStore.TrainTaskType v3);
				uint taskId3 = LuaRef.xlua_touint(L, 3);
				entrustTaskNewStore.DoStart(v3, taskId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.DoStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_req_CSProtoTeachStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				uint taskId = LuaRef.xlua_touint(L, 2);
				uint activityId = LuaRef.xlua_touint(L, 3);
				Action call = objectTranslator.GetDelegate<Action>(L, 4);
				entrustTaskNewStore.req_CSProtoTeachStart(taskId, activityId, call);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint taskId2 = LuaRef.xlua_touint(L, 2);
				uint activityId2 = LuaRef.xlua_touint(L, 3);
				entrustTaskNewStore.req_CSProtoTeachStart(taskId2, activityId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.req_CSProtoTeachStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqCSProtoKiboDuelStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				uint duelId = LuaRef.xlua_touint(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				entrustTaskNewStore.ReqCSProtoKiboDuelStart(duelId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint duelId2 = LuaRef.xlua_touint(L, 2);
				entrustTaskNewStore.ReqCSProtoKiboDuelStart(duelId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.ReqCSProtoKiboDuelStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_req_enterEntrustLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				uint levelId = LuaRef.xlua_touint(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				entrustTaskNewStore.req_enterEntrustLevel(levelId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint levelId2 = LuaRef.xlua_touint(L, 2);
				entrustTaskNewStore.req_enterEntrustLevel(levelId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.req_enterEntrustLevel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_req_getEntrustReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<int>>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				List<int> rewardIdList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				entrustTaskNewStore.req_getEntrustReward(rewardIdList, callback);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<int>>(L, 2))
			{
				List<int> rewardIdList2 = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
				entrustTaskNewStore.req_getEntrustReward(rewardIdList2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.req_getEntrustReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_rsp_entrustReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			List<EntrustStarReward> datas = (List<EntrustStarReward>)objectTranslator.GetObject(L, 2, typeof(List<EntrustStarReward>));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			entrustTaskNewStore.rsp_entrustReward(datas, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_rsp_entrustKiboInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			object data = objectTranslator.GetObject(L, 2, typeof(object));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			entrustTaskNewStore.rsp_entrustKiboInfo(data, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSyncTrainTaskCompletedData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			object data = objectTranslator.GetObject(L, 2, typeof(object));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			entrustTaskNewStore.RspSyncTrainTaskCompletedData(data, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterMultiCoopLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int levelId = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				entrustTaskNewStore.ReqEnterMultiCoopLevel(levelId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int levelId2 = LuaRef.xlua_tointeger(L, 2);
				entrustTaskNewStore.ReqEnterMultiCoopLevel(levelId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.ReqEnterMultiCoopLevel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspMultiCoopInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			object data = objectTranslator.GetObject(L, 2, typeof(object));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			entrustTaskNewStore.RspMultiCoopInfo(data, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspMultiCoopReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			object data = objectTranslator.GetObject(L, 2, typeof(object));
			int errorCode = LuaRef.xlua_tointeger(L, 3);
			entrustTaskNewStore.RspMultiCoopReward(data, errorCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_call(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string eventName = Lua.lua_tostring(L, 2);
				int param = LuaRef.xlua_tointeger(L, 3);
				entrustTaskNewStore.call(eventName, param);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TFUNCTION))
			{
				string eventName2 = Lua.lua_tostring(L, 2);
				LuaFunction param2 = (LuaFunction)objectTranslator.GetObject(L, 3, typeof(LuaFunction));
				entrustTaskNewStore.call(eventName2, param2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string eventName3 = Lua.lua_tostring(L, 2);
				entrustTaskNewStore.call(eventName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.call!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_listenCallFunc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			string eventName = Lua.lua_tostring(L, 2);
			LuaFunction action = (LuaFunction)objectTranslator.GetObject(L, 3, typeof(LuaFunction));
			LuaTable self = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
			entrustTaskNewStore.listenCallFunc(eventName, action, self);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_unListenCallFunc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			string eventName = Lua.lua_tostring(L, 2);
			LuaFunction action = (LuaFunction)objectTranslator.GetObject(L, 3, typeof(LuaFunction));
			LuaTable self = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
			entrustTaskNewStore.unListenCallFunc(eventName, action, self);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getIsTrainTaskCompleted(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint trainTaskId = LuaRef.xlua_touint(L, 2);
			bool isTrainTaskCompleted = entrustTaskNewStore.getIsTrainTaskCompleted(trainTaskId);
			LuaRef.lua_pushboolean(L, isTrainTaskCompleted);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRoleTaskRedId(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			string roleTaskRedId = entrustTaskNewStore.GetRoleTaskRedId(taskId);
			Lua.lua_pushstring(L, roleTaskRedId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTaskType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<TDTrainTask>(L, 2))
			{
				objectTranslator.Get(L, 2, out TDTrainTask v);
				EntrustTaskNewStore.TrainTaskType taskType = entrustTaskNewStore.GetTaskType(v);
				objectTranslator.Push(L, taskType);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<TDTrainTaskGroup>(L, 2))
			{
				objectTranslator.Get(L, 2, out TDTrainTaskGroup v2);
				EntrustTaskNewStore.TrainTaskType taskType2 = entrustTaskNewStore.GetTaskType(v2);
				objectTranslator.Push(L, taskType2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.GetTaskType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasUnlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDTrainTask v);
			bool value = entrustTaskNewStore.HasUnlock(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasUnlockInHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<List<int>>(L, 2))
			{
				List<int> heroCids = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
				bool value = entrustTaskNewStore.HasUnlockInHero(heroCids);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<TDTrainTask>(L, 2))
			{
				objectTranslator.Get(L, 2, out TDTrainTask v);
				bool value2 = entrustTaskNewStore.HasUnlockInHero(v);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.HasUnlockInHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsOpenState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDTrainTask v);
			bool value = entrustTaskNewStore.IsOpenState(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanUseTask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDTrainTask v);
			bool value = entrustTaskNewStore.CanUseTask(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasAnyNewState(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				bool value2 = entrustTaskNewStore.HasAnyNewState();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int groupType = LuaRef.xlua_tointeger(L, 2);
					bool value = entrustTaskNewStore.HasAnyNewState(groupType);
					LuaRef.lua_pushboolean(L, value);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.HasAnyNewState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNewState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDTrainTask v);
			bool value = entrustTaskNewStore.IsNewState(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIntroductoryTrainingPassLevelByGroup(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			int introductoryTrainingPassLevelByGroup = entrustTaskNewStore.GetIntroductoryTrainingPassLevelByGroup(groupId);
			LuaRef.xlua_pushinteger(L, introductoryTrainingPassLevelByGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getFirstCanReceiveStarNum(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entrustType = LuaRef.xlua_tointeger(L, 2);
			int difficulty = LuaRef.xlua_tointeger(L, 3);
			entrustTaskNewStore.getFirstCanReceiveStarNum(entrustType, difficulty, out var starNum, out var rewardId);
			LuaRef.xlua_pushinteger(L, starNum);
			LuaRef.xlua_pushinteger(L, rewardId);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCanReceiveRewardIdList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int entrustType = LuaRef.xlua_tointeger(L, 2);
				int curStarNum = LuaRef.xlua_tointeger(L, 3);
				int difficulty = LuaRef.xlua_tointeger(L, 4);
				List<int> canReceiveRewardIdList = entrustTaskNewStore.getCanReceiveRewardIdList(entrustType, curStarNum, difficulty);
				objectTranslator.Push(L, canReceiveRewardIdList);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int entrustType2 = LuaRef.xlua_tointeger(L, 2);
				int curStarNum2 = LuaRef.xlua_tointeger(L, 3);
				List<int> canReceiveRewardIdList2 = entrustTaskNewStore.getCanReceiveRewardIdList(entrustType2, curStarNum2);
				objectTranslator.Push(L, canReceiveRewardIdList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.getCanReceiveRewardIdList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getEntrustStarNumByDifficulty(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entrustType = LuaRef.xlua_tointeger(L, 2);
			int difficulty = LuaRef.xlua_tointeger(L, 3);
			int entrustStarNumByDifficulty = entrustTaskNewStore.getEntrustStarNumByDifficulty(entrustType, difficulty);
			LuaRef.xlua_pushinteger(L, entrustStarNumByDifficulty);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getEntrustLevelStar(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			int entrustLevelStar = entrustTaskNewStore.getEntrustLevelStar(levelId);
			LuaRef.xlua_pushinteger(L, entrustLevelStar);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getEntrustLevelStarBit(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			int entrustLevelStarBit = entrustTaskNewStore.getEntrustLevelStarBit(levelId);
			LuaRef.xlua_pushinteger(L, entrustLevelStarBit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getEntrustKiboLevelStar(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			int entrustKiboLevelStar = entrustTaskNewStore.getEntrustKiboLevelStar(levelId);
			LuaRef.xlua_pushinteger(L, entrustKiboLevelStar);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntrustKiboLevelStarBit(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			int entrustKiboLevelStarBit = entrustTaskNewStore.GetEntrustKiboLevelStarBit(levelId);
			LuaRef.xlua_pushinteger(L, entrustKiboLevelStarBit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getEntrustKiboSucTime(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			long entrustKiboSucTime = entrustTaskNewStore.getEntrustKiboSucTime(levelId);
			LuaRef.lua_pushint64(L, entrustKiboSucTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_checkEntrustKiboBattleSuc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			List<int> levelIdLevel = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool value = entrustTaskNewStore.checkEntrustKiboBattleSuc(levelIdLevel);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_isEntrustKiboBattleLevel(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.isEntrustKiboBattleLevel(levelId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_isActivityEntrustLevel(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.isActivityEntrustLevel(levelId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getEntrustBuffByLevelId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			List<int> entrustBuffByLevelId = entrustTaskNewStore.getEntrustBuffByLevelId(levelId);
			objectTranslator.Push(L, entrustBuffByLevelId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getActivityIdByDuelID(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			int activityIdByDuelID = entrustTaskNewStore.getActivityIdByDuelID(levelId);
			LuaRef.xlua_pushinteger(L, activityIdByDuelID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckEntrustLevelSuc(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.CheckEntrustLevelSuc(levelId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckEntrustRewardReceived(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int rewardId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.CheckEntrustRewardReceived(rewardId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_checkEntrustLevelShow(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.checkEntrustLevelShow(levelId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_checkEntrustLevelUnlock(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.checkEntrustLevelUnlock(levelId, out var lockDesc);
			LuaRef.lua_pushboolean(L, value);
			Lua.lua_pushstring(L, lockDesc);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getMultiCoopLevelStar(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			entrustTaskNewStore.getMultiCoopLevelStar(levelId, out var rank, out var score);
			LuaRef.xlua_pushinteger(L, rank);
			LuaRef.xlua_pushinteger(L, score);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMultiCoopLevelSuc(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			bool value = entrustTaskNewStore.CheckMultiCoopLevelSuc(levelId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMultiCoopLevelUnlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			(bool, string) tuple = entrustTaskNewStore.CheckMultiCoopLevelUnlock(levelId);
			objectTranslator.Push(L, tuple);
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
			((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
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
			EntrustTaskNewStore store = EntrustTaskNewStore.GetStore();
			objectTranslator.Push(L, store);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_rsp_syncTrainTaskCompletedData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			CSRepeatedUint32 rsp = (CSRepeatedUint32)objectTranslator.GetObject(L, 3, typeof(CSRepeatedUint32));
			entrustTaskNewStore.rsp_syncTrainTaskCompletedData(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setCurChallengeEntrustId(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int curChallengeEntrustId = LuaRef.xlua_tointeger(L, 2);
			entrustTaskNewStore.setCurChallengeEntrustId(curChallengeEntrustId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurChallengeEntrustId(IntPtr L)
	{
		try
		{
			int curChallengeEntrustId = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getCurChallengeEntrustId();
			LuaRef.xlua_pushinteger(L, curChallengeEntrustId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setIsRuneJump(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isRuneJump = LuaRef.lua_toboolean(L, 2);
			entrustTaskNewStore.setIsRuneJump(isRuneJump);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsRuneJump(IntPtr L)
	{
		try
		{
			bool isRuneJump = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsRuneJump();
			LuaRef.lua_pushboolean(L, isRuneJump);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setIsRuneRestore(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isRuneRestore = LuaRef.lua_toboolean(L, 2);
			entrustTaskNewStore.setIsRuneRestore(isRuneRestore);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getIsRuneRestore(IntPtr L)
	{
		try
		{
			bool isRuneRestore = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getIsRuneRestore();
			LuaRef.lua_pushboolean(L, isRuneRestore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuneJumpEntrustId(IntPtr L)
	{
		try
		{
			int runeJumpEntrustId = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRuneJumpEntrustId();
			LuaRef.xlua_pushinteger(L, runeJumpEntrustId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setCurLackRuneInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			EntrustTaskNewStore.RuneInfoRecord curLackRuneInfo = (EntrustTaskNewStore.RuneInfoRecord)objectTranslator.GetObject(L, 2, typeof(EntrustTaskNewStore.RuneInfoRecord));
			entrustTaskNewStore.setCurLackRuneInfo(curLackRuneInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurLackRuneId(IntPtr L)
	{
		try
		{
			int curLackRuneId = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getCurLackRuneId();
			LuaRef.xlua_pushinteger(L, curLackRuneId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getRestoreCurWorldId(IntPtr L)
	{
		try
		{
			int restoreCurWorldId = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getRestoreCurWorldId();
			LuaRef.xlua_pushinteger(L, restoreCurWorldId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getCurLackRuneItemId(IntPtr L)
	{
		try
		{
			int curLackRuneItemId = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).getCurLackRuneItemId();
			LuaRef.xlua_pushinteger(L, curLackRuneItemId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurLackRuneNum(IntPtr L)
	{
		try
		{
			int curLackRuneNum = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurLackRuneNum();
			LuaRef.xlua_pushinteger(L, curLackRuneNum);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setRuneComponentState(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int runeComponentState = LuaRef.xlua_tointeger(L, 2);
			entrustTaskNewStore.setRuneComponentState(runeComponentState);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_clearRuneRecord(IntPtr L)
	{
		try
		{
			((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clearRuneRecord();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_openRuneRelatedPage(IntPtr L)
	{
		try
		{
			((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).openRuneRelatedPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_openPageHeroTalentInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action openCallBack = objectTranslator.GetDelegate<Action>(L, 2);
			entrustTaskNewStore.openPageHeroTalentInfo(openCallBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_openPageRuneCompose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action openCallBack = objectTranslator.GetDelegate<Action>(L, 2);
			entrustTaskNewStore.openPageRuneCompose(openCallBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowScene(IntPtr L)
	{
		try
		{
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isShow = LuaRef.lua_toboolean(L, 2);
			entrustTaskNewStore.ShowScene(isShow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShowHeroConfigId(IntPtr L)
	{
		try
		{
			int showHeroConfigId = ((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetShowHeroConfigId();
			LuaRef.xlua_pushinteger(L, showHeroConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseScene(IntPtr L)
	{
		try
		{
			((EntrustTaskNewStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CloseScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EntrustInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.EntrustInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EntrustReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.EntrustReward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EntrustKiboInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.EntrustKiboInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MultiCoopInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.MultiCoopInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MultiCoopReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.MultiCoopReward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TrainTaskRecord(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.TrainTaskRecord);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entrustTaskNewStore.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1)).data = (EntrustTaskNewStore.Info)objectTranslator.GetObject(L, 2, typeof(EntrustTaskNewStore.Info));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustTaskGroupFolder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustTaskGroupFolder += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustTaskGroupFolder -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustTaskGroupFolder!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustLevelSelect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustLevelSelect += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustLevelSelect -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustLevelSelect!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustInfoRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustInfoRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustInfoRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustInfoRefresh!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustRewardRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustRewardRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustRewardRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustRewardRefresh!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustTrainRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustTrainRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustTrainRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustTrainRefresh!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustEnter += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustEnter -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustEnter!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustReturnToMain(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustReturnToMain += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustReturnToMain -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustReturnToMain!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustEnterDetail(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustEnterDetail += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustEnterDetail -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustEnterDetail!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustKiboInfoRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustKiboInfoRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustKiboInfoRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustKiboInfoRefresh!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustMultiCoopInfoRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustMultiCoopInfoRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustMultiCoopInfoRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustMultiCoopInfoRefresh!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnEntrustMultiCoopRewardRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnEntrustMultiCoopRewardRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnEntrustMultiCoopRewardRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnEntrustMultiCoopRewardRefresh!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnIntroductoryTrainingRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			EntrustTaskNewStore entrustTaskNewStore = (EntrustTaskNewStore)objectTranslator.FastGetCSObj(L, 1);
			Action<object> action = objectTranslator.GetDelegate<Action<object>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<object>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					entrustTaskNewStore.OnIntroductoryTrainingRefresh += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					entrustTaskNewStore.OnIntroductoryTrainingRefresh -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.EntrustTaskNewStore.OnIntroductoryTrainingRefresh!");
		return 0;
	}
}

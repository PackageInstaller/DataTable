using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIAchievementStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AchievementStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 33, 0, 0);
		Utils.RegisterFunc(L, -3, "RspSyncAchievementInfo", _m_RspSyncAchievementInfo);
		Utils.RegisterFunc(L, -3, "RspSyncAchievementTip", _m_RspSyncAchievementTip);
		Utils.RegisterFunc(L, -3, "RspCollectAchievementReward", _m_RspCollectAchievementReward);
		Utils.RegisterFunc(L, -3, "Req_collectAchievementGroupReward", _m_Req_collectAchievementGroupReward);
		Utils.RegisterFunc(L, -3, "Req_collectAchievementReward", _m_Req_collectAchievementReward);
		Utils.RegisterFunc(L, -3, "Req_clientBehaviourRecord", _m_Req_clientBehaviourRecord);
		Utils.RegisterFunc(L, -3, "Req_getAchievementPointRewaed", _m_Req_getAchievementPointRewaed);
		Utils.RegisterFunc(L, -3, "RspSyncAchievementItem", _m_RspSyncAchievementItem);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "State", _m_State);
		Utils.RegisterFunc(L, -3, "GetAchieveTrackID", _m_GetAchieveTrackID);
		Utils.RegisterFunc(L, -3, "GetIsTrack", _m_GetIsTrack);
		Utils.RegisterFunc(L, -3, "GetAchieveIndexbyId", _m_GetAchieveIndexbyId);
		Utils.RegisterFunc(L, -3, "GetAchievementItem", _m_GetAchievementItem);
		Utils.RegisterFunc(L, -3, "GetAchievementListByGroupId", _m_GetAchievementListByGroupId);
		Utils.RegisterFunc(L, -3, "GetTrophyByQuality", _m_GetTrophyByQuality);
		Utils.RegisterFunc(L, -3, "GetFinishMap", _m_GetFinishMap);
		Utils.RegisterFunc(L, -3, "GetFinishTime", _m_GetFinishTime);
		Utils.RegisterFunc(L, -3, "GetBigGroupByID", _m_GetBigGroupByID);
		Utils.RegisterFunc(L, -3, "GetCurAllPointValueByBigGroup", _m_GetCurAllPointValueByBigGroup);
		Utils.RegisterFunc(L, -3, "GetCurAllPointValue", _m_GetCurAllPointValue);
		Utils.RegisterFunc(L, -3, "GetAchievementList", _m_GetAchievementList);
		Utils.RegisterFunc(L, -3, "GetLastAchievementAwardPoint", _m_GetLastAchievementAwardPoint);
		Utils.RegisterFunc(L, -3, "GetIsAchievementRewardCollect", _m_GetIsAchievementRewardCollect);
		Utils.RegisterFunc(L, -3, "GetFinishCountOfGroup", _m_GetFinishCountOfGroup);
		Utils.RegisterFunc(L, -3, "GetIsAchievementCompleted", _m_GetIsAchievementCompleted);
		Utils.RegisterFunc(L, -3, "GetEachLevelFinishNum", _m_GetEachLevelFinishNum);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "RemoveFirstPopup", _m_RemoveFirstPopup);
		Utils.RegisterFunc(L, -3, "SetAchieveTrackId", _m_SetAchieveTrackId);
		Utils.RegisterFunc(L, -3, "ClearAchieveTrack", _m_ClearAchieveTrack);
		Utils.RegisterFunc(L, -3, "RefreshTaskUI", _m_RefreshTaskUI);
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
				AchievementStore o = new AchievementStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AchievementStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSyncAchievementInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			SCAchievementSync data = (SCAchievementSync)objectTranslator.GetObject(L, 2, typeof(SCAchievementSync));
			achievementStore.RspSyncAchievementInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSyncAchievementTip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			SCAchievementFinishNotice data = (SCAchievementFinishNotice)objectTranslator.GetObject(L, 2, typeof(SCAchievementFinishNotice));
			achievementStore.RspSyncAchievementTip(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspCollectAchievementReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			Rewards data = (Rewards)objectTranslator.GetObject(L, 2, typeof(Rewards));
			achievementStore.RspCollectAchievementReward(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_collectAchievementGroupReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int guid = LuaRef.xlua_tointeger(L, 2);
			Action<object> callback = objectTranslator.GetDelegate<Action<object>>(L, 3);
			achievementStore.Req_collectAchievementGroupReward(guid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_collectAchievementReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int guid = LuaRef.xlua_tointeger(L, 2);
			Action<object> callback = objectTranslator.GetDelegate<Action<object>>(L, 3);
			achievementStore.Req_collectAchievementReward(guid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_clientBehaviourRecord(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			int[] args = (int[])objectTranslator.GetObject(L, 3, typeof(int[]));
			Action callback = objectTranslator.GetDelegate<Action>(L, 4);
			achievementStore.Req_clientBehaviourRecord(key, args, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Req_getAchievementPointRewaed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			achievementStore.Req_getAchievementPointRewaed(configId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspSyncAchievementItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			Achievement data = (Achievement)objectTranslator.GetObject(L, 2, typeof(Achievement));
			achievementStore.RspSyncAchievementItem(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Init();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_State(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<string, object> o = ((AchievementStore)objectTranslator.FastGetCSObj(L, 1)).State();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAchieveTrackID(IntPtr L)
	{
		try
		{
			int achieveTrackID = ((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAchieveTrackID();
			LuaRef.xlua_pushinteger(L, achieveTrackID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsTrack(IntPtr L)
	{
		try
		{
			bool isTrack = ((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsTrack();
			LuaRef.lua_pushboolean(L, isTrack);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAchieveIndexbyId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			AchievementIndexData achieveIndexbyId = achievementStore.GetAchieveIndexbyId(id);
			objectTranslator.Push(L, achieveIndexbyId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAchievementItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int achievementId = LuaRef.xlua_tointeger(L, 2);
				bool isCreate = LuaRef.lua_toboolean(L, 3);
				AchievementItemData achievementItem = achievementStore.GetAchievementItem(achievementId, isCreate);
				objectTranslator.Push(L, achievementItem);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int achievementId2 = LuaRef.xlua_tointeger(L, 2);
				AchievementItemData achievementItem2 = achievementStore.GetAchievementItem(achievementId2);
				objectTranslator.Push(L, achievementItem2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.AchievementStore.GetAchievementItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAchievementListByGroupId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AchievementStore achievementStore = (AchievementStore)objectTranslator.FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			List<KeyValuePair<int, AchievementItemData>> achievementListByGroupId = achievementStore.GetAchievementListByGroupId(groupId);
			objectTranslator.Push(L, achievementListByGroupId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTrophyByQuality(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int quality = LuaRef.xlua_tointeger(L, 2);
			int trophyByQuality = achievementStore.GetTrophyByQuality(quality);
			LuaRef.xlua_pushinteger(L, trophyByQuality);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFinishMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<KeyValuePair<int, long>> finishMap = ((AchievementStore)objectTranslator.FastGetCSObj(L, 1)).GetFinishMap();
			objectTranslator.Push(L, finishMap);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFinishTime(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int achieveID = LuaRef.xlua_tointeger(L, 2);
			long finishTime = achievementStore.GetFinishTime(achieveID);
			LuaRef.lua_pushint64(L, finishTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBigGroupByID(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int achieveID = LuaRef.xlua_tointeger(L, 2);
			int bigGroupByID = achievementStore.GetBigGroupByID(achieveID);
			LuaRef.xlua_pushinteger(L, bigGroupByID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurAllPointValueByBigGroup(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int bigGroupID = LuaRef.xlua_tointeger(L, 2);
			int curAllPointValueByBigGroup = achievementStore.GetCurAllPointValueByBigGroup(bigGroupID);
			LuaRef.xlua_pushinteger(L, curAllPointValueByBigGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurAllPointValue(IntPtr L)
	{
		try
		{
			int curAllPointValue = ((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurAllPointValue();
			LuaRef.xlua_pushinteger(L, curAllPointValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAchievementList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<KeyValuePair<int, AchievementItemData>> achievementList = ((AchievementStore)objectTranslator.FastGetCSObj(L, 1)).GetAchievementList();
			objectTranslator.Push(L, achievementList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastAchievementAwardPoint(IntPtr L)
	{
		try
		{
			int lastAchievementAwardPoint = ((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLastAchievementAwardPoint();
			LuaRef.xlua_pushinteger(L, lastAchievementAwardPoint);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsAchievementRewardCollect(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			bool isAchievementRewardCollect = achievementStore.GetIsAchievementRewardCollect(groupId);
			LuaRef.lua_pushboolean(L, isAchievementRewardCollect);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFinishCountOfGroup(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int groupId = LuaRef.xlua_tointeger(L, 2);
			int finishCountOfGroup = achievementStore.GetFinishCountOfGroup(groupId);
			LuaRef.xlua_pushinteger(L, finishCountOfGroup);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsAchievementCompleted(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int achievementId = LuaRef.xlua_tointeger(L, 2);
			bool isAchievementCompleted = achievementStore.GetIsAchievementCompleted(achievementId);
			LuaRef.lua_pushboolean(L, isAchievementCompleted);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEachLevelFinishNum(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<KeyValuePair<int, int>> eachLevelFinishNum = ((AchievementStore)objectTranslator.FastGetCSObj(L, 1)).GetEachLevelFinishNum();
			objectTranslator.Push(L, eachLevelFinishNum);
			return 1;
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
			AchievementStore store = AchievementStore.GetStore();
			objectTranslator.Push(L, store);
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
			((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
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
			((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveFirstPopup(IntPtr L)
	{
		try
		{
			((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveFirstPopup();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAchieveTrackId(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int achieveTrackId = LuaRef.xlua_tointeger(L, 2);
			achievementStore.SetAchieveTrackId(achieveTrackId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAchieveTrack(IntPtr L)
	{
		try
		{
			((AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAchieveTrack();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshTaskUI(IntPtr L)
	{
		try
		{
			AchievementStore achievementStore = (AchievementStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isShow = LuaRef.lua_toboolean(L, 2);
			achievementStore.RefreshTaskUI(isShow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Dungeon;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayDungeonDungeonManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DungeonManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 40, 2, 0);
		Utils.RegisterFunc(L, -3, "SetReward", _m_SetReward);
		Utils.RegisterFunc(L, -3, "GetReward", _m_GetReward);
		Utils.RegisterFunc(L, -3, "IsInDungeonTask", _m_IsInDungeonTask);
		Utils.RegisterFunc(L, -3, "IsInDungeonTaskInstance", _m_IsInDungeonTaskInstance);
		Utils.RegisterFunc(L, -3, "GetCurrentDungeonTaskId", _m_GetCurrentDungeonTaskId);
		Utils.RegisterFunc(L, -3, "RequestDungeonTaskTraceRefresh", _m_RequestDungeonTaskTraceRefresh);
		Utils.RegisterFunc(L, -3, "GetDungeonPlayingManager", _m_GetDungeonPlayingManager);
		Utils.RegisterFunc(L, -3, "EnsureEnemyGroupBattleWaveComponent", _m_EnsureEnemyGroupBattleWaveComponent);
		Utils.RegisterFunc(L, -3, "SetWorldVisibleByTag", _m_SetWorldVisibleByTag);
		Utils.RegisterFunc(L, -3, "GetServerDungeonInfo", _m_GetServerDungeonInfo);
		Utils.RegisterFunc(L, -3, "CreateWorldObject", _m_CreateWorldObject);
		Utils.RegisterFunc(L, -3, "CreateWorldObjects", _m_CreateWorldObjects);
		Utils.RegisterFunc(L, -3, "UpdateBlackboardValue", _m_UpdateBlackboardValue);
		Utils.RegisterFunc(L, -3, "SetIsLoadScene", _m_SetIsLoadScene);
		Utils.RegisterFunc(L, -3, "Start", _m_Start);
		Utils.RegisterFunc(L, -3, "EnterScene", _m_EnterScene);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "SetServerInfoSyncLuaCallback", _m_SetServerInfoSyncLuaCallback);
		Utils.RegisterFunc(L, -3, "RefreshInstanceInfo", _m_RefreshInstanceInfo);
		Utils.RegisterFunc(L, -3, "ServerInfoSync", _m_ServerInfoSync);
		Utils.RegisterFunc(L, -3, "FilterWorldObjectToTag", _m_FilterWorldObjectToTag);
		Utils.RegisterFunc(L, -3, "GetAllWorldObjectIds", _m_GetAllWorldObjectIds);
		Utils.RegisterFunc(L, -3, "GetCurrentDungeonPlayingStatus", _m_GetCurrentDungeonPlayingStatus);
		Utils.RegisterFunc(L, -3, "GetCurrentDungeonStatus", _m_GetCurrentDungeonStatus);
		Utils.RegisterFunc(L, -3, "CreateWorldMapByTag", _m_CreateWorldMapByTag);
		Utils.RegisterFunc(L, -3, "RefreshWorldObjectStatus", _m_RefreshWorldObjectStatus);
		Utils.RegisterFunc(L, -3, "CheckIsLastPlaying", _m_CheckIsLastPlaying);
		Utils.RegisterFunc(L, -3, "GetMaxPlayingCount", _m_GetMaxPlayingCount);
		Utils.RegisterFunc(L, -3, "GetCurrentPlayingIndex", _m_GetCurrentPlayingIndex);
		Utils.RegisterFunc(L, -3, "GetDungeonInstanceId", _m_GetDungeonInstanceId);
		Utils.RegisterFunc(L, -3, "OnRefreshReconnect", _m_OnRefreshReconnect);
		Utils.RegisterFunc(L, -3, "GetDungeonInstanceInfo", _m_GetDungeonInstanceInfo);
		Utils.RegisterFunc(L, -3, "CheckIsInTeaching", _m_CheckIsInTeaching);
		Utils.RegisterFunc(L, -3, "CheckIsDungeonScene", _m_CheckIsDungeonScene);
		Utils.RegisterFunc(L, -3, "CheckIsStaminaChestReceive", _m_CheckIsStaminaChestReceive);
		Utils.RegisterFunc(L, -3, "CheckIsReward", _m_CheckIsReward);
		Utils.RegisterFunc(L, -3, "ExitDungeon", _m_ExitDungeon);
		Utils.RegisterFunc(L, -3, "EscExitDungeon", _m_EscExitDungeon);
		Utils.RegisterFunc(L, -3, "ReqExitDungeon", _m_ReqExitDungeon);
		Utils.RegisterFunc(L, -3, "CreateDungeon", _m_CreateDungeon);
		Utils.RegisterFunc(L, -2, "DungeonID", _g_get_DungeonID);
		Utils.RegisterFunc(L, -2, "GetIsReqExitDungeon", _g_get_GetIsReqExitDungeon);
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
				DungeonManager o = new DungeonManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Dungeon.DungeonManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			Rewards reward = (Rewards)objectTranslator.GetObject(L, 2, typeof(Rewards));
			dungeonManager.SetReward(reward);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Rewards reward = ((DungeonManager)objectTranslator.FastGetCSObj(L, 1)).GetReward();
			objectTranslator.Push(L, reward);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInDungeonTask(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInDungeonTask();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInDungeonTaskInstance(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInDungeonTaskInstance();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDungeonTaskId(IntPtr L)
	{
		try
		{
			int currentDungeonTaskId = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentDungeonTaskId();
			LuaRef.xlua_pushinteger(L, currentDungeonTaskId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestDungeonTaskTraceRefresh(IntPtr L)
	{
		try
		{
			((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RequestDungeonTaskTraceRefresh();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDungeonPlayingManager(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IDungeonPlayingManager dungeonPlayingManager = ((DungeonManager)objectTranslator.FastGetCSObj(L, 1)).GetDungeonPlayingManager();
			objectTranslator.PushAny(L, dungeonPlayingManager);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnsureEnemyGroupBattleWaveComponent(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool waveMode = LuaRef.lua_toboolean(L, 2);
			dungeonManager.EnsureEnemyGroupBattleWaveComponent(waveMode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldVisibleByTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> tags = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool visible = LuaRef.lua_toboolean(L, 3);
			bool value = dungeonManager.SetWorldVisibleByTag(tags, visible);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetServerDungeonInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ServerDungeonInfo serverDungeonInfo = ((DungeonManager)objectTranslator.FastGetCSObj(L, 1)).GetServerDungeonInfo();
			objectTranslator.Push(L, serverDungeonInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorldObject(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int objId = LuaRef.xlua_tointeger(L, 2);
			bool value = dungeonManager.CreateWorldObject(objId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorldObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> objIds = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool value = dungeonManager.CreateWorldObjects(objIds);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateBlackboardValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			VarList blackboardValue = (VarList)objectTranslator.GetObject(L, 2, typeof(VarList));
			dungeonManager.UpdateBlackboardValue(blackboardValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsLoadScene(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isLoadScene = LuaRef.lua_toboolean(L, 2);
			dungeonManager.SetIsLoadScene(isLoadScene);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Start(IntPtr L)
	{
		try
		{
			((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Start();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterScene(IntPtr L)
	{
		try
		{
			((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Stop(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
				dungeonManager.Stop();
				return 0;
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int worldId = LuaRef.xlua_tointeger(L, 2);
					dungeonManager.Stop(worldId);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Dungeon.DungeonManager.Stop!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetServerInfoSyncLuaCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			LuaFunction serverInfoSyncLuaCallback = (LuaFunction)objectTranslator.GetObject(L, 2, typeof(LuaFunction));
			dungeonManager.SetServerInfoSyncLuaCallback(serverInfoSyncLuaCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshInstanceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			InstanceInfo info = (InstanceInfo)objectTranslator.GetObject(L, 2, typeof(InstanceInfo));
			dungeonManager.RefreshInstanceInfo(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ServerInfoSync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			CampaignInfo info = (CampaignInfo)objectTranslator.GetObject(L, 2, typeof(CampaignInfo));
			bool value = dungeonManager.ServerInfoSync(info);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FilterWorldObjectToTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> tag = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			List<int> objIds = (List<int>)objectTranslator.GetObject(L, 3, typeof(List<int>));
			bool value = dungeonManager.FilterWorldObjectToTag(tag, ref objIds);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, objIds);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllWorldObjectIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> objIds = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool allWorldObjectIds = dungeonManager.GetAllWorldObjectIds(ref objIds);
			LuaRef.lua_pushboolean(L, allWorldObjectIds);
			objectTranslator.Push(L, objIds);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDungeonPlayingStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CampaignSceneStatusType currentDungeonPlayingStatus = ((DungeonManager)objectTranslator.FastGetCSObj(L, 1)).GetCurrentDungeonPlayingStatus();
			objectTranslator.Push(L, currentDungeonPlayingStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentDungeonStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CampaignStatusType currentDungeonStatus = ((DungeonManager)objectTranslator.FastGetCSObj(L, 1)).GetCurrentDungeonStatus();
			objectTranslator.Push(L, currentDungeonStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorldMapByTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> tags = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			bool value = dungeonManager.CreateWorldMapByTag(tags);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshWorldObjectStatus(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int objId = LuaRef.xlua_tointeger(L, 2);
			bool value = dungeonManager.RefreshWorldObjectStatus(objId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsLastPlaying(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsLastPlaying();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxPlayingCount(IntPtr L)
	{
		try
		{
			int maxPlayingCount = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxPlayingCount();
			LuaRef.xlua_pushinteger(L, maxPlayingCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentPlayingIndex(IntPtr L)
	{
		try
		{
			int currentPlayingIndex = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentPlayingIndex();
			LuaRef.xlua_pushinteger(L, currentPlayingIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDungeonInstanceId(IntPtr L)
	{
		try
		{
			int dungeonInstanceId = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDungeonInstanceId();
			LuaRef.xlua_pushinteger(L, dungeonInstanceId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshReconnect(IntPtr L)
	{
		try
		{
			((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRefreshReconnect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDungeonInstanceInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			int dungeonId = LuaRef.xlua_tointeger(L, 2);
			InstanceInfo dungeonInstanceInfo = dungeonManager.GetDungeonInstanceInfo(dungeonId);
			objectTranslator.Push(L, dungeonInstanceInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsInTeaching(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsInTeaching();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsDungeonScene(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsDungeonScene();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsStaminaChestReceive(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsStaminaChestReceive();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsReward(IntPtr L)
	{
		try
		{
			bool value = ((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckIsReward();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitDungeon(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isProactive = LuaRef.lua_toboolean(L, 2);
			dungeonManager.ExitDungeon(isProactive);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EscExitDungeon(IntPtr L)
	{
		try
		{
			((DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EscExitDungeon();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqExitDungeon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				dungeonManager.ReqExitDungeon(callback);
				return 0;
			}
			if (num == 1)
			{
				dungeonManager.ReqExitDungeon();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Dungeon.DungeonManager.ReqExitDungeon!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDungeon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonManager dungeonManager = (DungeonManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				int groupId = LuaRef.xlua_tointeger(L, 2);
				int difficulty = LuaRef.xlua_tointeger(L, 3);
				Action callback = objectTranslator.GetDelegate<Action>(L, 4);
				dungeonManager.CreateDungeon(groupId, difficulty, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int groupId2 = LuaRef.xlua_tointeger(L, 2);
				int difficulty2 = LuaRef.xlua_tointeger(L, 3);
				dungeonManager.CreateDungeon(groupId2, difficulty2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Dungeon.DungeonManager.CreateDungeon!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DungeonID(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dungeonManager.DungeonID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GetIsReqExitDungeon(IntPtr L)
	{
		try
		{
			DungeonManager dungeonManager = (DungeonManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, dungeonManager.GetIsReqExitDungeon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

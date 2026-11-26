using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePlayerManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 38, 8, 0);
		Utils.RegisterFunc(L, -3, "GetOtherPlayerData", _m_GetOtherPlayerData);
		Utils.RegisterFunc(L, -3, "GetPlayerData", _m_GetPlayerData);
		Utils.RegisterFunc(L, -3, "EncodePlayerId", _m_EncodePlayerId);
		Utils.RegisterFunc(L, -3, "DecodeDisplayPlayerId", _m_DecodeDisplayPlayerId);
		Utils.RegisterFunc(L, -3, "CreateMyPlayer", _m_CreateMyPlayer);
		Utils.RegisterFunc(L, -3, "TriggerEvent", _m_TriggerEvent);
		Utils.RegisterFunc(L, -3, "SyncMapViewOtherPlayerInfo", _m_SyncMapViewOtherPlayerInfo);
		Utils.RegisterFunc(L, -3, "RefreshOtherPlayerLod", _m_RefreshOtherPlayerLod);
		Utils.RegisterFunc(L, -3, "SyncMyPlayerMoveOnEnterScene", _m_SyncMyPlayerMoveOnEnterScene);
		Utils.RegisterFunc(L, -3, "SyncCampaignPing", _m_SyncCampaignPing);
		Utils.RegisterFunc(L, -3, "GetCampaignPing", _m_GetCampaignPing);
		Utils.RegisterFunc(L, -3, "TryGetCampaignPing", _m_TryGetCampaignPing);
		Utils.RegisterFunc(L, -3, "ClearCampaignPing", _m_ClearCampaignPing);
		Utils.RegisterFunc(L, -3, "SetActivityNameHudEnabled", _m_SetActivityNameHudEnabled);
		Utils.RegisterFunc(L, -3, "ReqChangePlayerStatus", _m_ReqChangePlayerStatus);
		Utils.RegisterFunc(L, -3, "ReqChangePlayerExtraStatus", _m_ReqChangePlayerExtraStatus);
		Utils.RegisterFunc(L, -3, "ReqWorldMapPlayerMountStatus", _m_ReqWorldMapPlayerMountStatus);
		Utils.RegisterFunc(L, -3, "ReqChangePlayerName", _m_ReqChangePlayerName);
		Utils.RegisterFunc(L, -3, "ReqChangePlayerSign", _m_ReqChangePlayerSign);
		Utils.RegisterFunc(L, -3, "ReqChangeDisplayHero", _m_ReqChangeDisplayHero);
		Utils.RegisterFunc(L, -3, "ReqStartKiBoTransform", _m_ReqStartKiBoTransform);
		Utils.RegisterFunc(L, -3, "ReqEndKiBoTransform", _m_ReqEndKiBoTransform);
		Utils.RegisterFunc(L, -3, "OnPlayerSwitchHeroFinish", _m_OnPlayerSwitchHeroFinish);
		Utils.RegisterFunc(L, -3, "OnPlayerSwitchPetFinish", _m_OnPlayerSwitchPetFinish);
		Utils.RegisterFunc(L, -3, "ReqBuyStamina", _m_ReqBuyStamina);
		Utils.RegisterFunc(L, -3, "ReqSyncStamina", _m_ReqSyncStamina);
		Utils.RegisterFunc(L, -3, "RemovePlayerAdapter", _m_RemovePlayerAdapter);
		Utils.RegisterFunc(L, -3, "CreatePlayerAdapter", _m_CreatePlayerAdapter);
		Utils.RegisterFunc(L, -3, "PlayerAppear", _m_PlayerAppear);
		Utils.RegisterFunc(L, -3, "PlayerDisappear", _m_PlayerDisappear);
		Utils.RegisterFunc(L, -3, "OnMultiPlayerVisibleCountChange", _m_OnMultiPlayerVisibleCountChange);
		Utils.RegisterFunc(L, -3, "RefreshOtherPlayerPetModelBySetting", _m_RefreshOtherPlayerPetModelBySetting);
		Utils.RegisterFunc(L, -3, "RefreshOtherPlayerPos", _m_RefreshOtherPlayerPos);
		Utils.RegisterFunc(L, -3, "TryCreateOtherPlayerUnit", _m_TryCreateOtherPlayerUnit);
		Utils.RegisterFunc(L, -3, "DisposeOtherPlayerUnit", _m_DisposeOtherPlayerUnit);
		Utils.RegisterFunc(L, -3, "DisposeAllPlayerUnit", _m_DisposeAllPlayerUnit);
		Utils.RegisterFunc(L, -3, "FadeOutAllOtherPlayer", _m_FadeOutAllOtherPlayer);
		Utils.RegisterFunc(L, -3, "GetPlayerUnit", _m_GetPlayerUnit);
		Utils.RegisterFunc(L, -2, "myPlayerId", _g_get_myPlayerId);
		Utils.RegisterFunc(L, -2, "myDisplayPlayerId", _g_get_myDisplayPlayerId);
		Utils.RegisterFunc(L, -2, "myPlayerData", _g_get_myPlayerData);
		Utils.RegisterFunc(L, -2, "playerDataCenter", _g_get_playerDataCenter);
		Utils.RegisterFunc(L, -2, "myPlayerUnit", _g_get_myPlayerUnit);
		Utils.RegisterFunc(L, -2, "myPlayerUnitAdapter", _g_get_myPlayerUnitAdapter);
		Utils.RegisterFunc(L, -2, "IsActivityNameHudEnabled", _g_get_IsActivityNameHudEnabled);
		Utils.RegisterFunc(L, -2, "otherPlayerUnits", _g_get_otherPlayerUnits);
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
				PlayerManager o = new PlayerManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOtherPlayerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			OtherPlayerData otherPlayerData = playerManager.GetOtherPlayerData(playerId);
			objectTranslator.Push(L, otherPlayerData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			AzurPlayerData playerData = playerManager.GetPlayerData(playerId);
			objectTranslator.Push(L, playerData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EncodePlayerId(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			ulong n = playerManager.EncodePlayerId(playerId);
			LuaRef.lua_pushuint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecodeDisplayPlayerId(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong displayPlayerId = LuaRef.lua_touint64(L, 2);
			uint value = playerManager.DecodeDisplayPlayerId(displayPlayerId);
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMyPlayer(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreateMyPlayer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && objectTranslator.Assignable<EPlayerInternalEvent>(L, 3) && objectTranslator.Assignable<VarList>(L, 4))
			{
				long playerId = LuaRef.lua_toint64(L, 2);
				objectTranslator.Get(L, 3, out EPlayerInternalEvent v);
				VarList value = (VarList)objectTranslator.GetObject(L, 4, typeof(VarList));
				bool value2 = playerManager.TriggerEvent(playerId, v, value);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && objectTranslator.Assignable<EPlayerInternalEvent>(L, 3))
			{
				long playerId2 = LuaRef.lua_toint64(L, 2);
				objectTranslator.Get(L, 3, out EPlayerInternalEvent v2);
				bool value3 = playerManager.TriggerEvent(playerId2, v2);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerManager.TriggerEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMapViewOtherPlayerInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			MapViewOtherPlayerInfo info = (MapViewOtherPlayerInfo)objectTranslator.GetObject(L, 2, typeof(MapViewOtherPlayerInfo));
			playerManager.SyncMapViewOtherPlayerInfo(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshOtherPlayerLod(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshOtherPlayerLod();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMyPlayerMoveOnEnterScene(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			WorldMapNotify notifyData = (WorldMapNotify)objectTranslator.GetObject(L, 2, typeof(WorldMapNotify));
			playerManager.SyncMyPlayerMoveOnEnterScene(notifyData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncCampaignPing(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			CampaignPingSync sync = (CampaignPingSync)objectTranslator.GetObject(L, 2, typeof(CampaignPingSync));
			playerManager.SyncCampaignPing(sync);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCampaignPing(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			uint campaignPing = playerManager.GetCampaignPing(playerId);
			LuaRef.xlua_pushuint(L, campaignPing);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetCampaignPing(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			bool value = playerManager.TryGetCampaignPing(playerId, out var ping);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.xlua_pushuint(L, ping);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCampaignPing(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearCampaignPing();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActivityNameHudEnabled(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool activityNameHudEnabled = LuaRef.lua_toboolean(L, 2);
			playerManager.SetActivityNameHudEnabled(activityNameHudEnabled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangePlayerStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<WorldMapPlayerStatusType>(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out WorldMapPlayerStatusType v);
				ulong arg = LuaRef.lua_touint64(L, 3);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				bool doRecord = LuaRef.lua_toboolean(L, 5);
				playerManager.ReqChangePlayerStatus(v, arg, callback, doRecord);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<WorldMapPlayerStatusType>(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				objectTranslator.Get(L, 2, out WorldMapPlayerStatusType v2);
				ulong arg2 = LuaRef.lua_touint64(L, 3);
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				playerManager.ReqChangePlayerStatus(v2, arg2, callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerManager.ReqChangePlayerStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangePlayerExtraStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerStatusType v);
			ulong arg = LuaRef.lua_touint64(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			playerManager.ReqChangePlayerExtraStatus(v, arg, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqWorldMapPlayerMountStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<int, object>>(L, 3))
			{
				int state = LuaRef.xlua_tointeger(L, 2);
				Action<int, object> callback = objectTranslator.GetDelegate<Action<int, object>>(L, 3);
				playerManager.ReqWorldMapPlayerMountStatus(state, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				int state2 = LuaRef.xlua_tointeger(L, 2);
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				playerManager.ReqWorldMapPlayerMountStatus(state2, callback2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int state3 = LuaRef.xlua_tointeger(L, 2);
				playerManager.ReqWorldMapPlayerMountStatus(state3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerManager.ReqWorldMapPlayerMountStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangePlayerName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			playerManager.ReqChangePlayerName(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangePlayerSign(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			string sign = Lua.lua_tostring(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			playerManager.ReqChangePlayerSign(sign, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeDisplayHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			LuaTable heroList = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			playerManager.ReqChangeDisplayHero(heroList, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqStartKiBoTransform(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				uint configId = LuaRef.xlua_touint(L, 2);
				bool useServerHpLogic = LuaRef.lua_toboolean(L, 3);
				bool value = playerManager.ReqStartKiBoTransform(configId, useServerHpLogic);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint configId2 = LuaRef.xlua_touint(L, 2);
				bool value2 = playerManager.ReqStartKiBoTransform(configId2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerManager.ReqStartKiBoTransform!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEndKiBoTransform(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqEndKiBoTransform();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayerSwitchHeroFinish(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong uuid = LuaRef.lua_touint64(L, 2);
			playerManager.OnPlayerSwitchHeroFinish(uuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlayerSwitchPetFinish(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong uuid = LuaRef.lua_touint64(L, 2);
			bool isEnter = LuaRef.lua_toboolean(L, 3);
			playerManager.OnPlayerSwitchPetFinish(uuid, isEnter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqBuyStamina(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
			playerManager.ReqBuyStamina(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSyncStamina(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
			playerManager.ReqSyncStamina(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayerAdapter(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemovePlayerAdapter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayerAdapter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EWorldType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EWorldType val);
				playerManager.CreatePlayerAdapter(val);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ESimulateType>(L, 2))
			{
				objectTranslator.Get(L, 2, out ESimulateType v);
				playerManager.CreatePlayerAdapter(v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerManager.CreatePlayerAdapter!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayerAppear(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			OtherPlayerData data = (OtherPlayerData)objectTranslator.GetObject(L, 3, typeof(OtherPlayerData));
			playerManager.PlayerAppear(playerId, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayerDisappear(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			playerManager.PlayerDisappear(playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnMultiPlayerVisibleCountChange(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnMultiPlayerVisibleCountChange();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshOtherPlayerPetModelBySetting(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshOtherPlayerPetModelBySetting();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshOtherPlayerPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			ulong entityUUID = LuaRef.lua_touint64(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			playerManager.RefreshOtherPlayerPos(entityUUID, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryCreateOtherPlayerUnit(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			bool value = playerManager.TryCreateOtherPlayerUnit(playerId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeOtherPlayerUnit(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			playerManager.DisposeOtherPlayerUnit(playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeAllPlayerUnit(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeAllPlayerUnit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FadeOutAllOtherPlayer(IntPtr L)
	{
		try
		{
			((PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FadeOutAllOtherPlayer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			long playerId = LuaRef.lua_toint64(L, 2);
			PlayerUnit playerUnit = playerManager.GetPlayerUnit(playerId);
			objectTranslator.Push(L, playerUnit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_myPlayerId(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, playerManager.myPlayerId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_myDisplayPlayerId(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, playerManager.myDisplayPlayerId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_myPlayerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerManager.myPlayerData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerDataCenter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerManager.playerDataCenter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_myPlayerUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerManager.myPlayerUnit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_myPlayerUnitAdapter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerManager.myPlayerUnitAdapter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsActivityNameHudEnabled(IntPtr L)
	{
		try
		{
			PlayerManager playerManager = (PlayerManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerManager.IsActivityNameHudEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_otherPlayerUnits(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerManager playerManager = (PlayerManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, playerManager.otherPlayerUnits);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}

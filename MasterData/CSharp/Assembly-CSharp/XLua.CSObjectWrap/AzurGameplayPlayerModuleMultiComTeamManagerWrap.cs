using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleMultiComTeamManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MultiComTeamManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 62, 2, 1);
		Utils.RegisterFunc(L, -3, "TryGetMultiDataByPosition", _m_TryGetMultiDataByPosition);
		Utils.RegisterFunc(L, -3, "TryGetMultiDataByPlayerId", _m_TryGetMultiDataByPlayerId);
		Utils.RegisterFunc(L, -3, "TryGetSelfDataByPlayerId", _m_TryGetSelfDataByPlayerId);
		Utils.RegisterFunc(L, -3, "GetAllTeamData", _m_GetAllTeamData);
		Utils.RegisterFunc(L, -3, "GetCurrentTeamCount", _m_GetCurrentTeamCount);
		Utils.RegisterFunc(L, -3, "GetIsPlayerInNestTeam", _m_GetIsPlayerInNestTeam);
		Utils.RegisterFunc(L, -3, "GetPlayerGetLikeNumber", _m_GetPlayerGetLikeNumber);
		Utils.RegisterFunc(L, -3, "GetCurrentTeamId", _m_GetCurrentTeamId);
		Utils.RegisterFunc(L, -3, "GetTeamType", _m_GetTeamType);
		Utils.RegisterFunc(L, -3, "ClearEndData", _m_ClearEndData);
		Utils.RegisterFunc(L, -3, "TrySetupPetDuelSuccess", _m_TrySetupPetDuelSuccess);
		Utils.RegisterFunc(L, -3, "BlockAcceptInviteByTimeline", _m_BlockAcceptInviteByTimeline);
		Utils.RegisterFunc(L, -3, "IsBlockAcceptInvite", _m_IsBlockAcceptInvite);
		Utils.RegisterFunc(L, -3, "ReqEnterSingleMaterialDungeon", _m_ReqEnterSingleMaterialDungeon);
		Utils.RegisterFunc(L, -3, "ReqEnterLevel", _m_ReqEnterLevel);
		Utils.RegisterFunc(L, -3, "ReqCreateTeam", _m_ReqCreateTeam);
		Utils.RegisterFunc(L, -3, "ReqCreateNestTeam", _m_ReqCreateNestTeam);
		Utils.RegisterFunc(L, -3, "SyncUpdateTeam", _m_SyncUpdateTeam);
		Utils.RegisterFunc(L, -3, "ReqExitTeam", _m_ReqExitTeam);
		Utils.RegisterFunc(L, -3, "SyncDimMissTeam", _m_SyncDimMissTeam);
		Utils.RegisterFunc(L, -3, "SyncExitTeam", _m_SyncExitTeam);
		Utils.RegisterFunc(L, -3, "ReqKickOutPlayer", _m_ReqKickOutPlayer);
		Utils.RegisterFunc(L, -3, "SyncKickOutPlayer", _m_SyncKickOutPlayer);
		Utils.RegisterFunc(L, -3, "ReqInvitePlayer", _m_ReqInvitePlayer);
		Utils.RegisterFunc(L, -3, "ReqInviteNestPlayer", _m_ReqInviteNestPlayer);
		Utils.RegisterFunc(L, -3, "SyncTeamInvite", _m_SyncTeamInvite);
		Utils.RegisterFunc(L, -3, "ReqAcceptInvitePlayer", _m_ReqAcceptInvitePlayer);
		Utils.RegisterFunc(L, -3, "ReqPushTeamWorld", _m_ReqPushTeamWorld);
		Utils.RegisterFunc(L, -3, "ReqEnterTeam", _m_ReqEnterTeam);
		Utils.RegisterFunc(L, -3, "NtfEnterTeam", _m_NtfEnterTeam);
		Utils.RegisterFunc(L, -3, "ReqApproveEnterTeam", _m_ReqApproveEnterTeam);
		Utils.RegisterFunc(L, -3, "ReqTeamNumberReady", _m_ReqTeamNumberReady);
		Utils.RegisterFunc(L, -3, "SyncTeamNumberReady", _m_SyncTeamNumberReady);
		Utils.RegisterFunc(L, -3, "ReqChangeNumberReady", _m_ReqChangeNumberReady);
		Utils.RegisterFunc(L, -3, "RspChangNumberReady", _m_RspChangNumberReady);
		Utils.RegisterFunc(L, -3, "SyncSettlementData", _m_SyncSettlementData);
		Utils.RegisterFunc(L, -3, "ReqNestTeamLimitSetting", _m_ReqNestTeamLimitSetting);
		Utils.RegisterFunc(L, -3, "ReqAddLike", _m_ReqAddLike);
		Utils.RegisterFunc(L, -3, "NtfTeamLoading", _m_NtfTeamLoading);
		Utils.RegisterFunc(L, -3, "NtfCreateTeamFailed", _m_NtfCreateTeamFailed);
		Utils.RegisterFunc(L, -3, "CanShowMultipleTeamInvite", _m_CanShowMultipleTeamInvite);
		Utils.RegisterFunc(L, -3, "GetMultipleTeamLevelLimit", _m_GetMultipleTeamLevelLimit);
		Utils.RegisterFunc(L, -3, "TryOpenPageMultipleTeam", _m_TryOpenPageMultipleTeam);
		Utils.RegisterFunc(L, -3, "TryOpenPageMultipleWeekly", _m_TryOpenPageMultipleWeekly);
		Utils.RegisterFunc(L, -3, "TryOpenPageMultipleCrisiscrusade", _m_TryOpenPageMultipleCrisiscrusade);
		Utils.RegisterFunc(L, -3, "SetCheckFirstOpenPage", _m_SetCheckFirstOpenPage);
		Utils.RegisterFunc(L, -3, "SetLocalMultipleTeamSetting", _m_SetLocalMultipleTeamSetting);
		Utils.RegisterFunc(L, -3, "ReqUpdateTeamSetting", _m_ReqUpdateTeamSetting);
		Utils.RegisterFunc(L, -3, "CheckDungeonMaterialUnlock", _m_CheckDungeonMaterialUnlock);
		Utils.RegisterFunc(L, -3, "CheckDungeonWeeklyUnlock", _m_CheckDungeonWeeklyUnlock);
		Utils.RegisterFunc(L, -3, "req_ApplyEnterTeam", _m_req_ApplyEnterTeam);
		Utils.RegisterFunc(L, -3, "ParseDungeonMaterialConfig", _m_ParseDungeonMaterialConfig);
		Utils.RegisterFunc(L, -3, "PreloadMultipleTeamScene", _m_PreloadMultipleTeamScene);
		Utils.RegisterFunc(L, -3, "CancelPreloadMultipleTeamScene", _m_CancelPreloadMultipleTeamScene);
		Utils.RegisterFunc(L, -3, "OpenDungeonMaterialMultipleTeamPage", _m_OpenDungeonMaterialMultipleTeamPage);
		Utils.RegisterFunc(L, -3, "OpenDungeonMaterialChangeLevelPage", _m_OpenDungeonMaterialChangeLevelPage);
		Utils.RegisterFunc(L, -3, "CheckCanChangeLevel", _m_CheckCanChangeLevel);
		Utils.RegisterFunc(L, -3, "ParseDungeonWeeklyConfig", _m_ParseDungeonWeeklyConfig);
		Utils.RegisterFunc(L, -3, "OpenDungeonWeeklyChangeLevelPage", _m_OpenDungeonWeeklyChangeLevelPage);
		Utils.RegisterFunc(L, -3, "ParseDungeonCrisiscrusadeConfig", _m_ParseDungeonCrisiscrusadeConfig);
		Utils.RegisterFunc(L, -3, "OpenDungeonCrisiscrusadeMultipleTeamPage", _m_OpenDungeonCrisiscrusadeMultipleTeamPage);
		Utils.RegisterFunc(L, -3, "OpenDungeonCrisiscrusadeChangeLevelPage", _m_OpenDungeonCrisiscrusadeChangeLevelPage);
		Utils.RegisterFunc(L, -2, "InTransfer", _g_get_InTransfer);
		Utils.RegisterFunc(L, -2, "m_MultiFlyMsgLimit", _g_get_m_MultiFlyMsgLimit);
		Utils.RegisterFunc(L, -1, "m_MultiFlyMsgLimit", _s_set_m_MultiFlyMsgLimit);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "NEST_GUIDE_SITE", 3);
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
				MultiComTeamManager o = new MultiComTeamManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MultiComTeamManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetMultiDataByPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMultiTeamType val);
			bool value = multiComTeamManager.TryGetMultiDataByPosition(position: LuaRef.xlua_tointeger(L, 3), teamType: val, data: out var data);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, data);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetMultiDataByPlayerId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMultiTeamType val);
			bool value = multiComTeamManager.TryGetMultiDataByPlayerId(playerId: LuaRef.lua_touint64(L, 3), teamType: val, data: out var data);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, data);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetSelfDataByPlayerId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMultiTeamType val);
			bool value = multiComTeamManager.TryGetSelfDataByPlayerId(val, out var data);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, data);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTeamData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMultiTeamType val);
			List<MultTeamNumData> dataList = (List<MultTeamNumData>)objectTranslator.GetObject(L, 3, typeof(List<MultTeamNumData>));
			multiComTeamManager.GetAllTeamData(val, ref dataList);
			objectTranslator.Push(L, dataList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentTeamCount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMultiTeamType val);
			int currentTeamCount = multiComTeamManager.GetCurrentTeamCount(val);
			LuaRef.xlua_pushinteger(L, currentTeamCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsPlayerInNestTeam(IntPtr L)
	{
		try
		{
			bool isPlayerInNestTeam = ((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsPlayerInNestTeam();
			LuaRef.lua_pushboolean(L, isPlayerInNestTeam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerGetLikeNumber(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			int playerGetLikeNumber = multiComTeamManager.GetPlayerGetLikeNumber(playerId);
			LuaRef.xlua_pushinteger(L, playerGetLikeNumber);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentTeamId(IntPtr L)
	{
		try
		{
			int currentTeamId = ((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentTeamId();
			LuaRef.xlua_pushinteger(L, currentTeamId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTeamType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EMultiTeamType teamType = ((MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1)).GetTeamType();
			objectTranslator.PushLensGameplayUIEMultiTeamType(L, teamType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearEndData(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEndData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetupPetDuelSuccess(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TrySetupPetDuelSuccess();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BlockAcceptInviteByTimeline(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool block = LuaRef.lua_toboolean(L, 2);
			multiComTeamManager.BlockAcceptInviteByTimeline(block);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBlockAcceptInvite(IntPtr L)
	{
		try
		{
			bool value = ((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsBlockAcceptInvite();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterSingleMaterialDungeon(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dungeonId = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.ReqEnterSingleMaterialDungeon(dungeonId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMultiTeamType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int levelId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EMultiTeamType val);
				int siteId = LuaRef.xlua_tointeger(L, 4);
				multiComTeamManager.ReqEnterLevel(levelId, val, siteId);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMultiTeamType>(L, 3))
			{
				int levelId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EMultiTeamType val2);
				multiComTeamManager.ReqEnterLevel(levelId2, val2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int levelId3 = LuaRef.xlua_tointeger(L, 2);
				multiComTeamManager.ReqEnterLevel(levelId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MultiComTeamManager.ReqEnterLevel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqCreateTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMultiTeamType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int levelId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EMultiTeamType val);
				int siteId = LuaRef.xlua_tointeger(L, 4);
				multiComTeamManager.ReqCreateTeam(levelId, val, siteId);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMultiTeamType>(L, 3))
			{
				int levelId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EMultiTeamType val2);
				multiComTeamManager.ReqCreateTeam(levelId2, val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MultiComTeamManager.ReqCreateTeam!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqCreateNestTeam(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int levelId = LuaRef.xlua_tointeger(L, 2);
				int siteId = LuaRef.xlua_tointeger(L, 3);
				multiComTeamManager.ReqCreateNestTeam(levelId, siteId);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int levelId2 = LuaRef.xlua_tointeger(L, 2);
				multiComTeamManager.ReqCreateNestTeam(levelId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MultiComTeamManager.ReqCreateNestTeam!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncUpdateTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			CSSyncMatchTeamData sync = (CSSyncMatchTeamData)objectTranslator.GetObject(L, 2, typeof(CSSyncMatchTeamData));
			multiComTeamManager.SyncUpdateTeam(sync);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqExitTeam(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isDisbandTeam = LuaRef.lua_toboolean(L, 2);
			multiComTeamManager.ReqExitTeam(isDisbandTeam);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncDimMissTeam(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SyncDimMissTeam();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncExitTeam(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			ulong newCaptain = LuaRef.lua_touint64(L, 3);
			multiComTeamManager.SyncExitTeam(playerId, newCaptain);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqKickOutPlayer(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			multiComTeamManager.ReqKickOutPlayer(playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncKickOutPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			CSUint32 rsp = (CSUint32)objectTranslator.GetObject(L, 3, typeof(CSUint32));
			multiComTeamManager.SyncKickOutPlayer(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqInvitePlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			int position = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out EMultiTeamType val);
			multiComTeamManager.ReqInvitePlayer(playerId, position, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqInviteNestPlayer(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			int position = LuaRef.xlua_tointeger(L, 3);
			multiComTeamManager.ReqInviteNestPlayer(playerId, position);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncTeamInvite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			CSSyncInviteData rsp = (CSSyncInviteData)objectTranslator.GetObject(L, 3, typeof(CSSyncInviteData));
			multiComTeamManager.SyncTeamInvite(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqAcceptInvitePlayer(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong teamId = LuaRef.lua_touint64(L, 2);
			bool isAccepted = LuaRef.lua_toboolean(L, 3);
			multiComTeamManager.ReqAcceptInvitePlayer(teamId, isAccepted);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqPushTeamWorld(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			int teamId = LuaRef.xlua_tointeger(L, 3);
			string playerName = Lua.lua_tostring(L, 4);
			objectTranslator.Get(L, 5, out EMultiTeamType val);
			multiComTeamManager.ReqPushTeamWorld(levelId, teamId, playerName, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int teamId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out MultiTeamApplySrc val);
			multiComTeamManager.ReqEnterTeam(teamId, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NtfEnterTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int errorCode = LuaRef.xlua_tointeger(L, 2);
			ApplyEnterTeamNtf rsp = (ApplyEnterTeamNtf)objectTranslator.GetObject(L, 3, typeof(ApplyEnterTeamNtf));
			multiComTeamManager.NtfEnterTeam(errorCode, rsp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqApproveEnterTeam(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			multiComTeamManager.ReqApproveEnterTeam(playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqTeamNumberReady(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqTeamNumberReady();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncTeamNumberReady(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SyncTeamNumberReady();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeNumberReady(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ready = LuaRef.lua_toboolean(L, 2);
			multiComTeamManager.ReqChangeNumberReady(ready);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RspChangNumberReady(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			bool ready = LuaRef.lua_toboolean(L, 3);
			multiComTeamManager.RspChangNumberReady(playerId, ready);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncSettlementData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			SCTeamPlayerSettlementInfo sync = (SCTeamPlayerSettlementInfo)objectTranslator.GetObject(L, 2, typeof(SCTeamPlayerSettlementInfo));
			multiComTeamManager.SyncSettlementData(sync);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqNestTeamLimitSetting(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int src = LuaRef.xlua_tointeger(L, 2);
			int level = LuaRef.xlua_tointeger(L, 3);
			multiComTeamManager.ReqNestTeamLimitSetting(src, level);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqAddLike(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong playerId = LuaRef.lua_touint64(L, 2);
			multiComTeamManager.ReqAddLike(playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NtfTeamLoading(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint sceneTypeId = LuaRef.xlua_touint(L, 2);
			ulong teamId = LuaRef.lua_touint64(L, 3);
			multiComTeamManager.NtfTeamLoading(sceneTypeId, teamId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NtfCreateTeamFailed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			CSMultiCampaignStart info = (CSMultiCampaignStart)objectTranslator.GetObject(L, 2, typeof(CSMultiCampaignStart));
			multiComTeamManager.NtfCreateTeamFailed(info);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanShowMultipleTeamInvite(IntPtr L)
	{
		try
		{
			bool value = ((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanShowMultipleTeamInvite();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMultipleTeamLevelLimit(IntPtr L)
	{
		try
		{
			int multipleTeamLevelLimit = ((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMultipleTeamLevelLimit();
			LuaRef.xlua_pushinteger(L, multipleTeamLevelLimit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenPageMultipleTeam(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dungeonId = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.TryOpenPageMultipleTeam(dungeonId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenPageMultipleWeekly(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dungeonId = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.TryOpenPageMultipleWeekly(dungeonId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryOpenPageMultipleCrisiscrusade(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int crisiscrusadeId = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.TryOpenPageMultipleCrisiscrusade(crisiscrusadeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCheckFirstOpenPage(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCheckFirstOpenPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLocalMultipleTeamSetting(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int localMultipleTeamSetting = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.SetLocalMultipleTeamSetting(localMultipleTeamSetting);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUpdateTeamSetting(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				long teamId = LuaRef.lua_toint64(L, 2);
				int levelLimit = LuaRef.xlua_tointeger(L, 3);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				multiComTeamManager.ReqUpdateTeamSetting(teamId, levelLimit, callback);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				long teamId2 = LuaRef.lua_toint64(L, 2);
				int levelLimit2 = LuaRef.xlua_tointeger(L, 3);
				multiComTeamManager.ReqUpdateTeamSetting(teamId2, levelLimit2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MultiComTeamManager.ReqUpdateTeamSetting!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckDungeonMaterialUnlock(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dungeonMaterialId = LuaRef.xlua_tointeger(L, 2);
			bool showTip = LuaRef.lua_toboolean(L, 3);
			bool value = multiComTeamManager.CheckDungeonMaterialUnlock(dungeonMaterialId, showTip);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckDungeonWeeklyUnlock(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dungeonWeeklyId = LuaRef.xlua_tointeger(L, 2);
			bool showTip = LuaRef.lua_toboolean(L, 3);
			bool value = multiComTeamManager.CheckDungeonWeeklyUnlock(dungeonWeeklyId, showTip);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_req_ApplyEnterTeam(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long teamId = LuaRef.lua_toint64(L, 2);
			int campType = LuaRef.xlua_tointeger(L, 3);
			int systemId = LuaRef.xlua_tointeger(L, 4);
			long worldInvite = LuaRef.lua_toint64(L, 5);
			multiComTeamManager.req_ApplyEnterTeam(teamId, campType, systemId, worldInvite);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseDungeonMaterialConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int dungeonMaterialId = LuaRef.xlua_tointeger(L, 2);
			PageMultipleTeamParams o = multiComTeamManager.ParseDungeonMaterialConfig(dungeonMaterialId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadMultipleTeamScene(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PreloadMultipleTeamScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelPreloadMultipleTeamScene(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CancelPreloadMultipleTeamScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenDungeonMaterialMultipleTeamPage(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dungeonMaterialId = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.OpenDungeonMaterialMultipleTeamPage(dungeonMaterialId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenDungeonMaterialChangeLevelPage(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OpenDungeonMaterialChangeLevelPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanChangeLevel(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int systemId = LuaRef.xlua_tointeger(L, 2);
			int levelId = LuaRef.xlua_tointeger(L, 3);
			bool value = multiComTeamManager.CheckCanChangeLevel(systemId, levelId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseDungeonWeeklyConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int dungeonWeeklyId = LuaRef.xlua_tointeger(L, 2);
			PageMultipleTeamParams o = multiComTeamManager.ParseDungeonWeeklyConfig(dungeonWeeklyId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenDungeonWeeklyChangeLevelPage(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OpenDungeonWeeklyChangeLevelPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseDungeonCrisiscrusadeConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			int crisiscrusadeId = LuaRef.xlua_tointeger(L, 2);
			PageMultipleTeamParams o = multiComTeamManager.ParseDungeonCrisiscrusadeConfig(crisiscrusadeId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenDungeonCrisiscrusadeMultipleTeamPage(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int crisiscrusadeId = LuaRef.xlua_tointeger(L, 2);
			multiComTeamManager.OpenDungeonCrisiscrusadeMultipleTeamPage(crisiscrusadeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenDungeonCrisiscrusadeChangeLevelPage(IntPtr L)
	{
		try
		{
			((MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OpenDungeonCrisiscrusadeChangeLevelPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InTransfer(IntPtr L)
	{
		try
		{
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, multiComTeamManager.InTransfer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_MultiFlyMsgLimit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultiComTeamManager multiComTeamManager = (MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, multiComTeamManager.m_MultiFlyMsgLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_MultiFlyMsgLimit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MultiComTeamManager)objectTranslator.FastGetCSObj(L, 1)).m_MultiFlyMsgLimit = (MultiFlyMsgLimit)objectTranslator.GetObject(L, 2, typeof(MultiFlyMsgLimit));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}

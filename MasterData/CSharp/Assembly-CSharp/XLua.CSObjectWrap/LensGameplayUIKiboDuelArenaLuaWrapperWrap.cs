using System;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIKiboDuelArenaLuaWrapperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(KiboDuelArenaLuaWrapper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 31, 0, 0);
		Utils.RegisterFunc(L, -4, "GetPetDuelArenaCurFormationInfo", _m_GetPetDuelArenaCurFormationInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetDuelArenaSlotFormationInfo", _m_GetPetDuelArenaSlotFormationInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetDuelArenaCurSlot", _m_GetPetDuelArenaCurSlot_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqEnterKiboArenaGame", _m_ReqEnterKiboArenaGame_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqStartMatchKiboArenaGamePvp", _m_ReqStartMatchKiboArenaGamePvp_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetDuelArenaPvpEnemyPlayerId", _m_GetPetDuelArenaPvpEnemyPlayerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsMatching", _m_GetIsMatching_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurMatchingArenaDungeonId", _m_GetCurMatchingArenaDungeonId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetDuelArenaPvpEnemyFormationInfo", _m_GetPetDuelArenaPvpEnemyFormationInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnAcceptKiboDuelInvite", _m_OnAcceptKiboDuelInvite_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCurKiboArenaMode", _m_SetCurKiboArenaMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurKiboArenaMode", _m_GetCurKiboArenaMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsPvpMode", _m_GetIsPvpMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqKiboArenaInvitePlayer", _m_ReqKiboArenaInvitePlayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqLeaveRoom", _m_ReqLeaveRoom_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqChangeMap", _m_ReqChangeMap_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqReplyMapChange", _m_ReqReplyMapChange_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqChangeUIStatus", _m_ReqChangeUIStatus_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCurIsRankMode", _m_SetCurIsRankMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurIsRankMode", _m_GetCurIsRankMode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHasRankReward", _m_GetHasRankReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckAndTipIsInMatchTime", _m_CheckAndTipIsInMatchTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckIsInSeason", _m_CheckIsInSeason_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckIsNewSeacon", _m_CheckIsNewSeacon_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerKiboArenaRank", _m_GetPlayerKiboArenaRank_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerRankIcon", _m_GetPlayerRankIcon_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerRankName", _m_GetPlayerRankName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEnemyRankIcon", _m_GetEnemyRankIcon_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEnemyRankName", _m_GetEnemyRankName_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqTeamV2Prepare", _m_ReqTeamV2Prepare_xlua_st_);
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
				KiboDuelArenaLuaWrapper o = new KiboDuelArenaLuaWrapper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.KiboDuelArenaLuaWrapper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetDuelArenaCurFormationInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaTable petDuelArenaCurFormationInfo = KiboDuelArenaLuaWrapper.GetPetDuelArenaCurFormationInfo();
			objectTranslator.Push(L, petDuelArenaCurFormationInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetDuelArenaSlotFormationInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaTable petDuelArenaSlotFormationInfo = KiboDuelArenaLuaWrapper.GetPetDuelArenaSlotFormationInfo(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, petDuelArenaSlotFormationInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetDuelArenaCurSlot_xlua_st_(IntPtr L)
	{
		try
		{
			int petDuelArenaCurSlot = KiboDuelArenaLuaWrapper.GetPetDuelArenaCurSlot();
			LuaRef.xlua_pushinteger(L, petDuelArenaCurSlot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterKiboArenaGame_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int dungeonId = LuaRef.xlua_tointeger(L, 1);
			Action callback = objectTranslator.GetDelegate<Action>(L, 2);
			KiboDuelArenaLuaWrapper.ReqEnterKiboArenaGame(dungeonId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqStartMatchKiboArenaGamePvp_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool isStart = LuaRef.lua_toboolean(L, 1);
			int dungeonId = LuaRef.xlua_tointeger(L, 2);
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			KiboDuelArenaLuaWrapper.ReqStartMatchKiboArenaGamePvp(isStart, dungeonId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetDuelArenaPvpEnemyPlayerId_xlua_st_(IntPtr L)
	{
		try
		{
			int petDuelArenaPvpEnemyPlayerId = KiboDuelArenaLuaWrapper.GetPetDuelArenaPvpEnemyPlayerId();
			LuaRef.xlua_pushinteger(L, petDuelArenaPvpEnemyPlayerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsMatching_xlua_st_(IntPtr L)
	{
		try
		{
			bool isMatching = KiboDuelArenaLuaWrapper.GetIsMatching();
			LuaRef.lua_pushboolean(L, isMatching);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurMatchingArenaDungeonId_xlua_st_(IntPtr L)
	{
		try
		{
			int curMatchingArenaDungeonId = KiboDuelArenaLuaWrapper.GetCurMatchingArenaDungeonId();
			LuaRef.xlua_pushinteger(L, curMatchingArenaDungeonId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetDuelArenaPvpEnemyFormationInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaTable petDuelArenaPvpEnemyFormationInfo = KiboDuelArenaLuaWrapper.GetPetDuelArenaPvpEnemyFormationInfo();
			objectTranslator.Push(L, petDuelArenaPvpEnemyFormationInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAcceptKiboDuelInvite_xlua_st_(IntPtr L)
	{
		try
		{
			int playerId = LuaRef.xlua_tointeger(L, 1);
			string playerName = Lua.lua_tostring(L, 2);
			KiboDuelArenaLuaWrapper.OnAcceptKiboDuelInvite(playerId, playerName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurKiboArenaMode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EKiboArenaMode v);
			KiboDuelArenaLuaWrapper.SetCurKiboArenaMode(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurKiboArenaMode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EKiboArenaMode curKiboArenaMode = KiboDuelArenaLuaWrapper.GetCurKiboArenaMode();
			objectTranslator.Push(L, curKiboArenaMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsPvpMode_xlua_st_(IntPtr L)
	{
		try
		{
			bool isPvpMode = KiboDuelArenaLuaWrapper.GetIsPvpMode();
			LuaRef.lua_pushboolean(L, isPvpMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqKiboArenaInvitePlayer_xlua_st_(IntPtr L)
	{
		try
		{
			int playerId = LuaRef.xlua_tointeger(L, 1);
			int dungeonId = LuaRef.xlua_tointeger(L, 2);
			KiboDuelArenaLuaWrapper.ReqKiboArenaInvitePlayer(playerId, dungeonId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqLeaveRoom_xlua_st_(IntPtr L)
	{
		try
		{
			KiboDuelArenaLuaWrapper.ReqLeaveRoom();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeMap_xlua_st_(IntPtr L)
	{
		try
		{
			int dungeonId = LuaRef.xlua_tointeger(L, 1);
			bool isCancel = LuaRef.lua_toboolean(L, 2);
			KiboDuelArenaLuaWrapper.ReqChangeMap(dungeonId, isCancel);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqReplyMapChange_xlua_st_(IntPtr L)
	{
		try
		{
			int dungeonId = LuaRef.xlua_tointeger(L, 1);
			bool accept = LuaRef.lua_toboolean(L, 2);
			KiboDuelArenaLuaWrapper.ReqReplyMapChange(dungeonId, accept);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeUIStatus_xlua_st_(IntPtr L)
	{
		try
		{
			int playerId = LuaRef.xlua_tointeger(L, 1);
			int status = LuaRef.xlua_tointeger(L, 2);
			KiboDuelArenaLuaWrapper.ReqChangeUIStatus(playerId, status);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurIsRankMode_xlua_st_(IntPtr L)
	{
		try
		{
			KiboDuelArenaLuaWrapper.SetCurIsRankMode(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurIsRankMode_xlua_st_(IntPtr L)
	{
		try
		{
			bool curIsRankMode = KiboDuelArenaLuaWrapper.GetCurIsRankMode();
			LuaRef.lua_pushboolean(L, curIsRankMode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHasRankReward_xlua_st_(IntPtr L)
	{
		try
		{
			bool hasRankReward = KiboDuelArenaLuaWrapper.GetHasRankReward();
			LuaRef.lua_pushboolean(L, hasRankReward);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckAndTipIsInMatchTime_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiboDuelArenaLuaWrapper.CheckAndTipIsInMatchTime();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsInSeason_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiboDuelArenaLuaWrapper.CheckIsInSeason();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsNewSeacon_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiboDuelArenaLuaWrapper.CheckIsNewSeacon();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerKiboArenaRank_xlua_st_(IntPtr L)
	{
		try
		{
			int playerKiboArenaRank = KiboDuelArenaLuaWrapper.GetPlayerKiboArenaRank();
			LuaRef.xlua_pushinteger(L, playerKiboArenaRank);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerRankIcon_xlua_st_(IntPtr L)
	{
		try
		{
			string playerRankIcon = KiboDuelArenaLuaWrapper.GetPlayerRankIcon(LuaRef.xlua_tointeger(L, 1));
			Lua.lua_pushstring(L, playerRankIcon);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerRankName_xlua_st_(IntPtr L)
	{
		try
		{
			string playerRankName = KiboDuelArenaLuaWrapper.GetPlayerRankName(LuaRef.xlua_tointeger(L, 1));
			Lua.lua_pushstring(L, playerRankName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnemyRankIcon_xlua_st_(IntPtr L)
	{
		try
		{
			string enemyRankIcon = KiboDuelArenaLuaWrapper.GetEnemyRankIcon();
			Lua.lua_pushstring(L, enemyRankIcon);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnemyRankName_xlua_st_(IntPtr L)
	{
		try
		{
			string enemyRankName = KiboDuelArenaLuaWrapper.GetEnemyRankName();
			Lua.lua_pushstring(L, enemyRankName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqTeamV2Prepare_xlua_st_(IntPtr L)
	{
		try
		{
			KiboDuelArenaLuaWrapper.ReqTeamV2Prepare(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}

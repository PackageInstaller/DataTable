using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Lens.Gameplay.UI;

public class KiboDuelArenaLuaWrapper
{
	public static LuaTable GetPetDuelArenaCurFormationInfo()
	{
		return AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelFormationLua();
	}

	public static LuaTable GetPetDuelArenaSlotFormationInfo(int slot)
	{
		return AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelFormationLua(slot);
	}

	public static int GetPetDuelArenaCurSlot()
	{
		return AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelCurFormationSlot();
	}

	public static void ReqEnterKiboArenaGame(int dungeonId, Action callback)
	{
		StoreManager.GetStore<KiboArenaStore>().Req_CSProtoMultiCampaignCreate(dungeonId, callback);
	}

	public static void ReqStartMatchKiboArenaGamePvp(bool isStart, int dungeonId, Action callback)
	{
		StoreManager.GetStore<KiboArenaStore>().Req_CSProtoStartMatch(isStart, dungeonId, callback);
	}

	public static int GetPetDuelArenaPvpEnemyPlayerId()
	{
		return (int)StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyPlayerId();
	}

	public static bool GetIsMatching()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetisMatching();
	}

	public static int GetCurMatchingArenaDungeonId()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetCurMatchingDungeonId();
	}

	public static LuaTable GetPetDuelArenaPvpEnemyFormationInfo()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetKiboArenaPvpEnemyFormationInfo();
	}

	public static void OnAcceptKiboDuelInvite(int playerId, string playerName)
	{
		AzurWorld.KiboArenaSystemMgr.OnAcceptKiboDuelPvpInvite(playerId, playerName);
	}

	public static void SetCurKiboArenaMode(EKiboArenaMode mode)
	{
		AzurWorld.KiboArenaSystemMgr.SetCurKiboArenaMode(mode);
	}

	public static EKiboArenaMode GetCurKiboArenaMode()
	{
		return AzurWorld.KiboArenaSystemMgr.GetCurKiboArenaMode();
	}

	public static bool GetIsPvpMode()
	{
		return AzurWorld.KiboArenaSystemMgr.GetIsPvpMode();
	}

	public static void ReqKiboArenaInvitePlayer(int playerId, int dungeonId)
	{
		StoreManager.GetStore<KiboArenaStore>().ReqInvitePlayer(playerId, dungeonId);
	}

	public static void ReqLeaveRoom()
	{
		StoreManager.GetStore<KiboArenaStore>().ReqLeaveRoom();
	}

	public static void ReqChangeMap(int dungeonId, bool isCancel)
	{
		StoreManager.GetStore<KiboArenaStore>().ReqChangeMap(dungeonId, isCancel);
	}

	public static void ReqReplyMapChange(int dungeonId, bool accept)
	{
		StoreManager.GetStore<KiboArenaStore>().ReqReplyMapChange(dungeonId, accept);
	}

	public static void ReqChangeUIStatus(int playerId, int status)
	{
		StoreManager.GetStore<KiboArenaStore>().ReqChangeUIStatus(playerId, status);
	}

	public static void SetCurIsRankMode(bool isRank)
	{
		AzurWorld.KiboArenaSystemMgr.SetCurIsRankMode(isRank);
	}

	public static bool GetCurIsRankMode()
	{
		return AzurWorld.KiboArenaSystemMgr.GetIsRankMode();
	}

	public static bool GetHasRankReward()
	{
		return AzurWorld.KiboArenaSystemMgr.GetHasRankReward();
	}

	public static bool CheckAndTipIsInMatchTime()
	{
		return AzurWorld.KiboArenaSystemMgr.CheckAndTipIsInMatchTime();
	}

	public static bool CheckIsInSeason()
	{
		return AzurWorld.KiboArenaSystemMgr.CheckIsInSeason();
	}

	public static bool CheckIsNewSeacon()
	{
		return AzurWorld.KiboArenaSystemMgr.CheckIsNewSeacon();
	}

	public static int GetPlayerKiboArenaRank()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetRankInfo()?.rank ?? 0;
	}

	public static string GetPlayerRankIcon(int rank)
	{
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(rank).icon[0];
	}

	public static string GetPlayerRankName(int rank)
	{
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(rank).name.value;
	}

	public static string GetEnemyRankIcon()
	{
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(StoreManager.GetStore<KiboArenaStore>().GetEnemyRank()).icon[0];
	}

	public static string GetEnemyRankName()
	{
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(StoreManager.GetStore<KiboArenaStore>().GetEnemyRank()).name.value;
	}

	public static void ReqTeamV2Prepare(bool isCancel)
	{
		StoreManager.GetStore<KiboArenaStore>().ReqTeamV2Prepare(isCancel);
	}
}

namespace Cfg.Svrplayerstateconf
{
	public enum EStateType
	{
		[OriginalName("EStateType_NORMAL")]
		Normal = 0,
		[OriginalName("EStateType_MATCH_PVE")]
		MatchPve = 101,
		[OriginalName("EStateType_MATCH_PVP")]
		MatchPvp = 102,
		[OriginalName("EStateType_FIGHT_PVE")]
		FightPve = 201,
		[OriginalName("EStateType_FIGHT_PVP")]
		FightPvp = 202,
		[OriginalName("EStateType_fight_pvp_train")]
		FightPvpTrain = 203,
		[OriginalName("EStateType_OFFLINE_PVP")]
		OfflinePvp = 204
	}
}

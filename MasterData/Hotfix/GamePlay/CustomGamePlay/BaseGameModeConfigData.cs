using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class BaseGameModeConfigData
{
	public uint GameMode;

	public bool IsSingleMode;

	public bool IsOBMode;

	public bool IsPveMode;

	public VersionList<int> CombatTeams;

	public VersionList<int> GroupIDs;

	public VersionList<int> MinTeamPersons;

	public int MatchTotalSecs;

	public int MatchPrepareSecs;

	public bool MatchPrepareInvincible;

	public bool MatchPrepareCanShop;

	public int RoundPrepareSecs;

	public int RoundInProgressSecs;

	public int EndRoundSecs;

	public int EndMatchSecs;

	public int EndSettleSecs;

	public int PoiWaitSecs;

	public int PoiVoteReduceSecs;

	public int PoiBossVoteSecs;

	public int PoiBossWaitSecs;

	public int EndMatchResultEffect;

	public int WinType;

	public int NumVictoryRounds;

	public int TargetScore;

	public bool CanWatch;

	public bool CanWatchEnemy;

	public bool CheckFriendDamage;

	public int InvincibleBuffId;

	public int SpawnSkillGroupID;

	public int MatchCampScoreWay;

	public List<int> MatchCampScoreMultiple;

	public int JoinMidWayExtendSecs;

	public int ScoreType;

	public int MaxReconnectTimeSec;

	public bool AIEnable;

	public float DeathCameraSeconds;

	public string DeathCameraConfig;

	public bool OpenIdleCasualCamera;

	public bool OpenEntranceVFX;

	public int SpawnType;

	public int RespawnType;

	public int ScoreBasedConfigId;

	public VersionList<bool> RespawnReset;

	public float RespawnSeconds;

	public VersionList<int> RespawnSecondsTimeExtra;

	public bool AutoRespawn;

	public float AllDeadWaitTime;

	public int SaveSeconds;

	public float KillDissolveDelay;

	public float KillDissolveDuration;

	public eRespawnMode RespawnMode;

	public int RespawnCostId;

	public List<int> RespawnCostNum;

	public VersionList<int> RespawnCoinTimeExtra;

	public List<int> RespawnAddExp;

	public VersionList<int> RespawnExpTimeExtra;

	public int MonsterIndicatorId;

	public EGameHostileMode HostileMode;

	public float DisplayRevengeIndicatorDuration;

	public bool DisplayCampIndicatorEanbled;

	public bool DisplayRevengeIndicatoEnabled;

	public Dictionary<int, int> StartRes;

	public bool AllowSurrender;

	public int SurrenderOpenTime;

	public int SurrenderCD;

	public int SurrenderVoteTime;

	public BaseGameModeConfigData()
	{
		CombatTeams = new VersionList<int>();
		GroupIDs = new VersionList<int>();
		MinTeamPersons = new VersionList<int>();
		MatchCampScoreMultiple = new VersionList<int>();
		StartRes = new Dictionary<int, int>();
		RespawnCoinTimeExtra = new VersionList<int>();
		RespawnExpTimeExtra = new VersionList<int>();
		RespawnSecondsTimeExtra = new VersionList<int>();
		RespawnReset = new VersionList<bool>();
	}

	public void InitConfig(ModeSceneConfig _config)
	{
		GameMode = (uint)_config.Id;
		IsSingleMode = _config.ModeType;
		IsPveMode = _config.CombatType == 1;
		CombatTeams.AddRange(_config.Team);
		GroupIDs.AddRange(_config.Faction);
		MinTeamPersons.AddRange(_config.MinTeamPerson);
		MatchTotalSecs = _config.MatchTotalSecs;
		MatchPrepareSecs = _config.MatchPrepareSecs;
		MatchPrepareInvincible = _config.MatchPrepareInvincible > 0;
		MatchPrepareCanShop = _config.MatchPrepareCanShop > 0;
		RoundPrepareSecs = _config.RoundPrepareSecs;
		RoundInProgressSecs = _config.RoundInProgressSecs;
		EndRoundSecs = _config.EndRoundSecs;
		EndMatchSecs = _config.EndMatchSecs;
		EndSettleSecs = _config.EndSettleSecs;
		PoiWaitSecs = _config.PoiWaitSecs;
		PoiVoteReduceSecs = _config.PoiVoteReduceSecs;
		PoiBossVoteSecs = _config.PoiBossVoteSecs;
		PoiBossWaitSecs = _config.PoiBossWaitSecs;
		EndMatchResultEffect = _config.EndMatchResultEffect;
		WinType = _config.WinType;
		NumVictoryRounds = _config.NumVictoryRounds;
		TargetScore = _config.TargetScore;
		CanWatchEnemy = _config.CanWatchEnemy;
		CanWatch = _config.CanWatch;
		InvincibleBuffId = _config.InvincibleBuffId;
		MatchCampScoreWay = _config.MatchCampScoreWay;
		JoinMidWayExtendSecs = _config.JoinMidWayExtendSecs;
		JoinMidWayExtendSecs = _config.JoinMidWayExtendSecs;
		ScoreType = _config.ScoreType;
		DeathCameraSeconds = _config.DeathCameraSeconds;
		DeathCameraConfig = _config.DeathCameraConfig;
		OpenIdleCasualCamera = _config.IdleCamera;
		OpenEntranceVFX = _config.EntranceVFX;
		SpawnType = _config.SpawnType;
		ScoreBasedConfigId = _config.ScoreBasedConfigId;
		RespawnReset.AddRange(_config.RespawnReset);
		RespawnType = _config.RespawnType;
		RespawnSeconds = _config.RespawnSeconds;
		RespawnSecondsTimeExtra.AddRange(_config.RespawnSecondsTimeExtra);
		AutoRespawn = _config.AutoRespawn;
		AllDeadWaitTime = _config.AllDeadWaitTime;
		SaveSeconds = _config.SaveSeconds;
		KillDissolveDelay = _config.KillDissolveDelay;
		KillDissolveDuration = _config.KillDissolveDuration;
		RespawnMode = (eRespawnMode)_config.RespawnMode;
		RespawnCostId = _config.RespawnCoinId;
		RespawnCostNum = _config.RespawnCoinCost;
		RespawnCoinTimeExtra.AddRange(_config.RespawnCoinTimeExtra);
		RespawnAddExp = _config.RespawnAddExp;
		RespawnExpTimeExtra.AddRange(_config.RespawnExpTimeExtra);
		MatchCampScoreMultiple.AddRange(_config.MatchCampScoreMultiple);
		HostileMode = (EGameHostileMode)_config.HostileMode;
		CheckFriendDamage = _config.CheckFriendDamage;
		MonsterIndicatorId = _config.MonsterIndicator;
		SpawnSkillGroupID = _config.SpawnSkillGroupID;
		DisplayRevengeIndicatorDuration = (float)_config.DisplayRevengeIndicatorDuration * 0.001f;
		DisplayCampIndicatorEanbled = _config.DisplayCampIndicatorEanbled;
		DisplayRevengeIndicatoEnabled = _config.DisplayRevengeIndicatoEnabled;
		StartRes = _config.StartRes;
		AllowSurrender = _config.SurrenderParams.Count > 0;
		if (AllowSurrender)
		{
			SurrenderOpenTime = _config.SurrenderParams[0];
			SurrenderCD = _config.SurrenderParams[1];
			SurrenderVoteTime = _config.SurrenderParams[2];
		}
	}

	public void Clear()
	{
		if (CombatTeams != null)
		{
			CombatTeams.Clear();
		}
		if (GroupIDs != null)
		{
			GroupIDs.Clear();
		}
		if (MinTeamPersons != null)
		{
			MinTeamPersons.Clear();
		}
		if (MatchCampScoreMultiple != null)
		{
			MatchCampScoreMultiple.Clear();
		}
		if (RespawnReset != null)
		{
			RespawnReset.Clear();
		}
		RespawnSecondsTimeExtra?.Clear();
		RespawnCoinTimeExtra?.Clear();
		GameMode = 0u;
		MatchTotalSecs = 0;
		MatchPrepareSecs = 0;
		RoundPrepareSecs = 0;
		RoundInProgressSecs = 0;
		EndRoundSecs = 0;
		EndMatchSecs = 0;
		EndSettleSecs = 0;
		PoiWaitSecs = 0;
		PoiVoteReduceSecs = 0;
		PoiBossVoteSecs = 0;
		PoiBossWaitSecs = 0;
		EndMatchResultEffect = 0;
		WinType = 0;
		NumVictoryRounds = 0;
		TargetScore = 0;
		DeathCameraSeconds = 0f;
		DeathCameraConfig = string.Empty;
		RespawnType = 0;
		SpawnType = 0;
		ScoreBasedConfigId = 0;
		RespawnSeconds = 0f;
		AutoRespawn = false;
		AllDeadWaitTime = 0f;
		CanWatch = false;
		CanWatchEnemy = false;
		CheckFriendDamage = false;
		InvincibleBuffId = 0;
		SpawnSkillGroupID = 0;
		MatchCampScoreWay = 0;
		JoinMidWayExtendSecs = 0;
		ScoreType = 0;
		MaxReconnectTimeSec = 0;
		HostileMode = EGameHostileMode.None;
		AIEnable = false;
		MonsterIndicatorId = 0;
		AllowSurrender = false;
		SurrenderCD = 0;
		SurrenderOpenTime = 0;
		SurrenderVoteTime = 0;
	}
}

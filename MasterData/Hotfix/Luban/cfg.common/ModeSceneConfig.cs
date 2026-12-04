using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ModeSceneConfig : BeanBase
{
	public readonly int Id;

	public readonly int? GameModeName;

	public readonly string GameTypeServer;

	public readonly string GameEntryServer;

	public readonly string GameMatchRoomServer;

	public readonly string GameTypeClient;

	public readonly string GameEntryClient;

	public readonly List<int> ModuleList;

	public readonly string RadioBankName;

	public readonly bool ModeType;

	public readonly int CombatType;

	public readonly List<int> Team;

	public readonly List<int> Faction;

	public readonly List<int> MinTeamPerson;

	public readonly bool SoloMatch;

	public readonly int CampLimit;

	public readonly int MaxPerson;

	public readonly int MaxGameTime;

	public readonly List<int> GameReward;

	public readonly int MatchTotalSecs;

	public readonly int MatchPrepareSecs;

	public readonly int MatchPrepareInvincible;

	public readonly int MatchPrepareCanShop;

	public readonly int JoinMidWayExtendSecs;

	public readonly int RoundPrepareSecs;

	public readonly int RoundPrepareText;

	public readonly int RoundInProgressSecs;

	public readonly int EndRoundSecs;

	public readonly int EndMatchSecs;

	public readonly int EndSettleSecs;

	public readonly int PoiWaitSecs;

	public readonly int? PoiWaitTimeDesc;

	public readonly int PoiVoteReduceSecs;

	public readonly int PoiBossVoteSecs;

	public readonly int? BossVoteTimeDesc;

	public readonly int PoiBossWaitSecs;

	public readonly int? BossWaitTimeDesc;

	public readonly int EndMatchResultEffect;

	public readonly int WinType;

	public readonly int NumVictoryRounds;

	public readonly int TargetScore;

	public readonly int MatchCampScoreWay;

	public readonly List<int> MatchCampScoreMultiple;

	public readonly int ScoreType;

	public readonly List<int> SurrenderParams;

	public readonly int HostileMode;

	public readonly bool CheckFriendDamage;

	public readonly bool CanWatch;

	public readonly bool CanWatchEnemy;

	public readonly float DeathCameraSeconds;

	public readonly string DeathCameraConfig;

	public readonly int SpawnType;

	public readonly int RespawnType;

	public readonly int ScoreBasedConfigId;

	public readonly List<bool> RespawnReset;

	public readonly int RespawnSeconds;

	public readonly List<int> RespawnSecondsTimeExtra;

	public readonly int InvincibleBuffId;

	public readonly int SpawnSkillGroupID;

	public readonly bool AutoRespawn;

	public readonly int RespawnMode;

	public readonly int RespawnCoinId;

	public readonly List<int> RespawnCoinCost;

	public readonly List<int> RespawnCoinTimeExtra;

	public readonly List<int> RespawnAddExp;

	public readonly List<int> RespawnExpTimeExtra;

	public readonly int RespawnHpAfterPoi;

	public readonly float AllDeadWaitTime;

	public readonly int SaveSeconds;

	public readonly float KillDissolveDelay;

	public readonly float KillDissolveDuration;

	public readonly int HpAfterSave;

	public readonly bool ListShow;

	public readonly int MonsterIndicator;

	public readonly bool IdleCamera;

	public readonly bool ModeWithPrePlot;

	public readonly bool EntranceVFX;

	public readonly bool IfNoMatch;

	public readonly int DisplayRevengeIndicatorDuration;

	public readonly bool DisplayRevengeIndicatoEnabled;

	public readonly bool DisplayCampIndicatorEanbled;

	public readonly List<int> BDDispatchType;

	public readonly int GuideMatchPool;

	public readonly Dictionary<int, int> StartRes;

	public readonly int GuideCount;

	public readonly List<int> GuideModeParams;

	public readonly int GuideCountNovice;

	public readonly List<int> GuideModeParamsNovice;

	public readonly float DefaultNearClipPlane;

	public readonly float DefaultFarClipPlane;

	public readonly bool MinionMode;

	public readonly int InputConfig;

	public readonly int OpenVoice;

	public const int __ID__ = 2082968360;

	public ModeSceneConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			GameModeName = _buf.ReadInt();
		}
		else
		{
			GameModeName = null;
		}
		GameTypeServer = _buf.ReadString();
		GameEntryServer = _buf.ReadString();
		GameMatchRoomServer = _buf.ReadString();
		GameTypeClient = _buf.ReadString();
		GameEntryClient = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ModuleList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ModuleList.Add(item);
		}
		RadioBankName = _buf.ReadString();
		ModeType = _buf.ReadBool();
		CombatType = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Team = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Team.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Faction = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			Faction.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		MinTeamPerson = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			MinTeamPerson.Add(item4);
		}
		SoloMatch = _buf.ReadBool();
		CampLimit = _buf.ReadInt();
		MaxPerson = _buf.ReadInt();
		MaxGameTime = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		GameReward = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			GameReward.Add(item5);
		}
		MatchTotalSecs = _buf.ReadInt();
		MatchPrepareSecs = _buf.ReadInt();
		MatchPrepareInvincible = _buf.ReadInt();
		MatchPrepareCanShop = _buf.ReadInt();
		JoinMidWayExtendSecs = _buf.ReadInt();
		RoundPrepareSecs = _buf.ReadInt();
		RoundPrepareText = _buf.ReadInt();
		RoundInProgressSecs = _buf.ReadInt();
		EndRoundSecs = _buf.ReadInt();
		EndMatchSecs = _buf.ReadInt();
		EndSettleSecs = _buf.ReadInt();
		PoiWaitSecs = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			PoiWaitTimeDesc = _buf.ReadInt();
		}
		else
		{
			PoiWaitTimeDesc = null;
		}
		PoiVoteReduceSecs = _buf.ReadInt();
		PoiBossVoteSecs = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			BossVoteTimeDesc = _buf.ReadInt();
		}
		else
		{
			BossVoteTimeDesc = null;
		}
		PoiBossWaitSecs = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			BossWaitTimeDesc = _buf.ReadInt();
		}
		else
		{
			BossWaitTimeDesc = null;
		}
		EndMatchResultEffect = _buf.ReadInt();
		WinType = _buf.ReadInt();
		NumVictoryRounds = _buf.ReadInt();
		TargetScore = _buf.ReadInt();
		MatchCampScoreWay = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		MatchCampScoreMultiple = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			MatchCampScoreMultiple.Add(item6);
		}
		ScoreType = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		SurrenderParams = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			SurrenderParams.Add(item7);
		}
		HostileMode = _buf.ReadInt();
		CheckFriendDamage = _buf.ReadBool();
		CanWatch = _buf.ReadBool();
		CanWatchEnemy = _buf.ReadBool();
		DeathCameraSeconds = _buf.ReadFloat();
		DeathCameraConfig = _buf.ReadString();
		SpawnType = _buf.ReadInt();
		RespawnType = _buf.ReadInt();
		ScoreBasedConfigId = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		RespawnReset = new List<bool>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			bool item8 = _buf.ReadBool();
			RespawnReset.Add(item8);
		}
		RespawnSeconds = _buf.ReadInt();
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		RespawnSecondsTimeExtra = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			RespawnSecondsTimeExtra.Add(item9);
		}
		InvincibleBuffId = _buf.ReadInt();
		SpawnSkillGroupID = _buf.ReadInt();
		AutoRespawn = _buf.ReadBool();
		RespawnMode = _buf.ReadInt();
		RespawnCoinId = _buf.ReadInt();
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		RespawnCoinCost = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item10 = _buf.ReadInt();
			RespawnCoinCost.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		RespawnCoinTimeExtra = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item11 = _buf.ReadInt();
			RespawnCoinTimeExtra.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		RespawnAddExp = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item12 = _buf.ReadInt();
			RespawnAddExp.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		RespawnExpTimeExtra = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item13 = _buf.ReadInt();
			RespawnExpTimeExtra.Add(item13);
		}
		RespawnHpAfterPoi = _buf.ReadInt();
		AllDeadWaitTime = _buf.ReadFloat();
		SaveSeconds = _buf.ReadInt();
		KillDissolveDelay = _buf.ReadFloat();
		KillDissolveDuration = _buf.ReadFloat();
		HpAfterSave = _buf.ReadInt();
		ListShow = _buf.ReadBool();
		MonsterIndicator = _buf.ReadInt();
		IdleCamera = _buf.ReadBool();
		ModeWithPrePlot = _buf.ReadBool();
		EntranceVFX = _buf.ReadBool();
		IfNoMatch = _buf.ReadBool();
		DisplayRevengeIndicatorDuration = _buf.ReadInt();
		DisplayRevengeIndicatoEnabled = _buf.ReadBool();
		DisplayCampIndicatorEanbled = _buf.ReadBool();
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDDispatchType = new List<int>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int item14 = _buf.ReadInt();
			BDDispatchType.Add(item14);
		}
		GuideMatchPool = _buf.ReadInt();
		int num23 = Math.Min(_buf.ReadSize(), _buf.Size);
		StartRes = new Dictionary<int, int>(num23 * 3 / 2);
		for (int num24 = 0; num24 < num23; num24++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			StartRes.Add(key, value);
		}
		GuideCount = _buf.ReadInt();
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		GuideModeParams = new List<int>(num25);
		for (int num26 = 0; num26 < num25; num26++)
		{
			int item15 = _buf.ReadInt();
			GuideModeParams.Add(item15);
		}
		GuideCountNovice = _buf.ReadInt();
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		GuideModeParamsNovice = new List<int>(num27);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int item16 = _buf.ReadInt();
			GuideModeParamsNovice.Add(item16);
		}
		DefaultNearClipPlane = _buf.ReadFloat();
		DefaultFarClipPlane = _buf.ReadFloat();
		MinionMode = _buf.ReadBool();
		InputConfig = _buf.ReadInt();
		OpenVoice = _buf.ReadInt();
	}

	public static ModeSceneConfig DeserializeModeSceneConfig(ByteBuf _buf)
	{
		return new ModeSceneConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2082968360;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",gameModeName:" + GameModeName + ",gameTypeServer:" + GameTypeServer + ",gameEntryServer:" + GameEntryServer + ",gameMatchRoomServer:" + GameMatchRoomServer + ",gameTypeClient:" + GameTypeClient + ",gameEntryClient:" + GameEntryClient + ",moduleList:" + StringUtil.CollectionToString(ModuleList) + ",RadioBankName:" + RadioBankName + ",ModeType:" + ModeType + ",combatType:" + CombatType + ",team:" + StringUtil.CollectionToString(Team) + ",faction:" + StringUtil.CollectionToString(Faction) + ",minTeamPerson:" + StringUtil.CollectionToString(MinTeamPerson) + ",soloMatch:" + SoloMatch + ",campLimit:" + CampLimit + ",maxPerson:" + MaxPerson + ",maxGameTime:" + MaxGameTime + ",GameReward:" + StringUtil.CollectionToString(GameReward) + ",MatchTotalSecs:" + MatchTotalSecs + ",matchPrepareSecs:" + MatchPrepareSecs + ",matchPrepareInvincible:" + MatchPrepareInvincible + ",matchPrepareCanShop:" + MatchPrepareCanShop + ",joinMidWayExtendSecs:" + JoinMidWayExtendSecs + ",roundPrepareSecs:" + RoundPrepareSecs + ",roundPrepareText:" + RoundPrepareText + ",roundInProgressSecs:" + RoundInProgressSecs + ",endRoundSecs:" + EndRoundSecs + ",endMatchSecs:" + EndMatchSecs + ",endSettleSecs:" + EndSettleSecs + ",poiWaitSecs:" + PoiWaitSecs + ",poiWaitTimeDesc:" + PoiWaitTimeDesc + ",poiVoteReduceSecs:" + PoiVoteReduceSecs + ",poiBossVoteSecs:" + PoiBossVoteSecs + ",bossVoteTimeDesc:" + BossVoteTimeDesc + ",poiBossWaitSecs:" + PoiBossWaitSecs + ",bossWaitTimeDesc:" + BossWaitTimeDesc + ",endMatchResultEffect:" + EndMatchResultEffect + ",WinType:" + WinType + ",numVictoryRounds:" + NumVictoryRounds + ",targetScore:" + TargetScore + ",matchCampScoreWay:" + MatchCampScoreWay + ",matchCampScoreMultiple:" + StringUtil.CollectionToString(MatchCampScoreMultiple) + ",scoreType:" + ScoreType + ",surrenderParams:" + StringUtil.CollectionToString(SurrenderParams) + ",HostileMode:" + HostileMode + ",checkFriendDamage:" + CheckFriendDamage + ",canWatch:" + CanWatch + ",canWatchEnemy:" + CanWatchEnemy + ",deathCameraSeconds:" + DeathCameraSeconds + ",deathCameraConfig:" + DeathCameraConfig + ",spawnType:" + SpawnType + ",respawnType:" + RespawnType + ",scoreBasedConfigId:" + ScoreBasedConfigId + ",respawnReset:" + StringUtil.CollectionToString(RespawnReset) + ",RespawnSeconds:" + RespawnSeconds + ",RespawnSecondsTimeExtra:" + StringUtil.CollectionToString(RespawnSecondsTimeExtra) + ",InvincibleBuffId:" + InvincibleBuffId + ",SpawnSkillGroupID:" + SpawnSkillGroupID + ",AutoRespawn:" + AutoRespawn + ",RespawnMode:" + RespawnMode + ",RespawnCoinId:" + RespawnCoinId + ",RespawnCoinCost:" + StringUtil.CollectionToString(RespawnCoinCost) + ",RespawnCoinTimeExtra:" + StringUtil.CollectionToString(RespawnCoinTimeExtra) + ",RespawnAddExp:" + StringUtil.CollectionToString(RespawnAddExp) + ",RespawnExpTimeExtra:" + StringUtil.CollectionToString(RespawnExpTimeExtra) + ",RespawnHpAfterPoi:" + RespawnHpAfterPoi + ",AllDeadWaitTime:" + AllDeadWaitTime + ",saveSeconds:" + SaveSeconds + ",KillDissolveDelay:" + KillDissolveDelay + ",KillDissolveDuration:" + KillDissolveDuration + ",HpAfterSave:" + HpAfterSave + ",ListShow:" + ListShow + ",MonsterIndicator:" + MonsterIndicator + ",IdleCamera:" + IdleCamera + ",ModeWithPrePlot:" + ModeWithPrePlot + ",EntranceVFX:" + EntranceVFX + ",IfNoMatch:" + IfNoMatch + ",DisplayRevengeIndicatorDuration:" + DisplayRevengeIndicatorDuration + ",DisplayRevengeIndicatoEnabled:" + DisplayRevengeIndicatoEnabled + ",DisplayCampIndicatorEanbled:" + DisplayCampIndicatorEanbled + ",BDDispatchType:" + StringUtil.CollectionToString(BDDispatchType) + ",guideMatchPool:" + GuideMatchPool + ",StartRes:" + StringUtil.CollectionToString(StartRes) + ",guideCount:" + GuideCount + ",guideModeParams:" + StringUtil.CollectionToString(GuideModeParams) + ",guideCountNovice:" + GuideCountNovice + ",guideModeParamsNovice:" + StringUtil.CollectionToString(GuideModeParamsNovice) + ",DefaultNearClipPlane:" + DefaultNearClipPlane + ",DefaultFarClipPlane:" + DefaultFarClipPlane + ",MinionMode:" + MinionMode + ",InputConfig:" + InputConfig + ",openVoice:" + OpenVoice + ",}";
	}
}

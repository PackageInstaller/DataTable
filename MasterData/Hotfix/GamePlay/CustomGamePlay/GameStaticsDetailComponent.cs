#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameStaticsDetailComponent : BaseComponent
{
	public CoinScoreDataAnalysis CoinScoreDataAnalysis = new CoinScoreDataAnalysis();

	public KillDataAnalysis KillDataAnalysis = new KillDataAnalysis();

	public long GameStartTime;

	public uint RoundStartFrame;

	public uint GameTime;

	public uint WinGroupId;

	public List<uint> RoundVictoryTeamList = new List<uint>();

	public uint MvpEntityID;

	public bool SaveBattleRecord;

	public int TaskCount;

	public int StrongPointCount;

	public bool isBossRoom;

	public bool roomStageCount;

	public int realPlayerCount;

	public Dictionary<uint, int> AIBotCount;

	public Dictionary<uint, RoleStatisDetail> RoleStatisDict = new Dictionary<uint, RoleStatisDetail>();

	public Dictionary<uint, TeamStatisDetail> TeamStatisDict = new Dictionary<uint, TeamStatisDetail>();

	public Dictionary<uint, AliveHurtCountInfo> RoleHurtCountDict = new Dictionary<uint, AliveHurtCountInfo>();

	public Dictionary<int, BDStatisDetail> BDStatisDetails = new Dictionary<int, BDStatisDetail>();

	public Dictionary<int, BulletStatisDetail> BulletStatisDetails = new Dictionary<int, BulletStatisDetail>();

	public Dictionary<int, AoeStatisDetail> AoeStatisDetails = new Dictionary<int, AoeStatisDetail>();

	public Dictionary<uint, MonsterStatisDetail> MonsterStatisDetails = new Dictionary<uint, MonsterStatisDetail>();

	public Dictionary<uint, PlayerStatisDetail> PlayerStatisDetails = new Dictionary<uint, PlayerStatisDetail>();

	public Dictionary<uint, PlayerPermanentStaticsDetail> PlayerPermanentStaticsDetail = new Dictionary<uint, PlayerPermanentStaticsDetail>();

	public GlobalPermanentStaticsDetail GlobalPermanentStaticsDetail = new GlobalPermanentStaticsDetail();

	public float occupyOverTotalTime;

	public float occupyCompeteTotalTime;

	public int occupyCompeteTotalCount;

	public Dictionary<uint, OccupyPermanentStaticsDetail> OccupyTeamStaticsDetails = new Dictionary<uint, OccupyPermanentStaticsDetail>();

	public Dictionary<uint, PayloadPermanentStaticsDetail> PayloadTeamStaticsDetails = new Dictionary<uint, PayloadPermanentStaticsDetail>();

	public Dictionary<uint, OccupyPlayerPermanentStaticsDetail> OccupyPlayerStaticsDetails = new Dictionary<uint, OccupyPlayerPermanentStaticsDetail>();

	public Dictionary<uint, PayloadPlayerPermanentStaticsDetail> PayloadPlayerStaticsDetails = new Dictionary<uint, PayloadPlayerPermanentStaticsDetail>();

	public override void OnReset()
	{
		GameStartTime = 0L;
		GameTime = 0u;
		WinGroupId = 0u;
		MvpEntityID = 0u;
		RoleStatisDict.Clear();
		RoleHurtCountDict.Clear();
		TeamStatisDict.Clear();
		BDStatisDetails.Clear();
		BulletStatisDetails.Clear();
		AoeStatisDetails.Clear();
		MonsterStatisDetails.Clear();
		PlayerStatisDetails.Clear();
		PlayerPermanentStaticsDetail.Clear();
		CoinScoreDataAnalysis?.Reset();
		GlobalPermanentStaticsDetail?.Reset();
		OnOccupyReset();
	}

	public void ResetPlayerStatisDetails()
	{
		foreach (KeyValuePair<uint, PlayerStatisDetail> playerStatisDetail in PlayerStatisDetails)
		{
			playerStatisDetail.Value.OnReset();
		}
	}

	public AliveHurtCountInfo TryGetAliveHurtCountInfo(uint entityID)
	{
		if (!RoleHurtCountDict.TryGetValue(entityID, out AliveHurtCountInfo value))
		{
			value = new AliveHurtCountInfo();
			RoleHurtCountDict.Add(entityID, value);
		}
		return value;
	}

	public RoleStatisDetail TryGetRoleStatisDetail(uint entityID)
	{
		if (!RoleStatisDict.TryGetValue(entityID, out RoleStatisDetail value))
		{
			value = new RoleStatisDetail();
			RoleStatisDict.Add(entityID, value);
		}
		return value;
	}

	public MonsterStatisDetail TryGetMonsterStatisDetail(World world, uint monsterEntityID)
	{
		if (MonsterStatisDetails.TryGetValue(monsterEntityID, out MonsterStatisDetail value))
		{
			return value;
		}
		Log.Error($"[GameStatis]Monster entityID{monsterEntityID} don't init MonsterStatisDetail,Please Check");
		return new MonsterStatisDetail();
	}

	public TeamStatisDetail TryGetTeamStatisDetail(uint groupId)
	{
		if (!TeamStatisDict.TryGetValue(groupId, out TeamStatisDetail value))
		{
			value = new TeamStatisDetail();
			value.GroupId = groupId;
			TeamStatisDict.Add(groupId, value);
		}
		return value;
	}

	public PlayerStatisDetail TryGetPlayerStatisDetail(uint entityID)
	{
		if (!PlayerStatisDetails.TryGetValue(entityID, out PlayerStatisDetail value))
		{
			value = new PlayerStatisDetail();
			PlayerStatisDetails.Add(entityID, value);
		}
		return value;
	}

	public PlayerPermanentStaticsDetail TryGetPlayerPermanentStaticsDetail(uint entityID, bool create = false)
	{
		if (!PlayerPermanentStaticsDetail.TryGetValue(entityID, out PlayerPermanentStaticsDetail value))
		{
			if (!create)
			{
				return null;
			}
			value = new PlayerPermanentStaticsDetail();
			PlayerPermanentStaticsDetail.Add(entityID, value);
		}
		return value;
	}

	public PlayerPermanentStaticsDetail TryGetPlayerPermanentStaticsDetailByPlayerId(uint playerId)
	{
		foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in PlayerPermanentStaticsDetail)
		{
			if (item.Value.PlayerId == playerId)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void RegisterRoleStatisDetail(uint entityID, RoleStatisDetail info)
	{
		if (!RoleStatisDict.ContainsKey(entityID))
		{
			RoleStatisDict.Add(entityID, info);
		}
		else
		{
			Log.Error("[切图了？导致重复]");
		}
	}

	public void RegisterPlayerStatisDetail(uint entityID, PlayerStatisDetail info)
	{
		if (!PlayerStatisDetails.ContainsKey(entityID))
		{
			PlayerStatisDetails.Add(entityID, info);
		}
	}

	public void RegisterPlayerPermanentStaticsDetail(uint entityID, PlayerPermanentStaticsDetail info)
	{
		if (!PlayerPermanentStaticsDetail.ContainsKey(entityID))
		{
			PlayerPermanentStaticsDetail.Add(entityID, info);
		}
	}

	public void RegisterMonsterStatisDetail(uint entityID, MonsterStatisDetail info)
	{
		MonsterStatisDetails.TryAdd(entityID, info);
	}

	public void RegisterTeamStatisDetail(uint groupId, TeamStatisDetail info)
	{
		if (!TeamStatisDict.ContainsKey(groupId))
		{
			TeamStatisDict.Add(groupId, info);
		}
	}

	public void CalcuArmrScore(World world)
	{
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		foreach (RoleStatisDetail value in RoleStatisDict.Values)
		{
			int num = 0;
			foreach (KeyValuePair<int, int> item in value.interactStatMap)
			{
				InteractStateAttach interactStateAttach = service.GetTables().TbInteractStateAttach.Get(item.Key);
				if (interactStateAttach != null)
				{
					float num2 = interactStateAttach.TeamScore * item.Value;
					num += (int)num2;
				}
			}
			int num3 = GameConfigManager.GetCurModeConfigData(world).MatchCampScoreMultiple[1];
			foreach (KeyValuePair<int, int> item2 in value.killMonsterMap)
			{
				MonsterInstance monsterInstance = service.GetTables().TbMonsterInstance.Get(item2.Key);
				if (monsterInstance != null)
				{
					float num4 = monsterInstance.Exp * item2.Value;
					num += (int)num4;
				}
			}
			num3 = GameConfigManager.GetCurModeConfigData(world).MatchCampScoreMultiple[0];
			num += num3 * value.StatisList[9];
			value.Score = num;
		}
	}

	public void RecordPortalUseTime(World world, uint roleEntityId)
	{
		TryGetRoleStatisDetail(roleEntityId).PortalSuccessList.Add((int)(world.CommandFrameTime - (float)RoundStartFrame * world.CurrentFrameCommandFrameInterval));
	}

	public void OnOccupyReset()
	{
		OccupyTeamStaticsDetails.Clear();
		PayloadTeamStaticsDetails.Clear();
		OccupyPlayerStaticsDetails.Clear();
		PayloadPlayerStaticsDetails.Clear();
	}

	public OccupyPermanentStaticsDetail TryGetOccupyTeamStaticsDetail(uint teamID)
	{
		if (!OccupyTeamStaticsDetails.TryGetValue(teamID, out OccupyPermanentStaticsDetail value))
		{
			value = new OccupyPermanentStaticsDetail();
			OccupyTeamStaticsDetails.Add(teamID, value);
		}
		return value;
	}

	public void RegisterOccupyTeamStaticsDetail(uint teamID, OccupyPermanentStaticsDetail info)
	{
		OccupyTeamStaticsDetails.TryAdd(teamID, info);
	}

	public PayloadPermanentStaticsDetail TryGetPayloadTeamStaticsDetail(uint teamID)
	{
		if (!PayloadTeamStaticsDetails.TryGetValue(teamID, out PayloadPermanentStaticsDetail value))
		{
			PayloadPermanentStaticsDetail payloadPermanentStaticsDetail = new PayloadPermanentStaticsDetail(0f);
			PayloadTeamStaticsDetails.TryAdd(teamID, payloadPermanentStaticsDetail);
			return payloadPermanentStaticsDetail;
		}
		return value;
	}

	public void RegisterPayloadTeamStaticsDetail(uint teamID, PayloadPermanentStaticsDetail info)
	{
		PayloadTeamStaticsDetails.TryAdd(teamID, info);
	}

	public OccupyPlayerPermanentStaticsDetail TryGetOccupyPlayerStaticsDetail(uint entityID)
	{
		if (!OccupyPlayerStaticsDetails.TryGetValue(entityID, out OccupyPlayerPermanentStaticsDetail value))
		{
			value = new OccupyPlayerPermanentStaticsDetail();
			OccupyPlayerStaticsDetails.Add(entityID, value);
		}
		return value;
	}

	public void RegisterOccupyPlayerStaticsDetail(uint entityID, OccupyPlayerPermanentStaticsDetail info)
	{
		OccupyPlayerStaticsDetails.TryAdd(entityID, info);
	}

	public PayloadPlayerPermanentStaticsDetail TryGetPayloadPlayerStaticsDetail(uint entityID)
	{
		if (!PayloadPlayerStaticsDetails.TryGetValue(entityID, out PayloadPlayerPermanentStaticsDetail value))
		{
			value = new PayloadPlayerPermanentStaticsDetail(entityID);
			PayloadPlayerStaticsDetails.Add(entityID, value);
		}
		return value;
	}

	public void RegisterPayloadPlayerStaticsDetail(uint entityID, PayloadPlayerPermanentStaticsDetail info)
	{
		PayloadPlayerStaticsDetails.TryAdd(entityID, info);
	}
}

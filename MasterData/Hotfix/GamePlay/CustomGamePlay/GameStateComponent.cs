#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class GameStateComponent : BaseComponent
{
	[DontSerialize]
	private GameStateComponent_RoundTeamScoreList_OnRepNotify _OnRep_RoundTeamScoreList;

	[DontSerialize]
	private GameStateComponent_TeamPointsList_OnRepNotify _OnRep_TeamPointsList;

	[DontSerialize]
	public EGameMode GameMode;

	[DontSerialize]
	public bool IsGameOver;

	[DontSerialize]
	public uint MapID;

	[DontSerialize]
	public Dictionary<EGameMatchPhase, uint> EnterMatchPhaseFrameHistory = new Dictionary<EGameMatchPhase, uint>();

	[DontSerialize]
	public VersionList<int> TeamHumanList = new VersionList<int>();

	[DontSerialize]
	public VersionList<int> TeamBotList = new VersionList<int>();

	[DontSerialize]
	public VersionList<int> TeamAliveList = new VersionList<int>();

	[DontSerialize]
	public VersionList<int> TeamAreaList = new VersionList<int>();

	[DontSerialize]
	public HashSet<int> AutoToAttackerItemTypes = new HashSet<int>();

	[DontSerialize]
	public HashSet<int> DeathDropItemTypes = new HashSet<int>();

	[DontSerialize]
	public VersionList<uint> ConnectedPeerPlayerIDs = new VersionList<uint>();

	[DontSerialize]
	public VersionList<uint> AllCacheConnectPeerPlayerIDs = new VersionList<uint>();

	[DontSerialize]
	public bool InitStaticsData;

	public byte NumTotalRounds;

	public byte NumVictoryRounds;

	public bool HasFirstKill;

	[DontSerialize]
	public bool OpenDrawGame;

	public byte CurrentRound;

	public uint CurrentRoundWinGroupID;

	public RoundEndReason CurrentRoundEndReason;

	public VersionList<int> VictoryRoundsCountList = new VersionList<int>();

	public uint FinalGameWinGroupID;

	public RoundEndReason FinalMatchEndReason;

	[DontSerialize]
	public CampScoreRule ScoreRule;

	[DontSerialize]
	public ushort RoundTargetScore;

	[ValueChangeNotify]
	public VersionList<int> RoundTeamScoreList = new VersionList<int>();

	[DontSerialize]
	public byte WinCondType;

	[DontSerialize]
	public uint LastUpdateScoreGroupID;

	[DontSerialize]
	public int SurrenderedTeamId = -1;

	[ValueChangeNotify]
	public VersionList<int> TeamPointsList = new VersionList<int>();

	public VersionList<int> TeamLevelList = new VersionList<int>();

	public int TeamNum;

	public bool SingleDeathDontEndTheBattle;

	[DontSerialize]
	public float StartBattleTimestamps;

	[DontSerialize]
	public float EndBattleTimestamps;

	[DontSerialize]
	public float StartBossTimestamps;

	[DontSerialize]
	public float EndBossTimestamps;

	[DontSerialize]
	public int DisableInput;

	[DontSerialize]
	public int DisableAI;

	[DontSerialize]
	public float LockInputTime;

	public VersionList<PlayerInfo> PlayerInfos = new VersionList<PlayerInfo>();

	public int levelAtmosphereId;

	public GameStateComponent_RoundTeamScoreList_OnRepNotify OnRep_RoundTeamScoreList
	{
		get
		{
			if (_OnRep_RoundTeamScoreList == null)
			{
				_OnRep_RoundTeamScoreList = new GameStateComponent_RoundTeamScoreList_OnRepNotify();
			}
			return _OnRep_RoundTeamScoreList;
		}
	}

	public bool Has_OnRep_RoundTeamScoreList => _OnRep_RoundTeamScoreList != null;

	public GameStateComponent_TeamPointsList_OnRepNotify OnRep_TeamPointsList
	{
		get
		{
			if (_OnRep_TeamPointsList == null)
			{
				_OnRep_TeamPointsList = new GameStateComponent_TeamPointsList_OnRepNotify();
			}
			return _OnRep_TeamPointsList;
		}
	}

	public bool Has_OnRep_TeamPointsList => _OnRep_TeamPointsList != null;

	public void SetAndSimulateOnRepRoundTeamScoreList(World world, VersionList<int> newValue)
	{
		OnRep_RoundTeamScoreList.SaveOldValueParam(RoundTeamScoreList);
		OnRep_RoundTeamScoreList.SaveNewValueParam(newValue);
		RoundTeamScoreList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_RoundTeamScoreList);
	}

	public void SetAndSimulateOnRepTeamPointsList(World world, VersionList<int> newValue)
	{
		OnRep_TeamPointsList.SaveOldValueParam(TeamPointsList);
		OnRep_TeamPointsList.SaveNewValueParam(newValue);
		TeamPointsList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_TeamPointsList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_RoundTeamScoreList?.Reset();
		_OnRep_TeamPointsList?.Reset();
	}

	public override void OnReset()
	{
		IsGameOver = false;
		GameMode = (EGameMode)0;
		MapID = 0u;
		StartBattleTimestamps = 0f;
		EndBattleTimestamps = 0f;
		StartBossTimestamps = 0f;
		EndBossTimestamps = 0f;
		EnterMatchPhaseFrameHistory.Clear();
		TeamHumanList.Clear();
		ConnectedPeerPlayerIDs.Clear();
		AllCacheConnectPeerPlayerIDs.Clear();
		TeamBotList.Clear();
		TeamAliveList.Clear();
		TeamPointsList.Clear();
		TeamLevelList.Clear();
		RoundTeamScoreList.Clear();
		InitStaticsData = false;
		NumTotalRounds = 0;
		NumVictoryRounds = 0;
		CurrentRound = 0;
		CurrentRoundWinGroupID = 0u;
		CurrentRoundEndReason = RoundEndReason.None;
		OpenDrawGame = false;
		RoundTargetScore = 0;
		LastUpdateScoreGroupID = 0u;
		DisableInput = 0;
		LockInputTime = 0f;
		DisableAI = 0;
		SurrenderedTeamId = -1;
		SingleDeathDontEndTheBattle = false;
		HasFirstKill = false;
		PlayerInfos.Clear();
		VictoryRoundsCountList.Clear();
	}

	public void InitTeam(World world, List<int> groupIDs)
	{
		if (groupIDs == null)
		{
			Log.Error("[Game mode] GameStateComponent InitTeam error. groupIDs null");
			return;
		}
		int groupNum = groupIDs[groupIDs.Count - 1];
		InitTeam(groupNum);
		MarkBattleStartTimestamps(world);
	}

	private void InitTeam(int groupNum)
	{
		RoundTeamScoreList.Clear();
		TeamHumanList.Clear();
		TeamBotList.Clear();
		TeamAliveList.Clear();
		TeamPointsList.Clear();
		TeamAreaList.Clear();
		TeamLevelList.Clear();
		VictoryRoundsCountList.Clear();
		TeamNum = groupNum;
		for (int i = 0; i < groupNum; i++)
		{
			TeamHumanList.Add(0);
			TeamBotList.Add(0);
			TeamAliveList.Add(0);
			RoundTeamScoreList.Add(0);
			TeamPointsList.Add(0);
			TeamAreaList.Add(0);
			TeamLevelList.Add(1);
			VictoryRoundsCountList.Add(0);
		}
	}

	public void ResetTeam()
	{
		for (int i = 0; i < TeamNum; i++)
		{
			TeamHumanList.set_Item(i, 0);
		}
	}

	public void ResetTeamScore()
	{
		for (int i = 0; i < TeamNum; i++)
		{
			RoundTeamScoreList.set_Item(i, 0);
		}
	}

	public int DisplayCampScore(int groupId)
	{
		int index = groupId - 1;
		int num = RoundTeamScoreList.get_Item(index);
		if (ScoreRule == CampScoreRule.Decreasing)
		{
			if (RoundTargetScore <= num)
			{
				return 0;
			}
			return (byte)(RoundTargetScore - num);
		}
		return RoundTeamScoreList.get_Item(index);
	}

	public int GetTeamPlayers(int groupId)
	{
		int index = groupId - 1;
		return TeamHumanList.get_Item(index) + TeamBotList.get_Item(index);
	}

	public bool HasEnoughPeerPlayersForBattle(List<int> minTeamPersonConfig)
	{
		int num = 0;
		for (int i = 0; i < minTeamPersonConfig.Count; i++)
		{
			num += TeamHumanList.get_Item(i);
			if (TeamHumanList.get_Item(i) + TeamBotList.get_Item(i) < minTeamPersonConfig[i])
			{
				return false;
			}
		}
		int connectedPeerCompletedPeers = GetConnectedPeerCompletedPeers();
		Log.Publish($"[HasEnoughPeerPlayersForBattle]  totalHumanNum:{num}  Peers:{connectedPeerCompletedPeers}");
		return num == connectedPeerCompletedPeers;
	}

	public bool HasEnoughHumanForBattle(List<int> minTeamPersonConfig)
	{
		for (int i = 0; i < minTeamPersonConfig.Count; i++)
		{
			if (TeamHumanList.get_Item(i) + TeamBotList.get_Item(i) < minTeamPersonConfig[i])
			{
				Log.Publish($"[HasEnoughHumanForBattle] grouid:{i + 1}  totalNum:{TeamHumanList.get_Item(i) + TeamBotList.get_Item(i)}  mixNum:{minTeamPersonConfig[i]}");
				return false;
			}
		}
		return true;
	}

	public int GetNumReadyHumanPlayers(World world)
	{
		int num = 0;
		foreach (int teamHuman in TeamHumanList)
		{
			num += teamHuman;
		}
		return num;
	}

	public int GetNumReadyPlayers(World world)
	{
		int num = 0;
		for (int i = 0; i < TeamHumanList.Count; i++)
		{
			num += TeamHumanList.get_Item(i) + TeamBotList.get_Item(i);
		}
		return num;
	}

	public int GetConnectedPeerCompletedPeers()
	{
		return ConnectedPeerPlayerIDs.Count;
	}

	public void AddConnectedPeerCompletedPeers(uint playerID)
	{
		if (ConnectedPeerPlayerIDs == null)
		{
			ConnectedPeerPlayerIDs = new VersionList<uint>();
		}
		if (!ConnectedPeerPlayerIDs.Contains(playerID))
		{
			ConnectedPeerPlayerIDs.Add(playerID);
			Log.Publish($"[Peer]:ConnectedPeerPlayerIDs AddConnectedPeerCompletedPeers {playerID} ");
		}
		else
		{
			Log.Warning($"[peer]:AddConnectedPeerCompletedPeers,add {playerID} but repeat");
		}
		if (AllCacheConnectPeerPlayerIDs == null)
		{
			AllCacheConnectPeerPlayerIDs = new VersionList<uint>();
		}
		if (!AllCacheConnectPeerPlayerIDs.Contains(playerID))
		{
			AllCacheConnectPeerPlayerIDs.Add(playerID);
			Log.Publish($"[Peer]:AllCacheConnectPeerPlayerIDs AddConnectedPeerCompletedPeers {playerID} ");
		}
	}

	public void RemoveConnectedPeerCompletedPeers(uint playerID)
	{
		if (ConnectedPeerPlayerIDs == null)
		{
			ConnectedPeerPlayerIDs = new VersionList<uint>();
		}
		if (ConnectedPeerPlayerIDs.Contains(playerID))
		{
			ConnectedPeerPlayerIDs.Remove(playerID);
			Log.Publish($"[Peer]:RemoveConnectedPeerCompletedPeers {playerID} ");
		}
		else
		{
			Log.Warning($"[peer]:RemoveConnectedPeerCompletedPeers,remove {playerID} but miss");
		}
	}

	public bool ShouldBattleEnd(World world)
	{
		if (FinalGameWinGroupID != 0)
		{
			return true;
		}
		foreach (int victoryRoundsCount in VictoryRoundsCountList)
		{
			if (victoryRoundsCount >= NumVictoryRounds)
			{
				return true;
			}
		}
		return CurrentRound >= NumTotalRounds;
	}

	public void ResetScore()
	{
		for (int i = 0; i < RoundTeamScoreList.Count; i++)
		{
			RoundTeamScoreList.set_Item(i, 0);
		}
	}

	public uint DetermineFinalWinningGroup()
	{
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		bool flag = false;
		foreach (int victoryRoundsCount in VictoryRoundsCountList)
		{
			num3++;
			if (victoryRoundsCount > num2)
			{
				num2 = victoryRoundsCount;
				num = num3;
				flag = false;
			}
			else if (victoryRoundsCount == num2)
			{
				flag = true;
			}
		}
		if (flag || num < 0)
		{
			return 999u;
		}
		return (uint)num;
	}

	public uint DetermineWinningGroup()
	{
		if (SurrenderedTeamId > 0)
		{
			return DetermineWinningGroup();
		}
		int num = 0;
		int num2 = 0;
		int num3 = -1;
		for (int i = 0; i < RoundTeamScoreList.Count; i++)
		{
			if (RoundTeamScoreList.get_Item(i) > num)
			{
				num = RoundTeamScoreList.get_Item(i);
				num2 = 1;
				num3 = i;
			}
			else if (RoundTeamScoreList.get_Item(i) == num && num2 != 0)
			{
				num2++;
			}
		}
		if (num2 > 1)
		{
			if (GameModeUtils.IsTeamMatchMode(GameMode))
			{
				CurrentRoundWinGroupID = 999u;
			}
			else
			{
				CurrentRoundWinGroupID = (OpenDrawGame ? (CurrentRoundWinGroupID = 999u) : ((uint)(num3 + 1)));
			}
		}
		else if (num2 == 1)
		{
			CurrentRoundWinGroupID = (uint)(num3 + 1);
		}
		else if (GameModeUtils.IsTeamMatchMode(GameMode))
		{
			CurrentRoundWinGroupID = 999u;
		}
		else
		{
			CurrentRoundWinGroupID = 0u;
		}
		return CurrentRoundWinGroupID;
	}

	public uint DetermineWinGroup_Surrender()
	{
		for (uint num = 0u; num < RoundTeamScoreList.Count; num++)
		{
			uint num2 = num + 1;
			if (num2 != SurrenderedTeamId)
			{
				Log.Publish($"[Surrender]GameStateCom DetermineWinGroup_Surrender SurrenderedTeamId : {SurrenderedTeamId} FindTeamId : {num2}");
				return num2;
			}
		}
		Log.Publish($"[Surrender]GameStateCom DetermineWinGroup_Surrender SurrenderedTeamId : {SurrenderedTeamId} NotFindWinTeam");
		return 999u;
	}

	public void MarkBattleStartTimestamps(World world)
	{
		StartBattleTimestamps = world.CommandFrameTime;
	}

	public void MarkBattleEndTimestamps(World world)
	{
		EndBattleTimestamps = world.CommandFrameTime;
	}

	public void MarkBossStartTimestamps(World world)
	{
		StartBossTimestamps = world.CommandFrameTime;
	}

	public void MarkBossEndTimestamps(World world)
	{
		EndBossTimestamps = world.CommandFrameTime;
	}

	public void AddTeamRoundScore(World world, uint groupId, int score = 1)
	{
		if (score <= 0)
		{
			return;
		}
		int num = (int)(groupId - 1);
		if (num < 0 || num >= RoundTeamScoreList.Count)
		{
			Log.Error($"传入了错误的阵营 groupId:{groupId}, score:{score}");
			return;
		}
		if (RoundTeamScoreList.Count > num && num >= 0)
		{
			RoundTeamScoreList.get_Item(num) += score;
			TeamUtils.OnTeamScoreChange(world, groupId, RoundTeamScoreList.get_Item(num));
			Log.Publish($"[GameMode]  AddTeamRoundScore groupId:{groupId}  score:{RoundTeamScoreList.get_Item(num)} TargetScore:{RoundTargetScore}");
		}
		if (RoundTargetScore > 0 && LastUpdateScoreGroupID == 0 && RoundTeamScoreList.get_Item(num) >= RoundTargetScore)
		{
			LastUpdateScoreGroupID = groupId;
		}
		world.GetSingletonEntity().ModifyComponent<GameStateComponent>(1);
	}

	public void AddTeamPoints(World world, uint groupId, EExpObtainChannel channel, int score = 1)
	{
		if (score <= 0)
		{
			return;
		}
		int num = (int)(groupId - 1);
		if (num < 0 || num >= TeamPointsList.Count)
		{
			Log.Error($"传入了错误的阵营 groupId:{groupId}, score:{score}");
			return;
		}
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		singletonComponent.AddExpObtainRecord(world, groupId, channel, score);
		singletonComponent.TryGetTeamStatisDetail((uint)num).lastExp = TeamPointsList.get_Item(num);
		if (TeamPointsList.Count > num && num >= 0)
		{
			TeamPointsList.get_Item(num) += score;
		}
		world.GetSingletonEntity().AddTag(23);
		world.GetSingletonEntity().ModifyComponent<GameStateComponent>(1);
	}

	public void SetDisableInput(DisableInputType disableInputType, bool b)
	{
		Log.Publish($"[LevelProcess][Input]GameStateCom SetDisableInput To :【{b}】 DisableInputType : 【{disableInputType}】");
		DisableInput = Bitwise.SetBit(DisableInput, (int)disableInputType, b);
	}

	public void SetLockInput(Entity? localRoleEntity, Entity? localPlayerEntity, World world)
	{
		LockInputTime = world.CommandFrameTime + 0.5f;
		if (localPlayerEntity != null && localRoleEntity != null)
		{
			PlayerInputComponent component = localPlayerEntity.GetComponent<PlayerInputComponent, Game>();
			component.IsStartJump = false;
			component.IsCrouchInput = false;
			component.IsStartDash = false;
			component.IsLAutoDash = false;
			component.IsRAutoDash = false;
			component.IsAutoRun = false;
			component.IsGallop = false;
			component.IsPlayerFiring = false;
			component.OnReset();
			SpecialMoveComponent component2 = localRoleEntity.GetComponent<SpecialMoveComponent, Game>();
			component2.IsAutoRunning = false;
			component2.IsGallop = false;
			component2.IsJump = false;
			component2.IsAutoRun = false;
			component2.OnReset();
			uint currentWeaponEntityId = localRoleEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
			world.GetEntity(currentWeaponEntityId).GetComponent<WeaponFireStateComponent, Game>().m_WillStopFire = true;
			Log.Publish($"[LevelProcess][Input]GameStateCom SetLockInput LockInputTime :【{LockInputTime}】");
		}
	}

	public void SetDisableAI(DisableAIType disableAIType, bool b)
	{
		DisableAI = Bitwise.SetBit(DisableAI, (int)disableAIType, b);
	}
}

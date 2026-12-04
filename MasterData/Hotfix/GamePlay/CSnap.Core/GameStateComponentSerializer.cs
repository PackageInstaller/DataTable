#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GameStateComponentSerializer : ComponentSerializer<GameStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		byte b = lhs.ReadByte();
		byte b2 = rhs.ReadByte();
		flag = flag && b.Equals(b2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, b, b2);
			return flag;
		}
		byte b3 = lhs.ReadByte();
		byte b4 = rhs.ReadByte();
		flag = flag && b3.Equals(b4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, b3, b4);
			return flag;
		}
		byte b5 = lhs.ReadByte();
		byte b6 = rhs.ReadByte();
		flag = flag && b5.Equals(b6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, b5, b6);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		RoundEndReason roundEndReason = (RoundEndReason)lhs.ReadByte();
		RoundEndReason roundEndReason2 = (RoundEndReason)rhs.ReadByte();
		flag = flag && roundEndReason.ValueEquals(roundEndReason2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, roundEndReason, roundEndReason2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		RoundEndReason roundEndReason3 = (RoundEndReason)lhs.ReadByte();
		RoundEndReason roundEndReason4 = (RoundEndReason)rhs.ReadByte();
		flag = flag && roundEndReason3.ValueEquals(roundEndReason4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, roundEndReason3, roundEndReason4);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		int version7 = 0;
		int version8 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version7);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version8);
		flag = flag && version7 == version8;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, version7, version8);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int version9 = 0;
		int version10 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<PlayerInfo>(ref version9);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<PlayerInfo>(ref version10);
		flag = flag && version9 == version10;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 14, local :{1}, remote:{2}", GetType().Name, version9, version10);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 15, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameStateComponent gameStateComponent = ComponentSerializer<GameStateComponent>.Cast(lhs);
		GameStateComponent gameStateComponent2 = ComponentSerializer<GameStateComponent>.Cast(rhs);
		if (gameStateComponent == null || gameStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && gameStateComponent.NumTotalRounds.Equals(gameStateComponent2.NumTotalRounds);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.NumVictoryRounds.Equals(gameStateComponent2.NumVictoryRounds);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.HasFirstKill.Equals(gameStateComponent2.HasFirstKill);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.CurrentRound.Equals(gameStateComponent2.CurrentRound);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.CurrentRoundWinGroupID.Equals(gameStateComponent2.CurrentRoundWinGroupID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.CurrentRoundEndReason.ValueEquals(gameStateComponent2.CurrentRoundEndReason);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.VictoryRoundsCountList == gameStateComponent2.VictoryRoundsCountList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.FinalGameWinGroupID.Equals(gameStateComponent2.FinalGameWinGroupID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.FinalMatchEndReason.ValueEquals(gameStateComponent2.FinalMatchEndReason);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.RoundTeamScoreList == gameStateComponent2.RoundTeamScoreList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.TeamPointsList == gameStateComponent2.TeamPointsList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.TeamLevelList == gameStateComponent2.TeamLevelList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.TeamNum.Equals(gameStateComponent2.TeamNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.SingleDeathDontEndTheBattle.Equals(gameStateComponent2.SingleDeathDontEndTheBattle);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameStateComponent.PlayerInfos == gameStateComponent2.PlayerInfos;
		if (!flag)
		{
			return flag;
		}
		return flag && gameStateComponent.levelAtmosphereId.Equals(gameStateComponent2.levelAtmosphereId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameStateComponent gameStateComponent = ComponentSerializer<GameStateComponent>.Cast(from);
		GameStateComponent gameStateComponent2 = ComponentSerializer<GameStateComponent>.Cast(to);
		if (gameStateComponent == null || gameStateComponent2 == null)
		{
			return;
		}
		gameStateComponent2.NumTotalRounds = gameStateComponent.NumTotalRounds;
		gameStateComponent2.NumVictoryRounds = gameStateComponent.NumVictoryRounds;
		gameStateComponent2.HasFirstKill = gameStateComponent.HasFirstKill;
		gameStateComponent2.CurrentRound = gameStateComponent.CurrentRound;
		gameStateComponent2.CurrentRoundWinGroupID = gameStateComponent.CurrentRoundWinGroupID;
		gameStateComponent2.CurrentRoundEndReason = gameStateComponent.CurrentRoundEndReason;
		gameStateComponent2.VictoryRoundsCountList.Clear();
		foreach (int victoryRoundsCount in gameStateComponent.VictoryRoundsCountList)
		{
			gameStateComponent2.VictoryRoundsCountList.Add(victoryRoundsCount);
		}
		gameStateComponent2.VictoryRoundsCountList.Version = gameStateComponent.VictoryRoundsCountList.Version;
		gameStateComponent2.FinalGameWinGroupID = gameStateComponent.FinalGameWinGroupID;
		gameStateComponent2.FinalMatchEndReason = gameStateComponent.FinalMatchEndReason;
		gameStateComponent2.RoundTeamScoreList.Clear();
		foreach (int roundTeamScore in gameStateComponent.RoundTeamScoreList)
		{
			gameStateComponent2.RoundTeamScoreList.Add(roundTeamScore);
		}
		gameStateComponent2.RoundTeamScoreList.Version = gameStateComponent.RoundTeamScoreList.Version;
		gameStateComponent2.TeamPointsList.Clear();
		foreach (int teamPoints in gameStateComponent.TeamPointsList)
		{
			gameStateComponent2.TeamPointsList.Add(teamPoints);
		}
		gameStateComponent2.TeamPointsList.Version = gameStateComponent.TeamPointsList.Version;
		gameStateComponent2.TeamLevelList.Clear();
		foreach (int teamLevel in gameStateComponent.TeamLevelList)
		{
			gameStateComponent2.TeamLevelList.Add(teamLevel);
		}
		gameStateComponent2.TeamLevelList.Version = gameStateComponent.TeamLevelList.Version;
		gameStateComponent2.TeamNum = gameStateComponent.TeamNum;
		gameStateComponent2.SingleDeathDontEndTheBattle = gameStateComponent.SingleDeathDontEndTheBattle;
		gameStateComponent2.PlayerInfos.Clear();
		foreach (PlayerInfo playerInfo in gameStateComponent.PlayerInfos)
		{
			gameStateComponent2.PlayerInfos.Add(playerInfo);
		}
		gameStateComponent2.PlayerInfos.Version = gameStateComponent.PlayerInfos.Version;
		gameStateComponent2.levelAtmosphereId = gameStateComponent.levelAtmosphereId;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameStateComponent gameStateComponent = ComponentSerializer<GameStateComponent>.Cast(component);
		if (gameStateComponent != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddByte(gameStateComponent.NumTotalRounds);
			stream.AddByte(gameStateComponent.NumVictoryRounds);
			stream.AddByte(gameStateComponent.CurrentRound);
			stream.AddUInt(gameStateComponent.CurrentRoundWinGroupID);
			stream.AddByte((byte)gameStateComponent.CurrentRoundEndReason);
			stream.AddValueVersionList(gameStateComponent.VictoryRoundsCountList);
			stream.AddUInt(gameStateComponent.FinalGameWinGroupID);
			stream.AddByte((byte)gameStateComponent.FinalMatchEndReason);
			stream.AddValueVersionList(gameStateComponent.RoundTeamScoreList);
			stream.AddValueVersionList(gameStateComponent.TeamPointsList);
			stream.AddValueVersionList(gameStateComponent.TeamLevelList);
			stream.AddInt(gameStateComponent.TeamNum);
			stream.AddValueVersionList(gameStateComponent.PlayerInfos);
			stream.AddInt(gameStateComponent.levelAtmosphereId);
			ulong num = 0uL;
			if (gameStateComponent.HasFirstKill)
			{
				num |= 1;
			}
			if (gameStateComponent.SingleDeathDontEndTheBattle)
			{
				num |= 2;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		GameStateComponent gameStateComponent = ComponentSerializer<GameStateComponent>.Cast(component);
		if (gameStateComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(3);
		byte b = stream.ReadByte();
		if (b != gameStateComponent.NumTotalRounds)
		{
			gameStateComponent.NumTotalRounds = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b2 = stream.ReadByte();
		if (b2 != gameStateComponent.NumVictoryRounds)
		{
			gameStateComponent.NumVictoryRounds = b2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b3 = stream.ReadByte();
		if (b3 != gameStateComponent.CurrentRound)
		{
			gameStateComponent.CurrentRound = b3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != gameStateComponent.CurrentRoundWinGroupID)
		{
			gameStateComponent.CurrentRoundWinGroupID = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		RoundEndReason roundEndReason = (RoundEndReason)stream.ReadByte();
		if (roundEndReason != gameStateComponent.CurrentRoundEndReason)
		{
			gameStateComponent.CurrentRoundEndReason = roundEndReason;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameStateComponent.VictoryRoundsCountList);
		}
		else
		{
			stream.ReadValueVersionList(gameStateComponent.VictoryRoundsCountList);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != gameStateComponent.FinalGameWinGroupID)
		{
			gameStateComponent.FinalGameWinGroupID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		RoundEndReason roundEndReason2 = (RoundEndReason)stream.ReadByte();
		if (roundEndReason2 != gameStateComponent.FinalMatchEndReason)
		{
			gameStateComponent.FinalMatchEndReason = roundEndReason2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			gameStateComponent.OnRep_RoundTeamScoreList.SaveOldValueParam(gameStateComponent.RoundTeamScoreList);
			stream.ReadValueVersionList(gameStateComponent.RoundTeamScoreList);
			if (gameStateComponent.OnRep_RoundTeamScoreList.GetOldValueParam().Version != gameStateComponent.RoundTeamScoreList.Version)
			{
				gameStateComponent.OnRep_RoundTeamScoreList.SaveNewValueParam(gameStateComponent.RoundTeamScoreList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameStateComponent.OnRep_RoundTeamScoreList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(gameStateComponent.RoundTeamScoreList);
		}
		if (flag)
		{
			gameStateComponent.OnRep_TeamPointsList.SaveOldValueParam(gameStateComponent.TeamPointsList);
			stream.ReadValueVersionList(gameStateComponent.TeamPointsList);
			if (gameStateComponent.OnRep_TeamPointsList.GetOldValueParam().Version != gameStateComponent.TeamPointsList.Version)
			{
				gameStateComponent.OnRep_TeamPointsList.SaveNewValueParam(gameStateComponent.TeamPointsList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(gameStateComponent.OnRep_TeamPointsList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(gameStateComponent.TeamPointsList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameStateComponent.TeamLevelList);
		}
		else
		{
			stream.ReadValueVersionList(gameStateComponent.TeamLevelList);
		}
		int num3 = stream.ReadInt();
		if (num3 != gameStateComponent.TeamNum)
		{
			gameStateComponent.TeamNum = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameStateComponent.PlayerInfos);
		}
		else
		{
			stream.ReadValueVersionList(gameStateComponent.PlayerInfos);
		}
		int num4 = stream.ReadInt();
		if (num4 != gameStateComponent.levelAtmosphereId)
		{
			gameStateComponent.levelAtmosphereId = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		gameStateComponent.HasFirstKill = (num5 & 1) != 0;
		gameStateComponent.SingleDeathDontEndTheBattle = (num5 & 2) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}

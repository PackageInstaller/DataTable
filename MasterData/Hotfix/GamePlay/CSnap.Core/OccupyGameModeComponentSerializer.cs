#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class OccupyGameModeComponentSerializer : ComponentSerializer<OccupyGameModeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 44;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && (float)math.abs(num15 - num16) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		int num17 = lhs.ReadInt();
		int num18 = rhs.ReadInt();
		flag = flag && (float)math.abs(num17 - num18) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		int num19 = lhs.ReadInt();
		int num20 = rhs.ReadInt();
		flag = flag && (float)math.abs(num19 - num20) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		int num21 = lhs.ReadInt();
		int num22 = rhs.ReadInt();
		flag = flag && (float)math.abs(num21 - num22) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num21, num22);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		OccupyGameModeComponent occupyGameModeComponent = ComponentSerializer<OccupyGameModeComponent>.Cast(lhs);
		OccupyGameModeComponent occupyGameModeComponent2 = ComponentSerializer<OccupyGameModeComponent>.Cast(rhs);
		if (occupyGameModeComponent == null || occupyGameModeComponent2 == null)
		{
			return false;
		}
		bool flag = true && occupyGameModeComponent.OwnedTeamGroupId.Equals(occupyGameModeComponent2.OwnedTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyGameModeComponent.CompeteTeamGroupId.Equals(occupyGameModeComponent2.CompeteTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.ProgressUnlockTimeStamp - occupyGameModeComponent2.ProgressUnlockTimeStamp) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.ProgressRollbackTimeStamp - occupyGameModeComponent2.ProgressRollbackTimeStamp) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.NeedOverTime - occupyGameModeComponent2.NeedOverTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.StartOverTime - occupyGameModeComponent2.StartOverTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.TeamCompeteProgress - occupyGameModeComponent2.TeamCompeteProgress) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.TeamVictoryProgress1 - occupyGameModeComponent2.TeamVictoryProgress1) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.TeamVictoryProgress2 - occupyGameModeComponent2.TeamVictoryProgress2) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyGameModeComponent.LastCompeteChangeTime - occupyGameModeComponent2.LastCompeteChangeTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(occupyGameModeComponent.LastVictoryChangeTime - occupyGameModeComponent2.LastVictoryChangeTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		OccupyGameModeComponent occupyGameModeComponent = ComponentSerializer<OccupyGameModeComponent>.Cast(from);
		OccupyGameModeComponent occupyGameModeComponent2 = ComponentSerializer<OccupyGameModeComponent>.Cast(to);
		if (occupyGameModeComponent != null && occupyGameModeComponent2 != null)
		{
			occupyGameModeComponent2.OwnedTeamGroupId = occupyGameModeComponent.OwnedTeamGroupId;
			occupyGameModeComponent2.CompeteTeamGroupId = occupyGameModeComponent.CompeteTeamGroupId;
			occupyGameModeComponent2.ProgressUnlockTimeStamp = occupyGameModeComponent.ProgressUnlockTimeStamp;
			occupyGameModeComponent2.ProgressRollbackTimeStamp = occupyGameModeComponent.ProgressRollbackTimeStamp;
			occupyGameModeComponent2.NeedOverTime = occupyGameModeComponent.NeedOverTime;
			occupyGameModeComponent2.StartOverTime = occupyGameModeComponent.StartOverTime;
			occupyGameModeComponent2.TeamCompeteProgress = occupyGameModeComponent.TeamCompeteProgress;
			occupyGameModeComponent2.TeamVictoryProgress1 = occupyGameModeComponent.TeamVictoryProgress1;
			occupyGameModeComponent2.TeamVictoryProgress2 = occupyGameModeComponent.TeamVictoryProgress2;
			occupyGameModeComponent2.LastCompeteChangeTime = occupyGameModeComponent.LastCompeteChangeTime;
			occupyGameModeComponent2.LastVictoryChangeTime = occupyGameModeComponent.LastVictoryChangeTime;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		OccupyGameModeComponent occupyGameModeComponent = ComponentSerializer<OccupyGameModeComponent>.Cast(component);
		if (occupyGameModeComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(occupyGameModeComponent.OwnedTeamGroupId);
			stream.AddInt(occupyGameModeComponent.CompeteTeamGroupId);
			stream.AddInt((int)math.round(occupyGameModeComponent.ProgressUnlockTimeStamp * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.ProgressRollbackTimeStamp * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.NeedOverTime * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.StartOverTime * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.TeamCompeteProgress * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.TeamVictoryProgress1 * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.TeamVictoryProgress2 * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.LastCompeteChangeTime * 1000f));
			stream.AddInt((int)math.round(occupyGameModeComponent.LastVictoryChangeTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		OccupyGameModeComponent occupyGameModeComponent = ComponentSerializer<OccupyGameModeComponent>.Cast(component);
		if (occupyGameModeComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != occupyGameModeComponent.OwnedTeamGroupId)
		{
			occupyGameModeComponent.OwnedTeamGroupId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != occupyGameModeComponent.CompeteTeamGroupId)
		{
			occupyGameModeComponent.CompeteTeamGroupId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != occupyGameModeComponent.ProgressUnlockTimeStamp)
		{
			occupyGameModeComponent.ProgressUnlockTimeStamp = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != occupyGameModeComponent.ProgressRollbackTimeStamp)
		{
			occupyGameModeComponent.ProgressRollbackTimeStamp = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != occupyGameModeComponent.NeedOverTime)
		{
			occupyGameModeComponent.NeedOverTime = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != occupyGameModeComponent.StartOverTime)
		{
			occupyGameModeComponent.StartOverTime = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != occupyGameModeComponent.TeamCompeteProgress)
		{
			occupyGameModeComponent.TeamCompeteProgress = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num8 = (float)stream.ReadInt() / 1000f;
		if (num8 != occupyGameModeComponent.TeamVictoryProgress1)
		{
			occupyGameModeComponent.TeamVictoryProgress1 = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num9 = (float)stream.ReadInt() / 1000f;
		if (num9 != occupyGameModeComponent.TeamVictoryProgress2)
		{
			occupyGameModeComponent.TeamVictoryProgress2 = num9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num10 = (float)stream.ReadInt() / 1000f;
		if (num10 != occupyGameModeComponent.LastCompeteChangeTime)
		{
			occupyGameModeComponent.LastCompeteChangeTime = num10;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num11 = (float)stream.ReadInt() / 1000f;
		if (num11 != occupyGameModeComponent.LastVictoryChangeTime)
		{
			occupyGameModeComponent.LastVictoryChangeTime = num11;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

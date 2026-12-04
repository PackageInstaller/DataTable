#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class OccupyModeDataReliableMsgSerializer : ComponentSerializer<OccupyModeDataReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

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
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		uint num21 = lhs.ReadUInt();
		uint num22 = rhs.ReadUInt();
		flag = flag && num21.Equals(num22);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num21, num22);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		OccupyModeDataReliableMsg occupyModeDataReliableMsg = ComponentSerializer<OccupyModeDataReliableMsg>.Cast(lhs);
		OccupyModeDataReliableMsg occupyModeDataReliableMsg2 = ComponentSerializer<OccupyModeDataReliableMsg>.Cast(rhs);
		if (occupyModeDataReliableMsg == null || occupyModeDataReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && occupyModeDataReliableMsg.OwnedTeamGroupId.Equals(occupyModeDataReliableMsg2.OwnedTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyModeDataReliableMsg.CompeteTeamGroupId.Equals(occupyModeDataReliableMsg2.CompeteTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyModeDataReliableMsg.ProgressUnlockTimeStamp - occupyModeDataReliableMsg2.ProgressUnlockTimeStamp) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyModeDataReliableMsg.ProgressRollbackTimeStamp - occupyModeDataReliableMsg2.ProgressRollbackTimeStamp) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyModeDataReliableMsg.NeedOverTime - occupyModeDataReliableMsg2.NeedOverTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyModeDataReliableMsg.StartOverTime - occupyModeDataReliableMsg2.StartOverTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyModeDataReliableMsg.TeamVictoryProgress1 - occupyModeDataReliableMsg2.TeamVictoryProgress1) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(occupyModeDataReliableMsg.TeamVictoryProgress2 - occupyModeDataReliableMsg2.TeamVictoryProgress2) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyModeDataReliableMsg.Consumed.Equals(occupyModeDataReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyModeDataReliableMsg.RequestFrame.Equals(occupyModeDataReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyModeDataReliableMsg.CheckEntityID.Equals(occupyModeDataReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyModeDataReliableMsg.CheckKeepFrame.Equals(occupyModeDataReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && occupyModeDataReliableMsg.UnDiscard.Equals(occupyModeDataReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && occupyModeDataReliableMsg.WaitCheckEntity.Equals(occupyModeDataReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		OccupyModeDataReliableMsg occupyModeDataReliableMsg = ComponentSerializer<OccupyModeDataReliableMsg>.Cast(from);
		OccupyModeDataReliableMsg occupyModeDataReliableMsg2 = ComponentSerializer<OccupyModeDataReliableMsg>.Cast(to);
		if (occupyModeDataReliableMsg != null && occupyModeDataReliableMsg2 != null)
		{
			occupyModeDataReliableMsg2.OwnedTeamGroupId = occupyModeDataReliableMsg.OwnedTeamGroupId;
			occupyModeDataReliableMsg2.CompeteTeamGroupId = occupyModeDataReliableMsg.CompeteTeamGroupId;
			occupyModeDataReliableMsg2.ProgressUnlockTimeStamp = occupyModeDataReliableMsg.ProgressUnlockTimeStamp;
			occupyModeDataReliableMsg2.ProgressRollbackTimeStamp = occupyModeDataReliableMsg.ProgressRollbackTimeStamp;
			occupyModeDataReliableMsg2.NeedOverTime = occupyModeDataReliableMsg.NeedOverTime;
			occupyModeDataReliableMsg2.StartOverTime = occupyModeDataReliableMsg.StartOverTime;
			occupyModeDataReliableMsg2.TeamVictoryProgress1 = occupyModeDataReliableMsg.TeamVictoryProgress1;
			occupyModeDataReliableMsg2.TeamVictoryProgress2 = occupyModeDataReliableMsg.TeamVictoryProgress2;
			occupyModeDataReliableMsg2.Consumed = occupyModeDataReliableMsg.Consumed;
			occupyModeDataReliableMsg2.RequestFrame = occupyModeDataReliableMsg.RequestFrame;
			occupyModeDataReliableMsg2.CheckEntityID = occupyModeDataReliableMsg.CheckEntityID;
			occupyModeDataReliableMsg2.CheckKeepFrame = occupyModeDataReliableMsg.CheckKeepFrame;
			occupyModeDataReliableMsg2.UnDiscard = occupyModeDataReliableMsg.UnDiscard;
			occupyModeDataReliableMsg2.WaitCheckEntity = occupyModeDataReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		OccupyModeDataReliableMsg occupyModeDataReliableMsg = ComponentSerializer<OccupyModeDataReliableMsg>.Cast(component);
		if (occupyModeDataReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(occupyModeDataReliableMsg.OwnedTeamGroupId);
			stream.AddInt(occupyModeDataReliableMsg.CompeteTeamGroupId);
			stream.AddInt((int)math.round(occupyModeDataReliableMsg.ProgressUnlockTimeStamp * 1000f));
			stream.AddInt((int)math.round(occupyModeDataReliableMsg.ProgressRollbackTimeStamp * 1000f));
			stream.AddInt((int)math.round(occupyModeDataReliableMsg.NeedOverTime * 1000f));
			stream.AddInt((int)math.round(occupyModeDataReliableMsg.StartOverTime * 1000f));
			stream.AddInt((int)math.round(occupyModeDataReliableMsg.TeamVictoryProgress1 * 1000f));
			stream.AddInt((int)math.round(occupyModeDataReliableMsg.TeamVictoryProgress2 * 1000f));
			stream.AddUInt(occupyModeDataReliableMsg.RequestFrame);
			stream.AddUInt(occupyModeDataReliableMsg.CheckEntityID);
			stream.AddUInt(occupyModeDataReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (occupyModeDataReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (occupyModeDataReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (occupyModeDataReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		OccupyModeDataReliableMsg occupyModeDataReliableMsg = ComponentSerializer<OccupyModeDataReliableMsg>.Cast(component);
		if (occupyModeDataReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != occupyModeDataReliableMsg.OwnedTeamGroupId)
		{
			occupyModeDataReliableMsg.OwnedTeamGroupId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != occupyModeDataReliableMsg.CompeteTeamGroupId)
		{
			occupyModeDataReliableMsg.CompeteTeamGroupId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != occupyModeDataReliableMsg.ProgressUnlockTimeStamp)
		{
			occupyModeDataReliableMsg.ProgressUnlockTimeStamp = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != occupyModeDataReliableMsg.ProgressRollbackTimeStamp)
		{
			occupyModeDataReliableMsg.ProgressRollbackTimeStamp = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != occupyModeDataReliableMsg.NeedOverTime)
		{
			occupyModeDataReliableMsg.NeedOverTime = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != occupyModeDataReliableMsg.StartOverTime)
		{
			occupyModeDataReliableMsg.StartOverTime = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != occupyModeDataReliableMsg.TeamVictoryProgress1)
		{
			occupyModeDataReliableMsg.TeamVictoryProgress1 = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num8 = (float)stream.ReadInt() / 1000f;
		if (num8 != occupyModeDataReliableMsg.TeamVictoryProgress2)
		{
			occupyModeDataReliableMsg.TeamVictoryProgress2 = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != occupyModeDataReliableMsg.RequestFrame)
		{
			occupyModeDataReliableMsg.RequestFrame = num9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num10 = stream.ReadUInt();
		if (num10 != occupyModeDataReliableMsg.CheckEntityID)
		{
			occupyModeDataReliableMsg.CheckEntityID = num10;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num11 = stream.ReadUInt();
		if (num11 != occupyModeDataReliableMsg.CheckKeepFrame)
		{
			occupyModeDataReliableMsg.CheckKeepFrame = num11;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num12 = stream.ReadByte();
		occupyModeDataReliableMsg.Consumed = (num12 & 1) != 0;
		occupyModeDataReliableMsg.UnDiscard = (num12 & 2) != 0;
		occupyModeDataReliableMsg.WaitCheckEntity = (num12 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

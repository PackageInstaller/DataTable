#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class S2CMonsterKillRaceModeBattleStageReliableMsgSerializer : ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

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
		long num3 = lhs.ReadLong();
		long num4 = rhs.ReadLong();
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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>.Cast(lhs);
		S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg2 = ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>.Cast(rhs);
		if (s2CMonsterKillRaceModeBattleStageReliableMsg == null || s2CMonsterKillRaceModeBattleStageReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CMonsterKillRaceModeBattleStageReliableMsg.CurrentRound.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.CurrentRound);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeBattleStageReliableMsg.LevelMissionId.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.LevelMissionId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CMonsterKillRaceModeBattleStageReliableMsg.StartTime - s2CMonsterKillRaceModeBattleStageReliableMsg2.StartTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CMonsterKillRaceModeBattleStageReliableMsg.FinishTime - s2CMonsterKillRaceModeBattleStageReliableMsg2.FinishTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeBattleStageReliableMsg.Consumed.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeBattleStageReliableMsg.RequestFrame.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeBattleStageReliableMsg.CheckEntityID.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeBattleStageReliableMsg.CheckKeepFrame.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeBattleStageReliableMsg.UnDiscard.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CMonsterKillRaceModeBattleStageReliableMsg.WaitCheckEntity.Equals(s2CMonsterKillRaceModeBattleStageReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>.Cast(from);
		S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg2 = ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>.Cast(to);
		if (s2CMonsterKillRaceModeBattleStageReliableMsg != null && s2CMonsterKillRaceModeBattleStageReliableMsg2 != null)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg2.CurrentRound = s2CMonsterKillRaceModeBattleStageReliableMsg.CurrentRound;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.LevelMissionId = s2CMonsterKillRaceModeBattleStageReliableMsg.LevelMissionId;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.StartTime = s2CMonsterKillRaceModeBattleStageReliableMsg.StartTime;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.FinishTime = s2CMonsterKillRaceModeBattleStageReliableMsg.FinishTime;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.Consumed = s2CMonsterKillRaceModeBattleStageReliableMsg.Consumed;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.RequestFrame = s2CMonsterKillRaceModeBattleStageReliableMsg.RequestFrame;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.CheckEntityID = s2CMonsterKillRaceModeBattleStageReliableMsg.CheckEntityID;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.CheckKeepFrame = s2CMonsterKillRaceModeBattleStageReliableMsg.CheckKeepFrame;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.UnDiscard = s2CMonsterKillRaceModeBattleStageReliableMsg.UnDiscard;
			s2CMonsterKillRaceModeBattleStageReliableMsg2.WaitCheckEntity = s2CMonsterKillRaceModeBattleStageReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>.Cast(component);
		if (s2CMonsterKillRaceModeBattleStageReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(s2CMonsterKillRaceModeBattleStageReliableMsg.CurrentRound);
			stream.AddLong(s2CMonsterKillRaceModeBattleStageReliableMsg.LevelMissionId);
			stream.AddInt((int)math.round(s2CMonsterKillRaceModeBattleStageReliableMsg.StartTime * 1000f));
			stream.AddInt((int)math.round(s2CMonsterKillRaceModeBattleStageReliableMsg.FinishTime * 1000f));
			stream.AddUInt(s2CMonsterKillRaceModeBattleStageReliableMsg.RequestFrame);
			stream.AddUInt(s2CMonsterKillRaceModeBattleStageReliableMsg.CheckEntityID);
			stream.AddUInt(s2CMonsterKillRaceModeBattleStageReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CMonsterKillRaceModeBattleStageReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CMonsterKillRaceModeBattleStageReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CMonsterKillRaceModeBattleStageReliableMsg.WaitCheckEntity)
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
		S2CMonsterKillRaceModeBattleStageReliableMsg s2CMonsterKillRaceModeBattleStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeBattleStageReliableMsg>.Cast(component);
		if (s2CMonsterKillRaceModeBattleStageReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != s2CMonsterKillRaceModeBattleStageReliableMsg.CurrentRound)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.CurrentRound = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		long num2 = stream.ReadLong();
		if (num2 != s2CMonsterKillRaceModeBattleStageReliableMsg.LevelMissionId)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.LevelMissionId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != s2CMonsterKillRaceModeBattleStageReliableMsg.StartTime)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.StartTime = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != s2CMonsterKillRaceModeBattleStageReliableMsg.FinishTime)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.FinishTime = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != s2CMonsterKillRaceModeBattleStageReliableMsg.RequestFrame)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != s2CMonsterKillRaceModeBattleStageReliableMsg.CheckEntityID)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != s2CMonsterKillRaceModeBattleStageReliableMsg.CheckKeepFrame)
		{
			s2CMonsterKillRaceModeBattleStageReliableMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		s2CMonsterKillRaceModeBattleStageReliableMsg.Consumed = (num8 & 1) != 0;
		s2CMonsterKillRaceModeBattleStageReliableMsg.UnDiscard = (num8 & 2) != 0;
		s2CMonsterKillRaceModeBattleStageReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

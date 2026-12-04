#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class S2CMonsterKillRaceModeRestStageReliableMsgSerializer : ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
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
		S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>.Cast(lhs);
		S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg2 = ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>.Cast(rhs);
		if (s2CMonsterKillRaceModeRestStageReliableMsg == null || s2CMonsterKillRaceModeRestStageReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(s2CMonsterKillRaceModeRestStageReliableMsg.CurrentUseTime - s2CMonsterKillRaceModeRestStageReliableMsg2.CurrentUseTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CMonsterKillRaceModeRestStageReliableMsg.TotalTime - s2CMonsterKillRaceModeRestStageReliableMsg2.TotalTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CMonsterKillRaceModeRestStageReliableMsg.RestTimeInterval - s2CMonsterKillRaceModeRestStageReliableMsg2.RestTimeInterval) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(s2CMonsterKillRaceModeRestStageReliableMsg.FinishTime - s2CMonsterKillRaceModeRestStageReliableMsg2.FinishTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeRestStageReliableMsg.Consumed.Equals(s2CMonsterKillRaceModeRestStageReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeRestStageReliableMsg.RequestFrame.Equals(s2CMonsterKillRaceModeRestStageReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeRestStageReliableMsg.CheckEntityID.Equals(s2CMonsterKillRaceModeRestStageReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeRestStageReliableMsg.CheckKeepFrame.Equals(s2CMonsterKillRaceModeRestStageReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMonsterKillRaceModeRestStageReliableMsg.UnDiscard.Equals(s2CMonsterKillRaceModeRestStageReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CMonsterKillRaceModeRestStageReliableMsg.WaitCheckEntity.Equals(s2CMonsterKillRaceModeRestStageReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>.Cast(from);
		S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg2 = ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>.Cast(to);
		if (s2CMonsterKillRaceModeRestStageReliableMsg != null && s2CMonsterKillRaceModeRestStageReliableMsg2 != null)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg2.CurrentUseTime = s2CMonsterKillRaceModeRestStageReliableMsg.CurrentUseTime;
			s2CMonsterKillRaceModeRestStageReliableMsg2.TotalTime = s2CMonsterKillRaceModeRestStageReliableMsg.TotalTime;
			s2CMonsterKillRaceModeRestStageReliableMsg2.RestTimeInterval = s2CMonsterKillRaceModeRestStageReliableMsg.RestTimeInterval;
			s2CMonsterKillRaceModeRestStageReliableMsg2.FinishTime = s2CMonsterKillRaceModeRestStageReliableMsg.FinishTime;
			s2CMonsterKillRaceModeRestStageReliableMsg2.Consumed = s2CMonsterKillRaceModeRestStageReliableMsg.Consumed;
			s2CMonsterKillRaceModeRestStageReliableMsg2.RequestFrame = s2CMonsterKillRaceModeRestStageReliableMsg.RequestFrame;
			s2CMonsterKillRaceModeRestStageReliableMsg2.CheckEntityID = s2CMonsterKillRaceModeRestStageReliableMsg.CheckEntityID;
			s2CMonsterKillRaceModeRestStageReliableMsg2.CheckKeepFrame = s2CMonsterKillRaceModeRestStageReliableMsg.CheckKeepFrame;
			s2CMonsterKillRaceModeRestStageReliableMsg2.UnDiscard = s2CMonsterKillRaceModeRestStageReliableMsg.UnDiscard;
			s2CMonsterKillRaceModeRestStageReliableMsg2.WaitCheckEntity = s2CMonsterKillRaceModeRestStageReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>.Cast(component);
		if (s2CMonsterKillRaceModeRestStageReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(s2CMonsterKillRaceModeRestStageReliableMsg.CurrentUseTime * 1000f));
			stream.AddInt((int)math.round(s2CMonsterKillRaceModeRestStageReliableMsg.TotalTime * 1000f));
			stream.AddInt((int)math.round(s2CMonsterKillRaceModeRestStageReliableMsg.RestTimeInterval * 1000f));
			stream.AddInt((int)math.round(s2CMonsterKillRaceModeRestStageReliableMsg.FinishTime * 1000f));
			stream.AddUInt(s2CMonsterKillRaceModeRestStageReliableMsg.RequestFrame);
			stream.AddUInt(s2CMonsterKillRaceModeRestStageReliableMsg.CheckEntityID);
			stream.AddUInt(s2CMonsterKillRaceModeRestStageReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CMonsterKillRaceModeRestStageReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CMonsterKillRaceModeRestStageReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CMonsterKillRaceModeRestStageReliableMsg.WaitCheckEntity)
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
		S2CMonsterKillRaceModeRestStageReliableMsg s2CMonsterKillRaceModeRestStageReliableMsg = ComponentSerializer<S2CMonsterKillRaceModeRestStageReliableMsg>.Cast(component);
		if (s2CMonsterKillRaceModeRestStageReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != s2CMonsterKillRaceModeRestStageReliableMsg.CurrentUseTime)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.CurrentUseTime = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != s2CMonsterKillRaceModeRestStageReliableMsg.TotalTime)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.TotalTime = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != s2CMonsterKillRaceModeRestStageReliableMsg.RestTimeInterval)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.RestTimeInterval = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != s2CMonsterKillRaceModeRestStageReliableMsg.FinishTime)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.FinishTime = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != s2CMonsterKillRaceModeRestStageReliableMsg.RequestFrame)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != s2CMonsterKillRaceModeRestStageReliableMsg.CheckEntityID)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != s2CMonsterKillRaceModeRestStageReliableMsg.CheckKeepFrame)
		{
			s2CMonsterKillRaceModeRestStageReliableMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		s2CMonsterKillRaceModeRestStageReliableMsg.Consumed = (num8 & 1) != 0;
		s2CMonsterKillRaceModeRestStageReliableMsg.UnDiscard = (num8 & 2) != 0;
		s2CMonsterKillRaceModeRestStageReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

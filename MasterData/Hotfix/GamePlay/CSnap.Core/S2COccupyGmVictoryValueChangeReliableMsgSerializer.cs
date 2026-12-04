#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2COccupyGmVictoryValueChangeReliableMsgSerializer : ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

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
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2COccupyGmVictoryValueChangeReliableMsg s2COccupyGmVictoryValueChangeReliableMsg = ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>.Cast(lhs);
		S2COccupyGmVictoryValueChangeReliableMsg s2COccupyGmVictoryValueChangeReliableMsg2 = ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>.Cast(rhs);
		if (s2COccupyGmVictoryValueChangeReliableMsg == null || s2COccupyGmVictoryValueChangeReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2COccupyGmVictoryValueChangeReliableMsg.TeamId.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.TeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmVictoryValueChangeReliableMsg.Value.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.Value);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmVictoryValueChangeReliableMsg.Consumed.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmVictoryValueChangeReliableMsg.RequestFrame.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmVictoryValueChangeReliableMsg.CheckEntityID.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmVictoryValueChangeReliableMsg.CheckKeepFrame.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmVictoryValueChangeReliableMsg.UnDiscard.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2COccupyGmVictoryValueChangeReliableMsg.WaitCheckEntity.Equals(s2COccupyGmVictoryValueChangeReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2COccupyGmVictoryValueChangeReliableMsg s2COccupyGmVictoryValueChangeReliableMsg = ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>.Cast(from);
		S2COccupyGmVictoryValueChangeReliableMsg s2COccupyGmVictoryValueChangeReliableMsg2 = ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>.Cast(to);
		if (s2COccupyGmVictoryValueChangeReliableMsg != null && s2COccupyGmVictoryValueChangeReliableMsg2 != null)
		{
			s2COccupyGmVictoryValueChangeReliableMsg2.TeamId = s2COccupyGmVictoryValueChangeReliableMsg.TeamId;
			s2COccupyGmVictoryValueChangeReliableMsg2.Value = s2COccupyGmVictoryValueChangeReliableMsg.Value;
			s2COccupyGmVictoryValueChangeReliableMsg2.Consumed = s2COccupyGmVictoryValueChangeReliableMsg.Consumed;
			s2COccupyGmVictoryValueChangeReliableMsg2.RequestFrame = s2COccupyGmVictoryValueChangeReliableMsg.RequestFrame;
			s2COccupyGmVictoryValueChangeReliableMsg2.CheckEntityID = s2COccupyGmVictoryValueChangeReliableMsg.CheckEntityID;
			s2COccupyGmVictoryValueChangeReliableMsg2.CheckKeepFrame = s2COccupyGmVictoryValueChangeReliableMsg.CheckKeepFrame;
			s2COccupyGmVictoryValueChangeReliableMsg2.UnDiscard = s2COccupyGmVictoryValueChangeReliableMsg.UnDiscard;
			s2COccupyGmVictoryValueChangeReliableMsg2.WaitCheckEntity = s2COccupyGmVictoryValueChangeReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2COccupyGmVictoryValueChangeReliableMsg s2COccupyGmVictoryValueChangeReliableMsg = ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>.Cast(component);
		if (s2COccupyGmVictoryValueChangeReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(s2COccupyGmVictoryValueChangeReliableMsg.TeamId);
			stream.AddInt(s2COccupyGmVictoryValueChangeReliableMsg.Value);
			stream.AddUInt(s2COccupyGmVictoryValueChangeReliableMsg.RequestFrame);
			stream.AddUInt(s2COccupyGmVictoryValueChangeReliableMsg.CheckEntityID);
			stream.AddUInt(s2COccupyGmVictoryValueChangeReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2COccupyGmVictoryValueChangeReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2COccupyGmVictoryValueChangeReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2COccupyGmVictoryValueChangeReliableMsg.WaitCheckEntity)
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
		S2COccupyGmVictoryValueChangeReliableMsg s2COccupyGmVictoryValueChangeReliableMsg = ComponentSerializer<S2COccupyGmVictoryValueChangeReliableMsg>.Cast(component);
		if (s2COccupyGmVictoryValueChangeReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != s2COccupyGmVictoryValueChangeReliableMsg.TeamId)
		{
			s2COccupyGmVictoryValueChangeReliableMsg.TeamId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != s2COccupyGmVictoryValueChangeReliableMsg.Value)
		{
			s2COccupyGmVictoryValueChangeReliableMsg.Value = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2COccupyGmVictoryValueChangeReliableMsg.RequestFrame)
		{
			s2COccupyGmVictoryValueChangeReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2COccupyGmVictoryValueChangeReliableMsg.CheckEntityID)
		{
			s2COccupyGmVictoryValueChangeReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != s2COccupyGmVictoryValueChangeReliableMsg.CheckKeepFrame)
		{
			s2COccupyGmVictoryValueChangeReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		s2COccupyGmVictoryValueChangeReliableMsg.Consumed = (num6 & 1) != 0;
		s2COccupyGmVictoryValueChangeReliableMsg.UnDiscard = (num6 & 2) != 0;
		s2COccupyGmVictoryValueChangeReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2COccupyGmMemberValueChangeReliableMsgSerializer : ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>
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
		S2COccupyGmMemberValueChangeReliableMsg s2COccupyGmMemberValueChangeReliableMsg = ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>.Cast(lhs);
		S2COccupyGmMemberValueChangeReliableMsg s2COccupyGmMemberValueChangeReliableMsg2 = ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>.Cast(rhs);
		if (s2COccupyGmMemberValueChangeReliableMsg == null || s2COccupyGmMemberValueChangeReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2COccupyGmMemberValueChangeReliableMsg.TeamId.Equals(s2COccupyGmMemberValueChangeReliableMsg2.TeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmMemberValueChangeReliableMsg.Value.Equals(s2COccupyGmMemberValueChangeReliableMsg2.Value);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmMemberValueChangeReliableMsg.Consumed.Equals(s2COccupyGmMemberValueChangeReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmMemberValueChangeReliableMsg.RequestFrame.Equals(s2COccupyGmMemberValueChangeReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmMemberValueChangeReliableMsg.CheckEntityID.Equals(s2COccupyGmMemberValueChangeReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmMemberValueChangeReliableMsg.CheckKeepFrame.Equals(s2COccupyGmMemberValueChangeReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2COccupyGmMemberValueChangeReliableMsg.UnDiscard.Equals(s2COccupyGmMemberValueChangeReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2COccupyGmMemberValueChangeReliableMsg.WaitCheckEntity.Equals(s2COccupyGmMemberValueChangeReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2COccupyGmMemberValueChangeReliableMsg s2COccupyGmMemberValueChangeReliableMsg = ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>.Cast(from);
		S2COccupyGmMemberValueChangeReliableMsg s2COccupyGmMemberValueChangeReliableMsg2 = ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>.Cast(to);
		if (s2COccupyGmMemberValueChangeReliableMsg != null && s2COccupyGmMemberValueChangeReliableMsg2 != null)
		{
			s2COccupyGmMemberValueChangeReliableMsg2.TeamId = s2COccupyGmMemberValueChangeReliableMsg.TeamId;
			s2COccupyGmMemberValueChangeReliableMsg2.Value = s2COccupyGmMemberValueChangeReliableMsg.Value;
			s2COccupyGmMemberValueChangeReliableMsg2.Consumed = s2COccupyGmMemberValueChangeReliableMsg.Consumed;
			s2COccupyGmMemberValueChangeReliableMsg2.RequestFrame = s2COccupyGmMemberValueChangeReliableMsg.RequestFrame;
			s2COccupyGmMemberValueChangeReliableMsg2.CheckEntityID = s2COccupyGmMemberValueChangeReliableMsg.CheckEntityID;
			s2COccupyGmMemberValueChangeReliableMsg2.CheckKeepFrame = s2COccupyGmMemberValueChangeReliableMsg.CheckKeepFrame;
			s2COccupyGmMemberValueChangeReliableMsg2.UnDiscard = s2COccupyGmMemberValueChangeReliableMsg.UnDiscard;
			s2COccupyGmMemberValueChangeReliableMsg2.WaitCheckEntity = s2COccupyGmMemberValueChangeReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2COccupyGmMemberValueChangeReliableMsg s2COccupyGmMemberValueChangeReliableMsg = ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>.Cast(component);
		if (s2COccupyGmMemberValueChangeReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(s2COccupyGmMemberValueChangeReliableMsg.TeamId);
			stream.AddInt(s2COccupyGmMemberValueChangeReliableMsg.Value);
			stream.AddUInt(s2COccupyGmMemberValueChangeReliableMsg.RequestFrame);
			stream.AddUInt(s2COccupyGmMemberValueChangeReliableMsg.CheckEntityID);
			stream.AddUInt(s2COccupyGmMemberValueChangeReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2COccupyGmMemberValueChangeReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2COccupyGmMemberValueChangeReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2COccupyGmMemberValueChangeReliableMsg.WaitCheckEntity)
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
		S2COccupyGmMemberValueChangeReliableMsg s2COccupyGmMemberValueChangeReliableMsg = ComponentSerializer<S2COccupyGmMemberValueChangeReliableMsg>.Cast(component);
		if (s2COccupyGmMemberValueChangeReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != s2COccupyGmMemberValueChangeReliableMsg.TeamId)
		{
			s2COccupyGmMemberValueChangeReliableMsg.TeamId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != s2COccupyGmMemberValueChangeReliableMsg.Value)
		{
			s2COccupyGmMemberValueChangeReliableMsg.Value = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2COccupyGmMemberValueChangeReliableMsg.RequestFrame)
		{
			s2COccupyGmMemberValueChangeReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2COccupyGmMemberValueChangeReliableMsg.CheckEntityID)
		{
			s2COccupyGmMemberValueChangeReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != s2COccupyGmMemberValueChangeReliableMsg.CheckKeepFrame)
		{
			s2COccupyGmMemberValueChangeReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		s2COccupyGmMemberValueChangeReliableMsg.Consumed = (num6 & 1) != 0;
		s2COccupyGmMemberValueChangeReliableMsg.UnDiscard = (num6 & 2) != 0;
		s2COccupyGmMemberValueChangeReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CAFKReliableMsgSerializer : ComponentSerializer<S2CAFKReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CAFKReliableMsg s2CAFKReliableMsg = ComponentSerializer<S2CAFKReliableMsg>.Cast(lhs);
		S2CAFKReliableMsg s2CAFKReliableMsg2 = ComponentSerializer<S2CAFKReliableMsg>.Cast(rhs);
		if (s2CAFKReliableMsg == null || s2CAFKReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CAFKReliableMsg.playerEntityId.Equals(s2CAFKReliableMsg2.playerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.isWarn.Equals(s2CAFKReliableMsg2.isWarn);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.isKick.Equals(s2CAFKReliableMsg2.isKick);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.Consumed.Equals(s2CAFKReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.RequestFrame.Equals(s2CAFKReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.CheckEntityID.Equals(s2CAFKReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.CheckKeepFrame.Equals(s2CAFKReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CAFKReliableMsg.UnDiscard.Equals(s2CAFKReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CAFKReliableMsg.WaitCheckEntity.Equals(s2CAFKReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CAFKReliableMsg s2CAFKReliableMsg = ComponentSerializer<S2CAFKReliableMsg>.Cast(from);
		S2CAFKReliableMsg s2CAFKReliableMsg2 = ComponentSerializer<S2CAFKReliableMsg>.Cast(to);
		if (s2CAFKReliableMsg != null && s2CAFKReliableMsg2 != null)
		{
			s2CAFKReliableMsg2.playerEntityId = s2CAFKReliableMsg.playerEntityId;
			s2CAFKReliableMsg2.isWarn = s2CAFKReliableMsg.isWarn;
			s2CAFKReliableMsg2.isKick = s2CAFKReliableMsg.isKick;
			s2CAFKReliableMsg2.Consumed = s2CAFKReliableMsg.Consumed;
			s2CAFKReliableMsg2.RequestFrame = s2CAFKReliableMsg.RequestFrame;
			s2CAFKReliableMsg2.CheckEntityID = s2CAFKReliableMsg.CheckEntityID;
			s2CAFKReliableMsg2.CheckKeepFrame = s2CAFKReliableMsg.CheckKeepFrame;
			s2CAFKReliableMsg2.UnDiscard = s2CAFKReliableMsg.UnDiscard;
			s2CAFKReliableMsg2.WaitCheckEntity = s2CAFKReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CAFKReliableMsg s2CAFKReliableMsg = ComponentSerializer<S2CAFKReliableMsg>.Cast(component);
		if (s2CAFKReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(s2CAFKReliableMsg.playerEntityId);
			stream.AddUInt(s2CAFKReliableMsg.RequestFrame);
			stream.AddUInt(s2CAFKReliableMsg.CheckEntityID);
			stream.AddUInt(s2CAFKReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CAFKReliableMsg.isWarn)
			{
				num |= 1;
			}
			if (s2CAFKReliableMsg.isKick)
			{
				num |= 2;
			}
			if (s2CAFKReliableMsg.Consumed)
			{
				num |= 4;
			}
			if (s2CAFKReliableMsg.UnDiscard)
			{
				num |= 8;
			}
			if (s2CAFKReliableMsg.WaitCheckEntity)
			{
				num |= 0x10;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		S2CAFKReliableMsg s2CAFKReliableMsg = ComponentSerializer<S2CAFKReliableMsg>.Cast(component);
		if (s2CAFKReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != s2CAFKReliableMsg.playerEntityId)
		{
			s2CAFKReliableMsg.playerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CAFKReliableMsg.RequestFrame)
		{
			s2CAFKReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CAFKReliableMsg.CheckEntityID)
		{
			s2CAFKReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2CAFKReliableMsg.CheckKeepFrame)
		{
			s2CAFKReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		s2CAFKReliableMsg.isWarn = (num5 & 1) != 0;
		s2CAFKReliableMsg.isKick = (num5 & 2) != 0;
		s2CAFKReliableMsg.Consumed = (num5 & 4) != 0;
		s2CAFKReliableMsg.UnDiscard = (num5 & 8) != 0;
		s2CAFKReliableMsg.WaitCheckEntity = (num5 & 0x10) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

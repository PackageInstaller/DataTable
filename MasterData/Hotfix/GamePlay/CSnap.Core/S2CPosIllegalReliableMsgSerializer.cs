#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CPosIllegalReliableMsgSerializer : ComponentSerializer<S2CPosIllegalReliableMsg>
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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CPosIllegalReliableMsg s2CPosIllegalReliableMsg = ComponentSerializer<S2CPosIllegalReliableMsg>.Cast(lhs);
		S2CPosIllegalReliableMsg s2CPosIllegalReliableMsg2 = ComponentSerializer<S2CPosIllegalReliableMsg>.Cast(rhs);
		if (s2CPosIllegalReliableMsg == null || s2CPosIllegalReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CPosIllegalReliableMsg.PlayerEntityId.Equals(s2CPosIllegalReliableMsg2.PlayerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPosIllegalReliableMsg.Consumed.Equals(s2CPosIllegalReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPosIllegalReliableMsg.RequestFrame.Equals(s2CPosIllegalReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPosIllegalReliableMsg.CheckEntityID.Equals(s2CPosIllegalReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPosIllegalReliableMsg.CheckKeepFrame.Equals(s2CPosIllegalReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPosIllegalReliableMsg.UnDiscard.Equals(s2CPosIllegalReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CPosIllegalReliableMsg.WaitCheckEntity.Equals(s2CPosIllegalReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CPosIllegalReliableMsg s2CPosIllegalReliableMsg = ComponentSerializer<S2CPosIllegalReliableMsg>.Cast(from);
		S2CPosIllegalReliableMsg s2CPosIllegalReliableMsg2 = ComponentSerializer<S2CPosIllegalReliableMsg>.Cast(to);
		if (s2CPosIllegalReliableMsg != null && s2CPosIllegalReliableMsg2 != null)
		{
			s2CPosIllegalReliableMsg2.PlayerEntityId = s2CPosIllegalReliableMsg.PlayerEntityId;
			s2CPosIllegalReliableMsg2.Consumed = s2CPosIllegalReliableMsg.Consumed;
			s2CPosIllegalReliableMsg2.RequestFrame = s2CPosIllegalReliableMsg.RequestFrame;
			s2CPosIllegalReliableMsg2.CheckEntityID = s2CPosIllegalReliableMsg.CheckEntityID;
			s2CPosIllegalReliableMsg2.CheckKeepFrame = s2CPosIllegalReliableMsg.CheckKeepFrame;
			s2CPosIllegalReliableMsg2.UnDiscard = s2CPosIllegalReliableMsg.UnDiscard;
			s2CPosIllegalReliableMsg2.WaitCheckEntity = s2CPosIllegalReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CPosIllegalReliableMsg s2CPosIllegalReliableMsg = ComponentSerializer<S2CPosIllegalReliableMsg>.Cast(component);
		if (s2CPosIllegalReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(s2CPosIllegalReliableMsg.PlayerEntityId);
			stream.AddUInt(s2CPosIllegalReliableMsg.RequestFrame);
			stream.AddUInt(s2CPosIllegalReliableMsg.CheckEntityID);
			stream.AddUInt(s2CPosIllegalReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CPosIllegalReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CPosIllegalReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CPosIllegalReliableMsg.WaitCheckEntity)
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
		S2CPosIllegalReliableMsg s2CPosIllegalReliableMsg = ComponentSerializer<S2CPosIllegalReliableMsg>.Cast(component);
		if (s2CPosIllegalReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != s2CPosIllegalReliableMsg.PlayerEntityId)
		{
			s2CPosIllegalReliableMsg.PlayerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CPosIllegalReliableMsg.RequestFrame)
		{
			s2CPosIllegalReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CPosIllegalReliableMsg.CheckEntityID)
		{
			s2CPosIllegalReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2CPosIllegalReliableMsg.CheckKeepFrame)
		{
			s2CPosIllegalReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		s2CPosIllegalReliableMsg.Consumed = (num5 & 1) != 0;
		s2CPosIllegalReliableMsg.UnDiscard = (num5 & 2) != 0;
		s2CPosIllegalReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

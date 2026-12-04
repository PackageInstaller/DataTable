#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CBotTagReliableMsgSerializer : ComponentSerializer<S2CBotTagReliableMsg>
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
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CBotTagReliableMsg s2CBotTagReliableMsg = ComponentSerializer<S2CBotTagReliableMsg>.Cast(lhs);
		S2CBotTagReliableMsg s2CBotTagReliableMsg2 = ComponentSerializer<S2CBotTagReliableMsg>.Cast(rhs);
		if (s2CBotTagReliableMsg == null || s2CBotTagReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CBotTagReliableMsg.EntityId.Equals(s2CBotTagReliableMsg2.EntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBotTagReliableMsg.IsBot.Equals(s2CBotTagReliableMsg2.IsBot);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBotTagReliableMsg.Consumed.Equals(s2CBotTagReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBotTagReliableMsg.RequestFrame.Equals(s2CBotTagReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBotTagReliableMsg.CheckEntityID.Equals(s2CBotTagReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBotTagReliableMsg.CheckKeepFrame.Equals(s2CBotTagReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBotTagReliableMsg.UnDiscard.Equals(s2CBotTagReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CBotTagReliableMsg.WaitCheckEntity.Equals(s2CBotTagReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CBotTagReliableMsg s2CBotTagReliableMsg = ComponentSerializer<S2CBotTagReliableMsg>.Cast(from);
		S2CBotTagReliableMsg s2CBotTagReliableMsg2 = ComponentSerializer<S2CBotTagReliableMsg>.Cast(to);
		if (s2CBotTagReliableMsg != null && s2CBotTagReliableMsg2 != null)
		{
			s2CBotTagReliableMsg2.EntityId = s2CBotTagReliableMsg.EntityId;
			s2CBotTagReliableMsg2.IsBot = s2CBotTagReliableMsg.IsBot;
			s2CBotTagReliableMsg2.Consumed = s2CBotTagReliableMsg.Consumed;
			s2CBotTagReliableMsg2.RequestFrame = s2CBotTagReliableMsg.RequestFrame;
			s2CBotTagReliableMsg2.CheckEntityID = s2CBotTagReliableMsg.CheckEntityID;
			s2CBotTagReliableMsg2.CheckKeepFrame = s2CBotTagReliableMsg.CheckKeepFrame;
			s2CBotTagReliableMsg2.UnDiscard = s2CBotTagReliableMsg.UnDiscard;
			s2CBotTagReliableMsg2.WaitCheckEntity = s2CBotTagReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CBotTagReliableMsg s2CBotTagReliableMsg = ComponentSerializer<S2CBotTagReliableMsg>.Cast(component);
		if (s2CBotTagReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(s2CBotTagReliableMsg.EntityId);
			stream.AddUInt(s2CBotTagReliableMsg.RequestFrame);
			stream.AddUInt(s2CBotTagReliableMsg.CheckEntityID);
			stream.AddUInt(s2CBotTagReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CBotTagReliableMsg.IsBot)
			{
				num |= 1;
			}
			if (s2CBotTagReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (s2CBotTagReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (s2CBotTagReliableMsg.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		S2CBotTagReliableMsg s2CBotTagReliableMsg = ComponentSerializer<S2CBotTagReliableMsg>.Cast(component);
		if (s2CBotTagReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != s2CBotTagReliableMsg.EntityId)
		{
			s2CBotTagReliableMsg.EntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CBotTagReliableMsg.RequestFrame)
		{
			s2CBotTagReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CBotTagReliableMsg.CheckEntityID)
		{
			s2CBotTagReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2CBotTagReliableMsg.CheckKeepFrame)
		{
			s2CBotTagReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		s2CBotTagReliableMsg.IsBot = (num5 & 1) != 0;
		s2CBotTagReliableMsg.Consumed = (num5 & 2) != 0;
		s2CBotTagReliableMsg.UnDiscard = (num5 & 4) != 0;
		s2CBotTagReliableMsg.WaitCheckEntity = (num5 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

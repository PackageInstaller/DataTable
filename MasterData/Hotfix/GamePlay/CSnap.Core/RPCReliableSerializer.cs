#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RPCReliableSerializer : ComponentSerializer<RPCReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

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
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		CommandID commandID = (CommandID)lhs.ReadInt();
		CommandID commandID2 = (CommandID)rhs.ReadInt();
		flag = flag && commandID.ValueEquals(commandID2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, commandID, commandID2);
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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RPCReliable rPCReliable = ComponentSerializer<RPCReliable>.Cast(lhs);
		RPCReliable rPCReliable2 = ComponentSerializer<RPCReliable>.Cast(rhs);
		if (rPCReliable == null || rPCReliable2 == null)
		{
			return false;
		}
		bool flag = true && rPCReliable.sender.Equals(rPCReliable2.sender);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.receiver.Equals(rPCReliable2.receiver);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.commandID.ValueEquals(rPCReliable2.commandID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.Consumed.Equals(rPCReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.RequestFrame.Equals(rPCReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.CheckEntityID.Equals(rPCReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.CheckKeepFrame.Equals(rPCReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && rPCReliable.UnDiscard.Equals(rPCReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && rPCReliable.WaitCheckEntity.Equals(rPCReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RPCReliable rPCReliable = ComponentSerializer<RPCReliable>.Cast(from);
		RPCReliable rPCReliable2 = ComponentSerializer<RPCReliable>.Cast(to);
		if (rPCReliable != null && rPCReliable2 != null)
		{
			rPCReliable2.sender = rPCReliable.sender;
			rPCReliable2.receiver = rPCReliable.receiver;
			rPCReliable2.commandID = rPCReliable.commandID;
			rPCReliable2.Consumed = rPCReliable.Consumed;
			rPCReliable2.RequestFrame = rPCReliable.RequestFrame;
			rPCReliable2.CheckEntityID = rPCReliable.CheckEntityID;
			rPCReliable2.CheckKeepFrame = rPCReliable.CheckKeepFrame;
			rPCReliable2.UnDiscard = rPCReliable.UnDiscard;
			rPCReliable2.WaitCheckEntity = rPCReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RPCReliable rPCReliable = ComponentSerializer<RPCReliable>.Cast(component);
		if (rPCReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(rPCReliable.sender);
			stream.AddUInt(rPCReliable.receiver);
			stream.AddInt((int)rPCReliable.commandID);
			stream.AddUInt(rPCReliable.RequestFrame);
			stream.AddUInt(rPCReliable.CheckEntityID);
			stream.AddUInt(rPCReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (rPCReliable.Consumed)
			{
				num |= 1;
			}
			if (rPCReliable.UnDiscard)
			{
				num |= 2;
			}
			if (rPCReliable.WaitCheckEntity)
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
		RPCReliable rPCReliable = ComponentSerializer<RPCReliable>.Cast(component);
		if (rPCReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != rPCReliable.sender)
		{
			rPCReliable.sender = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != rPCReliable.receiver)
		{
			rPCReliable.receiver = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		CommandID commandID = (CommandID)stream.ReadInt();
		if (commandID != rPCReliable.commandID)
		{
			rPCReliable.commandID = commandID;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != rPCReliable.RequestFrame)
		{
			rPCReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != rPCReliable.CheckEntityID)
		{
			rPCReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != rPCReliable.CheckKeepFrame)
		{
			rPCReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		rPCReliable.Consumed = (num6 & 1) != 0;
		rPCReliable.UnDiscard = (num6 & 2) != 0;
		rPCReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

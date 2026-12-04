#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class C2SAFKInputReliableMsgSerializer : ComponentSerializer<C2SAFKInputReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 13;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		C2SAFKInputReliableMsg c2SAFKInputReliableMsg = ComponentSerializer<C2SAFKInputReliableMsg>.Cast(lhs);
		C2SAFKInputReliableMsg c2SAFKInputReliableMsg2 = ComponentSerializer<C2SAFKInputReliableMsg>.Cast(rhs);
		if (c2SAFKInputReliableMsg == null || c2SAFKInputReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && c2SAFKInputReliableMsg.Consumed.Equals(c2SAFKInputReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAFKInputReliableMsg.RequestFrame.Equals(c2SAFKInputReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAFKInputReliableMsg.CheckEntityID.Equals(c2SAFKInputReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAFKInputReliableMsg.CheckKeepFrame.Equals(c2SAFKInputReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAFKInputReliableMsg.UnDiscard.Equals(c2SAFKInputReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && c2SAFKInputReliableMsg.WaitCheckEntity.Equals(c2SAFKInputReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		C2SAFKInputReliableMsg c2SAFKInputReliableMsg = ComponentSerializer<C2SAFKInputReliableMsg>.Cast(from);
		C2SAFKInputReliableMsg c2SAFKInputReliableMsg2 = ComponentSerializer<C2SAFKInputReliableMsg>.Cast(to);
		if (c2SAFKInputReliableMsg != null && c2SAFKInputReliableMsg2 != null)
		{
			c2SAFKInputReliableMsg2.Consumed = c2SAFKInputReliableMsg.Consumed;
			c2SAFKInputReliableMsg2.RequestFrame = c2SAFKInputReliableMsg.RequestFrame;
			c2SAFKInputReliableMsg2.CheckEntityID = c2SAFKInputReliableMsg.CheckEntityID;
			c2SAFKInputReliableMsg2.CheckKeepFrame = c2SAFKInputReliableMsg.CheckKeepFrame;
			c2SAFKInputReliableMsg2.UnDiscard = c2SAFKInputReliableMsg.UnDiscard;
			c2SAFKInputReliableMsg2.WaitCheckEntity = c2SAFKInputReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		C2SAFKInputReliableMsg c2SAFKInputReliableMsg = ComponentSerializer<C2SAFKInputReliableMsg>.Cast(component);
		if (c2SAFKInputReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(c2SAFKInputReliableMsg.RequestFrame);
			stream.AddUInt(c2SAFKInputReliableMsg.CheckEntityID);
			stream.AddUInt(c2SAFKInputReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (c2SAFKInputReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (c2SAFKInputReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (c2SAFKInputReliableMsg.WaitCheckEntity)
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
		C2SAFKInputReliableMsg c2SAFKInputReliableMsg = ComponentSerializer<C2SAFKInputReliableMsg>.Cast(component);
		if (c2SAFKInputReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != c2SAFKInputReliableMsg.RequestFrame)
		{
			c2SAFKInputReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != c2SAFKInputReliableMsg.CheckEntityID)
		{
			c2SAFKInputReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != c2SAFKInputReliableMsg.CheckKeepFrame)
		{
			c2SAFKInputReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		c2SAFKInputReliableMsg.Consumed = (num4 & 1) != 0;
		c2SAFKInputReliableMsg.UnDiscard = (num4 & 2) != 0;
		c2SAFKInputReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

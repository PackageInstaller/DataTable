#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AllDeadGiveUpRescueReliableMsgSerializer : ComponentSerializer<AllDeadGiveUpRescueReliableMsg>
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
		AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg = ComponentSerializer<AllDeadGiveUpRescueReliableMsg>.Cast(lhs);
		AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg2 = ComponentSerializer<AllDeadGiveUpRescueReliableMsg>.Cast(rhs);
		if (allDeadGiveUpRescueReliableMsg == null || allDeadGiveUpRescueReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && allDeadGiveUpRescueReliableMsg.RoleId.Equals(allDeadGiveUpRescueReliableMsg2.RoleId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && allDeadGiveUpRescueReliableMsg.Consumed.Equals(allDeadGiveUpRescueReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && allDeadGiveUpRescueReliableMsg.RequestFrame.Equals(allDeadGiveUpRescueReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && allDeadGiveUpRescueReliableMsg.CheckEntityID.Equals(allDeadGiveUpRescueReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && allDeadGiveUpRescueReliableMsg.CheckKeepFrame.Equals(allDeadGiveUpRescueReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && allDeadGiveUpRescueReliableMsg.UnDiscard.Equals(allDeadGiveUpRescueReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && allDeadGiveUpRescueReliableMsg.WaitCheckEntity.Equals(allDeadGiveUpRescueReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg = ComponentSerializer<AllDeadGiveUpRescueReliableMsg>.Cast(from);
		AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg2 = ComponentSerializer<AllDeadGiveUpRescueReliableMsg>.Cast(to);
		if (allDeadGiveUpRescueReliableMsg != null && allDeadGiveUpRescueReliableMsg2 != null)
		{
			allDeadGiveUpRescueReliableMsg2.RoleId = allDeadGiveUpRescueReliableMsg.RoleId;
			allDeadGiveUpRescueReliableMsg2.Consumed = allDeadGiveUpRescueReliableMsg.Consumed;
			allDeadGiveUpRescueReliableMsg2.RequestFrame = allDeadGiveUpRescueReliableMsg.RequestFrame;
			allDeadGiveUpRescueReliableMsg2.CheckEntityID = allDeadGiveUpRescueReliableMsg.CheckEntityID;
			allDeadGiveUpRescueReliableMsg2.CheckKeepFrame = allDeadGiveUpRescueReliableMsg.CheckKeepFrame;
			allDeadGiveUpRescueReliableMsg2.UnDiscard = allDeadGiveUpRescueReliableMsg.UnDiscard;
			allDeadGiveUpRescueReliableMsg2.WaitCheckEntity = allDeadGiveUpRescueReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg = ComponentSerializer<AllDeadGiveUpRescueReliableMsg>.Cast(component);
		if (allDeadGiveUpRescueReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(allDeadGiveUpRescueReliableMsg.RoleId);
			stream.AddUInt(allDeadGiveUpRescueReliableMsg.RequestFrame);
			stream.AddUInt(allDeadGiveUpRescueReliableMsg.CheckEntityID);
			stream.AddUInt(allDeadGiveUpRescueReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (allDeadGiveUpRescueReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (allDeadGiveUpRescueReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (allDeadGiveUpRescueReliableMsg.WaitCheckEntity)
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
		AllDeadGiveUpRescueReliableMsg allDeadGiveUpRescueReliableMsg = ComponentSerializer<AllDeadGiveUpRescueReliableMsg>.Cast(component);
		if (allDeadGiveUpRescueReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != allDeadGiveUpRescueReliableMsg.RoleId)
		{
			allDeadGiveUpRescueReliableMsg.RoleId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != allDeadGiveUpRescueReliableMsg.RequestFrame)
		{
			allDeadGiveUpRescueReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != allDeadGiveUpRescueReliableMsg.CheckEntityID)
		{
			allDeadGiveUpRescueReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != allDeadGiveUpRescueReliableMsg.CheckKeepFrame)
		{
			allDeadGiveUpRescueReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		allDeadGiveUpRescueReliableMsg.Consumed = (num5 & 1) != 0;
		allDeadGiveUpRescueReliableMsg.UnDiscard = (num5 & 2) != 0;
		allDeadGiveUpRescueReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

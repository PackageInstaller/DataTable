#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleStatisticDataC2SReliableMsgSerializer : ComponentSerializer<RoleStatisticDataC2SReliableMsg>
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
		RoleStatisticDataC2SReliableMsg roleStatisticDataC2SReliableMsg = ComponentSerializer<RoleStatisticDataC2SReliableMsg>.Cast(lhs);
		RoleStatisticDataC2SReliableMsg roleStatisticDataC2SReliableMsg2 = ComponentSerializer<RoleStatisticDataC2SReliableMsg>.Cast(rhs);
		if (roleStatisticDataC2SReliableMsg == null || roleStatisticDataC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && roleStatisticDataC2SReliableMsg.Consumed.Equals(roleStatisticDataC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataC2SReliableMsg.RequestFrame.Equals(roleStatisticDataC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataC2SReliableMsg.CheckEntityID.Equals(roleStatisticDataC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataC2SReliableMsg.CheckKeepFrame.Equals(roleStatisticDataC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataC2SReliableMsg.UnDiscard.Equals(roleStatisticDataC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && roleStatisticDataC2SReliableMsg.WaitCheckEntity.Equals(roleStatisticDataC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleStatisticDataC2SReliableMsg roleStatisticDataC2SReliableMsg = ComponentSerializer<RoleStatisticDataC2SReliableMsg>.Cast(from);
		RoleStatisticDataC2SReliableMsg roleStatisticDataC2SReliableMsg2 = ComponentSerializer<RoleStatisticDataC2SReliableMsg>.Cast(to);
		if (roleStatisticDataC2SReliableMsg != null && roleStatisticDataC2SReliableMsg2 != null)
		{
			roleStatisticDataC2SReliableMsg2.Consumed = roleStatisticDataC2SReliableMsg.Consumed;
			roleStatisticDataC2SReliableMsg2.RequestFrame = roleStatisticDataC2SReliableMsg.RequestFrame;
			roleStatisticDataC2SReliableMsg2.CheckEntityID = roleStatisticDataC2SReliableMsg.CheckEntityID;
			roleStatisticDataC2SReliableMsg2.CheckKeepFrame = roleStatisticDataC2SReliableMsg.CheckKeepFrame;
			roleStatisticDataC2SReliableMsg2.UnDiscard = roleStatisticDataC2SReliableMsg.UnDiscard;
			roleStatisticDataC2SReliableMsg2.WaitCheckEntity = roleStatisticDataC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleStatisticDataC2SReliableMsg roleStatisticDataC2SReliableMsg = ComponentSerializer<RoleStatisticDataC2SReliableMsg>.Cast(component);
		if (roleStatisticDataC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(roleStatisticDataC2SReliableMsg.RequestFrame);
			stream.AddUInt(roleStatisticDataC2SReliableMsg.CheckEntityID);
			stream.AddUInt(roleStatisticDataC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (roleStatisticDataC2SReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (roleStatisticDataC2SReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (roleStatisticDataC2SReliableMsg.WaitCheckEntity)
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
		RoleStatisticDataC2SReliableMsg roleStatisticDataC2SReliableMsg = ComponentSerializer<RoleStatisticDataC2SReliableMsg>.Cast(component);
		if (roleStatisticDataC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != roleStatisticDataC2SReliableMsg.RequestFrame)
		{
			roleStatisticDataC2SReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != roleStatisticDataC2SReliableMsg.CheckEntityID)
		{
			roleStatisticDataC2SReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != roleStatisticDataC2SReliableMsg.CheckKeepFrame)
		{
			roleStatisticDataC2SReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		roleStatisticDataC2SReliableMsg.Consumed = (num4 & 1) != 0;
		roleStatisticDataC2SReliableMsg.UnDiscard = (num4 & 2) != 0;
		roleStatisticDataC2SReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

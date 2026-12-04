#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class TeleportEndNotifyReliableSerializer : ComponentSerializer<TeleportEndNotifyReliable>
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
		TeleportEndNotifyReliable teleportEndNotifyReliable = ComponentSerializer<TeleportEndNotifyReliable>.Cast(lhs);
		TeleportEndNotifyReliable teleportEndNotifyReliable2 = ComponentSerializer<TeleportEndNotifyReliable>.Cast(rhs);
		if (teleportEndNotifyReliable == null || teleportEndNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && teleportEndNotifyReliable.RoleEntityId.Equals(teleportEndNotifyReliable2.RoleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportEndNotifyReliable.Consumed.Equals(teleportEndNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportEndNotifyReliable.RequestFrame.Equals(teleportEndNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportEndNotifyReliable.CheckEntityID.Equals(teleportEndNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportEndNotifyReliable.CheckKeepFrame.Equals(teleportEndNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportEndNotifyReliable.UnDiscard.Equals(teleportEndNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && teleportEndNotifyReliable.WaitCheckEntity.Equals(teleportEndNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		TeleportEndNotifyReliable teleportEndNotifyReliable = ComponentSerializer<TeleportEndNotifyReliable>.Cast(from);
		TeleportEndNotifyReliable teleportEndNotifyReliable2 = ComponentSerializer<TeleportEndNotifyReliable>.Cast(to);
		if (teleportEndNotifyReliable != null && teleportEndNotifyReliable2 != null)
		{
			teleportEndNotifyReliable2.RoleEntityId = teleportEndNotifyReliable.RoleEntityId;
			teleportEndNotifyReliable2.Consumed = teleportEndNotifyReliable.Consumed;
			teleportEndNotifyReliable2.RequestFrame = teleportEndNotifyReliable.RequestFrame;
			teleportEndNotifyReliable2.CheckEntityID = teleportEndNotifyReliable.CheckEntityID;
			teleportEndNotifyReliable2.CheckKeepFrame = teleportEndNotifyReliable.CheckKeepFrame;
			teleportEndNotifyReliable2.UnDiscard = teleportEndNotifyReliable.UnDiscard;
			teleportEndNotifyReliable2.WaitCheckEntity = teleportEndNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		TeleportEndNotifyReliable teleportEndNotifyReliable = ComponentSerializer<TeleportEndNotifyReliable>.Cast(component);
		if (teleportEndNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(teleportEndNotifyReliable.RoleEntityId);
			stream.AddUInt(teleportEndNotifyReliable.RequestFrame);
			stream.AddUInt(teleportEndNotifyReliable.CheckEntityID);
			stream.AddUInt(teleportEndNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (teleportEndNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (teleportEndNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (teleportEndNotifyReliable.WaitCheckEntity)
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
		TeleportEndNotifyReliable teleportEndNotifyReliable = ComponentSerializer<TeleportEndNotifyReliable>.Cast(component);
		if (teleportEndNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != teleportEndNotifyReliable.RoleEntityId)
		{
			teleportEndNotifyReliable.RoleEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != teleportEndNotifyReliable.RequestFrame)
		{
			teleportEndNotifyReliable.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != teleportEndNotifyReliable.CheckEntityID)
		{
			teleportEndNotifyReliable.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != teleportEndNotifyReliable.CheckKeepFrame)
		{
			teleportEndNotifyReliable.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		teleportEndNotifyReliable.Consumed = (num5 & 1) != 0;
		teleportEndNotifyReliable.UnDiscard = (num5 & 2) != 0;
		teleportEndNotifyReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

#define LOG_PUBLISH
namespace CSnap.Core;

public class TauntBasedTargetNotifyReliableSerializer : ComponentSerializer<TauntBasedTargetNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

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
		TauntBasedTargetNotifyReliable tauntBasedTargetNotifyReliable = ComponentSerializer<TauntBasedTargetNotifyReliable>.Cast(lhs);
		TauntBasedTargetNotifyReliable tauntBasedTargetNotifyReliable2 = ComponentSerializer<TauntBasedTargetNotifyReliable>.Cast(rhs);
		if (tauntBasedTargetNotifyReliable == null || tauntBasedTargetNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && tauntBasedTargetNotifyReliable.TargetEntityId.Equals(tauntBasedTargetNotifyReliable2.TargetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && tauntBasedTargetNotifyReliable.OwnerEntityId.Equals(tauntBasedTargetNotifyReliable2.OwnerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && tauntBasedTargetNotifyReliable.Consumed.Equals(tauntBasedTargetNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && tauntBasedTargetNotifyReliable.RequestFrame.Equals(tauntBasedTargetNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && tauntBasedTargetNotifyReliable.CheckEntityID.Equals(tauntBasedTargetNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && tauntBasedTargetNotifyReliable.CheckKeepFrame.Equals(tauntBasedTargetNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && tauntBasedTargetNotifyReliable.UnDiscard.Equals(tauntBasedTargetNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && tauntBasedTargetNotifyReliable.WaitCheckEntity.Equals(tauntBasedTargetNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		TauntBasedTargetNotifyReliable tauntBasedTargetNotifyReliable = ComponentSerializer<TauntBasedTargetNotifyReliable>.Cast(from);
		TauntBasedTargetNotifyReliable tauntBasedTargetNotifyReliable2 = ComponentSerializer<TauntBasedTargetNotifyReliable>.Cast(to);
		if (tauntBasedTargetNotifyReliable != null && tauntBasedTargetNotifyReliable2 != null)
		{
			tauntBasedTargetNotifyReliable2.TargetEntityId = tauntBasedTargetNotifyReliable.TargetEntityId;
			tauntBasedTargetNotifyReliable2.OwnerEntityId = tauntBasedTargetNotifyReliable.OwnerEntityId;
			tauntBasedTargetNotifyReliable2.Consumed = tauntBasedTargetNotifyReliable.Consumed;
			tauntBasedTargetNotifyReliable2.RequestFrame = tauntBasedTargetNotifyReliable.RequestFrame;
			tauntBasedTargetNotifyReliable2.CheckEntityID = tauntBasedTargetNotifyReliable.CheckEntityID;
			tauntBasedTargetNotifyReliable2.CheckKeepFrame = tauntBasedTargetNotifyReliable.CheckKeepFrame;
			tauntBasedTargetNotifyReliable2.UnDiscard = tauntBasedTargetNotifyReliable.UnDiscard;
			tauntBasedTargetNotifyReliable2.WaitCheckEntity = tauntBasedTargetNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		TauntBasedTargetNotifyReliable tauntBasedTargetNotifyReliable = ComponentSerializer<TauntBasedTargetNotifyReliable>.Cast(component);
		if (tauntBasedTargetNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(tauntBasedTargetNotifyReliable.TargetEntityId);
			stream.AddUInt(tauntBasedTargetNotifyReliable.OwnerEntityId);
			stream.AddUInt(tauntBasedTargetNotifyReliable.RequestFrame);
			stream.AddUInt(tauntBasedTargetNotifyReliable.CheckEntityID);
			stream.AddUInt(tauntBasedTargetNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (tauntBasedTargetNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (tauntBasedTargetNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (tauntBasedTargetNotifyReliable.WaitCheckEntity)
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
		TauntBasedTargetNotifyReliable tauntBasedTargetNotifyReliable = ComponentSerializer<TauntBasedTargetNotifyReliable>.Cast(component);
		if (tauntBasedTargetNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != tauntBasedTargetNotifyReliable.TargetEntityId)
		{
			tauntBasedTargetNotifyReliable.TargetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != tauntBasedTargetNotifyReliable.OwnerEntityId)
		{
			tauntBasedTargetNotifyReliable.OwnerEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != tauntBasedTargetNotifyReliable.RequestFrame)
		{
			tauntBasedTargetNotifyReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != tauntBasedTargetNotifyReliable.CheckEntityID)
		{
			tauntBasedTargetNotifyReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != tauntBasedTargetNotifyReliable.CheckKeepFrame)
		{
			tauntBasedTargetNotifyReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		tauntBasedTargetNotifyReliable.Consumed = (num6 & 1) != 0;
		tauntBasedTargetNotifyReliable.UnDiscard = (num6 & 2) != 0;
		tauntBasedTargetNotifyReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

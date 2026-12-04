#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RespawnNotifyReliableSerializer : ComponentSerializer<RespawnNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 69;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		PendingRespawnData pendingRespawnData = lhs.ReadValueType<PendingRespawnData>();
		PendingRespawnData pendingRespawnData2 = rhs.ReadValueType<PendingRespawnData>();
		flag = flag && pendingRespawnData.ValueEquals(pendingRespawnData2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, pendingRespawnData, pendingRespawnData2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RespawnNotifyReliable respawnNotifyReliable = ComponentSerializer<RespawnNotifyReliable>.Cast(lhs);
		RespawnNotifyReliable respawnNotifyReliable2 = ComponentSerializer<RespawnNotifyReliable>.Cast(rhs);
		if (respawnNotifyReliable == null || respawnNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && respawnNotifyReliable.RespawnData.ValueEquals(respawnNotifyReliable2.RespawnData);
		if (!flag)
		{
			return flag;
		}
		flag = flag && respawnNotifyReliable.Consumed.Equals(respawnNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && respawnNotifyReliable.RequestFrame.Equals(respawnNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && respawnNotifyReliable.CheckEntityID.Equals(respawnNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && respawnNotifyReliable.CheckKeepFrame.Equals(respawnNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && respawnNotifyReliable.UnDiscard.Equals(respawnNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && respawnNotifyReliable.WaitCheckEntity.Equals(respawnNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RespawnNotifyReliable respawnNotifyReliable = ComponentSerializer<RespawnNotifyReliable>.Cast(from);
		RespawnNotifyReliable respawnNotifyReliable2 = ComponentSerializer<RespawnNotifyReliable>.Cast(to);
		if (respawnNotifyReliable != null && respawnNotifyReliable2 != null)
		{
			respawnNotifyReliable2.RespawnData = respawnNotifyReliable.RespawnData;
			respawnNotifyReliable2.Consumed = respawnNotifyReliable.Consumed;
			respawnNotifyReliable2.RequestFrame = respawnNotifyReliable.RequestFrame;
			respawnNotifyReliable2.CheckEntityID = respawnNotifyReliable.CheckEntityID;
			respawnNotifyReliable2.CheckKeepFrame = respawnNotifyReliable.CheckKeepFrame;
			respawnNotifyReliable2.UnDiscard = respawnNotifyReliable.UnDiscard;
			respawnNotifyReliable2.WaitCheckEntity = respawnNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RespawnNotifyReliable respawnNotifyReliable = ComponentSerializer<RespawnNotifyReliable>.Cast(component);
		if (respawnNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueType(respawnNotifyReliable.RespawnData);
			stream.AddUInt(respawnNotifyReliable.RequestFrame);
			stream.AddUInt(respawnNotifyReliable.CheckEntityID);
			stream.AddUInt(respawnNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (respawnNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (respawnNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (respawnNotifyReliable.WaitCheckEntity)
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
		RespawnNotifyReliable respawnNotifyReliable = ComponentSerializer<RespawnNotifyReliable>.Cast(component);
		if (respawnNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		PendingRespawnData pendingRespawnData = stream.ReadValueType<PendingRespawnData>();
		if (!pendingRespawnData.ValueEquals(respawnNotifyReliable.RespawnData))
		{
			respawnNotifyReliable.RespawnData = pendingRespawnData;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != respawnNotifyReliable.RequestFrame)
		{
			respawnNotifyReliable.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != respawnNotifyReliable.CheckEntityID)
		{
			respawnNotifyReliable.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != respawnNotifyReliable.CheckKeepFrame)
		{
			respawnNotifyReliable.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		respawnNotifyReliable.Consumed = (num4 & 1) != 0;
		respawnNotifyReliable.UnDiscard = (num4 & 2) != 0;
		respawnNotifyReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

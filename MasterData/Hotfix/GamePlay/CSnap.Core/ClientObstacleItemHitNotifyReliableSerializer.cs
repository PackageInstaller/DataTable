#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class ClientObstacleItemHitNotifyReliableSerializer : ComponentSerializer<ClientObstacleItemHitNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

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
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
		ClientObstacleItemHitNotifyReliable clientObstacleItemHitNotifyReliable = ComponentSerializer<ClientObstacleItemHitNotifyReliable>.Cast(lhs);
		ClientObstacleItemHitNotifyReliable clientObstacleItemHitNotifyReliable2 = ComponentSerializer<ClientObstacleItemHitNotifyReliable>.Cast(rhs);
		if (clientObstacleItemHitNotifyReliable == null || clientObstacleItemHitNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && clientObstacleItemHitNotifyReliable.entityId.Equals(clientObstacleItemHitNotifyReliable2.entityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(clientObstacleItemHitNotifyReliable.position - clientObstacleItemHitNotifyReliable2.position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientObstacleItemHitNotifyReliable.Consumed.Equals(clientObstacleItemHitNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientObstacleItemHitNotifyReliable.RequestFrame.Equals(clientObstacleItemHitNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientObstacleItemHitNotifyReliable.CheckEntityID.Equals(clientObstacleItemHitNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientObstacleItemHitNotifyReliable.CheckKeepFrame.Equals(clientObstacleItemHitNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientObstacleItemHitNotifyReliable.UnDiscard.Equals(clientObstacleItemHitNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && clientObstacleItemHitNotifyReliable.WaitCheckEntity.Equals(clientObstacleItemHitNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClientObstacleItemHitNotifyReliable clientObstacleItemHitNotifyReliable = ComponentSerializer<ClientObstacleItemHitNotifyReliable>.Cast(from);
		ClientObstacleItemHitNotifyReliable clientObstacleItemHitNotifyReliable2 = ComponentSerializer<ClientObstacleItemHitNotifyReliable>.Cast(to);
		if (clientObstacleItemHitNotifyReliable != null && clientObstacleItemHitNotifyReliable2 != null)
		{
			clientObstacleItemHitNotifyReliable2.entityId = clientObstacleItemHitNotifyReliable.entityId;
			clientObstacleItemHitNotifyReliable2.position = clientObstacleItemHitNotifyReliable.position;
			clientObstacleItemHitNotifyReliable2.Consumed = clientObstacleItemHitNotifyReliable.Consumed;
			clientObstacleItemHitNotifyReliable2.RequestFrame = clientObstacleItemHitNotifyReliable.RequestFrame;
			clientObstacleItemHitNotifyReliable2.CheckEntityID = clientObstacleItemHitNotifyReliable.CheckEntityID;
			clientObstacleItemHitNotifyReliable2.CheckKeepFrame = clientObstacleItemHitNotifyReliable.CheckKeepFrame;
			clientObstacleItemHitNotifyReliable2.UnDiscard = clientObstacleItemHitNotifyReliable.UnDiscard;
			clientObstacleItemHitNotifyReliable2.WaitCheckEntity = clientObstacleItemHitNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClientObstacleItemHitNotifyReliable clientObstacleItemHitNotifyReliable = ComponentSerializer<ClientObstacleItemHitNotifyReliable>.Cast(component);
		if (clientObstacleItemHitNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(clientObstacleItemHitNotifyReliable.entityId);
			stream.AddInt((int)math.round(clientObstacleItemHitNotifyReliable.position.x * 1000f)).AddInt((int)math.round(clientObstacleItemHitNotifyReliable.position.y * 1000f)).AddInt((int)math.round(clientObstacleItemHitNotifyReliable.position.z * 1000f));
			stream.AddUInt(clientObstacleItemHitNotifyReliable.RequestFrame);
			stream.AddUInt(clientObstacleItemHitNotifyReliable.CheckEntityID);
			stream.AddUInt(clientObstacleItemHitNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (clientObstacleItemHitNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (clientObstacleItemHitNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (clientObstacleItemHitNotifyReliable.WaitCheckEntity)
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
		ClientObstacleItemHitNotifyReliable clientObstacleItemHitNotifyReliable = ComponentSerializer<ClientObstacleItemHitNotifyReliable>.Cast(component);
		if (clientObstacleItemHitNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != clientObstacleItemHitNotifyReliable.entityId)
		{
			clientObstacleItemHitNotifyReliable.entityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != clientObstacleItemHitNotifyReliable.position;
		if (bool5.x || bool5.y || bool5.z)
		{
			clientObstacleItemHitNotifyReliable.position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != clientObstacleItemHitNotifyReliable.RequestFrame)
		{
			clientObstacleItemHitNotifyReliable.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != clientObstacleItemHitNotifyReliable.CheckEntityID)
		{
			clientObstacleItemHitNotifyReliable.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != clientObstacleItemHitNotifyReliable.CheckKeepFrame)
		{
			clientObstacleItemHitNotifyReliable.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		clientObstacleItemHitNotifyReliable.Consumed = (num5 & 1) != 0;
		clientObstacleItemHitNotifyReliable.UnDiscard = (num5 & 2) != 0;
		clientObstacleItemHitNotifyReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

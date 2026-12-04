#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendEffectNotifyReliableSerializer : ComponentSerializer<SendEffectNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 53;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
		int3 int7 = default;
		int7.x = lhs.ReadInt();
		int7.y = lhs.ReadInt();
		int7.z = lhs.ReadInt();
		int3 int8 = default;
		int8.x = rhs.ReadInt();
		int8.y = rhs.ReadInt();
		int8.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int7 - int8) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendEffectNotifyReliable sendEffectNotifyReliable = ComponentSerializer<SendEffectNotifyReliable>.Cast(lhs);
		SendEffectNotifyReliable sendEffectNotifyReliable2 = ComponentSerializer<SendEffectNotifyReliable>.Cast(rhs);
		if (sendEffectNotifyReliable == null || sendEffectNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendEffectNotifyReliable.EffectIndex.Equals(sendEffectNotifyReliable2.EffectIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.EffectType.Equals(sendEffectNotifyReliable2.EffectType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendEffectNotifyReliable.WorldPosition - sendEffectNotifyReliable2.WorldPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.SpawnerEntityId.Equals(sendEffectNotifyReliable2.SpawnerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.ReceiverEntityId.Equals(sendEffectNotifyReliable2.ReceiverEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendEffectNotifyReliable.Scale - sendEffectNotifyReliable2.Scale) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.Consumed.Equals(sendEffectNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.RequestFrame.Equals(sendEffectNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.CheckEntityID.Equals(sendEffectNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.CheckKeepFrame.Equals(sendEffectNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendEffectNotifyReliable.UnDiscard.Equals(sendEffectNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendEffectNotifyReliable.WaitCheckEntity.Equals(sendEffectNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendEffectNotifyReliable sendEffectNotifyReliable = ComponentSerializer<SendEffectNotifyReliable>.Cast(from);
		SendEffectNotifyReliable sendEffectNotifyReliable2 = ComponentSerializer<SendEffectNotifyReliable>.Cast(to);
		if (sendEffectNotifyReliable != null && sendEffectNotifyReliable2 != null)
		{
			sendEffectNotifyReliable2.EffectIndex = sendEffectNotifyReliable.EffectIndex;
			sendEffectNotifyReliable2.EffectType = sendEffectNotifyReliable.EffectType;
			sendEffectNotifyReliable2.WorldPosition = sendEffectNotifyReliable.WorldPosition;
			sendEffectNotifyReliable2.SpawnerEntityId = sendEffectNotifyReliable.SpawnerEntityId;
			sendEffectNotifyReliable2.ReceiverEntityId = sendEffectNotifyReliable.ReceiverEntityId;
			sendEffectNotifyReliable2.Scale = sendEffectNotifyReliable.Scale;
			sendEffectNotifyReliable2.Consumed = sendEffectNotifyReliable.Consumed;
			sendEffectNotifyReliable2.RequestFrame = sendEffectNotifyReliable.RequestFrame;
			sendEffectNotifyReliable2.CheckEntityID = sendEffectNotifyReliable.CheckEntityID;
			sendEffectNotifyReliable2.CheckKeepFrame = sendEffectNotifyReliable.CheckKeepFrame;
			sendEffectNotifyReliable2.UnDiscard = sendEffectNotifyReliable.UnDiscard;
			sendEffectNotifyReliable2.WaitCheckEntity = sendEffectNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendEffectNotifyReliable sendEffectNotifyReliable = ComponentSerializer<SendEffectNotifyReliable>.Cast(component);
		if (sendEffectNotifyReliable != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt(sendEffectNotifyReliable.EffectIndex);
			stream.AddInt(sendEffectNotifyReliable.EffectType);
			stream.AddInt((int)math.round(sendEffectNotifyReliable.WorldPosition.x * 1000f)).AddInt((int)math.round(sendEffectNotifyReliable.WorldPosition.y * 1000f)).AddInt((int)math.round(sendEffectNotifyReliable.WorldPosition.z * 1000f));
			stream.AddUInt(sendEffectNotifyReliable.SpawnerEntityId);
			stream.AddUInt(sendEffectNotifyReliable.ReceiverEntityId);
			stream.AddInt((int)math.round(sendEffectNotifyReliable.Scale.x * 1000f)).AddInt((int)math.round(sendEffectNotifyReliable.Scale.y * 1000f)).AddInt((int)math.round(sendEffectNotifyReliable.Scale.z * 1000f));
			stream.AddUInt(sendEffectNotifyReliable.RequestFrame);
			stream.AddUInt(sendEffectNotifyReliable.CheckEntityID);
			stream.AddUInt(sendEffectNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendEffectNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (sendEffectNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendEffectNotifyReliable.WaitCheckEntity)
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
		SendEffectNotifyReliable sendEffectNotifyReliable = ComponentSerializer<SendEffectNotifyReliable>.Cast(component);
		if (sendEffectNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		int num = stream.ReadInt();
		if (num != sendEffectNotifyReliable.EffectIndex)
		{
			sendEffectNotifyReliable.EffectIndex = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != sendEffectNotifyReliable.EffectType)
		{
			sendEffectNotifyReliable.EffectType = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendEffectNotifyReliable.WorldPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendEffectNotifyReliable.WorldPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendEffectNotifyReliable.SpawnerEntityId)
		{
			sendEffectNotifyReliable.SpawnerEntityId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendEffectNotifyReliable.ReceiverEntityId)
		{
			sendEffectNotifyReliable.ReceiverEntityId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != sendEffectNotifyReliable.Scale;
		if (bool6.x || bool6.y || bool6.z)
		{
			sendEffectNotifyReliable.Scale = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendEffectNotifyReliable.RequestFrame)
		{
			sendEffectNotifyReliable.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendEffectNotifyReliable.CheckEntityID)
		{
			sendEffectNotifyReliable.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != sendEffectNotifyReliable.CheckKeepFrame)
		{
			sendEffectNotifyReliable.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		sendEffectNotifyReliable.Consumed = (num8 & 1) != 0;
		sendEffectNotifyReliable.UnDiscard = (num8 & 2) != 0;
		sendEffectNotifyReliable.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

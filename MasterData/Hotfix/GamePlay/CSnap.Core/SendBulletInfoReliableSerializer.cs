#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendBulletInfoReliableSerializer : ComponentSerializer<SendBulletInfoReliable>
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
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendBulletInfoReliable sendBulletInfoReliable = ComponentSerializer<SendBulletInfoReliable>.Cast(lhs);
		SendBulletInfoReliable sendBulletInfoReliable2 = ComponentSerializer<SendBulletInfoReliable>.Cast(rhs);
		if (sendBulletInfoReliable == null || sendBulletInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendBulletInfoReliable.BulletEntityId.Equals(sendBulletInfoReliable2.BulletEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendBulletInfoReliable.Position - sendBulletInfoReliable2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBulletInfoReliable.bIsNeedDestory.Equals(sendBulletInfoReliable2.bIsNeedDestory);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBulletInfoReliable.Consumed.Equals(sendBulletInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBulletInfoReliable.RequestFrame.Equals(sendBulletInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBulletInfoReliable.CheckEntityID.Equals(sendBulletInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBulletInfoReliable.CheckKeepFrame.Equals(sendBulletInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBulletInfoReliable.UnDiscard.Equals(sendBulletInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendBulletInfoReliable.WaitCheckEntity.Equals(sendBulletInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendBulletInfoReliable sendBulletInfoReliable = ComponentSerializer<SendBulletInfoReliable>.Cast(from);
		SendBulletInfoReliable sendBulletInfoReliable2 = ComponentSerializer<SendBulletInfoReliable>.Cast(to);
		if (sendBulletInfoReliable != null && sendBulletInfoReliable2 != null)
		{
			sendBulletInfoReliable2.BulletEntityId = sendBulletInfoReliable.BulletEntityId;
			sendBulletInfoReliable2.Position = sendBulletInfoReliable.Position;
			sendBulletInfoReliable2.bIsNeedDestory = sendBulletInfoReliable.bIsNeedDestory;
			sendBulletInfoReliable2.Consumed = sendBulletInfoReliable.Consumed;
			sendBulletInfoReliable2.RequestFrame = sendBulletInfoReliable.RequestFrame;
			sendBulletInfoReliable2.CheckEntityID = sendBulletInfoReliable.CheckEntityID;
			sendBulletInfoReliable2.CheckKeepFrame = sendBulletInfoReliable.CheckKeepFrame;
			sendBulletInfoReliable2.UnDiscard = sendBulletInfoReliable.UnDiscard;
			sendBulletInfoReliable2.WaitCheckEntity = sendBulletInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendBulletInfoReliable sendBulletInfoReliable = ComponentSerializer<SendBulletInfoReliable>.Cast(component);
		if (sendBulletInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(sendBulletInfoReliable.BulletEntityId);
			stream.AddInt((int)math.round(sendBulletInfoReliable.Position.x * 1000f)).AddInt((int)math.round(sendBulletInfoReliable.Position.y * 1000f)).AddInt((int)math.round(sendBulletInfoReliable.Position.z * 1000f));
			stream.AddUInt(sendBulletInfoReliable.RequestFrame);
			stream.AddUInt(sendBulletInfoReliable.CheckEntityID);
			stream.AddUInt(sendBulletInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendBulletInfoReliable.bIsNeedDestory)
			{
				num |= 1;
			}
			if (sendBulletInfoReliable.Consumed)
			{
				num |= 2;
			}
			if (sendBulletInfoReliable.UnDiscard)
			{
				num |= 4;
			}
			if (sendBulletInfoReliable.WaitCheckEntity)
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
		SendBulletInfoReliable sendBulletInfoReliable = ComponentSerializer<SendBulletInfoReliable>.Cast(component);
		if (sendBulletInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != sendBulletInfoReliable.BulletEntityId)
		{
			sendBulletInfoReliable.BulletEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendBulletInfoReliable.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendBulletInfoReliable.Position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendBulletInfoReliable.RequestFrame)
		{
			sendBulletInfoReliable.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendBulletInfoReliable.CheckEntityID)
		{
			sendBulletInfoReliable.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendBulletInfoReliable.CheckKeepFrame)
		{
			sendBulletInfoReliable.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		sendBulletInfoReliable.bIsNeedDestory = (num5 & 1) != 0;
		sendBulletInfoReliable.Consumed = (num5 & 2) != 0;
		sendBulletInfoReliable.UnDiscard = (num5 & 4) != 0;
		sendBulletInfoReliable.WaitCheckEntity = (num5 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

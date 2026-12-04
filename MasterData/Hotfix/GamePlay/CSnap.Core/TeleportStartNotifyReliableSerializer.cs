#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class TeleportStartNotifyReliableSerializer : ComponentSerializer<TeleportStartNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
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
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int7, int8);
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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		TeleportStartNotifyReliable teleportStartNotifyReliable = ComponentSerializer<TeleportStartNotifyReliable>.Cast(lhs);
		TeleportStartNotifyReliable teleportStartNotifyReliable2 = ComponentSerializer<TeleportStartNotifyReliable>.Cast(rhs);
		if (teleportStartNotifyReliable == null || teleportStartNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(teleportStartNotifyReliable.Position - teleportStartNotifyReliable2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(teleportStartNotifyReliable.Rotation - teleportStartNotifyReliable2.Rotation) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.RoleEntityId.Equals(teleportStartNotifyReliable2.RoleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.IsNoUIType.Equals(teleportStartNotifyReliable2.IsNoUIType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.Consumed.Equals(teleportStartNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.RequestFrame.Equals(teleportStartNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.CheckEntityID.Equals(teleportStartNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.CheckKeepFrame.Equals(teleportStartNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && teleportStartNotifyReliable.UnDiscard.Equals(teleportStartNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && teleportStartNotifyReliable.WaitCheckEntity.Equals(teleportStartNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		TeleportStartNotifyReliable teleportStartNotifyReliable = ComponentSerializer<TeleportStartNotifyReliable>.Cast(from);
		TeleportStartNotifyReliable teleportStartNotifyReliable2 = ComponentSerializer<TeleportStartNotifyReliable>.Cast(to);
		if (teleportStartNotifyReliable != null && teleportStartNotifyReliable2 != null)
		{
			teleportStartNotifyReliable2.Position = teleportStartNotifyReliable.Position;
			teleportStartNotifyReliable2.Rotation = teleportStartNotifyReliable.Rotation;
			teleportStartNotifyReliable2.RoleEntityId = teleportStartNotifyReliable.RoleEntityId;
			teleportStartNotifyReliable2.IsNoUIType = teleportStartNotifyReliable.IsNoUIType;
			teleportStartNotifyReliable2.Consumed = teleportStartNotifyReliable.Consumed;
			teleportStartNotifyReliable2.RequestFrame = teleportStartNotifyReliable.RequestFrame;
			teleportStartNotifyReliable2.CheckEntityID = teleportStartNotifyReliable.CheckEntityID;
			teleportStartNotifyReliable2.CheckKeepFrame = teleportStartNotifyReliable.CheckKeepFrame;
			teleportStartNotifyReliable2.UnDiscard = teleportStartNotifyReliable.UnDiscard;
			teleportStartNotifyReliable2.WaitCheckEntity = teleportStartNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		TeleportStartNotifyReliable teleportStartNotifyReliable = ComponentSerializer<TeleportStartNotifyReliable>.Cast(component);
		if (teleportStartNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(teleportStartNotifyReliable.Position.x * 1000f)).AddInt((int)math.round(teleportStartNotifyReliable.Position.y * 1000f)).AddInt((int)math.round(teleportStartNotifyReliable.Position.z * 1000f));
			stream.AddInt((int)math.round(teleportStartNotifyReliable.Rotation.x * 1000f)).AddInt((int)math.round(teleportStartNotifyReliable.Rotation.y * 1000f)).AddInt((int)math.round(teleportStartNotifyReliable.Rotation.z * 1000f));
			stream.AddUInt(teleportStartNotifyReliable.RoleEntityId);
			stream.AddInt(teleportStartNotifyReliable.IsNoUIType);
			stream.AddUInt(teleportStartNotifyReliable.RequestFrame);
			stream.AddUInt(teleportStartNotifyReliable.CheckEntityID);
			stream.AddUInt(teleportStartNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (teleportStartNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (teleportStartNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (teleportStartNotifyReliable.WaitCheckEntity)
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
		TeleportStartNotifyReliable teleportStartNotifyReliable = ComponentSerializer<TeleportStartNotifyReliable>.Cast(component);
		if (teleportStartNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != teleportStartNotifyReliable.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			teleportStartNotifyReliable.Position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != teleportStartNotifyReliable.Rotation;
		if (bool6.x || bool6.y || bool6.z)
		{
			teleportStartNotifyReliable.Rotation = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != teleportStartNotifyReliable.RoleEntityId)
		{
			teleportStartNotifyReliable.RoleEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != teleportStartNotifyReliable.IsNoUIType)
		{
			teleportStartNotifyReliable.IsNoUIType = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != teleportStartNotifyReliable.RequestFrame)
		{
			teleportStartNotifyReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != teleportStartNotifyReliable.CheckEntityID)
		{
			teleportStartNotifyReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != teleportStartNotifyReliable.CheckKeepFrame)
		{
			teleportStartNotifyReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		teleportStartNotifyReliable.Consumed = (num6 & 1) != 0;
		teleportStartNotifyReliable.UnDiscard = (num6 & 2) != 0;
		teleportStartNotifyReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

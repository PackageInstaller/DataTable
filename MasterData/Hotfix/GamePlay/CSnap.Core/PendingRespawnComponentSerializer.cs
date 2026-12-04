#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PendingRespawnComponentSerializer : ComponentSerializer<PendingRespawnComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 52;

	protected override byte TypeQualifiers => 4;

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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num13, num14);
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
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PendingRespawnComponent pendingRespawnComponent = ComponentSerializer<PendingRespawnComponent>.Cast(lhs);
		PendingRespawnComponent pendingRespawnComponent2 = ComponentSerializer<PendingRespawnComponent>.Cast(rhs);
		if (pendingRespawnComponent == null || pendingRespawnComponent2 == null)
		{
			return false;
		}
		bool flag = true && pendingRespawnComponent.KilledCommandFrame.Equals(pendingRespawnComponent2.KilledCommandFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingRespawnComponent.RespawnAtFrame.Equals(pendingRespawnComponent2.RespawnAtFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingRespawnComponent.RespawnCheckPosAtFrame.Equals(pendingRespawnComponent2.RespawnCheckPosAtFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingRespawnComponent.DeadCameraAtFrame.Equals(pendingRespawnComponent2.DeadCameraAtFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingRespawnComponent.RespawnHp.Equals(pendingRespawnComponent2.RespawnHp);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingRespawnComponent.RespawnArmor.Equals(pendingRespawnComponent2.RespawnArmor);
		if (!flag)
		{
			return flag;
		}
		flag = flag && pendingRespawnComponent.InvincibleBuffId.Equals(pendingRespawnComponent2.InvincibleBuffId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(pendingRespawnComponent.Position - pendingRespawnComponent2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(pendingRespawnComponent.Rotation - pendingRespawnComponent2.Rotation) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PendingRespawnComponent pendingRespawnComponent = ComponentSerializer<PendingRespawnComponent>.Cast(from);
		PendingRespawnComponent pendingRespawnComponent2 = ComponentSerializer<PendingRespawnComponent>.Cast(to);
		if (pendingRespawnComponent != null && pendingRespawnComponent2 != null)
		{
			pendingRespawnComponent2.KilledCommandFrame = pendingRespawnComponent.KilledCommandFrame;
			pendingRespawnComponent2.RespawnAtFrame = pendingRespawnComponent.RespawnAtFrame;
			pendingRespawnComponent2.RespawnCheckPosAtFrame = pendingRespawnComponent.RespawnCheckPosAtFrame;
			pendingRespawnComponent2.DeadCameraAtFrame = pendingRespawnComponent.DeadCameraAtFrame;
			pendingRespawnComponent2.RespawnHp = pendingRespawnComponent.RespawnHp;
			pendingRespawnComponent2.RespawnArmor = pendingRespawnComponent.RespawnArmor;
			pendingRespawnComponent2.InvincibleBuffId = pendingRespawnComponent.InvincibleBuffId;
			pendingRespawnComponent2.Position = pendingRespawnComponent.Position;
			pendingRespawnComponent2.Rotation = pendingRespawnComponent.Rotation;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PendingRespawnComponent pendingRespawnComponent = ComponentSerializer<PendingRespawnComponent>.Cast(component);
		if (pendingRespawnComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(pendingRespawnComponent.KilledCommandFrame);
			stream.AddUInt(pendingRespawnComponent.RespawnAtFrame);
			stream.AddUInt(pendingRespawnComponent.RespawnCheckPosAtFrame);
			stream.AddUInt(pendingRespawnComponent.DeadCameraAtFrame);
			stream.AddInt(pendingRespawnComponent.RespawnHp);
			stream.AddInt(pendingRespawnComponent.RespawnArmor);
			stream.AddInt(pendingRespawnComponent.InvincibleBuffId);
			stream.AddInt((int)math.round(pendingRespawnComponent.Position.x * 1000f)).AddInt((int)math.round(pendingRespawnComponent.Position.y * 1000f)).AddInt((int)math.round(pendingRespawnComponent.Position.z * 1000f));
			stream.AddInt((int)math.round(pendingRespawnComponent.Rotation.x * 1000f)).AddInt((int)math.round(pendingRespawnComponent.Rotation.y * 1000f)).AddInt((int)math.round(pendingRespawnComponent.Rotation.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PendingRespawnComponent pendingRespawnComponent = ComponentSerializer<PendingRespawnComponent>.Cast(component);
		if (pendingRespawnComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != pendingRespawnComponent.KilledCommandFrame)
		{
			pendingRespawnComponent.KilledCommandFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != pendingRespawnComponent.RespawnAtFrame)
		{
			pendingRespawnComponent.RespawnAtFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != pendingRespawnComponent.RespawnCheckPosAtFrame)
		{
			pendingRespawnComponent.RespawnCheckPosAtFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != pendingRespawnComponent.DeadCameraAtFrame)
		{
			pendingRespawnComponent.DeadCameraAtFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != pendingRespawnComponent.RespawnHp)
		{
			pendingRespawnComponent.RespawnHp = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != pendingRespawnComponent.RespawnArmor)
		{
			pendingRespawnComponent.RespawnArmor = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != pendingRespawnComponent.InvincibleBuffId)
		{
			pendingRespawnComponent.InvincibleBuffId = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != pendingRespawnComponent.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			pendingRespawnComponent.Position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != pendingRespawnComponent.Rotation;
		if (bool6.x || bool6.y || bool6.z)
		{
			pendingRespawnComponent.Rotation = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

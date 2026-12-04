#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class BulletDebugPosDataComponentSerializer : ComponentSerializer<BulletDebugPosDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 24;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BulletDebugPosDataComponent bulletDebugPosDataComponent = ComponentSerializer<BulletDebugPosDataComponent>.Cast(lhs);
		BulletDebugPosDataComponent bulletDebugPosDataComponent2 = ComponentSerializer<BulletDebugPosDataComponent>.Cast(rhs);
		if (bulletDebugPosDataComponent == null || bulletDebugPosDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(bulletDebugPosDataComponent.Position - bulletDebugPosDataComponent2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(bulletDebugPosDataComponent.Forward - bulletDebugPosDataComponent2.Forward) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BulletDebugPosDataComponent bulletDebugPosDataComponent = ComponentSerializer<BulletDebugPosDataComponent>.Cast(from);
		BulletDebugPosDataComponent bulletDebugPosDataComponent2 = ComponentSerializer<BulletDebugPosDataComponent>.Cast(to);
		if (bulletDebugPosDataComponent != null && bulletDebugPosDataComponent2 != null)
		{
			bulletDebugPosDataComponent2.Position = bulletDebugPosDataComponent.Position;
			bulletDebugPosDataComponent2.Forward = bulletDebugPosDataComponent.Forward;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BulletDebugPosDataComponent bulletDebugPosDataComponent = ComponentSerializer<BulletDebugPosDataComponent>.Cast(component);
		if (bulletDebugPosDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(bulletDebugPosDataComponent.Position.x * 1000f)).AddInt((int)math.round(bulletDebugPosDataComponent.Position.y * 1000f)).AddInt((int)math.round(bulletDebugPosDataComponent.Position.z * 1000f));
			stream.AddInt((int)math.round(bulletDebugPosDataComponent.Forward.x * 1000f)).AddInt((int)math.round(bulletDebugPosDataComponent.Forward.y * 1000f)).AddInt((int)math.round(bulletDebugPosDataComponent.Forward.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		BulletDebugPosDataComponent bulletDebugPosDataComponent = ComponentSerializer<BulletDebugPosDataComponent>.Cast(component);
		if (bulletDebugPosDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != bulletDebugPosDataComponent.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			bulletDebugPosDataComponent.Position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != bulletDebugPosDataComponent.Forward;
		if (bool6.x || bool6.y || bool6.z)
		{
			bulletDebugPosDataComponent.Forward = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

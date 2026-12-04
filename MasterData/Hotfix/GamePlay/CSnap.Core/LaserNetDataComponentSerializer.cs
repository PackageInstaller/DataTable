#define LOG_PUBLISH
using CSnap.Math;
using GamePlay;

namespace CSnap.Core;

public class LaserNetDataComponentSerializer : ComponentSerializer<LaserNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 40;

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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		int3 int9 = default;
		int9.x = lhs.ReadInt();
		int9.y = lhs.ReadInt();
		int9.z = lhs.ReadInt();
		int3 int10 = default;
		int10.x = rhs.ReadInt();
		int10.y = rhs.ReadInt();
		int10.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int9 - int10) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, int9, int10);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		LaserNetDataComponent laserNetDataComponent = ComponentSerializer<LaserNetDataComponent>.Cast(lhs);
		LaserNetDataComponent laserNetDataComponent2 = ComponentSerializer<LaserNetDataComponent>.Cast(rhs);
		if (laserNetDataComponent == null || laserNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && laserNetDataComponent.LaserId.Equals(laserNetDataComponent2.LaserId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(laserNetDataComponent.StartPosition - laserNetDataComponent2.StartPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(laserNetDataComponent.EndPosition - laserNetDataComponent2.EndPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(laserNetDataComponent.Width - laserNetDataComponent2.Width) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		LaserNetDataComponent laserNetDataComponent = ComponentSerializer<LaserNetDataComponent>.Cast(from);
		LaserNetDataComponent laserNetDataComponent2 = ComponentSerializer<LaserNetDataComponent>.Cast(to);
		if (laserNetDataComponent != null && laserNetDataComponent2 != null)
		{
			laserNetDataComponent2.LaserId = laserNetDataComponent.LaserId;
			laserNetDataComponent2.StartPosition = laserNetDataComponent.StartPosition;
			laserNetDataComponent2.EndPosition = laserNetDataComponent.EndPosition;
			laserNetDataComponent2.Width = laserNetDataComponent.Width;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		LaserNetDataComponent laserNetDataComponent = ComponentSerializer<LaserNetDataComponent>.Cast(component);
		if (laserNetDataComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(laserNetDataComponent.LaserId);
			stream.AddInt((int)math.round(laserNetDataComponent.StartPosition.x * 1000f)).AddInt((int)math.round(laserNetDataComponent.StartPosition.y * 1000f)).AddInt((int)math.round(laserNetDataComponent.StartPosition.z * 1000f));
			stream.AddInt((int)math.round(laserNetDataComponent.EndPosition.x * 1000f)).AddInt((int)math.round(laserNetDataComponent.EndPosition.y * 1000f)).AddInt((int)math.round(laserNetDataComponent.EndPosition.z * 1000f));
			stream.AddInt((int)math.round(laserNetDataComponent.Width.x * 1000f)).AddInt((int)math.round(laserNetDataComponent.Width.y * 1000f)).AddInt((int)math.round(laserNetDataComponent.Width.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		LaserNetDataComponent laserNetDataComponent = ComponentSerializer<LaserNetDataComponent>.Cast(component);
		if (laserNetDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != laserNetDataComponent.LaserId)
		{
			laserNetDataComponent.LaserId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != laserNetDataComponent.StartPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			laserNetDataComponent.StartPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != laserNetDataComponent.EndPosition;
		if (bool6.x || bool6.y || bool6.z)
		{
			laserNetDataComponent.EndPosition = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != laserNetDataComponent.Width;
		if (bool7.x || bool7.y || bool7.z)
		{
			laserNetDataComponent.Width = float7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

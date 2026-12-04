#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class MoveRoadTargetComponentSerializer : ComponentSerializer<MoveRoadTargetComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 49;

	protected override byte TypeQualifiers => 4;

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
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MoveRoadTargetComponent moveRoadTargetComponent = ComponentSerializer<MoveRoadTargetComponent>.Cast(lhs);
		MoveRoadTargetComponent moveRoadTargetComponent2 = ComponentSerializer<MoveRoadTargetComponent>.Cast(rhs);
		if (moveRoadTargetComponent == null || moveRoadTargetComponent2 == null)
		{
			return false;
		}
		bool flag = true && moveRoadTargetComponent.Active.Equals(moveRoadTargetComponent2.Active);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(moveRoadTargetComponent.StartPos - moveRoadTargetComponent2.StartPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(moveRoadTargetComponent.TargetPos - moveRoadTargetComponent2.TargetPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(moveRoadTargetComponent.CurVel - moveRoadTargetComponent2.CurVel) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(moveRoadTargetComponent.MoveStartTime - moveRoadTargetComponent2.MoveStartTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(moveRoadTargetComponent.MoveTotalTime - moveRoadTargetComponent2.MoveTotalTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(moveRoadTargetComponent.MoveStopTime - moveRoadTargetComponent2.MoveStopTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MoveRoadTargetComponent moveRoadTargetComponent = ComponentSerializer<MoveRoadTargetComponent>.Cast(from);
		MoveRoadTargetComponent moveRoadTargetComponent2 = ComponentSerializer<MoveRoadTargetComponent>.Cast(to);
		if (moveRoadTargetComponent != null && moveRoadTargetComponent2 != null)
		{
			moveRoadTargetComponent2.Active = moveRoadTargetComponent.Active;
			moveRoadTargetComponent2.StartPos = moveRoadTargetComponent.StartPos;
			moveRoadTargetComponent2.TargetPos = moveRoadTargetComponent.TargetPos;
			moveRoadTargetComponent2.CurVel = moveRoadTargetComponent.CurVel;
			moveRoadTargetComponent2.MoveStartTime = moveRoadTargetComponent.MoveStartTime;
			moveRoadTargetComponent2.MoveTotalTime = moveRoadTargetComponent.MoveTotalTime;
			moveRoadTargetComponent2.MoveStopTime = moveRoadTargetComponent.MoveStopTime;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MoveRoadTargetComponent moveRoadTargetComponent = ComponentSerializer<MoveRoadTargetComponent>.Cast(component);
		if (moveRoadTargetComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(moveRoadTargetComponent.StartPos.x * 1000f)).AddInt((int)math.round(moveRoadTargetComponent.StartPos.y * 1000f)).AddInt((int)math.round(moveRoadTargetComponent.StartPos.z * 1000f));
			stream.AddInt((int)math.round(moveRoadTargetComponent.TargetPos.x * 1000f)).AddInt((int)math.round(moveRoadTargetComponent.TargetPos.y * 1000f)).AddInt((int)math.round(moveRoadTargetComponent.TargetPos.z * 1000f));
			stream.AddInt((int)math.round(moveRoadTargetComponent.CurVel.x * 1000f)).AddInt((int)math.round(moveRoadTargetComponent.CurVel.y * 1000f)).AddInt((int)math.round(moveRoadTargetComponent.CurVel.z * 1000f));
			stream.AddInt((int)math.round(moveRoadTargetComponent.MoveStartTime * 1000f));
			stream.AddInt((int)math.round(moveRoadTargetComponent.MoveTotalTime * 1000f));
			stream.AddInt((int)math.round(moveRoadTargetComponent.MoveStopTime * 1000f));
			ulong num = 0uL;
			if (moveRoadTargetComponent.Active)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		MoveRoadTargetComponent moveRoadTargetComponent = ComponentSerializer<MoveRoadTargetComponent>.Cast(component);
		if (moveRoadTargetComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != moveRoadTargetComponent.StartPos;
		if (bool5.x || bool5.y || bool5.z)
		{
			moveRoadTargetComponent.StartPos = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != moveRoadTargetComponent.TargetPos;
		if (bool6.x || bool6.y || bool6.z)
		{
			moveRoadTargetComponent.TargetPos = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != moveRoadTargetComponent.CurVel;
		if (bool7.x || bool7.y || bool7.z)
		{
			moveRoadTargetComponent.CurVel = float7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num = (float)stream.ReadInt() / 1000f;
		if (num != moveRoadTargetComponent.MoveStartTime)
		{
			moveRoadTargetComponent.MoveStartTime = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != moveRoadTargetComponent.MoveTotalTime)
		{
			moveRoadTargetComponent.MoveTotalTime = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != moveRoadTargetComponent.MoveStopTime)
		{
			moveRoadTargetComponent.MoveStopTime = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		moveRoadTargetComponent.Active = (num4 & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

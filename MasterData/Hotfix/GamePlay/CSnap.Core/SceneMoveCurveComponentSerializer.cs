#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SceneMoveCurveComponentSerializer : ComponentSerializer<SceneMoveCurveComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SceneMoveCurveComponent sceneMoveCurveComponent = ComponentSerializer<SceneMoveCurveComponent>.Cast(lhs);
		SceneMoveCurveComponent sceneMoveCurveComponent2 = ComponentSerializer<SceneMoveCurveComponent>.Cast(rhs);
		if (sceneMoveCurveComponent == null || sceneMoveCurveComponent2 == null)
		{
			return false;
		}
		bool flag = true && sceneMoveCurveComponent.Active.Equals(sceneMoveCurveComponent2.Active);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sceneMoveCurveComponent.StartPos - sceneMoveCurveComponent2.StartPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(sceneMoveCurveComponent.TargetPos - sceneMoveCurveComponent2.TargetPos) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SceneMoveCurveComponent sceneMoveCurveComponent = ComponentSerializer<SceneMoveCurveComponent>.Cast(from);
		SceneMoveCurveComponent sceneMoveCurveComponent2 = ComponentSerializer<SceneMoveCurveComponent>.Cast(to);
		if (sceneMoveCurveComponent != null && sceneMoveCurveComponent2 != null)
		{
			sceneMoveCurveComponent2.Active = sceneMoveCurveComponent.Active;
			sceneMoveCurveComponent2.StartPos = sceneMoveCurveComponent.StartPos;
			sceneMoveCurveComponent2.TargetPos = sceneMoveCurveComponent.TargetPos;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SceneMoveCurveComponent sceneMoveCurveComponent = ComponentSerializer<SceneMoveCurveComponent>.Cast(component);
		if (sceneMoveCurveComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(sceneMoveCurveComponent.StartPos.x * 1000f)).AddInt((int)math.round(sceneMoveCurveComponent.StartPos.y * 1000f)).AddInt((int)math.round(sceneMoveCurveComponent.StartPos.z * 1000f));
			stream.AddInt((int)math.round(sceneMoveCurveComponent.TargetPos.x * 1000f)).AddInt((int)math.round(sceneMoveCurveComponent.TargetPos.y * 1000f)).AddInt((int)math.round(sceneMoveCurveComponent.TargetPos.z * 1000f));
			ulong num = 0uL;
			if (sceneMoveCurveComponent.Active)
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
		SceneMoveCurveComponent sceneMoveCurveComponent = ComponentSerializer<SceneMoveCurveComponent>.Cast(component);
		if (sceneMoveCurveComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sceneMoveCurveComponent.StartPos;
		if (bool5.x || bool5.y || bool5.z)
		{
			sceneMoveCurveComponent.StartPos = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != sceneMoveCurveComponent.TargetPos;
		if (bool6.x || bool6.y || bool6.z)
		{
			sceneMoveCurveComponent.TargetPos = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num = stream.ReadByte();
		sceneMoveCurveComponent.Active = (num & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

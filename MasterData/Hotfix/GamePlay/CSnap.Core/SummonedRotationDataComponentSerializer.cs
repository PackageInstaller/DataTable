#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SummonedRotationDataComponentSerializer : ComponentSerializer<SummonedRotationDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 32;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		AIRotationMode aIRotationMode = (AIRotationMode)lhs.ReadInt();
		AIRotationMode aIRotationMode2 = (AIRotationMode)rhs.ReadInt();
		flag = flag && aIRotationMode.ValueEquals(aIRotationMode2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, aIRotationMode, aIRotationMode2);
			return flag;
		}
		int4 zero = int4.zero;
		int4 zero2 = int4.zero;
		zero.x = lhs.ReadInt();
		zero.y = lhs.ReadInt();
		zero.z = lhs.ReadInt();
		zero2.x = rhs.ReadInt();
		zero2.y = rhs.ReadInt();
		zero2.z = rhs.ReadInt();
		flag = flag && (float)math.abs(zero.x - zero2.x) < 100f && (float)math.abs(zero.y - zero2.y) < 100f && (float)math.abs(zero.z - zero2.z) < 100f && (float)math.abs(zero.w - zero2.w) < 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, zero, zero2);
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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SummonedRotationDataComponent summonedRotationDataComponent = ComponentSerializer<SummonedRotationDataComponent>.Cast(lhs);
		SummonedRotationDataComponent summonedRotationDataComponent2 = ComponentSerializer<SummonedRotationDataComponent>.Cast(rhs);
		if (summonedRotationDataComponent == null || summonedRotationDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && summonedRotationDataComponent.RotationMode.ValueEquals(summonedRotationDataComponent2.RotationMode);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(summonedRotationDataComponent.ControlRotation.x - summonedRotationDataComponent2.ControlRotation.x) < 0.1f && math.abs(summonedRotationDataComponent.ControlRotation.y - summonedRotationDataComponent2.ControlRotation.y) < 0.1f && math.abs(summonedRotationDataComponent.ControlRotation.z - summonedRotationDataComponent2.ControlRotation.z) < 0.1f && math.abs(summonedRotationDataComponent.ControlRotation.w - summonedRotationDataComponent2.ControlRotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(summonedRotationDataComponent.FocalPoint - summonedRotationDataComponent2.FocalPoint) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SummonedRotationDataComponent summonedRotationDataComponent = ComponentSerializer<SummonedRotationDataComponent>.Cast(from);
		SummonedRotationDataComponent summonedRotationDataComponent2 = ComponentSerializer<SummonedRotationDataComponent>.Cast(to);
		if (summonedRotationDataComponent != null && summonedRotationDataComponent2 != null)
		{
			summonedRotationDataComponent2.RotationMode = summonedRotationDataComponent.RotationMode;
			summonedRotationDataComponent2.ControlRotation = summonedRotationDataComponent.ControlRotation;
			summonedRotationDataComponent2.FocalPoint = summonedRotationDataComponent.FocalPoint;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SummonedRotationDataComponent summonedRotationDataComponent = ComponentSerializer<SummonedRotationDataComponent>.Cast(component);
		if (summonedRotationDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)summonedRotationDataComponent.RotationMode);
			float3 float5 = summonedRotationDataComponent.ControlRotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddInt((int)math.round(summonedRotationDataComponent.FocalPoint.x * 1000f)).AddInt((int)math.round(summonedRotationDataComponent.FocalPoint.y * 1000f)).AddInt((int)math.round(summonedRotationDataComponent.FocalPoint.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		SummonedRotationDataComponent summonedRotationDataComponent = ComponentSerializer<SummonedRotationDataComponent>.Cast(component);
		if (summonedRotationDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		AIRotationMode aIRotationMode = (AIRotationMode)stream.ReadInt();
		if (aIRotationMode != summonedRotationDataComponent.RotationMode)
		{
			summonedRotationDataComponent.RotationMode = aIRotationMode;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (summonedRotationDataComponent.ControlRotation != quaternion2)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || summonedRotationDataComponent.Has_OnRep_ControlRotation))
			{
				summonedRotationDataComponent.OnRep_ControlRotation.SaveOldValueParam(summonedRotationDataComponent.ControlRotation);
				summonedRotationDataComponent.OnRep_ControlRotation.SaveNewValueParam(quaternion2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(summonedRotationDataComponent.OnRep_ControlRotation);
			}
			summonedRotationDataComponent.ControlRotation = quaternion2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != summonedRotationDataComponent.FocalPoint;
		if (bool5.x || bool5.y || bool5.z)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || summonedRotationDataComponent.Has_OnRep_FocalPoint))
			{
				summonedRotationDataComponent.OnRep_FocalPoint.SaveOldValueParam(summonedRotationDataComponent.FocalPoint);
				summonedRotationDataComponent.OnRep_FocalPoint.SaveNewValueParam(float5);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(summonedRotationDataComponent.OnRep_FocalPoint);
			}
			summonedRotationDataComponent.FocalPoint = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

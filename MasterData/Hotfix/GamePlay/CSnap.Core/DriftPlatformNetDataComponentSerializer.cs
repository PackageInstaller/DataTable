#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class DriftPlatformNetDataComponentSerializer : ComponentSerializer<DriftPlatformNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 31;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		DriftPlatformNetDataComponent driftPlatformNetDataComponent = ComponentSerializer<DriftPlatformNetDataComponent>.Cast(lhs);
		DriftPlatformNetDataComponent driftPlatformNetDataComponent2 = ComponentSerializer<DriftPlatformNetDataComponent>.Cast(rhs);
		if (driftPlatformNetDataComponent == null || driftPlatformNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && driftPlatformNetDataComponent.EventName.Equals(driftPlatformNetDataComponent2.EventName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformNetDataComponent.InstanceId.Equals(driftPlatformNetDataComponent2.InstanceId);
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(driftPlatformNetDataComponent.Scale - driftPlatformNetDataComponent2.Scale) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DriftPlatformNetDataComponent driftPlatformNetDataComponent = ComponentSerializer<DriftPlatformNetDataComponent>.Cast(from);
		DriftPlatformNetDataComponent driftPlatformNetDataComponent2 = ComponentSerializer<DriftPlatformNetDataComponent>.Cast(to);
		if (driftPlatformNetDataComponent != null && driftPlatformNetDataComponent2 != null)
		{
			driftPlatformNetDataComponent2.EventName = driftPlatformNetDataComponent.EventName;
			driftPlatformNetDataComponent2.InstanceId = driftPlatformNetDataComponent.InstanceId;
			driftPlatformNetDataComponent2.Scale = driftPlatformNetDataComponent.Scale;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DriftPlatformNetDataComponent driftPlatformNetDataComponent = ComponentSerializer<DriftPlatformNetDataComponent>.Cast(component);
		if (driftPlatformNetDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddString(driftPlatformNetDataComponent.EventName);
			stream.AddInt(driftPlatformNetDataComponent.InstanceId);
			stream.AddInt((int)math.round(driftPlatformNetDataComponent.Scale.x * 1000f)).AddInt((int)math.round(driftPlatformNetDataComponent.Scale.y * 1000f)).AddInt((int)math.round(driftPlatformNetDataComponent.Scale.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		DriftPlatformNetDataComponent driftPlatformNetDataComponent = ComponentSerializer<DriftPlatformNetDataComponent>.Cast(component);
		if (driftPlatformNetDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			driftPlatformNetDataComponent.EventName = stream.ReadString();
		}
		else
		{
			driftPlatformNetDataComponent.EventName = stream.ReadString();
		}
		int num = stream.ReadInt();
		if (num != driftPlatformNetDataComponent.InstanceId)
		{
			driftPlatformNetDataComponent.InstanceId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != driftPlatformNetDataComponent.Scale;
		if (bool5.x || bool5.y || bool5.z)
		{
			driftPlatformNetDataComponent.Scale = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

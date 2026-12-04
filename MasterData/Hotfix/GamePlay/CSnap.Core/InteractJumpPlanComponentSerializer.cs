#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class InteractJumpPlanComponentSerializer : ComponentSerializer<InteractJumpPlanComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 16;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractJumpPlanComponent interactJumpPlanComponent = ComponentSerializer<InteractJumpPlanComponent>.Cast(lhs);
		InteractJumpPlanComponent interactJumpPlanComponent2 = ComponentSerializer<InteractJumpPlanComponent>.Cast(rhs);
		if (interactJumpPlanComponent == null || interactJumpPlanComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(interactJumpPlanComponent.JumpDuration - interactJumpPlanComponent2.JumpDuration) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(interactJumpPlanComponent.JumpScale - interactJumpPlanComponent2.JumpScale) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractJumpPlanComponent interactJumpPlanComponent = ComponentSerializer<InteractJumpPlanComponent>.Cast(from);
		InteractJumpPlanComponent interactJumpPlanComponent2 = ComponentSerializer<InteractJumpPlanComponent>.Cast(to);
		if (interactJumpPlanComponent != null && interactJumpPlanComponent2 != null)
		{
			interactJumpPlanComponent2.JumpDuration = interactJumpPlanComponent.JumpDuration;
			interactJumpPlanComponent2.JumpScale = interactJumpPlanComponent.JumpScale;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractJumpPlanComponent interactJumpPlanComponent = ComponentSerializer<InteractJumpPlanComponent>.Cast(component);
		if (interactJumpPlanComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(interactJumpPlanComponent.JumpDuration * 1000f));
			stream.AddInt((int)math.round(interactJumpPlanComponent.JumpScale.x * 1000f)).AddInt((int)math.round(interactJumpPlanComponent.JumpScale.y * 1000f)).AddInt((int)math.round(interactJumpPlanComponent.JumpScale.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		InteractJumpPlanComponent interactJumpPlanComponent = ComponentSerializer<InteractJumpPlanComponent>.Cast(component);
		if (interactJumpPlanComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != interactJumpPlanComponent.JumpDuration)
		{
			interactJumpPlanComponent.JumpDuration = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != interactJumpPlanComponent.JumpScale;
		if (bool5.x || bool5.y || bool5.z)
		{
			interactJumpPlanComponent.JumpScale = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

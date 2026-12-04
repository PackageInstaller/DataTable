#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PayloadOverTimeComponentSerializer : ComponentSerializer<PayloadOverTimeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 16;

	protected override byte TypeQualifiers => 4;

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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PayloadOverTimeComponent payloadOverTimeComponent = ComponentSerializer<PayloadOverTimeComponent>.Cast(lhs);
		PayloadOverTimeComponent payloadOverTimeComponent2 = ComponentSerializer<PayloadOverTimeComponent>.Cast(rhs);
		if (payloadOverTimeComponent == null || payloadOverTimeComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(payloadOverTimeComponent.FirstTriggerTime - payloadOverTimeComponent2.FirstTriggerTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadOverTimeComponent.CurTriggerTime - payloadOverTimeComponent2.CurTriggerTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadOverTimeComponent.CurTotalTime - payloadOverTimeComponent2.CurTotalTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(payloadOverTimeComponent.ForceEndTime - payloadOverTimeComponent2.ForceEndTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PayloadOverTimeComponent payloadOverTimeComponent = ComponentSerializer<PayloadOverTimeComponent>.Cast(from);
		PayloadOverTimeComponent payloadOverTimeComponent2 = ComponentSerializer<PayloadOverTimeComponent>.Cast(to);
		if (payloadOverTimeComponent != null && payloadOverTimeComponent2 != null)
		{
			payloadOverTimeComponent2.FirstTriggerTime = payloadOverTimeComponent.FirstTriggerTime;
			payloadOverTimeComponent2.CurTriggerTime = payloadOverTimeComponent.CurTriggerTime;
			payloadOverTimeComponent2.CurTotalTime = payloadOverTimeComponent.CurTotalTime;
			payloadOverTimeComponent2.ForceEndTime = payloadOverTimeComponent.ForceEndTime;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PayloadOverTimeComponent payloadOverTimeComponent = ComponentSerializer<PayloadOverTimeComponent>.Cast(component);
		if (payloadOverTimeComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(payloadOverTimeComponent.FirstTriggerTime * 1000f));
			stream.AddInt((int)math.round(payloadOverTimeComponent.CurTriggerTime * 1000f));
			stream.AddInt((int)math.round(payloadOverTimeComponent.CurTotalTime * 1000f));
			stream.AddInt((int)math.round(payloadOverTimeComponent.ForceEndTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PayloadOverTimeComponent payloadOverTimeComponent = ComponentSerializer<PayloadOverTimeComponent>.Cast(component);
		if (payloadOverTimeComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != payloadOverTimeComponent.FirstTriggerTime)
		{
			payloadOverTimeComponent.FirstTriggerTime = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != payloadOverTimeComponent.CurTriggerTime)
		{
			payloadOverTimeComponent.CurTriggerTime = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != payloadOverTimeComponent.CurTotalTime)
		{
			payloadOverTimeComponent.CurTotalTime = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != payloadOverTimeComponent.ForceEndTime)
		{
			payloadOverTimeComponent.ForceEndTime = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

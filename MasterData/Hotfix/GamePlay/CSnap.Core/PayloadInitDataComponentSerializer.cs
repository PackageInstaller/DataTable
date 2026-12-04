#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PayloadInitDataComponentSerializer : ComponentSerializer<PayloadInitDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 22;

	protected override byte TypeQualifiers => 4;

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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PayloadInitDataComponent payloadInitDataComponent = ComponentSerializer<PayloadInitDataComponent>.Cast(lhs);
		PayloadInitDataComponent payloadInitDataComponent2 = ComponentSerializer<PayloadInitDataComponent>.Cast(rhs);
		if (payloadInitDataComponent == null || payloadInitDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && payloadInitDataComponent.TargetIndex_1.Equals(payloadInitDataComponent2.TargetIndex_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadInitDataComponent.TargetIndex_2.Equals(payloadInitDataComponent2.TargetIndex_2);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadInitDataComponent.BornIndex_1.Equals(payloadInitDataComponent2.BornIndex_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadInitDataComponent.BornIndex_2.Equals(payloadInitDataComponent2.BornIndex_2);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadInitDataComponent.SplinePointList == payloadInitDataComponent2.SplinePointList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadInitDataComponent.SplineDisList == payloadInitDataComponent2.SplineDisList;
		if (!flag)
		{
			return flag;
		}
		return flag && payloadInitDataComponent.SplinePointCount.Equals(payloadInitDataComponent2.SplinePointCount);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PayloadInitDataComponent payloadInitDataComponent = ComponentSerializer<PayloadInitDataComponent>.Cast(from);
		PayloadInitDataComponent payloadInitDataComponent2 = ComponentSerializer<PayloadInitDataComponent>.Cast(to);
		if (payloadInitDataComponent == null || payloadInitDataComponent2 == null)
		{
			return;
		}
		payloadInitDataComponent2.TargetIndex_1 = payloadInitDataComponent.TargetIndex_1;
		payloadInitDataComponent2.TargetIndex_2 = payloadInitDataComponent.TargetIndex_2;
		payloadInitDataComponent2.BornIndex_1 = payloadInitDataComponent.BornIndex_1;
		payloadInitDataComponent2.BornIndex_2 = payloadInitDataComponent.BornIndex_2;
		payloadInitDataComponent2.SplinePointList.Clear();
		foreach (float3 splinePoint in payloadInitDataComponent.SplinePointList)
		{
			payloadInitDataComponent2.SplinePointList.Add(splinePoint);
		}
		payloadInitDataComponent2.SplinePointList.Version = payloadInitDataComponent.SplinePointList.Version;
		payloadInitDataComponent2.SplineDisList.Clear();
		foreach (float splineDis in payloadInitDataComponent.SplineDisList)
		{
			payloadInitDataComponent2.SplineDisList.Add(splineDis);
		}
		payloadInitDataComponent2.SplineDisList.Version = payloadInitDataComponent.SplineDisList.Version;
		payloadInitDataComponent2.SplinePointCount = payloadInitDataComponent.SplinePointCount;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PayloadInitDataComponent payloadInitDataComponent = ComponentSerializer<PayloadInitDataComponent>.Cast(component);
		if (payloadInitDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(payloadInitDataComponent.TargetIndex_1);
			stream.AddInt(payloadInitDataComponent.TargetIndex_2);
			stream.AddInt(payloadInitDataComponent.BornIndex_1);
			stream.AddInt(payloadInitDataComponent.BornIndex_2);
			stream.AddValueVersionList(payloadInitDataComponent.SplinePointList);
			stream.AddValueVersionList(payloadInitDataComponent.SplineDisList);
			stream.AddInt(payloadInitDataComponent.SplinePointCount);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PayloadInitDataComponent payloadInitDataComponent = ComponentSerializer<PayloadInitDataComponent>.Cast(component);
		if (payloadInitDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != payloadInitDataComponent.TargetIndex_1)
		{
			payloadInitDataComponent.TargetIndex_1 = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != payloadInitDataComponent.TargetIndex_2)
		{
			payloadInitDataComponent.TargetIndex_2 = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != payloadInitDataComponent.BornIndex_1)
		{
			payloadInitDataComponent.BornIndex_1 = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != payloadInitDataComponent.BornIndex_2)
		{
			payloadInitDataComponent.BornIndex_2 = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(payloadInitDataComponent.SplinePointList);
		}
		else
		{
			stream.ReadValueVersionList(payloadInitDataComponent.SplinePointList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(payloadInitDataComponent.SplineDisList);
		}
		else
		{
			stream.ReadValueVersionList(payloadInitDataComponent.SplineDisList);
		}
		int num5 = stream.ReadInt();
		if (num5 != payloadInitDataComponent.SplinePointCount)
		{
			payloadInitDataComponent.SplinePointCount = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

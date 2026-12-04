#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class DriftCarrierComponentSerializer : ComponentSerializer<DriftCarrierComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		int version7 = 0;
		int version8 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version7);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float3>(ref version8);
		flag = flag && version7 == version8;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, version7, version8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		DriftCarrierComponent driftCarrierComponent = ComponentSerializer<DriftCarrierComponent>.Cast(lhs);
		DriftCarrierComponent driftCarrierComponent2 = ComponentSerializer<DriftCarrierComponent>.Cast(rhs);
		if (driftCarrierComponent == null || driftCarrierComponent2 == null)
		{
			return false;
		}
		bool flag = true && driftCarrierComponent.CarryingKCCEntityList == driftCarrierComponent2.CarryingKCCEntityList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftCarrierComponent.CarryingNormalEntityList == driftCarrierComponent2.CarryingNormalEntityList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftCarrierComponent.CarryEntityLocalPositionList == driftCarrierComponent2.CarryEntityLocalPositionList;
		if (!flag)
		{
			return flag;
		}
		return flag && driftCarrierComponent.CarryEntityLocalRotationList == driftCarrierComponent2.CarryEntityLocalRotationList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DriftCarrierComponent driftCarrierComponent = ComponentSerializer<DriftCarrierComponent>.Cast(from);
		DriftCarrierComponent driftCarrierComponent2 = ComponentSerializer<DriftCarrierComponent>.Cast(to);
		if (driftCarrierComponent == null || driftCarrierComponent2 == null)
		{
			return;
		}
		driftCarrierComponent2.CarryingKCCEntityList.Clear();
		foreach (uint carryingKCCEntity in driftCarrierComponent.CarryingKCCEntityList)
		{
			driftCarrierComponent2.CarryingKCCEntityList.Add(carryingKCCEntity);
		}
		driftCarrierComponent2.CarryingKCCEntityList.Version = driftCarrierComponent.CarryingKCCEntityList.Version;
		driftCarrierComponent2.CarryingNormalEntityList.Clear();
		foreach (uint carryingNormalEntity in driftCarrierComponent.CarryingNormalEntityList)
		{
			driftCarrierComponent2.CarryingNormalEntityList.Add(carryingNormalEntity);
		}
		driftCarrierComponent2.CarryingNormalEntityList.Version = driftCarrierComponent.CarryingNormalEntityList.Version;
		driftCarrierComponent2.CarryEntityLocalPositionList.Clear();
		foreach (float3 carryEntityLocalPosition in driftCarrierComponent.CarryEntityLocalPositionList)
		{
			driftCarrierComponent2.CarryEntityLocalPositionList.Add(carryEntityLocalPosition);
		}
		driftCarrierComponent2.CarryEntityLocalPositionList.Version = driftCarrierComponent.CarryEntityLocalPositionList.Version;
		driftCarrierComponent2.CarryEntityLocalRotationList.Clear();
		foreach (float3 carryEntityLocalRotation in driftCarrierComponent.CarryEntityLocalRotationList)
		{
			driftCarrierComponent2.CarryEntityLocalRotationList.Add(carryEntityLocalRotation);
		}
		driftCarrierComponent2.CarryEntityLocalRotationList.Version = driftCarrierComponent.CarryEntityLocalRotationList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DriftCarrierComponent driftCarrierComponent = ComponentSerializer<DriftCarrierComponent>.Cast(component);
		if (driftCarrierComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(driftCarrierComponent.CarryingKCCEntityList);
			stream.AddValueVersionList(driftCarrierComponent.CarryingNormalEntityList);
			stream.AddValueVersionList(driftCarrierComponent.CarryEntityLocalPositionList);
			stream.AddValueVersionList(driftCarrierComponent.CarryEntityLocalRotationList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		DriftCarrierComponent driftCarrierComponent = ComponentSerializer<DriftCarrierComponent>.Cast(component);
		if (driftCarrierComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryingKCCEntityList);
		}
		else
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryingKCCEntityList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryingNormalEntityList);
		}
		else
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryingNormalEntityList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryEntityLocalPositionList);
		}
		else
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryEntityLocalPositionList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryEntityLocalRotationList);
		}
		else
		{
			stream.ReadValueVersionList(driftCarrierComponent.CarryEntityLocalRotationList);
		}
		stream.EndReadComponent();
		return result;
	}
}

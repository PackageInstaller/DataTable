#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class EnergyProgressNetInitRepInfoComponentSerializer : ComponentSerializer<EnergyProgressNetInitRepInfoComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FEnergyProgressNetRepInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FEnergyProgressNetRepInfo>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		EnergyProgressNetInitRepInfoComponent energyProgressNetInitRepInfoComponent = ComponentSerializer<EnergyProgressNetInitRepInfoComponent>.Cast(lhs);
		EnergyProgressNetInitRepInfoComponent energyProgressNetInitRepInfoComponent2 = ComponentSerializer<EnergyProgressNetInitRepInfoComponent>.Cast(rhs);
		if (energyProgressNetInitRepInfoComponent == null || energyProgressNetInitRepInfoComponent2 == null)
		{
			return false;
		}
		return true && energyProgressNetInitRepInfoComponent.NetRepInfos == energyProgressNetInitRepInfoComponent2.NetRepInfos;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		EnergyProgressNetInitRepInfoComponent energyProgressNetInitRepInfoComponent = ComponentSerializer<EnergyProgressNetInitRepInfoComponent>.Cast(from);
		EnergyProgressNetInitRepInfoComponent energyProgressNetInitRepInfoComponent2 = ComponentSerializer<EnergyProgressNetInitRepInfoComponent>.Cast(to);
		if (energyProgressNetInitRepInfoComponent == null || energyProgressNetInitRepInfoComponent2 == null)
		{
			return;
		}
		energyProgressNetInitRepInfoComponent2.NetRepInfos.Clear();
		foreach (FEnergyProgressNetRepInfo netRepInfo in energyProgressNetInitRepInfoComponent.NetRepInfos)
		{
			energyProgressNetInitRepInfoComponent2.NetRepInfos.Add(netRepInfo);
		}
		energyProgressNetInitRepInfoComponent2.NetRepInfos.Version = energyProgressNetInitRepInfoComponent.NetRepInfos.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		EnergyProgressNetInitRepInfoComponent energyProgressNetInitRepInfoComponent = ComponentSerializer<EnergyProgressNetInitRepInfoComponent>.Cast(component);
		if (energyProgressNetInitRepInfoComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(energyProgressNetInitRepInfoComponent.NetRepInfos);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		EnergyProgressNetInitRepInfoComponent energyProgressNetInitRepInfoComponent = ComponentSerializer<EnergyProgressNetInitRepInfoComponent>.Cast(component);
		if (energyProgressNetInitRepInfoComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(energyProgressNetInitRepInfoComponent.NetRepInfos);
		}
		else
		{
			stream.ReadValueVersionList(energyProgressNetInitRepInfoComponent.NetRepInfos);
		}
		stream.EndReadComponent();
		return result;
	}
}

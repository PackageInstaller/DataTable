#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class EnergyProgressNetRepInfoComponentSerializer : ComponentSerializer<EnergyProgressNetRepInfoComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 5;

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
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		EnergyProgressNetRepInfoComponent energyProgressNetRepInfoComponent = ComponentSerializer<EnergyProgressNetRepInfoComponent>.Cast(lhs);
		EnergyProgressNetRepInfoComponent energyProgressNetRepInfoComponent2 = ComponentSerializer<EnergyProgressNetRepInfoComponent>.Cast(rhs);
		if (energyProgressNetRepInfoComponent == null || energyProgressNetRepInfoComponent2 == null)
		{
			return false;
		}
		bool flag = true && energyProgressNetRepInfoComponent.NetRepInfos == energyProgressNetRepInfoComponent2.NetRepInfos;
		if (!flag)
		{
			return flag;
		}
		return flag && energyProgressNetRepInfoComponent.Version.Equals(energyProgressNetRepInfoComponent2.Version);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		EnergyProgressNetRepInfoComponent energyProgressNetRepInfoComponent = ComponentSerializer<EnergyProgressNetRepInfoComponent>.Cast(from);
		EnergyProgressNetRepInfoComponent energyProgressNetRepInfoComponent2 = ComponentSerializer<EnergyProgressNetRepInfoComponent>.Cast(to);
		if (energyProgressNetRepInfoComponent == null || energyProgressNetRepInfoComponent2 == null)
		{
			return;
		}
		energyProgressNetRepInfoComponent2.NetRepInfos.Clear();
		foreach (FEnergyProgressNetRepInfo netRepInfo in energyProgressNetRepInfoComponent.NetRepInfos)
		{
			energyProgressNetRepInfoComponent2.NetRepInfos.Add(netRepInfo);
		}
		energyProgressNetRepInfoComponent2.NetRepInfos.Version = energyProgressNetRepInfoComponent.NetRepInfos.Version;
		energyProgressNetRepInfoComponent2.Version = energyProgressNetRepInfoComponent.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		EnergyProgressNetRepInfoComponent energyProgressNetRepInfoComponent = ComponentSerializer<EnergyProgressNetRepInfoComponent>.Cast(component);
		if (energyProgressNetRepInfoComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(energyProgressNetRepInfoComponent.NetRepInfos);
			stream.AddInt(energyProgressNetRepInfoComponent.Version);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		EnergyProgressNetRepInfoComponent energyProgressNetRepInfoComponent = ComponentSerializer<EnergyProgressNetRepInfoComponent>.Cast(component);
		if (energyProgressNetRepInfoComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			energyProgressNetRepInfoComponent.OnRep_NetRepInfos.SaveOldValueParam(energyProgressNetRepInfoComponent.NetRepInfos);
			stream.ReadValueVersionList(energyProgressNetRepInfoComponent.NetRepInfos);
			if (energyProgressNetRepInfoComponent.OnRep_NetRepInfos.GetOldValueParam().Version != energyProgressNetRepInfoComponent.NetRepInfos.Version)
			{
				energyProgressNetRepInfoComponent.OnRep_NetRepInfos.SaveNewValueParam(energyProgressNetRepInfoComponent.NetRepInfos);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(energyProgressNetRepInfoComponent.OnRep_NetRepInfos);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(energyProgressNetRepInfoComponent.NetRepInfos);
		}
		int num = stream.ReadInt();
		if (num != energyProgressNetRepInfoComponent.Version)
		{
			energyProgressNetRepInfoComponent.Version = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

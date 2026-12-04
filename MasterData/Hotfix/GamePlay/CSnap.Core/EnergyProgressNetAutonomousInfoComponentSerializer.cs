#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class EnergyProgressNetAutonomousInfoComponentSerializer : ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.InputRequest;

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
		EnergyProgressNetAutonomousInfoComponent energyProgressNetAutonomousInfoComponent = ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>.Cast(lhs);
		EnergyProgressNetAutonomousInfoComponent energyProgressNetAutonomousInfoComponent2 = ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>.Cast(rhs);
		if (energyProgressNetAutonomousInfoComponent == null || energyProgressNetAutonomousInfoComponent2 == null)
		{
			return false;
		}
		bool flag = true && energyProgressNetAutonomousInfoComponent.NetRepInfos == energyProgressNetAutonomousInfoComponent2.NetRepInfos;
		if (!flag)
		{
			return flag;
		}
		return flag && energyProgressNetAutonomousInfoComponent.Version.Equals(energyProgressNetAutonomousInfoComponent2.Version);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		EnergyProgressNetAutonomousInfoComponent energyProgressNetAutonomousInfoComponent = ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>.Cast(from);
		EnergyProgressNetAutonomousInfoComponent energyProgressNetAutonomousInfoComponent2 = ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>.Cast(to);
		if (energyProgressNetAutonomousInfoComponent == null || energyProgressNetAutonomousInfoComponent2 == null)
		{
			return;
		}
		energyProgressNetAutonomousInfoComponent2.NetRepInfos.Clear();
		foreach (FEnergyProgressNetRepInfo netRepInfo in energyProgressNetAutonomousInfoComponent.NetRepInfos)
		{
			energyProgressNetAutonomousInfoComponent2.NetRepInfos.Add(netRepInfo);
		}
		energyProgressNetAutonomousInfoComponent2.NetRepInfos.Version = energyProgressNetAutonomousInfoComponent.NetRepInfos.Version;
		energyProgressNetAutonomousInfoComponent2.Version = energyProgressNetAutonomousInfoComponent.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		EnergyProgressNetAutonomousInfoComponent energyProgressNetAutonomousInfoComponent = ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>.Cast(component);
		if (energyProgressNetAutonomousInfoComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(energyProgressNetAutonomousInfoComponent.NetRepInfos);
			stream.AddInt(energyProgressNetAutonomousInfoComponent.Version);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		EnergyProgressNetAutonomousInfoComponent energyProgressNetAutonomousInfoComponent = ComponentSerializer<EnergyProgressNetAutonomousInfoComponent>.Cast(component);
		if (energyProgressNetAutonomousInfoComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			energyProgressNetAutonomousInfoComponent.OnRep_NetRepInfos.SaveOldValueParam(energyProgressNetAutonomousInfoComponent.NetRepInfos);
			stream.ReadValueVersionList(energyProgressNetAutonomousInfoComponent.NetRepInfos);
			if (energyProgressNetAutonomousInfoComponent.OnRep_NetRepInfos.GetOldValueParam().Version != energyProgressNetAutonomousInfoComponent.NetRepInfos.Version)
			{
				energyProgressNetAutonomousInfoComponent.OnRep_NetRepInfos.SaveNewValueParam(energyProgressNetAutonomousInfoComponent.NetRepInfos);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(energyProgressNetAutonomousInfoComponent.OnRep_NetRepInfos);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(energyProgressNetAutonomousInfoComponent.NetRepInfos);
		}
		int num = stream.ReadInt();
		if (num != energyProgressNetAutonomousInfoComponent.Version)
		{
			energyProgressNetAutonomousInfoComponent.Version = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

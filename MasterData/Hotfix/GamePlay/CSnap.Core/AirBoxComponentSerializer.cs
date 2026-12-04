#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AirBoxComponentSerializer : ComponentSerializer<AirBoxComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 3;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<ForceAirBoxData>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<ForceAirBoxData>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AirBoxComponent airBoxComponent = ComponentSerializer<AirBoxComponent>.Cast(lhs);
		AirBoxComponent airBoxComponent2 = ComponentSerializer<AirBoxComponent>.Cast(rhs);
		if (airBoxComponent == null || airBoxComponent2 == null)
		{
			return false;
		}
		bool flag = true && airBoxComponent.FixedAirBoxOpened.Equals(airBoxComponent2.FixedAirBoxOpened);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxComponent.OpenedDynamicAirBoxGroups == airBoxComponent2.OpenedDynamicAirBoxGroups;
		if (!flag)
		{
			return flag;
		}
		return flag && airBoxComponent.ForceAirBoxDataList == airBoxComponent2.ForceAirBoxDataList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AirBoxComponent airBoxComponent = ComponentSerializer<AirBoxComponent>.Cast(from);
		AirBoxComponent airBoxComponent2 = ComponentSerializer<AirBoxComponent>.Cast(to);
		if (airBoxComponent == null || airBoxComponent2 == null)
		{
			return;
		}
		airBoxComponent2.FixedAirBoxOpened = airBoxComponent.FixedAirBoxOpened;
		airBoxComponent2.OpenedDynamicAirBoxGroups.Clear();
		foreach (int openedDynamicAirBoxGroup in airBoxComponent.OpenedDynamicAirBoxGroups)
		{
			airBoxComponent2.OpenedDynamicAirBoxGroups.Add(openedDynamicAirBoxGroup);
		}
		airBoxComponent2.OpenedDynamicAirBoxGroups.Version = airBoxComponent.OpenedDynamicAirBoxGroups.Version;
		airBoxComponent2.ForceAirBoxDataList.Clear();
		foreach (ForceAirBoxData forceAirBoxData in airBoxComponent.ForceAirBoxDataList)
		{
			airBoxComponent2.ForceAirBoxDataList.Add(forceAirBoxData);
		}
		airBoxComponent2.ForceAirBoxDataList.Version = airBoxComponent.ForceAirBoxDataList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AirBoxComponent airBoxComponent = ComponentSerializer<AirBoxComponent>.Cast(component);
		if (airBoxComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(airBoxComponent.OpenedDynamicAirBoxGroups);
			stream.AddValueVersionList(airBoxComponent.ForceAirBoxDataList);
			ulong num = 0uL;
			if (airBoxComponent.FixedAirBoxOpened)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		AirBoxComponent airBoxComponent = ComponentSerializer<AirBoxComponent>.Cast(component);
		if (airBoxComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			airBoxComponent.OnRep_OpenedDynamicAirBoxGroups.SaveOldValueParam(airBoxComponent.OpenedDynamicAirBoxGroups);
			stream.ReadValueVersionList(airBoxComponent.OpenedDynamicAirBoxGroups);
			if (airBoxComponent.OnRep_OpenedDynamicAirBoxGroups.GetOldValueParam().Version != airBoxComponent.OpenedDynamicAirBoxGroups.Version)
			{
				airBoxComponent.OnRep_OpenedDynamicAirBoxGroups.SaveNewValueParam(airBoxComponent.OpenedDynamicAirBoxGroups);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(airBoxComponent.OnRep_OpenedDynamicAirBoxGroups);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(airBoxComponent.OpenedDynamicAirBoxGroups);
		}
		if (flag)
		{
			stream.ReadValueVersionList(airBoxComponent.ForceAirBoxDataList);
		}
		else
		{
			stream.ReadValueVersionList(airBoxComponent.ForceAirBoxDataList);
		}
		ulong num = stream.ReadByte();
		airBoxComponent.FixedAirBoxOpened = (num & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}

#define LOG_PUBLISH
using GamePlay;

namespace CSnap.Core;

public class DropItemShowDataComponentSerializer : ComponentSerializer<DropItemShowDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		DropItemChangeData dropItemChangeData = lhs.ReadValueType<DropItemChangeData>();
		DropItemChangeData dropItemChangeData2 = rhs.ReadValueType<DropItemChangeData>();
		flag = flag && dropItemChangeData.ValueEquals(dropItemChangeData2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, dropItemChangeData, dropItemChangeData2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		DropItemShowDataComponent dropItemShowDataComponent = ComponentSerializer<DropItemShowDataComponent>.Cast(lhs);
		DropItemShowDataComponent dropItemShowDataComponent2 = ComponentSerializer<DropItemShowDataComponent>.Cast(rhs);
		if (dropItemShowDataComponent == null || dropItemShowDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && dropItemShowDataComponent.DropItemChangeData.ValueEquals(dropItemShowDataComponent2.DropItemChangeData);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemShowDataComponent.ShowInHUDEntities == dropItemShowDataComponent2.ShowInHUDEntities;
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemShowDataComponent.FollowEntityID.Equals(dropItemShowDataComponent2.FollowEntityID);
		if (!flag)
		{
			return flag;
		}
		return flag && dropItemShowDataComponent.DropItemID.Equals(dropItemShowDataComponent2.DropItemID);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DropItemShowDataComponent dropItemShowDataComponent = ComponentSerializer<DropItemShowDataComponent>.Cast(from);
		DropItemShowDataComponent dropItemShowDataComponent2 = ComponentSerializer<DropItemShowDataComponent>.Cast(to);
		if (dropItemShowDataComponent == null || dropItemShowDataComponent2 == null)
		{
			return;
		}
		dropItemShowDataComponent2.DropItemChangeData = dropItemShowDataComponent.DropItemChangeData;
		dropItemShowDataComponent2.ShowInHUDEntities.Clear();
		foreach (uint showInHUDEntity in dropItemShowDataComponent.ShowInHUDEntities)
		{
			dropItemShowDataComponent2.ShowInHUDEntities.Add(showInHUDEntity);
		}
		dropItemShowDataComponent2.ShowInHUDEntities.Version = dropItemShowDataComponent.ShowInHUDEntities.Version;
		dropItemShowDataComponent2.FollowEntityID = dropItemShowDataComponent.FollowEntityID;
		dropItemShowDataComponent2.DropItemID = dropItemShowDataComponent.DropItemID;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DropItemShowDataComponent dropItemShowDataComponent = ComponentSerializer<DropItemShowDataComponent>.Cast(component);
		if (dropItemShowDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueType(dropItemShowDataComponent.DropItemChangeData);
			stream.AddValueVersionList(dropItemShowDataComponent.ShowInHUDEntities);
			stream.AddUInt(dropItemShowDataComponent.FollowEntityID);
			stream.AddInt(dropItemShowDataComponent.DropItemID);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		DropItemShowDataComponent dropItemShowDataComponent = ComponentSerializer<DropItemShowDataComponent>.Cast(component);
		if (dropItemShowDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		DropItemChangeData dropItemChangeData = stream.ReadValueType<DropItemChangeData>();
		if (!dropItemChangeData.ValueEquals(dropItemShowDataComponent.DropItemChangeData))
		{
			dropItemShowDataComponent.DropItemChangeData = dropItemChangeData;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			dropItemShowDataComponent.OnRep_ShowInHUDEntities.SaveOldValueParam(dropItemShowDataComponent.ShowInHUDEntities);
			stream.ReadValueVersionList(dropItemShowDataComponent.ShowInHUDEntities);
			if (dropItemShowDataComponent.OnRep_ShowInHUDEntities.GetOldValueParam().Version != dropItemShowDataComponent.ShowInHUDEntities.Version)
			{
				dropItemShowDataComponent.OnRep_ShowInHUDEntities.SaveNewValueParam(dropItemShowDataComponent.ShowInHUDEntities);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(dropItemShowDataComponent.OnRep_ShowInHUDEntities);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(dropItemShowDataComponent.ShowInHUDEntities);
		}
		uint num = stream.ReadUInt();
		if (num != dropItemShowDataComponent.FollowEntityID)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || dropItemShowDataComponent.Has_OnRep_FollowEntityID))
			{
				dropItemShowDataComponent.OnRep_FollowEntityID.SaveOldValueParam(dropItemShowDataComponent.FollowEntityID);
				dropItemShowDataComponent.OnRep_FollowEntityID.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(dropItemShowDataComponent.OnRep_FollowEntityID);
			}
			dropItemShowDataComponent.FollowEntityID = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != dropItemShowDataComponent.DropItemID)
		{
			dropItemShowDataComponent.DropItemID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

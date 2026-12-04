#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleDerivativeBindComponentSerializer : ComponentSerializer<RoleDerivativeBindComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 2;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RoleDerivativeBindComponent roleDerivativeBindComponent = ComponentSerializer<RoleDerivativeBindComponent>.Cast(lhs);
		RoleDerivativeBindComponent roleDerivativeBindComponent2 = ComponentSerializer<RoleDerivativeBindComponent>.Cast(rhs);
		if (roleDerivativeBindComponent == null || roleDerivativeBindComponent2 == null)
		{
			return false;
		}
		bool flag = true && roleDerivativeBindComponent.MinionEntityIdList == roleDerivativeBindComponent2.MinionEntityIdList;
		if (!flag)
		{
			return flag;
		}
		return flag && roleDerivativeBindComponent.ObstacleEntityIdList == roleDerivativeBindComponent2.ObstacleEntityIdList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleDerivativeBindComponent roleDerivativeBindComponent = ComponentSerializer<RoleDerivativeBindComponent>.Cast(from);
		RoleDerivativeBindComponent roleDerivativeBindComponent2 = ComponentSerializer<RoleDerivativeBindComponent>.Cast(to);
		if (roleDerivativeBindComponent == null || roleDerivativeBindComponent2 == null)
		{
			return;
		}
		roleDerivativeBindComponent2.MinionEntityIdList.Clear();
		foreach (uint minionEntityId in roleDerivativeBindComponent.MinionEntityIdList)
		{
			roleDerivativeBindComponent2.MinionEntityIdList.Add(minionEntityId);
		}
		roleDerivativeBindComponent2.MinionEntityIdList.Version = roleDerivativeBindComponent.MinionEntityIdList.Version;
		roleDerivativeBindComponent2.ObstacleEntityIdList.Clear();
		foreach (uint obstacleEntityId in roleDerivativeBindComponent.ObstacleEntityIdList)
		{
			roleDerivativeBindComponent2.ObstacleEntityIdList.Add(obstacleEntityId);
		}
		roleDerivativeBindComponent2.ObstacleEntityIdList.Version = roleDerivativeBindComponent.ObstacleEntityIdList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleDerivativeBindComponent roleDerivativeBindComponent = ComponentSerializer<RoleDerivativeBindComponent>.Cast(component);
		if (roleDerivativeBindComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(roleDerivativeBindComponent.MinionEntityIdList);
			stream.AddValueVersionList(roleDerivativeBindComponent.ObstacleEntityIdList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		RoleDerivativeBindComponent roleDerivativeBindComponent = ComponentSerializer<RoleDerivativeBindComponent>.Cast(component);
		if (roleDerivativeBindComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(roleDerivativeBindComponent.MinionEntityIdList);
		}
		else
		{
			stream.ReadValueVersionList(roleDerivativeBindComponent.MinionEntityIdList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleDerivativeBindComponent.ObstacleEntityIdList);
		}
		else
		{
			stream.ReadValueVersionList(roleDerivativeBindComponent.ObstacleEntityIdList);
		}
		stream.EndReadComponent();
		return result;
	}
}

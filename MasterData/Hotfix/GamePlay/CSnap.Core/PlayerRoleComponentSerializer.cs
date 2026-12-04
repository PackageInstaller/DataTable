#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerRoleComponentSerializer : ComponentSerializer<PlayerRoleComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerRoleComponent playerRoleComponent = ComponentSerializer<PlayerRoleComponent>.Cast(lhs);
		PlayerRoleComponent playerRoleComponent2 = ComponentSerializer<PlayerRoleComponent>.Cast(rhs);
		if (playerRoleComponent == null || playerRoleComponent2 == null)
		{
			return false;
		}
		return true && playerRoleComponent.RoleEntityIds == playerRoleComponent2.RoleEntityIds;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerRoleComponent playerRoleComponent = ComponentSerializer<PlayerRoleComponent>.Cast(from);
		PlayerRoleComponent playerRoleComponent2 = ComponentSerializer<PlayerRoleComponent>.Cast(to);
		if (playerRoleComponent == null || playerRoleComponent2 == null)
		{
			return;
		}
		playerRoleComponent2.RoleEntityIds.Clear();
		foreach (uint roleEntityId in playerRoleComponent.RoleEntityIds)
		{
			playerRoleComponent2.RoleEntityIds.Add(roleEntityId);
		}
		playerRoleComponent2.RoleEntityIds.Version = playerRoleComponent.RoleEntityIds.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerRoleComponent playerRoleComponent = ComponentSerializer<PlayerRoleComponent>.Cast(component);
		if (playerRoleComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(playerRoleComponent.RoleEntityIds);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		PlayerRoleComponent playerRoleComponent = ComponentSerializer<PlayerRoleComponent>.Cast(component);
		if (playerRoleComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(playerRoleComponent.RoleEntityIds);
		}
		else
		{
			stream.ReadValueVersionList(playerRoleComponent.RoleEntityIds);
		}
		stream.EndReadComponent();
		return result;
	}
}

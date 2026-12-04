#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerRoleConfigComponentSerializer : ComponentSerializer<PlayerRoleConfigComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 5;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadManagedValueVersionListOnlyForVersion<RoleInfo>(ref version);
		rhs.ReadManagedValueVersionListOnlyForVersion<RoleInfo>(ref version2);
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
		PlayerRoleConfigComponent playerRoleConfigComponent = ComponentSerializer<PlayerRoleConfigComponent>.Cast(lhs);
		PlayerRoleConfigComponent playerRoleConfigComponent2 = ComponentSerializer<PlayerRoleConfigComponent>.Cast(rhs);
		if (playerRoleConfigComponent == null || playerRoleConfigComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerRoleConfigComponent.RoleDatas == playerRoleConfigComponent2.RoleDatas;
		if (!flag)
		{
			return flag;
		}
		return flag && playerRoleConfigComponent.initRoleIndex.Equals(playerRoleConfigComponent2.initRoleIndex);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerRoleConfigComponent playerRoleConfigComponent = ComponentSerializer<PlayerRoleConfigComponent>.Cast(from);
		PlayerRoleConfigComponent playerRoleConfigComponent2 = ComponentSerializer<PlayerRoleConfigComponent>.Cast(to);
		if (playerRoleConfigComponent == null || playerRoleConfigComponent2 == null)
		{
			return;
		}
		playerRoleConfigComponent2.RoleDatas.Clear();
		foreach (RoleInfo roleData in playerRoleConfigComponent.RoleDatas)
		{
			playerRoleConfigComponent2.RoleDatas.Add(roleData);
		}
		playerRoleConfigComponent2.RoleDatas.Version = playerRoleConfigComponent.RoleDatas.Version;
		playerRoleConfigComponent2.initRoleIndex = playerRoleConfigComponent.initRoleIndex;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerRoleConfigComponent playerRoleConfigComponent = ComponentSerializer<PlayerRoleConfigComponent>.Cast(component);
		if (playerRoleConfigComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddManagedVersionList(playerRoleConfigComponent.RoleDatas);
			stream.AddInt(playerRoleConfigComponent.initRoleIndex);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerRoleConfigComponent playerRoleConfigComponent = ComponentSerializer<PlayerRoleConfigComponent>.Cast(component);
		if (playerRoleConfigComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadManagedVersionList(playerRoleConfigComponent.RoleDatas);
		}
		else
		{
			stream.ReadManagedVersionList(playerRoleConfigComponent.RoleDatas);
		}
		int num = stream.ReadInt();
		if (num != playerRoleConfigComponent.initRoleIndex)
		{
			playerRoleConfigComponent.initRoleIndex = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

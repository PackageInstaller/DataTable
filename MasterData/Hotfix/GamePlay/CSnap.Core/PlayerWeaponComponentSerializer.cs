#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerWeaponComponentSerializer : ComponentSerializer<PlayerWeaponComponent>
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
		PlayerWeaponComponent playerWeaponComponent = ComponentSerializer<PlayerWeaponComponent>.Cast(lhs);
		PlayerWeaponComponent playerWeaponComponent2 = ComponentSerializer<PlayerWeaponComponent>.Cast(rhs);
		if (playerWeaponComponent == null || playerWeaponComponent2 == null)
		{
			return false;
		}
		return true && playerWeaponComponent.WeaponEntityIds == playerWeaponComponent2.WeaponEntityIds;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerWeaponComponent playerWeaponComponent = ComponentSerializer<PlayerWeaponComponent>.Cast(from);
		PlayerWeaponComponent playerWeaponComponent2 = ComponentSerializer<PlayerWeaponComponent>.Cast(to);
		if (playerWeaponComponent == null || playerWeaponComponent2 == null)
		{
			return;
		}
		playerWeaponComponent2.WeaponEntityIds.Clear();
		foreach (uint weaponEntityId in playerWeaponComponent.WeaponEntityIds)
		{
			playerWeaponComponent2.WeaponEntityIds.Add(weaponEntityId);
		}
		playerWeaponComponent2.WeaponEntityIds.Version = playerWeaponComponent.WeaponEntityIds.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerWeaponComponent playerWeaponComponent = ComponentSerializer<PlayerWeaponComponent>.Cast(component);
		if (playerWeaponComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(playerWeaponComponent.WeaponEntityIds);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		PlayerWeaponComponent playerWeaponComponent = ComponentSerializer<PlayerWeaponComponent>.Cast(component);
		if (playerWeaponComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(playerWeaponComponent.WeaponEntityIds);
		}
		else
		{
			stream.ReadValueVersionList(playerWeaponComponent.WeaponEntityIds);
		}
		stream.EndReadComponent();
		return result;
	}
}

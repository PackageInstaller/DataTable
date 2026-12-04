#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class WeaponTagComponentSerializer : ComponentSerializer<WeaponTagComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponTagComponent weaponTagComponent = ComponentSerializer<WeaponTagComponent>.Cast(lhs);
		WeaponTagComponent weaponTagComponent2 = ComponentSerializer<WeaponTagComponent>.Cast(rhs);
		if (weaponTagComponent == null || weaponTagComponent2 == null)
		{
			return false;
		}
		return true && weaponTagComponent.WeaponId.Equals(weaponTagComponent2.WeaponId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponTagComponent weaponTagComponent = ComponentSerializer<WeaponTagComponent>.Cast(from);
		WeaponTagComponent weaponTagComponent2 = ComponentSerializer<WeaponTagComponent>.Cast(to);
		if (weaponTagComponent != null && weaponTagComponent2 != null)
		{
			weaponTagComponent2.WeaponId = weaponTagComponent.WeaponId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponTagComponent weaponTagComponent = ComponentSerializer<WeaponTagComponent>.Cast(component);
		if (weaponTagComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(weaponTagComponent.WeaponId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		WeaponTagComponent weaponTagComponent = ComponentSerializer<WeaponTagComponent>.Cast(component);
		if (weaponTagComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != weaponTagComponent.WeaponId)
		{
			weaponTagComponent.WeaponId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

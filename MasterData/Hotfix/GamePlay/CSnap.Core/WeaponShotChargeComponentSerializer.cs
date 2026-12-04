using CustomGamePlay;

namespace CSnap.Core;

public class WeaponShotChargeComponentSerializer : ComponentSerializer<WeaponShotChargeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		if (true)
		{
			return lhs.ReadByte() == rhs.ReadByte();
		}
		return false;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponShotChargeComponent weaponShotChargeComponent = ComponentSerializer<WeaponShotChargeComponent>.Cast(lhs);
		WeaponShotChargeComponent weaponShotChargeComponent2 = ComponentSerializer<WeaponShotChargeComponent>.Cast(rhs);
		if (weaponShotChargeComponent == null || weaponShotChargeComponent2 == null)
		{
			return false;
		}
		return true && weaponShotChargeComponent.IsCancelCharge.Equals(weaponShotChargeComponent2.IsCancelCharge);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponShotChargeComponent weaponShotChargeComponent = ComponentSerializer<WeaponShotChargeComponent>.Cast(from);
		WeaponShotChargeComponent weaponShotChargeComponent2 = ComponentSerializer<WeaponShotChargeComponent>.Cast(to);
		if (weaponShotChargeComponent != null && weaponShotChargeComponent2 != null)
		{
			weaponShotChargeComponent2.IsCancelCharge = weaponShotChargeComponent.IsCancelCharge;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponShotChargeComponent weaponShotChargeComponent = ComponentSerializer<WeaponShotChargeComponent>.Cast(component);
		if (weaponShotChargeComponent != null)
		{
			stream.BeginWriteComponent(1);
			ulong num = 0uL;
			if (weaponShotChargeComponent.IsCancelCharge)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool result = false;
		WeaponShotChargeComponent weaponShotChargeComponent = ComponentSerializer<WeaponShotChargeComponent>.Cast(component);
		if (weaponShotChargeComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		ulong num = stream.ReadByte();
		weaponShotChargeComponent.IsCancelCharge = (num & 1) != 0;
		stream.EndReadComponent();
		return result;
	}
}

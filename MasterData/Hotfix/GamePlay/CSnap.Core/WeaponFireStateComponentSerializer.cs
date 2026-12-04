#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class WeaponFireStateComponentSerializer : ComponentSerializer<WeaponFireStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		AcInt acInt = lhs.ReadInt();
		AcInt acInt2 = rhs.ReadInt();
		flag = flag && acInt.Equals(acInt2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, acInt, acInt2);
			return flag;
		}
		AcInt acInt3 = lhs.ReadInt();
		AcInt acInt4 = rhs.ReadInt();
		flag = flag && acInt3.Equals(acInt4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, acInt3, acInt4);
			return flag;
		}
		FireMode fireMode = (FireMode)lhs.ReadByte();
		FireMode fireMode2 = (FireMode)rhs.ReadByte();
		flag = flag && fireMode.ValueEquals(fireMode2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, fireMode, fireMode2);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponFireStateComponent weaponFireStateComponent = ComponentSerializer<WeaponFireStateComponent>.Cast(lhs);
		WeaponFireStateComponent weaponFireStateComponent2 = ComponentSerializer<WeaponFireStateComponent>.Cast(rhs);
		if (weaponFireStateComponent == null || weaponFireStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && weaponFireStateComponent.m_WillStopFire.Equals(weaponFireStateComponent2.m_WillStopFire);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateComponent.m_FireCounts.Equals(weaponFireStateComponent2.m_FireCounts);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateComponent.m_IsAiming.Equals(weaponFireStateComponent2.m_IsAiming);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateComponent.m_IsSkillDominateWeapon.Equals(weaponFireStateComponent2.m_IsSkillDominateWeapon);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateComponent.m_FireCountPersist.Equals(weaponFireStateComponent2.m_FireCountPersist);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponFireStateComponent.m_PreFireFlag.Equals(weaponFireStateComponent2.m_PreFireFlag);
		if (!flag)
		{
			return flag;
		}
		return flag && weaponFireStateComponent.m_CurrentFireMode.ValueEquals(weaponFireStateComponent2.m_CurrentFireMode);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponFireStateComponent weaponFireStateComponent = ComponentSerializer<WeaponFireStateComponent>.Cast(from);
		WeaponFireStateComponent weaponFireStateComponent2 = ComponentSerializer<WeaponFireStateComponent>.Cast(to);
		if (weaponFireStateComponent != null && weaponFireStateComponent2 != null)
		{
			weaponFireStateComponent2.m_WillStopFire = weaponFireStateComponent.m_WillStopFire;
			weaponFireStateComponent2.m_FireCounts = weaponFireStateComponent.m_FireCounts;
			weaponFireStateComponent2.m_IsAiming = weaponFireStateComponent.m_IsAiming;
			weaponFireStateComponent2.m_IsSkillDominateWeapon = weaponFireStateComponent.m_IsSkillDominateWeapon;
			weaponFireStateComponent2.m_FireCountPersist = weaponFireStateComponent.m_FireCountPersist;
			weaponFireStateComponent2.m_PreFireFlag = weaponFireStateComponent.m_PreFireFlag;
			weaponFireStateComponent2.m_CurrentFireMode = weaponFireStateComponent.m_CurrentFireMode;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponFireStateComponent weaponFireStateComponent = ComponentSerializer<WeaponFireStateComponent>.Cast(component);
		if (weaponFireStateComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(weaponFireStateComponent.m_FireCounts);
			stream.AddInt(weaponFireStateComponent.m_FireCountPersist);
			stream.AddByte((byte)weaponFireStateComponent.m_CurrentFireMode);
			ulong num = 0uL;
			if (weaponFireStateComponent.m_WillStopFire)
			{
				num |= 1;
			}
			if (weaponFireStateComponent.m_IsAiming)
			{
				num |= 2;
			}
			if (weaponFireStateComponent.m_IsSkillDominateWeapon)
			{
				num |= 4;
			}
			if (weaponFireStateComponent.m_PreFireFlag)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		WeaponFireStateComponent weaponFireStateComponent = ComponentSerializer<WeaponFireStateComponent>.Cast(component);
		if (weaponFireStateComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		AcInt acInt = stream.ReadInt();
		if (acInt != weaponFireStateComponent.m_FireCounts)
		{
			weaponFireStateComponent.m_FireCounts = acInt;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		AcInt acInt2 = stream.ReadInt();
		if (acInt2 != weaponFireStateComponent.m_FireCountPersist)
		{
			weaponFireStateComponent.m_FireCountPersist = acInt2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		FireMode fireMode = (FireMode)stream.ReadByte();
		if (fireMode != weaponFireStateComponent.m_CurrentFireMode)
		{
			weaponFireStateComponent.m_CurrentFireMode = fireMode;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num = stream.ReadByte();
		weaponFireStateComponent.m_WillStopFire = (num & 1) != 0;
		weaponFireStateComponent.m_IsAiming = (num & 2) != 0;
		weaponFireStateComponent.m_IsSkillDominateWeapon = (num & 4) != 0;
		weaponFireStateComponent.m_PreFireFlag = (num & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}

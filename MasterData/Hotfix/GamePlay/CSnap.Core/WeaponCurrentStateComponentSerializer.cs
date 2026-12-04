#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class WeaponCurrentStateComponentSerializer : ComponentSerializer<WeaponCurrentStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 24;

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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponCurrentStateComponent weaponCurrentStateComponent = ComponentSerializer<WeaponCurrentStateComponent>.Cast(lhs);
		WeaponCurrentStateComponent weaponCurrentStateComponent2 = ComponentSerializer<WeaponCurrentStateComponent>.Cast(rhs);
		if (weaponCurrentStateComponent == null || weaponCurrentStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && weaponCurrentStateComponent.OwnerEntityID.Equals(weaponCurrentStateComponent2.OwnerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponCurrentStateComponent.OwnerPlayerID.Equals(weaponCurrentStateComponent2.OwnerPlayerID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponCurrentStateComponent.OriginalOwnerPlayerID.Equals(weaponCurrentStateComponent2.OriginalOwnerPlayerID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponCurrentStateComponent.CurrentMainBulletId.Equals(weaponCurrentStateComponent2.CurrentMainBulletId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && weaponCurrentStateComponent.ShotBulletId.Equals(weaponCurrentStateComponent2.ShotBulletId);
		if (!flag)
		{
			return flag;
		}
		return flag && weaponCurrentStateComponent.CurrentMainLaserId.Equals(weaponCurrentStateComponent2.CurrentMainLaserId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponCurrentStateComponent weaponCurrentStateComponent = ComponentSerializer<WeaponCurrentStateComponent>.Cast(from);
		WeaponCurrentStateComponent weaponCurrentStateComponent2 = ComponentSerializer<WeaponCurrentStateComponent>.Cast(to);
		if (weaponCurrentStateComponent != null && weaponCurrentStateComponent2 != null)
		{
			weaponCurrentStateComponent2.OwnerEntityID = weaponCurrentStateComponent.OwnerEntityID;
			weaponCurrentStateComponent2.OwnerPlayerID = weaponCurrentStateComponent.OwnerPlayerID;
			weaponCurrentStateComponent2.OriginalOwnerPlayerID = weaponCurrentStateComponent.OriginalOwnerPlayerID;
			weaponCurrentStateComponent2.CurrentMainBulletId = weaponCurrentStateComponent.CurrentMainBulletId;
			weaponCurrentStateComponent2.ShotBulletId = weaponCurrentStateComponent.ShotBulletId;
			weaponCurrentStateComponent2.CurrentMainLaserId = weaponCurrentStateComponent.CurrentMainLaserId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponCurrentStateComponent weaponCurrentStateComponent = ComponentSerializer<WeaponCurrentStateComponent>.Cast(component);
		if (weaponCurrentStateComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(weaponCurrentStateComponent.OwnerEntityID);
			stream.AddUInt(weaponCurrentStateComponent.OwnerPlayerID);
			stream.AddUInt(weaponCurrentStateComponent.OriginalOwnerPlayerID);
			stream.AddInt(weaponCurrentStateComponent.CurrentMainBulletId);
			stream.AddInt(weaponCurrentStateComponent.ShotBulletId);
			stream.AddInt(weaponCurrentStateComponent.CurrentMainLaserId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		WeaponCurrentStateComponent weaponCurrentStateComponent = ComponentSerializer<WeaponCurrentStateComponent>.Cast(component);
		if (weaponCurrentStateComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != weaponCurrentStateComponent.OwnerEntityID)
		{
			weaponCurrentStateComponent.OwnerEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != weaponCurrentStateComponent.OwnerPlayerID)
		{
			weaponCurrentStateComponent.OwnerPlayerID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != weaponCurrentStateComponent.OriginalOwnerPlayerID)
		{
			weaponCurrentStateComponent.OriginalOwnerPlayerID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != weaponCurrentStateComponent.CurrentMainBulletId)
		{
			weaponCurrentStateComponent.CurrentMainBulletId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != weaponCurrentStateComponent.ShotBulletId)
		{
			weaponCurrentStateComponent.ShotBulletId = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != weaponCurrentStateComponent.CurrentMainLaserId)
		{
			weaponCurrentStateComponent.CurrentMainLaserId = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}

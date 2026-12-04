#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class WeaponFSMComponentSerializer : ComponentSerializer<WeaponFSMComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 2;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		byte b = lhs.ReadByte();
		byte b2 = rhs.ReadByte();
		flag = flag && b.Equals(b2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, b, b2);
			return flag;
		}
		byte b3 = lhs.ReadByte();
		byte b4 = rhs.ReadByte();
		flag = flag && b3.Equals(b4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, b3, b4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		WeaponFSMComponent weaponFSMComponent = ComponentSerializer<WeaponFSMComponent>.Cast(lhs);
		WeaponFSMComponent weaponFSMComponent2 = ComponentSerializer<WeaponFSMComponent>.Cast(rhs);
		if (weaponFSMComponent == null || weaponFSMComponent2 == null)
		{
			return false;
		}
		bool flag = true && weaponFSMComponent.CurrentBaseState.Equals(weaponFSMComponent2.CurrentBaseState);
		if (!flag)
		{
			return flag;
		}
		return flag && weaponFSMComponent.CurrentUpperAdditiveState.Equals(weaponFSMComponent2.CurrentUpperAdditiveState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		WeaponFSMComponent weaponFSMComponent = ComponentSerializer<WeaponFSMComponent>.Cast(from);
		WeaponFSMComponent weaponFSMComponent2 = ComponentSerializer<WeaponFSMComponent>.Cast(to);
		if (weaponFSMComponent != null && weaponFSMComponent2 != null)
		{
			weaponFSMComponent2.CurrentBaseState = weaponFSMComponent.CurrentBaseState;
			weaponFSMComponent2.CurrentUpperAdditiveState = weaponFSMComponent.CurrentUpperAdditiveState;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		WeaponFSMComponent weaponFSMComponent = ComponentSerializer<WeaponFSMComponent>.Cast(component);
		if (weaponFSMComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(weaponFSMComponent.CurrentBaseState);
			stream.AddByte(weaponFSMComponent.CurrentUpperAdditiveState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		WeaponFSMComponent weaponFSMComponent = ComponentSerializer<WeaponFSMComponent>.Cast(component);
		if (weaponFSMComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != weaponFSMComponent.CurrentBaseState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || weaponFSMComponent.Has_OnRep_CurrentBaseState))
			{
				weaponFSMComponent.OnRep_CurrentBaseState.SaveOldValueParam(weaponFSMComponent.CurrentBaseState);
				weaponFSMComponent.OnRep_CurrentBaseState.SaveNewValueParam(b);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(weaponFSMComponent.OnRep_CurrentBaseState);
			}
			weaponFSMComponent.CurrentBaseState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b2 = stream.ReadByte();
		if (b2 != weaponFSMComponent.CurrentUpperAdditiveState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || weaponFSMComponent.Has_OnRep_CurrentUpperAdditiveState))
			{
				weaponFSMComponent.OnRep_CurrentUpperAdditiveState.SaveOldValueParam(weaponFSMComponent.CurrentUpperAdditiveState);
				weaponFSMComponent.OnRep_CurrentUpperAdditiveState.SaveNewValueParam(b2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(weaponFSMComponent.OnRep_CurrentUpperAdditiveState);
			}
			weaponFSMComponent.CurrentUpperAdditiveState = b2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

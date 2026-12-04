#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleAvatarStateComponentSerializer : ComponentSerializer<RoleAvatarStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 10;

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
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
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
		RoleAvatarStateComponent roleAvatarStateComponent = ComponentSerializer<RoleAvatarStateComponent>.Cast(lhs);
		RoleAvatarStateComponent roleAvatarStateComponent2 = ComponentSerializer<RoleAvatarStateComponent>.Cast(rhs);
		if (roleAvatarStateComponent == null || roleAvatarStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && roleAvatarStateComponent.ModelState.Equals(roleAvatarStateComponent2.ModelState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarStateComponent.WeaponModelState.Equals(roleAvatarStateComponent2.WeaponModelState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAvatarStateComponent.visualState.Equals(roleAvatarStateComponent2.visualState);
		if (!flag)
		{
			return flag;
		}
		return flag && roleAvatarStateComponent.extendVisualState.Equals(roleAvatarStateComponent2.extendVisualState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleAvatarStateComponent roleAvatarStateComponent = ComponentSerializer<RoleAvatarStateComponent>.Cast(from);
		RoleAvatarStateComponent roleAvatarStateComponent2 = ComponentSerializer<RoleAvatarStateComponent>.Cast(to);
		if (roleAvatarStateComponent != null && roleAvatarStateComponent2 != null)
		{
			roleAvatarStateComponent2.ModelState = roleAvatarStateComponent.ModelState;
			roleAvatarStateComponent2.WeaponModelState = roleAvatarStateComponent.WeaponModelState;
			roleAvatarStateComponent2.visualState = roleAvatarStateComponent.visualState;
			roleAvatarStateComponent2.extendVisualState = roleAvatarStateComponent.extendVisualState;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleAvatarStateComponent roleAvatarStateComponent = ComponentSerializer<RoleAvatarStateComponent>.Cast(component);
		if (roleAvatarStateComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(roleAvatarStateComponent.ModelState);
			stream.AddByte(roleAvatarStateComponent.WeaponModelState);
			stream.AddInt(roleAvatarStateComponent.visualState);
			stream.AddInt(roleAvatarStateComponent.extendVisualState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		RoleAvatarStateComponent roleAvatarStateComponent = ComponentSerializer<RoleAvatarStateComponent>.Cast(component);
		if (roleAvatarStateComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != roleAvatarStateComponent.ModelState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || roleAvatarStateComponent.Has_OnRep_ModelState))
			{
				roleAvatarStateComponent.OnRep_ModelState.SaveOldValueParam(roleAvatarStateComponent.ModelState);
				roleAvatarStateComponent.OnRep_ModelState.SaveNewValueParam(b);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(roleAvatarStateComponent.OnRep_ModelState);
			}
			roleAvatarStateComponent.ModelState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b2 = stream.ReadByte();
		if (b2 != roleAvatarStateComponent.WeaponModelState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || roleAvatarStateComponent.Has_OnRep_WeaponModelState))
			{
				roleAvatarStateComponent.OnRep_WeaponModelState.SaveOldValueParam(roleAvatarStateComponent.WeaponModelState);
				roleAvatarStateComponent.OnRep_WeaponModelState.SaveNewValueParam(b2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(roleAvatarStateComponent.OnRep_WeaponModelState);
			}
			roleAvatarStateComponent.WeaponModelState = b2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != roleAvatarStateComponent.visualState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || roleAvatarStateComponent.Has_OnRep_visualState))
			{
				roleAvatarStateComponent.OnRep_visualState.SaveOldValueParam(roleAvatarStateComponent.visualState);
				roleAvatarStateComponent.OnRep_visualState.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(roleAvatarStateComponent.OnRep_visualState);
			}
			roleAvatarStateComponent.visualState = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != roleAvatarStateComponent.extendVisualState)
		{
			roleAvatarStateComponent.extendVisualState = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerCurrentWeaponComponentSerializer : ComponentSerializer<PlayerCurrentWeaponComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 20;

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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ComponentSerializer<PlayerCurrentWeaponComponent>.Cast(lhs);
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent2 = ComponentSerializer<PlayerCurrentWeaponComponent>.Cast(rhs);
		if (playerCurrentWeaponComponent == null || playerCurrentWeaponComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerCurrentWeaponComponent.CurrentWeaponEntityId.Equals(playerCurrentWeaponComponent2.CurrentWeaponEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerCurrentWeaponComponent.LastWeaponEntityId.Equals(playerCurrentWeaponComponent2.LastWeaponEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerCurrentWeaponComponent.ChangeFrame.Equals(playerCurrentWeaponComponent2.ChangeFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerCurrentWeaponComponent.ChangeCountAtSameFrame.Equals(playerCurrentWeaponComponent2.ChangeCountAtSameFrame);
		if (!flag)
		{
			return flag;
		}
		return flag && playerCurrentWeaponComponent.ChangeSameFrame.Equals(playerCurrentWeaponComponent2.ChangeSameFrame);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ComponentSerializer<PlayerCurrentWeaponComponent>.Cast(from);
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent2 = ComponentSerializer<PlayerCurrentWeaponComponent>.Cast(to);
		if (playerCurrentWeaponComponent != null && playerCurrentWeaponComponent2 != null)
		{
			playerCurrentWeaponComponent2.CurrentWeaponEntityId = playerCurrentWeaponComponent.CurrentWeaponEntityId;
			playerCurrentWeaponComponent2.LastWeaponEntityId = playerCurrentWeaponComponent.LastWeaponEntityId;
			playerCurrentWeaponComponent2.ChangeFrame = playerCurrentWeaponComponent.ChangeFrame;
			playerCurrentWeaponComponent2.ChangeCountAtSameFrame = playerCurrentWeaponComponent.ChangeCountAtSameFrame;
			playerCurrentWeaponComponent2.ChangeSameFrame = playerCurrentWeaponComponent.ChangeSameFrame;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ComponentSerializer<PlayerCurrentWeaponComponent>.Cast(component);
		if (playerCurrentWeaponComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			stream.AddUInt(playerCurrentWeaponComponent.LastWeaponEntityId);
			stream.AddUInt(playerCurrentWeaponComponent.ChangeFrame);
			stream.AddUInt(playerCurrentWeaponComponent.ChangeCountAtSameFrame);
			stream.AddUInt(playerCurrentWeaponComponent.ChangeSameFrame);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ComponentSerializer<PlayerCurrentWeaponComponent>.Cast(component);
		if (playerCurrentWeaponComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != playerCurrentWeaponComponent.CurrentWeaponEntityId)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || playerCurrentWeaponComponent.Has_OnRep_CurrentWeaponEntityId))
			{
				playerCurrentWeaponComponent.OnRep_CurrentWeaponEntityId.SaveOldValueParam(playerCurrentWeaponComponent.CurrentWeaponEntityId);
				playerCurrentWeaponComponent.OnRep_CurrentWeaponEntityId.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(playerCurrentWeaponComponent.OnRep_CurrentWeaponEntityId);
			}
			playerCurrentWeaponComponent.CurrentWeaponEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerCurrentWeaponComponent.LastWeaponEntityId)
		{
			playerCurrentWeaponComponent.LastWeaponEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != playerCurrentWeaponComponent.ChangeFrame)
		{
			playerCurrentWeaponComponent.ChangeFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != playerCurrentWeaponComponent.ChangeCountAtSameFrame)
		{
			playerCurrentWeaponComponent.ChangeCountAtSameFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != playerCurrentWeaponComponent.ChangeSameFrame)
		{
			playerCurrentWeaponComponent.ChangeSameFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

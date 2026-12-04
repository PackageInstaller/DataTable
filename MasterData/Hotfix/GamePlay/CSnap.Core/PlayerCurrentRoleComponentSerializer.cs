#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerCurrentRoleComponentSerializer : ComponentSerializer<PlayerCurrentRoleComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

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
		PlayerCurrentRoleComponent playerCurrentRoleComponent = ComponentSerializer<PlayerCurrentRoleComponent>.Cast(lhs);
		PlayerCurrentRoleComponent playerCurrentRoleComponent2 = ComponentSerializer<PlayerCurrentRoleComponent>.Cast(rhs);
		if (playerCurrentRoleComponent == null || playerCurrentRoleComponent2 == null)
		{
			return false;
		}
		return true && playerCurrentRoleComponent.CurrentRoleEntityId.Equals(playerCurrentRoleComponent2.CurrentRoleEntityId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerCurrentRoleComponent playerCurrentRoleComponent = ComponentSerializer<PlayerCurrentRoleComponent>.Cast(from);
		PlayerCurrentRoleComponent playerCurrentRoleComponent2 = ComponentSerializer<PlayerCurrentRoleComponent>.Cast(to);
		if (playerCurrentRoleComponent != null && playerCurrentRoleComponent2 != null)
		{
			playerCurrentRoleComponent2.CurrentRoleEntityId = playerCurrentRoleComponent.CurrentRoleEntityId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerCurrentRoleComponent playerCurrentRoleComponent = ComponentSerializer<PlayerCurrentRoleComponent>.Cast(component);
		if (playerCurrentRoleComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(playerCurrentRoleComponent.CurrentRoleEntityId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerCurrentRoleComponent playerCurrentRoleComponent = ComponentSerializer<PlayerCurrentRoleComponent>.Cast(component);
		if (playerCurrentRoleComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != playerCurrentRoleComponent.CurrentRoleEntityId)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || playerCurrentRoleComponent.Has_OnRep_CurrentRoleEntityId))
			{
				playerCurrentRoleComponent.OnRep_CurrentRoleEntityId.SaveOldValueParam(playerCurrentRoleComponent.CurrentRoleEntityId);
				playerCurrentRoleComponent.OnRep_CurrentRoleEntityId.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(playerCurrentRoleComponent.OnRep_CurrentRoleEntityId);
			}
			playerCurrentRoleComponent.CurrentRoleEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

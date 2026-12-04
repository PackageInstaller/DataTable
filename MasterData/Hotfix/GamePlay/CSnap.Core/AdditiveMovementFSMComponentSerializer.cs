#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AdditiveMovementFSMComponentSerializer : ComponentSerializer<AdditiveMovementFSMComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 2;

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
		AdditiveMovementFSMComponent additiveMovementFSMComponent = ComponentSerializer<AdditiveMovementFSMComponent>.Cast(lhs);
		AdditiveMovementFSMComponent additiveMovementFSMComponent2 = ComponentSerializer<AdditiveMovementFSMComponent>.Cast(rhs);
		if (additiveMovementFSMComponent == null || additiveMovementFSMComponent2 == null)
		{
			return false;
		}
		bool flag = true && additiveMovementFSMComponent.subMoveState.Equals(additiveMovementFSMComponent2.subMoveState);
		if (!flag)
		{
			return flag;
		}
		return flag && additiveMovementFSMComponent.CurrentState.Equals(additiveMovementFSMComponent2.CurrentState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AdditiveMovementFSMComponent additiveMovementFSMComponent = ComponentSerializer<AdditiveMovementFSMComponent>.Cast(from);
		AdditiveMovementFSMComponent additiveMovementFSMComponent2 = ComponentSerializer<AdditiveMovementFSMComponent>.Cast(to);
		if (additiveMovementFSMComponent != null && additiveMovementFSMComponent2 != null)
		{
			additiveMovementFSMComponent2.subMoveState = additiveMovementFSMComponent.subMoveState;
			additiveMovementFSMComponent2.CurrentState = additiveMovementFSMComponent.CurrentState;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AdditiveMovementFSMComponent additiveMovementFSMComponent = ComponentSerializer<AdditiveMovementFSMComponent>.Cast(component);
		if (additiveMovementFSMComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(additiveMovementFSMComponent.subMoveState);
			stream.AddByte(additiveMovementFSMComponent.CurrentState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		AdditiveMovementFSMComponent additiveMovementFSMComponent = ComponentSerializer<AdditiveMovementFSMComponent>.Cast(component);
		if (additiveMovementFSMComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != additiveMovementFSMComponent.subMoveState)
		{
			additiveMovementFSMComponent.subMoveState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b2 = stream.ReadByte();
		if (b2 != additiveMovementFSMComponent.CurrentState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || additiveMovementFSMComponent.Has_OnRep_CurrentState))
			{
				additiveMovementFSMComponent.OnRep_CurrentState.SaveOldValueParam(additiveMovementFSMComponent.CurrentState);
				additiveMovementFSMComponent.OnRep_CurrentState.SaveNewValueParam(b2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(additiveMovementFSMComponent.OnRep_CurrentState);
			}
			additiveMovementFSMComponent.CurrentState = b2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

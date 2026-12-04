#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MovementFSMComponentSerializer : ComponentSerializer<MovementFSMComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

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
		byte b5 = lhs.ReadByte();
		byte b6 = rhs.ReadByte();
		flag = flag && b5.Equals(b6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, b5, b6);
			return flag;
		}
		byte b7 = lhs.ReadByte();
		byte b8 = rhs.ReadByte();
		flag = flag && b7.Equals(b8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, b7, b8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MovementFSMComponent movementFSMComponent = ComponentSerializer<MovementFSMComponent>.Cast(lhs);
		MovementFSMComponent movementFSMComponent2 = ComponentSerializer<MovementFSMComponent>.Cast(rhs);
		if (movementFSMComponent == null || movementFSMComponent2 == null)
		{
			return false;
		}
		bool flag = true && movementFSMComponent.subMoveState.Equals(movementFSMComponent2.subMoveState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && movementFSMComponent.airState.Equals(movementFSMComponent2.airState);
		if (!flag)
		{
			return flag;
		}
		flag = flag && movementFSMComponent.lastAirState.Equals(movementFSMComponent2.lastAirState);
		if (!flag)
		{
			return flag;
		}
		return flag && movementFSMComponent.CurrentState.Equals(movementFSMComponent2.CurrentState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MovementFSMComponent movementFSMComponent = ComponentSerializer<MovementFSMComponent>.Cast(from);
		MovementFSMComponent movementFSMComponent2 = ComponentSerializer<MovementFSMComponent>.Cast(to);
		if (movementFSMComponent != null && movementFSMComponent2 != null)
		{
			movementFSMComponent2.subMoveState = movementFSMComponent.subMoveState;
			movementFSMComponent2.airState = movementFSMComponent.airState;
			movementFSMComponent2.lastAirState = movementFSMComponent.lastAirState;
			movementFSMComponent2.CurrentState = movementFSMComponent.CurrentState;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MovementFSMComponent movementFSMComponent = ComponentSerializer<MovementFSMComponent>.Cast(component);
		if (movementFSMComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(movementFSMComponent.subMoveState);
			stream.AddByte(movementFSMComponent.airState);
			stream.AddByte(movementFSMComponent.lastAirState);
			stream.AddByte(movementFSMComponent.CurrentState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		MovementFSMComponent movementFSMComponent = ComponentSerializer<MovementFSMComponent>.Cast(component);
		if (movementFSMComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != movementFSMComponent.subMoveState)
		{
			movementFSMComponent.subMoveState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b2 = stream.ReadByte();
		if (b2 != movementFSMComponent.airState)
		{
			movementFSMComponent.airState = b2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b3 = stream.ReadByte();
		if (b3 != movementFSMComponent.lastAirState)
		{
			movementFSMComponent.lastAirState = b3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b4 = stream.ReadByte();
		if (b4 != movementFSMComponent.CurrentState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || movementFSMComponent.Has_OnRep_CurrentState))
			{
				movementFSMComponent.OnRep_CurrentState.SaveOldValueParam(movementFSMComponent.CurrentState);
				movementFSMComponent.OnRep_CurrentState.SaveNewValueParam(b4);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(movementFSMComponent.OnRep_CurrentState);
			}
			movementFSMComponent.CurrentState = b4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}

using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AdditiveMovementFSMComponent : FSMComponent
{
	[DontSerialize]
	public bool configInit;

	[DontSerialize]
	public bool isInit;

	public byte subMoveState;

	[DontSerialize]
	private Dictionary<byte, IMoveFsmState> _moveFsmStates = new Dictionary<byte, IMoveFsmState>();

	public EAdditiveMoveState MoveState
	{
		get
		{
			return (EAdditiveMoveState)CurrentState;
		}
		set
		{
			if ((uint)CurrentState != (uint)value)
			{
				CurrentState = (byte)value;
			}
		}
	}

	public ESubMoveState SubMoveState
	{
		get
		{
			return (ESubMoveState)subMoveState;
		}
		set
		{
			if ((uint)subMoveState != (uint)value)
			{
				subMoveState = (byte)value;
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		subMoveState = 0;
		isInit = false;
		_moveFsmStates.Clear();
	}

	public bool TryGetActiveMoveFsmState(out IMoveFsmState activeMoveFsmState)
	{
		if (_moveFsmStates.TryGetValue(CustomFSM.ActiveState.name, out activeMoveFsmState))
		{
			return true;
		}
		if (CustomFSM.ActiveState is IMoveFsmState moveFsmState)
		{
			activeMoveFsmState = moveFsmState;
			_moveFsmStates.TryAdd(CustomFSM.ActiveState.name, moveFsmState);
			return true;
		}
		return false;
	}
}

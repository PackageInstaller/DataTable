using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class MovementFSMComponent : FSMComponent
{
	public byte subMoveState;

	[DontSerialize]
	public byte LastMoveState;

	[DontSerialize]
	public byte lastSubMoveState;

	public byte airState;

	public byte lastAirState;

	[DontSerialize]
	public bool openIdleCasual;

	[DontSerialize]
	public float StartFallingHeight;

	[DontSerialize]
	public float LandHeight;

	[DontSerialize]
	public float LandTimer;

	[DontSerialize]
	public float LandTime;

	[DontSerialize]
	public float ContinuousJumpCoolDownTime;

	[DontSerialize]
	public Dictionary<int, ECollisionType> collisionDict = new Dictionary<int, ECollisionType>();

	[DontSerialize]
	private Dictionary<byte, IMoveFsmState> _moveFsmStates = new Dictionary<byte, IMoveFsmState>();

	public EMoveState MoveState
	{
		get
		{
			return (EMoveState)CurrentState;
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

	public EAirState AirState
	{
		get
		{
			return (EAirState)airState;
		}
		set
		{
			if ((uint)airState != (uint)value)
			{
				airState = (byte)value;
			}
		}
	}

	public EAirState LastAirState
	{
		get
		{
			return (EAirState)lastAirState;
		}
		set
		{
			if ((uint)lastAirState != (uint)value)
			{
				lastAirState = (byte)value;
			}
		}
	}

	public override void OnReset()
	{
		airState = 0;
		openIdleCasual = false;
		DebugEntityID = 0u;
		LastMoveState = 0;
		lastAirState = 0;
		subMoveState = 0;
		lastSubMoveState = 0;
		CurrentState = 0;
		LandTimer = 0f;
		LandTime = 0f;
		StartFallingHeight = 0f;
		LandHeight = 0f;
		ContinuousJumpCoolDownTime = 0f;
		CustomFSM = null;
		_moveFsmStates.Clear();
		collisionDict.Clear();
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

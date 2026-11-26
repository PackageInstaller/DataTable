using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

public class RideStateMachine
{
	private RideStateBase m_CurrentState;

	private readonly Dictionary<EMountRideState, RideStateBase> m_States;

	private readonly MountComponent m_Owner;

	public EMountRideState CurrentState => m_CurrentState.StateType;

	public bool IsIdle => CurrentState == EMountRideState.Idle;

	public bool IsRiding => CurrentState == EMountRideState.Riding;

	public bool IsInRideFlow
	{
		get
		{
			if (CurrentState != EMountRideState.WaitingRide)
			{
				return CurrentState == EMountRideState.RideAnim;
			}
			return true;
		}
	}

	public bool IsInLeaveFlow
	{
		get
		{
			if (CurrentState != EMountRideState.WaitingLeave)
			{
				return CurrentState == EMountRideState.LeaveAnim;
			}
			return true;
		}
	}

	public bool IsInAnim
	{
		get
		{
			if (CurrentState != EMountRideState.RideAnim)
			{
				return CurrentState == EMountRideState.LeaveAnim;
			}
			return true;
		}
	}

	public RideStateMachine(MountComponent owner)
	{
		m_Owner = owner;
		m_States = new Dictionary<EMountRideState, RideStateBase>
		{
			{
				EMountRideState.Idle,
				new IdleState()
			},
			{
				EMountRideState.WaitingRide,
				new WaitingRideState()
			},
			{
				EMountRideState.RideAnim,
				new RideAnimState()
			},
			{
				EMountRideState.Riding,
				new RidingState()
			},
			{
				EMountRideState.WaitingLeave,
				new WaitingLeaveState()
			},
			{
				EMountRideState.LeaveAnim,
				new LeaveAnimState()
			}
		};
		m_CurrentState = m_States.get_Item(EMountRideState.Idle);
	}

	public bool CheckCanMount()
	{
		if (!IsIdle)
		{
			return IsRiding;
		}
		return true;
	}

	public bool ChangeState(EMountRideState target)
	{
		if (m_CurrentState.StateType == target)
		{
			return true;
		}
		if (!m_CurrentState.CanTransitionTo(target))
		{
			return false;
		}
		ChangeState(target, isForced: false);
		return true;
	}

	public void ForceChangeState(EMountRideState target)
	{
		if (m_CurrentState.StateType != target)
		{
			ChangeState(target, isForced: true);
		}
	}

	private void ChangeState(EMountRideState target, bool isForced)
	{
		m_CurrentState.OnExit(m_Owner);
		m_CurrentState = m_States.get_Item(target);
		m_CurrentState.OnEnter(m_Owner, isForced);
		m_Owner.mountData.rideState = CurrentState;
	}

	public void Reset()
	{
		ForceChangeState(EMountRideState.Idle);
	}
}

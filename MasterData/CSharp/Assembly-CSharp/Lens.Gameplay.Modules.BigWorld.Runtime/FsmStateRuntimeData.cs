using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.Runtime;

public class FsmStateRuntimeData : IClass
{
	private List<FsmRuntimeTransition> m_runtimeTransitions = new List<FsmRuntimeTransition>(10);

	private Fsm m_fsm { get; set; }

	public List<FsmRuntimeTransition> RuntimeTransitions => m_runtimeTransitions;

	private bool hasAnimatorConditions { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(IFsmState state, Fsm fsm)
	{
		m_fsm = fsm;
		if (state?.config?.transitionIds == null)
		{
			return;
		}
		List<long> transitionIds = state.config.transitionIds;
		hasAnimatorConditions = false;
		foreach (long item in transitionIds)
		{
			if (fsm.transitions.TryGetValue(item, out var value))
			{
				FsmRuntimeTransition fsmRuntimeTransition = FsmRuntimeTransition.New(value, state.blackBoard, item, m_fsm);
				m_runtimeTransitions.Add(fsmRuntimeTransition);
				hasAnimatorConditions |= fsmRuntimeTransition.HasAnimCondition;
			}
		}
	}

	public bool CheckStateConditionsParallelOp(FsmBaseStateData ignoreFsmStateData, bool checkAnimCondition, bool immediate = false)
	{
		for (int i = 0; i < m_runtimeTransitions.Count; i++)
		{
			FsmRuntimeTransition fsmRuntimeTransition = m_runtimeTransitions.get_Item(i);
			long transitionId = fsmRuntimeTransition.TransitionId;
			if (ignoreFsmStateData != null && IsIgnoreTransition(transitionId, ignoreFsmStateData.transitionIds))
			{
				continue;
			}
			bool flag = fsmRuntimeTransition.CanTransitionToDestination(checkAnimCondition);
			if (!flag)
			{
				continue;
			}
			IFsmState state = m_fsm.GetState<IFsmState>(fsmRuntimeTransition.TransitionData.toStateId);
			if (state.stateDataType == StateDataType.StateMachine)
			{
				FsmStateMachineData fsmStateMachineData = state.config as FsmStateMachineData;
				IFsmState state2 = m_fsm.GetState<IFsmState>(fsmStateMachineData.entryStateId);
				flag &= state2.runtimeData.CheckStateConditionsParallelOp(null, checkAnimCondition, immediate);
				if (flag)
				{
					m_fsm.AddTransitionRecordData(transitionId);
					return true;
				}
			}
			if (state.stateDataType == StateDataType.NewExitState)
			{
				FsmStateData fsmStateData = state.config as FsmStateData;
				IFsmState state3 = m_fsm.GetState<IFsmState>(fsmStateData.parentId);
				flag &= state3.runtimeData.CheckStateConditionsParallelOp(null, checkAnimCondition, immediate);
				if (flag)
				{
					m_fsm.AddTransitionRecordData(transitionId);
					return true;
				}
			}
			if (!flag)
			{
				continue;
			}
			bool flag2 = false;
			if (!((!immediate) ? m_fsm.ChangeStateParallel(fsmRuntimeTransition.TransitionData.toStateId) : m_fsm.ChangeState(fsmRuntimeTransition.TransitionData.toStateId)))
			{
				continue;
			}
			m_fsm.AddTransitionRecordData(transitionId);
			for (int j = 0; j < fsmRuntimeTransition.TransitionData.condition.Count; j++)
			{
				FsmConditionData fsmConditionData = fsmRuntimeTransition.TransitionData.condition.get_Item(j);
				if (m_fsm.GetParameterType(fsmConditionData.index) == EAnimatorControllerParameterType.Trigger)
				{
					m_fsm.globalData.UnsetTrigger(fsmConditionData.index);
				}
			}
			return true;
		}
		return false;
	}

	private bool IsIgnoreTransition(long transitionId, List<long> ignoreTransitionIdList)
	{
		foreach (long ignoreTransitionId in ignoreTransitionIdList)
		{
			if (transitionId == ignoreTransitionId)
			{
				return true;
			}
		}
		return false;
	}

	public void OnReset()
	{
		if (m_runtimeTransitions != null)
		{
			for (int i = 0; i < m_runtimeTransitions.Count; i++)
			{
				ClassManager.Free(m_runtimeTransitions.get_Item(i));
			}
			m_runtimeTransitions.Clear();
		}
		m_fsm = null;
	}
}

using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Utility;

public class FsmRuntimeTransition : IClass
{
	internal Fsm m_fsm;

	internal FsmTransitionData m_transitionData;

	internal long m_transitionId;

	internal long m_toStateId;

	private EFsmStateType m_fromStateName;

	private EFsmStateType m_toStateName;

	private List<FsmRuntimeCondition> m_runtimeConditions;

	private int m_conditionsCount;

	private bool m_hasAnimCondition;

	private FsmGlobalData m_globalData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public long TransitionId => m_transitionId;

	public long ToStateId => m_toStateId;

	public FsmTransitionData TransitionData => m_transitionData;

	public bool HasAnimCondition => m_hasAnimCondition;

	public bool MeetTheConditions => AreAllConditionsMet();

	public static FsmRuntimeTransition New(FsmTransitionData transitionData, FsmGlobalData globalData, long transitionId, Fsm fsm)
	{
		FsmRuntimeTransition fsmRuntimeTransition = ClassManager.Get<FsmRuntimeTransition>();
		fsmRuntimeTransition.m_fsm = fsm;
		fsmRuntimeTransition.Initialize(transitionData, globalData, transitionId);
		return fsmRuntimeTransition;
	}

	public void Initialize(FsmTransitionData transitionData, FsmGlobalData globalData, long transitionId)
	{
		m_transitionData = transitionData;
		m_globalData = globalData;
		m_transitionId = transitionId;
		m_toStateId = transitionData.toStateId;
		m_fromStateName = m_fsm.fsmConfig.GetFsmAllStateConfig(transitionData.fromStateId);
		m_toStateName = m_fsm.fsmConfig.GetFsmAllStateConfig(transitionData.toStateId);
		m_conditionsCount = transitionData.condition.Count;
		m_hasAnimCondition = transitionData.animCondition.Count > 0;
		if (m_runtimeConditions == null)
		{
			m_runtimeConditions = new List<FsmRuntimeCondition>(4);
		}
		if (m_runtimeConditions.Capacity < m_conditionsCount)
		{
			m_runtimeConditions.Capacity = m_conditionsCount;
		}
		for (int i = 0; i < m_conditionsCount; i++)
		{
			FsmRuntimeCondition item = FsmRuntimeCondition.New(transitionData.condition.get_Item(i), globalData, m_fromStateName, m_toStateName);
			m_runtimeConditions.Add(item);
		}
	}

	private bool AreAllConditionsMet()
	{
		for (int i = 0; i < m_conditionsCount; i++)
		{
			if (!m_runtimeConditions.get_Item(i).IsMeet())
			{
				return false;
			}
		}
		return true;
	}

	public bool CanTransitionToDestination(bool checkAnimCondition)
	{
		if (checkAnimCondition && m_transitionData.ignoreAnimationEventCheck)
		{
			return false;
		}
		bool flag = AreAllConditionsMet();
		if (checkAnimCondition && m_hasAnimCondition)
		{
			flag &= CheckStateAnimCondition();
		}
		else if (!checkAnimCondition && m_hasAnimCondition)
		{
			flag = false;
		}
		return flag;
	}

	private bool CheckStateAnimCondition()
	{
		bool flag = true;
		for (int i = 0; i < m_transitionData.animCondition.Count; i++)
		{
			if (!flag)
			{
				break;
			}
			FsmAnimConditionData fsmAnimConditionData = m_transitionData.animCondition.get_Item(i);
			flag &= fsmAnimConditionData.name == m_globalData.currentAnimStateName && m_globalData.currentStateNotifyType == fsmAnimConditionData.stateNotifyType;
		}
		return flag;
	}

	public bool ExecuteTransition()
	{
		if (m_fsm.ChangeState(m_toStateId))
		{
			ResetTriggerConditions();
			return true;
		}
		return false;
	}

	private void ResetTriggerConditions()
	{
		for (int i = 0; i < m_conditionsCount; i++)
		{
			FsmRuntimeCondition fsmRuntimeCondition = m_runtimeConditions.get_Item(i);
			if (fsmRuntimeCondition.m_parameterType == Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Trigger)
			{
				m_fsm.globalData.UnsetTrigger(fsmRuntimeCondition.m_parameterIndex);
			}
		}
	}

	public List<FsmRuntimeCondition> GetRuntimeConditions()
	{
		return m_runtimeConditions;
	}

	public string GetConditionStatusDebugInfo()
	{
		string text = $"Transition {m_transitionId} -> {m_toStateId}: ";
		text += $"Overall: {AreAllConditionsMet()}, ";
		text += "Conditions: ";
		for (int i = 0; i < m_conditionsCount; i++)
		{
			FsmRuntimeCondition fsmRuntimeCondition = m_runtimeConditions.get_Item(i);
			text += $"[{i}]{fsmRuntimeCondition.m_parameterIndex}={fsmRuntimeCondition.IsMeet()} ";
		}
		return text;
	}

	public void ForceUpdateConditionResult()
	{
		for (int i = 0; i < m_conditionsCount; i++)
		{
			m_runtimeConditions.get_Item(i).MarkDirty();
		}
	}

	public bool GetHasAnimCondition()
	{
		return m_hasAnimCondition;
	}

	public void OnReset()
	{
		if (m_runtimeConditions != null)
		{
			for (int i = 0; i < m_runtimeConditions.Count; i++)
			{
				ClassManager.Free(m_runtimeConditions.get_Item(i));
			}
			m_runtimeConditions.Clear();
		}
		m_fsm = null;
		m_transitionData = null;
		m_globalData = null;
		m_hasAnimCondition = false;
		m_conditionsCount = 0;
		m_transitionId = 0L;
		m_toStateId = 0L;
	}
}

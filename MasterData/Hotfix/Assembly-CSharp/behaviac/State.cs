using System.Collections.Generic;

namespace behaviac;

public class State : BehaviorNode
{
	public class StateTask : LeafTask
	{
		protected int m_nextStateId = -1;

		public bool IsEndState => ((State)GetNode()).IsEndState;

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		public override int GetNextStateId()
		{
			return m_nextStateId;
		}

		protected override bool onenter(Agent pAgent)
		{
			m_nextStateId = -1;
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			return ((State)GetNode()).Update(pAgent, out m_nextStateId);
		}
	}

	protected bool m_bIsEndState;

	protected IMethod m_method;

	protected List<Transition> m_transitions;

	public bool IsEndState => m_bIsEndState;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Method")
			{
				m_method = AgentMeta.ParseMethod(property_t2.value);
			}
			else if (property_t2.name == "IsEndState")
			{
				m_bIsEndState = property_t2.value == "true";
			}
		}
	}

	public override void Attach(BehaviorNode pAttachment, bool bIsPrecondition, bool bIsEffector, bool bIsTransition)
	{
		if (bIsTransition)
		{
			if (m_transitions == null)
			{
				m_transitions = new List<Transition>();
			}
			Transition item = pAttachment as Transition;
			m_transitions.Add(item);
		}
		else
		{
			base.Attach(pAttachment, bIsPrecondition, bIsEffector, bIsTransition);
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is State))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public EBTStatus Execute(Agent pAgent)
	{
		EBTStatus result = EBTStatus.BT_RUNNING;
		if (m_method != null)
		{
			m_method.Run(pAgent);
		}
		else
		{
			result = update_impl(pAgent, EBTStatus.BT_RUNNING);
		}
		return result;
	}

	protected override BehaviorTask createTask()
	{
		return new StateTask();
	}

	public EBTStatus Update(Agent pAgent, out int nextStateId)
	{
		nextStateId = -1;
		EBTStatus result = Execute(pAgent);
		if (m_bIsEndState)
		{
			result = EBTStatus.BT_SUCCESS;
		}
		else if (UpdateTransitions(pAgent, this, m_transitions, ref nextStateId, result))
		{
			result = EBTStatus.BT_SUCCESS;
		}
		return result;
	}

	public static bool UpdateTransitions(Agent pAgent, BehaviorNode node, List<Transition> transitions, ref int nextStateId, EBTStatus result)
	{
		bool result2 = false;
		if (transitions != null)
		{
			for (int i = 0; i < transitions.Count; i++)
			{
				Transition transition = transitions.get_Item(i);
				if (transition.Evaluate(pAgent, result))
				{
					nextStateId = transition.TargetStateId;
					transition.ApplyEffects(pAgent, Effector.EPhase.E_BOTH);
					result2 = true;
					break;
				}
			}
		}
		return result2;
	}
}

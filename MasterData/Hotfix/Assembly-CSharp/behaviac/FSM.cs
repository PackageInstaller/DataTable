using System;
using System.Collections.Generic;

namespace behaviac;

public class FSM : BehaviorNode
{
	public class FSMTask : CompositeTask
	{
		private int m_currentNodeId = -1;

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

		protected override bool onenter(Agent pAgent)
		{
			FSM fSM = (FSM)m_node;
			m_activeChildIndex = 0;
			m_currentNodeId = fSM.InitialId;
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			m_currentNodeId = -1;
			base.onexit(pAgent, s);
		}

		private EBTStatus UpdateFSM(Agent pAgent, EBTStatus childStatus)
		{
			bool flag = true;
			while (flag)
			{
				int num = -1;
				BehaviorTask childById = GetChildById(m_currentNodeId);
				if (childById != null)
				{
					childById.exec(pAgent);
					if (childById is State.StateTask)
					{
						State.StateTask stateTask = (State.StateTask)childById;
						if (stateTask != null && stateTask.IsEndState)
						{
							return EBTStatus.BT_SUCCESS;
						}
					}
					num = childById.GetNextStateId();
				}
				if (num < 0)
				{
					flag = false;
				}
				else
				{
					m_currentNodeId = num;
				}
			}
			return childStatus;
		}

		protected override EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
		{
			return update(pAgent, childStatus);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			return UpdateFSM(pAgent, childStatus);
		}
	}

	private int m_initialid = -1;

	public int InitialId
	{
		get
		{
			return m_initialid;
		}
		set
		{
			m_initialid = value;
		}
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "initialid")
			{
				m_initialid = Convert.ToInt32(property_t2.value);
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is FSM))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new FSMTask();
	}
}

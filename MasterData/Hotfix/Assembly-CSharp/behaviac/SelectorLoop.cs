using System.Collections.Generic;

namespace behaviac;

public class SelectorLoop : BehaviorNode
{
	public class SelectorLoopTask : CompositeTask
	{
		protected override void addChild(BehaviorTask pBehavior)
		{
			base.addChild(pBehavior);
		}

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
			((SelectorLoopTask)target).m_activeChildIndex = m_activeChildIndex;
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
			CSerializationID attrId = new CSerializationID("activeChild");
			node.setAttr(attrId, m_activeChildIndex);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			m_activeChildIndex = -1;
			return base.onenter(pAgent);
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			base.onexit(pAgent, s);
		}

		protected override EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
		{
			return update(pAgent, childStatus);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			int num = -1;
			switch (childStatus)
			{
			case EBTStatus.BT_SUCCESS:
				return EBTStatus.BT_SUCCESS;
			case EBTStatus.BT_FAILURE:
				num = m_activeChildIndex;
				break;
			}
			int num2 = -1;
			for (int i = num + 1; i < m_children.Count; i++)
			{
				if (((WithPreconditionTask)m_children.get_Item(i)).PreconditionNode.exec(pAgent) == EBTStatus.BT_SUCCESS)
				{
					num2 = i;
					break;
				}
			}
			if (num2 != -1)
			{
				if (m_activeChildIndex != -1)
				{
					bool flag = m_activeChildIndex != num2;
					if (!flag)
					{
						SelectorLoop selectorLoop = (SelectorLoop)GetNode();
						if (selectorLoop != null)
						{
							flag = selectorLoop.m_bResetChildren;
						}
					}
					if (flag)
					{
						((WithPreconditionTask)m_children.get_Item(m_activeChildIndex)).abort(pAgent);
					}
				}
				for (int j = num2; j < m_children.Count; j++)
				{
					WithPreconditionTask withPreconditionTask = (WithPreconditionTask)m_children.get_Item(j);
					if (j > num2 && withPreconditionTask.PreconditionNode.exec(pAgent) != EBTStatus.BT_SUCCESS)
					{
						continue;
					}
					EBTStatus eBTStatus = withPreconditionTask.ActionNode.exec(pAgent);
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						m_activeChildIndex = j;
						withPreconditionTask.m_status = EBTStatus.BT_RUNNING;
					}
					else
					{
						withPreconditionTask.m_status = eBTStatus;
						if (eBTStatus == EBTStatus.BT_FAILURE)
						{
							continue;
						}
					}
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected bool m_bResetChildren;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "ResetChildren")
			{
				m_bResetChildren = property_t2.value == "true";
				break;
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is SelectorLoop))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public override bool IsManagingChildrenAsSubTrees()
	{
		return true;
	}

	protected override BehaviorTask createTask()
	{
		return new SelectorLoopTask();
	}
}

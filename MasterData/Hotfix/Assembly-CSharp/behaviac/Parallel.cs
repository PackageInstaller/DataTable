using System.Collections.Generic;

namespace behaviac;

public class Parallel : BehaviorNode
{
	private class ParallelTask : CompositeTask
	{
		protected override bool onenter(Agent pAgent)
		{
			return true;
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
			return ((Parallel)GetNode()).ParallelUpdate(pAgent, m_children);
		}
	}

	protected FAILURE_POLICY m_failPolicy;

	protected SUCCESS_POLICY m_succeedPolicy;

	protected EXIT_POLICY m_exitPolicy;

	protected CHILDFINISH_POLICY m_childFinishPolicy;

	public Parallel()
	{
		m_failPolicy = FAILURE_POLICY.FAIL_ON_ONE;
		m_succeedPolicy = SUCCESS_POLICY.SUCCEED_ON_ALL;
		m_exitPolicy = EXIT_POLICY.EXIT_NONE;
		m_childFinishPolicy = CHILDFINISH_POLICY.CHILDFINISH_LOOP;
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "FailurePolicy")
			{
				if (property_t2.value == "FAIL_ON_ONE")
				{
					m_failPolicy = FAILURE_POLICY.FAIL_ON_ONE;
				}
				else if (property_t2.value == "FAIL_ON_ALL")
				{
					m_failPolicy = FAILURE_POLICY.FAIL_ON_ALL;
				}
			}
			else if (property_t2.name == "SuccessPolicy")
			{
				if (property_t2.value == "SUCCEED_ON_ONE")
				{
					m_succeedPolicy = SUCCESS_POLICY.SUCCEED_ON_ONE;
				}
				else if (property_t2.value == "SUCCEED_ON_ALL")
				{
					m_succeedPolicy = SUCCESS_POLICY.SUCCEED_ON_ALL;
				}
			}
			else if (property_t2.name == "ExitPolicy")
			{
				if (property_t2.value == "EXIT_NONE")
				{
					m_exitPolicy = EXIT_POLICY.EXIT_NONE;
				}
				else if (property_t2.value == "EXIT_ABORT_RUNNINGSIBLINGS")
				{
					m_exitPolicy = EXIT_POLICY.EXIT_ABORT_RUNNINGSIBLINGS;
				}
			}
			else if (property_t2.name == "ChildFinishPolicy")
			{
				if (property_t2.value == "CHILDFINISH_ONCE")
				{
					m_childFinishPolicy = CHILDFINISH_POLICY.CHILDFINISH_ONCE;
				}
				else if (property_t2.value == "CHILDFINISH_LOOP")
				{
					m_childFinishPolicy = CHILDFINISH_POLICY.CHILDFINISH_LOOP;
				}
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Parallel))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public override bool IsManagingChildrenAsSubTrees()
	{
		return true;
	}

	private void SetPolicy(FAILURE_POLICY failPolicy, SUCCESS_POLICY successPolicy, EXIT_POLICY exitPolicty)
	{
		m_failPolicy = failPolicy;
		m_succeedPolicy = successPolicy;
		m_exitPolicy = exitPolicty;
	}

	protected override BehaviorTask createTask()
	{
		return new ParallelTask();
	}

	public EBTStatus ParallelUpdate(Agent pAgent, List<BehaviorTask> children)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		bool flag5 = true;
		bool flag6 = m_childFinishPolicy == CHILDFINISH_POLICY.CHILDFINISH_LOOP;
		for (int i = 0; i < children.Count; i++)
		{
			BehaviorTask behaviorTask = children.get_Item(i);
			EBTStatus status = behaviorTask.GetStatus();
			if (!flag6)
			{
				switch (status)
				{
				case EBTStatus.BT_INVALID:
				case EBTStatus.BT_RUNNING:
					break;
				case EBTStatus.BT_SUCCESS:
					flag = true;
					flag4 = false;
					continue;
				default:
					flag2 = true;
					flag5 = false;
					continue;
				}
			}
			switch (behaviorTask.exec(pAgent))
			{
			case EBTStatus.BT_FAILURE:
				flag2 = true;
				flag5 = false;
				break;
			case EBTStatus.BT_SUCCESS:
				flag = true;
				flag4 = false;
				break;
			case EBTStatus.BT_RUNNING:
				flag3 = true;
				flag4 = false;
				flag5 = false;
				break;
			}
		}
		EBTStatus eBTStatus = (flag3 ? EBTStatus.BT_RUNNING : EBTStatus.BT_FAILURE);
		if (((m_failPolicy == FAILURE_POLICY.FAIL_ON_ALL) & flag4) || ((m_failPolicy == FAILURE_POLICY.FAIL_ON_ONE) & flag2))
		{
			eBTStatus = EBTStatus.BT_FAILURE;
		}
		else if (((m_succeedPolicy == SUCCESS_POLICY.SUCCEED_ON_ALL) & flag5) || ((m_succeedPolicy == SUCCESS_POLICY.SUCCEED_ON_ONE) & flag))
		{
			eBTStatus = EBTStatus.BT_SUCCESS;
		}
		if (m_exitPolicy == EXIT_POLICY.EXIT_ABORT_RUNNINGSIBLINGS && (eBTStatus == EBTStatus.BT_FAILURE || eBTStatus == EBTStatus.BT_SUCCESS))
		{
			for (int j = 0; j < children.Count; j++)
			{
				BehaviorTask behaviorTask2 = children.get_Item(j);
				if (behaviorTask2.GetStatus() == EBTStatus.BT_RUNNING)
				{
					behaviorTask2.abort(pAgent);
				}
			}
		}
		return eBTStatus;
	}
}

using System.Collections.Generic;

namespace behaviac;

public class Parallel : BehaviorNode
{
	private class ParallelTask : CompositeTask
	{
		protected override bool _0024TZc(Agent p1)
		{
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
		{
			return _0024tZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			return ((Parallel)_0024rD())._0024le(p1, m_children);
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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Parallel))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public override bool _0024jZc()
	{
		return true;
	}

	private void _0024Ke(FAILURE_POLICY p1, SUCCESS_POLICY p2, EXIT_POLICY p3)
	{
		m_failPolicy = p1;
		m_succeedPolicy = p2;
		m_exitPolicy = p3;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new ParallelTask();
	}

	public EBTStatus _0024le(Agent p1, List<BehaviorTask> p2)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		bool flag5 = true;
		bool flag6 = m_childFinishPolicy == CHILDFINISH_POLICY.CHILDFINISH_LOOP;
		for (int i = 0; i < p2.Count; i++)
		{
			BehaviorTask behaviorTask = p2.get_Item(i);
			EBTStatus eBTStatus = behaviorTask._0024qD();
			if (!flag6)
			{
				switch (eBTStatus)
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
			switch (behaviorTask._0024KD(p1))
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
		EBTStatus eBTStatus2 = (flag3 ? EBTStatus.BT_RUNNING : EBTStatus.BT_FAILURE);
		if (((m_failPolicy == FAILURE_POLICY.FAIL_ON_ALL) & flag4) || ((m_failPolicy == FAILURE_POLICY.FAIL_ON_ONE) & flag2))
		{
			eBTStatus2 = EBTStatus.BT_FAILURE;
		}
		else if (((m_succeedPolicy == SUCCESS_POLICY.SUCCEED_ON_ALL) & flag5) || ((m_succeedPolicy == SUCCESS_POLICY.SUCCEED_ON_ONE) & flag))
		{
			eBTStatus2 = EBTStatus.BT_SUCCESS;
		}
		if (m_exitPolicy == EXIT_POLICY.EXIT_ABORT_RUNNINGSIBLINGS && (eBTStatus2 == EBTStatus.BT_FAILURE || eBTStatus2 == EBTStatus.BT_SUCCESS))
		{
			for (int j = 0; j < p2.Count; j++)
			{
				BehaviorTask behaviorTask2 = p2.get_Item(j);
				if (behaviorTask2._0024qD() == EBTStatus.BT_RUNNING)
				{
					behaviorTask2._0024pD(p1);
				}
			}
		}
		return eBTStatus2;
	}
}

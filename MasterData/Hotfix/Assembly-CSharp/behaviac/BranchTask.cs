using System.Collections.Generic;

namespace behaviac;

public abstract class BranchTask : BehaviorTask
{
	private BehaviorTask m_currentTask;

	public override void Clear()
	{
		base.Clear();
		m_currentTask = null;
	}

	protected override bool onenter(Agent pAgent)
	{
		return true;
	}

	protected override void onexit(Agent pAgent, EBTStatus status)
	{
	}

	public override void onreset(Agent pAgent)
	{
	}

	private bool oneventCurrentNode(Agent pAgent, string eventName, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		if (m_currentTask != null)
		{
			m_currentTask.GetStatus();
			bool flag = m_currentTask.onevent(pAgent, eventName, eventParams);
			if (flag && m_currentTask != null)
			{
				BranchTask parent = m_currentTask.GetParent();
				while (parent != null && parent != this)
				{
					flag = parent.onevent(pAgent, eventName, eventParams);
					if (!flag)
					{
						return false;
					}
					parent = parent.GetParent();
				}
			}
			return flag;
		}
		return false;
	}

	public override bool onevent(Agent pAgent, string eventName, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		if (m_node.HasEvents())
		{
			bool flag = true;
			if (m_currentTask != null)
			{
				flag = oneventCurrentNode(pAgent, eventName, eventParams);
			}
			if (flag)
			{
				flag = base.onevent(pAgent, eventName, eventParams);
			}
			return flag;
		}
		return true;
	}

	private EBTStatus execCurrentTask(Agent pAgent, EBTStatus childStatus)
	{
		EBTStatus eBTStatus = m_currentTask.exec(pAgent, childStatus);
		if (eBTStatus != EBTStatus.BT_RUNNING)
		{
			BranchTask parent = m_currentTask.GetParent();
			m_currentTask = null;
			while (parent != null)
			{
				eBTStatus = ((parent != this) ? parent.exec(pAgent, eBTStatus) : parent.update(pAgent, eBTStatus));
				if (eBTStatus == EBTStatus.BT_RUNNING)
				{
					return EBTStatus.BT_RUNNING;
				}
				if (parent == this)
				{
					break;
				}
				parent = parent.GetParent();
			}
		}
		return eBTStatus;
	}

	protected override EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
	{
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		if (m_currentTask != null)
		{
			return execCurrentTask(pAgent, childStatus);
		}
		return update(pAgent, childStatus);
	}

	protected EBTStatus resume_branch(Agent pAgent, EBTStatus status)
	{
		BranchTask branchTask = null;
		branchTask = ((!m_currentTask.GetNode().IsManagingChildrenAsSubTrees()) ? m_currentTask.GetParent() : ((BranchTask)m_currentTask));
		m_currentTask = null;
		return branchTask?.exec(pAgent, status) ?? EBTStatus.BT_INVALID;
	}

	protected abstract void addChild(BehaviorTask pBehavior);

	public override BehaviorTask GetCurrentTask()
	{
		return m_currentTask;
	}

	public override void SetCurrentTask(BehaviorTask task)
	{
		if (task != null)
		{
			if (m_currentTask == null)
			{
				m_currentTask = task;
				task.SetHasManagingParent(bHasManagingParent: true);
			}
		}
		else if (m_status != EBTStatus.BT_RUNNING)
		{
			m_currentTask = task;
		}
	}
}

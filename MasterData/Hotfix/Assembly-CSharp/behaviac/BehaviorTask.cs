using System.Collections.Generic;

namespace behaviac;

public abstract class BehaviorTask
{
	private const int kMaxParentsCount = 512;

	private static BehaviorTask[] ms_parents = new BehaviorTask[512];

	private static NodeHandler_t getRunningNodes_handler_ = getRunningNodes_handler;

	private static NodeHandler_t abort_handler_ = abort_handler;

	private static NodeHandler_t reset_handler_ = reset_handler;

	public EBTStatus m_status;

	protected BehaviorNode m_node;

	protected BranchTask m_parent;

	protected int m_id;

	protected bool m_bHasManagingParent;

	public static void DestroyTask(BehaviorTask task)
	{
	}

	public virtual void Init(BehaviorNode node)
	{
		m_node = node;
		m_id = m_node.GetId();
	}

	public virtual void Clear()
	{
		m_status = EBTStatus.BT_INVALID;
		m_parent = null;
		m_id = -1;
	}

	public virtual void copyto(BehaviorTask target)
	{
		target.m_status = m_status;
	}

	public virtual void save(ISerializableNode node)
	{
	}

	public virtual void load(ISerializableNode node)
	{
	}

	public string GetClassNameString()
	{
		if (m_node != null)
		{
			return m_node.GetClassNameString();
		}
		return "SubBT";
	}

	public int GetId()
	{
		return m_id;
	}

	public virtual int GetNextStateId()
	{
		return -1;
	}

	public virtual BehaviorTask GetCurrentTask()
	{
		return null;
	}

	public EBTStatus exec(Agent pAgent)
	{
		EBTStatus childStatus = EBTStatus.BT_RUNNING;
		return exec(pAgent, childStatus);
	}

	public EBTStatus exec(Agent pAgent, EBTStatus childStatus)
	{
		bool flag = false;
		if (m_status == EBTStatus.BT_RUNNING)
		{
			flag = true;
		}
		else
		{
			m_status = EBTStatus.BT_INVALID;
			flag = onenter_action(pAgent);
		}
		if (flag)
		{
			if (CheckParentUpdatePreconditions(pAgent))
			{
				m_status = update_current(pAgent, childStatus);
			}
			else
			{
				m_status = EBTStatus.BT_FAILURE;
				if (GetCurrentTask() != null)
				{
					update_current(pAgent, EBTStatus.BT_FAILURE);
				}
			}
			if (m_status != EBTStatus.BT_RUNNING)
			{
				onexit_action(pAgent, m_status);
			}
			else
			{
				GetTopManageBranchTask()?.SetCurrentTask(this);
			}
		}
		else
		{
			m_status = EBTStatus.BT_FAILURE;
		}
		return m_status;
	}

	private bool CheckParentUpdatePreconditions(Agent pAgent)
	{
		bool flag = true;
		if (m_bHasManagingParent)
		{
			bool flag2 = false;
			int num = 0;
			BranchTask parent = GetParent();
			ms_parents[num++] = this;
			while (parent != null)
			{
				ms_parents[num++] = parent;
				if (parent.GetCurrentTask() == this)
				{
					flag2 = true;
					break;
				}
				parent = parent.GetParent();
			}
			if (flag2)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					flag = ms_parents[num2].CheckPreconditions(pAgent, bIsAlive: true);
					if (!flag)
					{
						break;
					}
				}
			}
		}
		else
		{
			flag = CheckPreconditions(pAgent, bIsAlive: true);
		}
		return flag;
	}

	private BranchTask GetTopManageBranchTask()
	{
		BranchTask result = null;
		for (BehaviorTask parent = m_parent; parent != null; parent = parent.m_parent)
		{
			if (parent is BehaviorTreeTask)
			{
				result = (BranchTask)parent;
				break;
			}
			if (parent.m_node.IsManagingChildrenAsSubTrees())
			{
				break;
			}
			if (parent is BranchTask)
			{
				result = (BranchTask)parent;
			}
		}
		return result;
	}

	private static bool getRunningNodes_handler(BehaviorTask node, Agent pAgent, object user_data)
	{
		if (node.m_status == EBTStatus.BT_RUNNING)
		{
			((List<BehaviorTask>)user_data).Add(node);
		}
		return true;
	}

	private static bool abort_handler(BehaviorTask node, Agent pAgent, object user_data)
	{
		if (node.m_status == EBTStatus.BT_RUNNING)
		{
			node.onexit_action(pAgent, EBTStatus.BT_FAILURE);
			node.m_status = EBTStatus.BT_FAILURE;
			node.SetCurrentTask(null);
		}
		return true;
	}

	private static bool reset_handler(BehaviorTask node, Agent pAgent, object user_data)
	{
		node.m_status = EBTStatus.BT_INVALID;
		node.onreset(pAgent);
		node.SetCurrentTask(null);
		return true;
	}

	public List<BehaviorTask> GetRunningNodes(bool onlyLeaves = true)
	{
		List<BehaviorTask> list = new List<BehaviorTask>();
		traverse(childFirst: true, getRunningNodes_handler_, null, list);
		if (onlyLeaves && list.Count > 0)
		{
			List<BehaviorTask> list2 = new List<BehaviorTask>();
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) is LeafTask)
				{
					list2.Add(list.get_Item(i));
				}
			}
			return list2;
		}
		return list;
	}

	public void abort(Agent pAgent)
	{
		traverse(childFirst: true, abort_handler_, pAgent, null);
	}

	public void reset(Agent pAgent)
	{
		traverse(childFirst: true, reset_handler_, pAgent, null);
	}

	public EBTStatus GetStatus()
	{
		return m_status;
	}

	public void SetStatus(EBTStatus s)
	{
		m_status = s;
	}

	public BehaviorNode GetNode()
	{
		return m_node;
	}

	public void SetParent(BranchTask parent)
	{
		m_parent = parent;
	}

	public BranchTask GetParent()
	{
		return m_parent;
	}

	public abstract void traverse(bool childFirst, NodeHandler_t handler, Agent pAgent, object user_data);

	public bool CheckEvents(string eventName, Agent pAgent, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		return m_node.CheckEvents(eventName, pAgent, eventParams);
	}

	public virtual void onreset(Agent pAgent)
	{
	}

	public virtual bool onevent(Agent pAgent, string eventName, Dictionary<uint, IInstantiatedVariable> eventParams)
	{
		if (m_status == EBTStatus.BT_RUNNING && m_node.HasEvents() && !CheckEvents(eventName, pAgent, eventParams))
		{
			return false;
		}
		return true;
	}

	protected BehaviorTask()
	{
		m_status = EBTStatus.BT_INVALID;
		m_node = null;
		m_parent = null;
		m_bHasManagingParent = false;
	}

	protected virtual EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
	{
		return update(pAgent, childStatus);
	}

	protected virtual EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		return EBTStatus.BT_SUCCESS;
	}

	protected virtual bool onenter(Agent pAgent)
	{
		return true;
	}

	protected virtual void onexit(Agent pAgent, EBTStatus status)
	{
	}

	public static string GetTickInfo(Agent pAgent, BehaviorTask bt, string action)
	{
		return GetTickInfo(pAgent, bt.GetNode(), action);
	}

	public static string GetTickInfo(Agent pAgent, BehaviorNode n, string action)
	{
		return string.Empty;
	}

	public static string GetParentTreeName(Agent pAgent, BehaviorNode n)
	{
		string result = null;
		if (n is ReferencedBehavior)
		{
			n = n.Parent;
		}
		bool flag = false;
		bool flag2 = false;
		while (n != null)
		{
			flag = n is BehaviorTree;
			flag2 = n is ReferencedBehavior;
			if (flag | flag2)
			{
				break;
			}
			n = n.Parent;
		}
		if (flag)
		{
			result = (n as BehaviorTree).GetName();
		}
		else if (flag2)
		{
			result = (n as ReferencedBehavior).GetReferencedTree(pAgent);
		}
		return result;
	}

	private static string GetActionResultStr(EActionResult actionResult)
	{
		return string.Empty;
	}

	private static void _MY_BREAKPOINT_BREAK_(Agent pAgent, string btMsg, EActionResult actionResult)
	{
	}

	public static void CHECK_BREAKPOINT(Agent pAgent, BehaviorNode b, string action, EActionResult actionResult)
	{
	}

	protected virtual bool CheckPreconditions(Agent pAgent, bool bIsAlive)
	{
		bool result = true;
		if (m_node != null && m_node.PreconditionsCount > 0)
		{
			result = m_node.CheckPreconditions(pAgent, bIsAlive);
		}
		return result;
	}

	public bool onenter_action(Agent pAgent)
	{
		bool flag = CheckPreconditions(pAgent, bIsAlive: false);
		if (flag)
		{
			m_bHasManagingParent = false;
			SetCurrentTask(null);
			flag = onenter(pAgent);
			if (!flag)
			{
				return false;
			}
		}
		return flag;
	}

	public void onexit_action(Agent pAgent, EBTStatus status)
	{
		onexit(pAgent, status);
		if (m_node != null)
		{
			Effector.EPhase phase = Effector.EPhase.E_SUCCESS;
			if (status == EBTStatus.BT_FAILURE)
			{
				phase = Effector.EPhase.E_FAILURE;
			}
			m_node.ApplyEffects(pAgent, phase);
		}
	}

	public void SetHasManagingParent(bool bHasManagingParent)
	{
		m_bHasManagingParent = bHasManagingParent;
	}

	public virtual void SetCurrentTask(BehaviorTask task)
	{
	}
}

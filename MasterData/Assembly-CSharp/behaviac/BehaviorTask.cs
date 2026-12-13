using System.Collections.Generic;

namespace behaviac;

public abstract class BehaviorTask
{
	protected static NodeHandler_t getRunningNodes_handler_ = (BehaviorTask behaviorTask, Agent agent, object obj) =>
	{
		if (behaviorTask.m_status == EBTStatus.BT_RUNNING)
		{
			((List<BehaviorTask>)obj).Add(behaviorTask);
		}
		return true;
	};

	protected static NodeHandler_t end_handler_ = (BehaviorTask behaviorTask, Agent agent, object obj) =>
	{
		if (behaviorTask.m_status == EBTStatus.BT_RUNNING || behaviorTask.m_status == EBTStatus.BT_INVALID)
		{
			EBTStatus eBTStatus = (EBTStatus)obj;
			behaviorTask._0024WD(agent, eBTStatus);
			behaviorTask.m_status = eBTStatus;
			behaviorTask._0024azc(null);
		}
		return true;
	};

	protected static NodeHandler_t abort_handler_ = (BehaviorTask behaviorTask, Agent agent, object obj) =>
	{
		if (behaviorTask.m_status == EBTStatus.BT_RUNNING)
		{
			behaviorTask._0024WD(agent, EBTStatus.BT_FAILURE);
			behaviorTask.m_status = EBTStatus.BT_FAILURE;
			behaviorTask._0024azc(null);
		}
		return true;
	};

	protected static NodeHandler_t reset_handler_ = (BehaviorTask behaviorTask, Agent agent, object obj) =>
	{
		behaviorTask.m_status = EBTStatus.BT_INVALID;
		behaviorTask._0024WYc(agent);
		behaviorTask._0024azc(null);
		return true;
	};

	public EBTStatus m_status;

	protected BehaviorNode m_node;

	protected BranchTask m_parent;

	protected int m_id;

	protected bool m_bHasManagingParent;

	public BehaviorTreeTask RootTask
	{
		get
		{
			BehaviorTask behaviorTask = this;
			while (behaviorTask.m_parent != null)
			{
				behaviorTask = behaviorTask.m_parent;
			}
			return (BehaviorTreeTask)behaviorTask;
		}
	}

	public static void _0024jD(BehaviorTask _1)
	{
	}

	public virtual void _0024SYc(BehaviorNode _1)
	{
		m_node = _1;
		m_id = m_node._0024bD();
	}

	public virtual void _0024tYc()
	{
		m_status = EBTStatus.BT_INVALID;
		m_parent = null;
		m_id = -1;
	}

	public virtual void _0024TYc(BehaviorTask _1)
	{
		_1.m_status = m_status;
	}

	public virtual void _0024uYc(ISerializableNode _1)
	{
	}

	public virtual void _0024UYc(ISerializableNode _1)
	{
	}

	public string _0024JD()
	{
		if (m_node != null)
		{
			return m_node._0024AD();
		}
		return "SubBT";
	}

	public int _0024kD()
	{
		return m_id;
	}

	public virtual int _0024vYc()
	{
		return -1;
	}

	public virtual BehaviorTask _0024VYc()
	{
		return null;
	}

	public EBTStatus _0024KD(Agent _1)
	{
		EBTStatus eBTStatus = EBTStatus.BT_RUNNING;
		return _0024lD(_1, eBTStatus);
	}

	public EBTStatus _0024lD(Agent _1, EBTStatus _1)
	{
		bool flag = false;
		if (m_status == EBTStatus.BT_RUNNING)
		{
			flag = true;
		}
		else
		{
			m_status = EBTStatus.BT_INVALID;
			flag = _0024wD(_1);
		}
		if (flag)
		{
			if (_0024LD(_1))
			{
				m_status = _0024XYc(_1, _1);
			}
			else
			{
				m_status = EBTStatus.BT_FAILURE;
				if (_0024VYc() != null)
				{
					_0024XYc(_1, EBTStatus.BT_FAILURE);
				}
			}
			if (m_status != EBTStatus.BT_RUNNING)
			{
				_0024WD(_1, m_status);
			}
			else
			{
				_0024mD()?._0024azc(this);
			}
		}
		else
		{
			m_status = EBTStatus.BT_FAILURE;
		}
		return m_status;
	}

	private bool _0024LD(Agent _1)
	{
		bool flag = true;
		if (m_bHasManagingParent)
		{
			List<BehaviorTask> list = new List<BehaviorTask>(16);
			bool flag2 = false;
			BranchTask branchTask = _0024sD();
			list.Add(this);
			while (branchTask != null)
			{
				list.Add(branchTask);
				if (branchTask._0024VYc() == this)
				{
					flag2 = true;
					break;
				}
				branchTask = branchTask._0024sD();
			}
			if (flag2)
			{
				for (int num = list.Count - 1; num >= 0; num--)
				{
					flag = list.get_Item(num)._0024ZYc(_1, _1: true);
					if (!flag)
					{
						break;
					}
				}
			}
		}
		else
		{
			flag = _0024ZYc(_1, _1: true);
		}
		return flag;
	}

	private BranchTask _0024mD()
	{
		BranchTask result = null;
		for (BehaviorTask parent = m_parent; parent != null; parent = parent.m_parent)
		{
			if (parent is BehaviorTreeTask)
			{
				result = (BranchTask)parent;
				break;
			}
			if (parent.m_node._0024oYc())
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

	private static bool _0024MD(BehaviorTask _1, Agent _1, object _1)
	{
		if (_1.m_status == EBTStatus.BT_RUNNING)
		{
			((List<BehaviorTask>)_1).Add(_1);
		}
		return true;
	}

	private static bool _0024nD(BehaviorTask _1, Agent _1, object _1)
	{
		if (_1.m_status == EBTStatus.BT_RUNNING || _1.m_status == EBTStatus.BT_INVALID)
		{
			EBTStatus eBTStatus = (EBTStatus)_1;
			_1._0024WD(_1, eBTStatus);
			_1.m_status = eBTStatus;
			_1._0024azc(null);
		}
		return true;
	}

	private static bool _0024ND(BehaviorTask _1, Agent _1, object _1)
	{
		if (_1.m_status == EBTStatus.BT_RUNNING)
		{
			_1._0024WD(_1, EBTStatus.BT_FAILURE);
			_1.m_status = EBTStatus.BT_FAILURE;
			_1._0024azc(null);
		}
		return true;
	}

	private static bool _0024oD(BehaviorTask _1, Agent _1, object _1)
	{
		_1.m_status = EBTStatus.BT_INVALID;
		_1._0024WYc(_1);
		_1._0024azc(null);
		return true;
	}

	public List<BehaviorTask> _0024OD(bool _1 = true)
	{
		List<BehaviorTask> list = new List<BehaviorTask>();
		_0024wYc(_1: true, getRunningNodes_handler_, null, list);
		if (_1 && list.Count > 0)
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

	public void _0024pD(Agent _1)
	{
		_0024wYc(_1: true, abort_handler_, _1, null);
	}

	public void _0024PD(Agent _1)
	{
		_0024wYc(_1: true, reset_handler_, _1, null);
	}

	public EBTStatus _0024qD()
	{
		return m_status;
	}

	public void _0024QD(EBTStatus _1)
	{
		m_status = _1;
	}

	public BehaviorNode _0024rD()
	{
		return m_node;
	}

	public void _0024RD(BranchTask _1)
	{
		m_parent = _1;
	}

	public BranchTask _0024sD()
	{
		return m_parent;
	}

	public abstract void _0024wYc(bool _1, NodeHandler_t _1, Agent _1, object _1);

	public bool _0024SD(string _1, Agent _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		return m_node._0024DD(_1, _1, _1);
	}

	public virtual void _0024WYc(Agent _1)
	{
	}

	public virtual bool _0024xYc(Agent _1, string _1, Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (m_status == EBTStatus.BT_RUNNING && m_node._0024Pd() && !_0024SD(_1, _1, _1))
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

	protected virtual EBTStatus _0024XYc(Agent _1, EBTStatus _1)
	{
		return _0024yYc(_1, _1);
	}

	protected virtual EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		return EBTStatus.BT_SUCCESS;
	}

	protected virtual bool _0024YYc(Agent _1)
	{
		return true;
	}

	protected virtual void _0024zYc(Agent _1, EBTStatus _1)
	{
	}

	public static string _0024tD(Agent _1, BehaviorTask _1, string _1)
	{
		return _0024TD(_1, _1._0024rD(), _1);
	}

	public static string _0024TD(Agent _1, BehaviorNode _1, string _1)
	{
		return string.Empty;
	}

	public static string _0024uD(Agent _1, BehaviorNode _1)
	{
		string result = null;
		if (_1 is ReferencedBehavior)
		{
			_1 = _1.Parent;
		}
		bool flag = false;
		bool flag2 = false;
		while (_1 != null)
		{
			flag = _1 is BehaviorTree;
			flag2 = _1 is ReferencedBehavior;
			if (flag | flag2)
			{
				break;
			}
			_1 = _1.Parent;
		}
		if (flag)
		{
			result = (_1 as BehaviorTree)._0024iD();
		}
		else if (flag2)
		{
			result = (_1 as ReferencedBehavior)._0024Dzc(_1);
		}
		return result;
	}

	private static string _0024UD(EActionResult _1)
	{
		return string.Empty;
	}

	private static void _0024vD(Agent _1, string _1, EActionResult _1)
	{
	}

	public static void _0024VD(Agent _1, BehaviorNode _1, string _1, EActionResult _1)
	{
	}

	protected virtual bool _0024ZYc(Agent _1, bool _1)
	{
		bool result = true;
		if (m_node != null && m_node.PreconditionsCount > 0)
		{
			result = m_node._0024CD(_1, _1);
		}
		return result;
	}

	public bool _0024wD(Agent _1)
	{
		bool flag = _0024ZYc(_1, _1: false);
		if (flag)
		{
			m_bHasManagingParent = false;
			_0024azc(null);
			flag = _0024YYc(_1);
			if (!flag)
			{
				return false;
			}
		}
		return flag;
	}

	public void _0024WD(Agent _1, EBTStatus _1)
	{
		_0024zYc(_1, _1);
		if (m_node != null)
		{
			Effector.EPhase ePhase = Effector.EPhase.E_SUCCESS;
			if (_1 == EBTStatus.BT_FAILURE)
			{
				ePhase = Effector.EPhase.E_FAILURE;
			}
			m_node._0024rYc(_1, ePhase);
		}
	}

	public void _0024xD(bool _1)
	{
		m_bHasManagingParent = _1;
	}

	public virtual void _0024azc(BehaviorTask _1)
	{
	}
}

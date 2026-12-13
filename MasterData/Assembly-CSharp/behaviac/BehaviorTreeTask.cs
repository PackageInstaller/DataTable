using System.Collections.Generic;

namespace behaviac;

public class BehaviorTreeTask : SingeChildTask
{
	private Dictionary<uint, IInstantiatedVariable> _0024bE = new Dictionary<uint, IInstantiatedVariable>();

	private BehaviorTreeTask _0024BE;

	private EBTStatus _0024cE;

	private List<BehaviorTask> _0024CE;

	public Dictionary<uint, IInstantiatedVariable> LocalVars => _0024bE;

	internal void _0024ZD<VariableType>(string _1, VariableType _1)
	{
		uint key = Utils._0024fC(_1);
		if (LocalVars.ContainsKey(key))
		{
			((CVariable<VariableType>)LocalVars.get_Item(key))?._0024CB(null, _1);
		}
	}

	internal void _0024ae(Dictionary<uint, IInstantiatedVariable> _1)
	{
		if (_1 != null)
		{
			Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator = _1.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				LocalVars.set_Item(current, _1.get_Item(current));
			}
		}
	}

	public override void _0024SYc(BehaviorNode _1)
	{
		base._0024SYc(_1);
		if (m_node != null)
		{
			((BehaviorTree)m_node)._0024gD(LocalVars);
		}
	}

	public override void _0024tYc()
	{
		m_root = null;
		if (m_node != null)
		{
			((BehaviorTree)m_node)._0024GD(LocalVars);
		}
		base._0024tYc();
	}

	public void _0024Ae(BehaviorTask _1)
	{
		_0024Azc(_1);
	}

	public void _0024be(BehaviorTreeTask _1)
	{
		_0024TYc(_1);
	}

	public void _0024Be(ISerializableNode _1)
	{
	}

	public void _0024ce(ISerializableNode _1)
	{
		_0024UYc(_1);
	}

	public string _0024Ce()
	{
		return (m_node as BehaviorTree)._0024iD();
	}

	public void _0024de(EBTStatus _1)
	{
		_0024cE = _1;
	}

	public EBTStatus _0024De(Agent _1, EBTStatus _1)
	{
		return _0024YD(_1, _1);
	}

	protected override bool _0024YYc(Agent _1)
	{
		_1.LogJumpTree(_0024Ce());
		return true;
	}

	protected override void _0024zYc(Agent _1, EBTStatus _1)
	{
		_1.ExcutingTreeTask = _0024BE;
		_1.LogReturnTree(_0024Ce());
		base._0024zYc(_1, _1);
	}

	public BehaviorTask _0024ee(int _1)
	{
		if (_0024CE != null && _0024CE.Count > 0)
		{
			for (int i = 0; i < _0024CE.Count; i++)
			{
				BehaviorTask behaviorTask = _0024CE.get_Item(i);
				if (behaviorTask._0024kD() == _1)
				{
					return behaviorTask;
				}
			}
		}
		return null;
	}

	protected override EBTStatus _0024XYc(Agent _1, EBTStatus _1)
	{
		_0024BE = _1.ExcutingTreeTask;
		_1.ExcutingTreeTask = this;
		BehaviorTree behaviorTree = (BehaviorTree)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_RUNNING;
		if (behaviorTree.IsFSM)
		{
			return _0024yYc(_1, _1);
		}
		return base._0024XYc(_1, _1);
	}

	private void _0024Ee(Agent _1, EBTStatus _1)
	{
		_0024wYc(_1: true, BehaviorTask.end_handler_, _1, _1);
	}

	protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		if (_1 != EBTStatus.BT_RUNNING)
		{
			return _1;
		}
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		eBTStatus = base._0024yYc(_1, _1);
		if (eBTStatus == EBTStatus.BT_RUNNING && _0024cE != EBTStatus.BT_INVALID)
		{
			_0024Ee(_1, _0024cE);
			return _0024cE;
		}
		return eBTStatus;
	}
}

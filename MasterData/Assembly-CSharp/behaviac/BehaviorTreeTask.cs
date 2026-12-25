using System.Collections.Generic;

namespace behaviac;

public class BehaviorTreeTask : SingeChildTask
{
	private Dictionary<uint, IInstantiatedVariable> _0024bE = new Dictionary<uint, IInstantiatedVariable>();

	private BehaviorTreeTask _0024BE;

	private EBTStatus _0024cE;

	private List<BehaviorTask> _0024CE;

	public Dictionary<uint, IInstantiatedVariable> LocalVars => _0024bE;

	internal void _0024ZD<VariableType>(string p1, VariableType p2)
	{
		uint key = Utils._0024fC(p1);
		if (LocalVars.ContainsKey(key))
		{
			((CVariable<VariableType>)LocalVars.get_Item(key))?._0024CB(null, p2);
		}
	}

	internal void _0024ae(Dictionary<uint, IInstantiatedVariable> p1)
	{
		if (p1 != null)
		{
			Dictionary<uint, IInstantiatedVariable>.KeyCollection.Enumerator enumerator = p1.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				LocalVars.set_Item(current, p1.get_Item(current));
			}
		}
	}

	public override void _0024NZc(BehaviorNode p1)
	{
		base._0024NZc(p1);
		if (m_node != null)
		{
			((BehaviorTree)m_node)._0024gD(LocalVars);
		}
	}

	public override void _0024oZc()
	{
		m_root = null;
		if (m_node != null)
		{
			((BehaviorTree)m_node)._0024GD(LocalVars);
		}
		base._0024oZc();
	}

	public void _0024Ae(BehaviorTask p1)
	{
		_0024VZc(p1);
	}

	public void _0024be(BehaviorTreeTask p1)
	{
		_0024OZc(p1);
	}

	public void _0024Be(ISerializableNode p1)
	{
	}

	public void _0024ce(ISerializableNode p1)
	{
		_0024PZc(p1);
	}

	public string _0024Ce()
	{
		return (m_node as BehaviorTree)._0024iD();
	}

	public void _0024de(EBTStatus p1)
	{
		_0024cE = p1;
	}

	public EBTStatus _0024De(Agent p1, EBTStatus p2)
	{
		return _0024YD(p1, p2);
	}

	protected override bool _0024TZc(Agent p1)
	{
		p1.LogJumpTree(_0024Ce());
		return true;
	}

	protected override void _0024uZc(Agent p1, EBTStatus p2)
	{
		p1.ExcutingTreeTask = _0024BE;
		p1.LogReturnTree(_0024Ce());
		base._0024uZc(p1, p2);
	}

	public BehaviorTask _0024ee(int p1)
	{
		if (_0024CE != null && _0024CE.Count > 0)
		{
			for (int i = 0; i < _0024CE.Count; i++)
			{
				BehaviorTask behaviorTask = _0024CE.get_Item(i);
				if (behaviorTask._0024kD() == p1)
				{
					return behaviorTask;
				}
			}
		}
		return null;
	}

	protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
	{
		_0024BE = p1.ExcutingTreeTask;
		p1.ExcutingTreeTask = this;
		BehaviorTree behaviorTree = (BehaviorTree)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_RUNNING;
		if (behaviorTree.IsFSM)
		{
			return _0024tZc(p1, p2);
		}
		return base._0024SZc(p1, p2);
	}

	private void _0024Ee(Agent p1, EBTStatus p2)
	{
		_0024rZc(p1: true, BehaviorTask.end_handler_, p1, p2);
	}

	protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
	{
		if (p2 != EBTStatus.BT_RUNNING)
		{
			return p2;
		}
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		eBTStatus = base._0024tZc(p1, p2);
		if (eBTStatus == EBTStatus.BT_RUNNING && _0024cE != EBTStatus.BT_INVALID)
		{
			_0024Ee(p1, _0024cE);
			return _0024cE;
		}
		return eBTStatus;
	}
}

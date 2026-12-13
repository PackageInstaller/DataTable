using System.Collections.Generic;

namespace behaviac;

public class ReferencedBehavior : BehaviorNode
{
	public class ReferencedBehaviorTask : SingeChildTask
	{
		private int _0024HE = -1;

		private BehaviorTreeTask _0024iE;

		protected override bool _0024ZYc(Agent _1, bool _1)
		{
			return base._0024ZYc(_1, _1);
		}

		public override int _0024vYc()
		{
			return _0024HE;
		}

		public override bool _0024xYc(Agent _1, string _1, Dictionary<uint, IInstantiatedVariable> _1)
		{
			if (m_status == EBTStatus.BT_RUNNING && m_node._0024Pd() && !_0024iE._0024xYc(_1, _1, _1))
			{
				return false;
			}
			return true;
		}

		protected override bool _0024YYc(Agent _1)
		{
			if (_0024rD() is ReferencedBehavior referencedBehavior)
			{
				_0024HE = -1;
				string text = referencedBehavior._0024Dzc(_1);
				if (_0024iE == null || text != _0024iE._0024Ce())
				{
					if (_0024iE != null)
					{
						Workspace.Instance._0024WE(_0024iE, _1);
					}
					_0024iE = Workspace.Instance._0024wE(text);
					referencedBehavior._0024Le(_1, _0024iE);
				}
				else if (_0024iE != null)
				{
					_0024iE._0024PD(_1);
				}
				referencedBehavior._0024Le(_1, _0024iE);
				return true;
			}
			return false;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
			base._0024zYc(_1, _1);
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			if (_0024rD() is ReferencedBehavior referencedBehavior)
			{
				EBTStatus eBTStatus = _0024iE._0024KD(_1);
				if (State._0024ve(_1, referencedBehavior, referencedBehavior.m_transitions, ref _0024HE, eBTStatus))
				{
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						_0024iE._0024pD(_1);
					}
					eBTStatus = EBTStatus.BT_SUCCESS;
				}
				return eBTStatus;
			}
			return EBTStatus.BT_INVALID;
		}
	}

	protected List<Transition> m_transitions;

	protected IInstanceMember m_referencedBehaviorPath;

	protected IMethod m_taskMethod;

	private Task _0024hE;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "ReferenceBehavior")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_referencedBehaviorPath = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_referencedBehaviorPath = AgentMeta._0024wB(property_t2.value);
				}
				string text = _0024Dzc(null);
				bool flag = true;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (Config.PreloadBehaviors)
				{
					BehaviorTree behaviorTree = Workspace.Instance._0024vE(text);
					if (behaviorTree != null)
					{
						flag = behaviorTree._0024Pd();
					}
				}
				m_bHasEvents |= flag;
			}
			else if (property_t2.name == "Task")
			{
				m_taskMethod = AgentMeta._0024wB(property_t2.value);
			}
		}
	}

	public override void _0024PYc(BehaviorNode _1, bool _1, bool _1, bool _1)
	{
		if (_1)
		{
			if (m_transitions == null)
			{
				m_transitions = new List<Transition>();
			}
			Transition item = _1 as Transition;
			m_transitions.Add(item);
		}
		else
		{
			base._0024PYc(_1, _1, _1, _1);
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is ReferencedBehavior))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new ReferencedBehaviorTask();
	}

	public virtual string _0024Dzc(Agent _1)
	{
		if (m_referencedBehaviorPath != null)
		{
			return ((CInstanceMember<string>)m_referencedBehaviorPath)._0024Tyc(_1);
		}
		return string.Empty;
	}

	public void _0024Le(Agent _1, BehaviorTreeTask _1)
	{
		if (m_taskMethod != null)
		{
			m_taskMethod._0024BYc(_1, _1);
		}
	}

	public Task _0024me(Agent _1)
	{
		if (_0024hE == null)
		{
			string text = _0024Dzc(_1);
			BehaviorTree behaviorTree = Workspace.Instance._0024vE(text);
			if (behaviorTree != null && behaviorTree._0024Qd() == 1)
			{
				BehaviorNode behaviorNode = behaviorTree._0024rd(0);
				_0024hE = behaviorNode as Task;
			}
		}
		return _0024hE;
	}
}

using System.Collections.Generic;

namespace behaviac;

public class ReferencedBehavior : BehaviorNode
{
	public class ReferencedBehaviorTask : SingeChildTask
	{
		private int _0024HE = -1;

		private BehaviorTreeTask _0024iE;

		protected override bool _0024UZc(Agent p1, bool p2)
		{
			return base._0024UZc(p1, p2);
		}

		public override int _0024qZc()
		{
			return _0024HE;
		}

		public override bool _0024sZc(Agent p1, string p2, Dictionary<uint, IInstantiatedVariable> p3)
		{
			if (m_status == EBTStatus.BT_RUNNING && m_node._0024Pd() && !_0024iE._0024sZc(p1, p2, p3))
			{
				return false;
			}
			return true;
		}

		protected override bool _0024TZc(Agent p1)
		{
			if (_0024rD() is ReferencedBehavior referencedBehavior)
			{
				_0024HE = -1;
				string text = referencedBehavior._0024YZc(p1);
				if (_0024iE == null || text != _0024iE._0024Ce())
				{
					if (_0024iE != null)
					{
						Workspace.Instance._0024WE(_0024iE, p1);
					}
					_0024iE = Workspace.Instance._0024wE(text);
					referencedBehavior._0024Le(p1, _0024iE);
				}
				else if (_0024iE != null)
				{
					_0024iE._0024PD(p1);
				}
				referencedBehavior._0024Le(p1, _0024iE);
				return true;
			}
			return false;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			if (_0024rD() is ReferencedBehavior referencedBehavior)
			{
				EBTStatus eBTStatus = _0024iE._0024KD(p1);
				if (State._0024ve(p1, referencedBehavior, referencedBehavior.m_transitions, ref _0024HE, eBTStatus))
				{
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						_0024iE._0024pD(p1);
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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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
				string text = _0024YZc(null);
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

	public override void _0024KZc(BehaviorNode p1, bool p2, bool p3, bool p4)
	{
		if (p4)
		{
			if (m_transitions == null)
			{
				m_transitions = new List<Transition>();
			}
			Transition item = p1 as Transition;
			m_transitions.Add(item);
		}
		else
		{
			base._0024KZc(p1, p2, p3, p4);
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is ReferencedBehavior))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new ReferencedBehaviorTask();
	}

	public virtual string _0024YZc(Agent p1)
	{
		if (m_referencedBehaviorPath != null)
		{
			return ((CInstanceMember<string>)m_referencedBehaviorPath)._0024Ozc(p1);
		}
		return string.Empty;
	}

	public void _0024Le(Agent p1, BehaviorTreeTask p2)
	{
		if (m_taskMethod != null)
		{
			m_taskMethod._0024Wzc(p1, p2);
		}
	}

	public Task _0024me(Agent p1)
	{
		if (_0024hE == null)
		{
			string p2 = _0024YZc(p1);
			BehaviorTree behaviorTree = Workspace.Instance._0024vE(p2);
			if (behaviorTree != null && behaviorTree._0024Qd() == 1)
			{
				BehaviorNode behaviorNode = behaviorTree._0024rd(0);
				_0024hE = behaviorNode as Task;
			}
		}
		return _0024hE;
	}
}

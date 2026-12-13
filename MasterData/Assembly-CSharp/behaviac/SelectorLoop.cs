using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class SelectorLoop : BehaviorNode
{
	public class SelectorLoopTask : CompositeTask
	{
		protected override void _0024Azc(BehaviorTask _1)
		{
			base._0024Azc(_1);
		}

		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
			((SelectorLoopTask)_1).m_activeChildIndex = m_activeChildIndex;
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
			CSerializationID cSerializationID = new CSerializationID("activeChild");
			_1._0024gYc(cSerializationID, m_activeChildIndex);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			m_activeChildIndex = -1;
			return base._0024YYc(_1);
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
			base._0024zYc(_1, _1);
		}

		protected override EBTStatus _0024XYc(Agent _1, EBTStatus _1)
		{
			return _0024yYc(_1, _1);
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			int num = -1;
			switch (_1)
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
				if (((_0024a._0024B)m_children.get_Item(i)).PreconditionNode._0024KD(_1) == EBTStatus.BT_SUCCESS)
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
						SelectorLoop selectorLoop = (SelectorLoop)_0024rD();
						if (selectorLoop != null)
						{
							flag = selectorLoop.m_bResetChildren;
						}
					}
					if (flag)
					{
						((_0024a._0024B)m_children.get_Item(m_activeChildIndex))._0024pD(_1);
					}
				}
				for (int j = num2; j < m_children.Count; j++)
				{
					_0024a._0024B obj = (_0024a._0024B)m_children.get_Item(j);
					if (j > num2 && obj.PreconditionNode._0024KD(_1) != EBTStatus.BT_SUCCESS)
					{
						continue;
					}
					EBTStatus eBTStatus = obj.ActionNode._0024KD(_1);
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						m_activeChildIndex = j;
						obj.m_status = EBTStatus.BT_RUNNING;
					}
					else
					{
						obj.m_status = eBTStatus;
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

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "ResetChildren")
			{
				m_bResetChildren = property_t2.value == "true";
				break;
			}
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is SelectorLoop))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public override bool _0024oYc()
	{
		return true;
	}

	protected override BehaviorTask _0024MYc()
	{
		return new SelectorLoopTask();
	}
}

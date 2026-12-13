using System.Collections.Generic;

namespace behaviac;

public class IfElse : BehaviorNode
{
	private class IfElseTask : CompositeTask
	{
		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		protected override bool _0024CUc(Agent _1)
		{
			m_activeChildIndex = -1;
			if (m_children.Count == 3)
			{
				return true;
			}
			return false;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
			base._0024dUc(_1, _1);
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			if (_1 == EBTStatus.BT_SUCCESS || _1 == EBTStatus.BT_FAILURE)
			{
				eBTStatus = _1;
			}
			if (m_activeChildIndex == -1)
			{
				BehaviorTask behaviorTask = m_children.get_Item(0);
				if (eBTStatus == EBTStatus.BT_INVALID)
				{
					eBTStatus = behaviorTask._0024KD(_1);
				}
				switch (eBTStatus)
				{
				case EBTStatus.BT_SUCCESS:
					m_activeChildIndex = 1;
					break;
				case EBTStatus.BT_FAILURE:
					m_activeChildIndex = 2;
					break;
				}
				if (m_activeChildIndex != -1)
				{
					return m_children.get_Item(m_activeChildIndex)._0024KD(_1);
				}
				return EBTStatus.BT_RUNNING;
			}
			return _1;
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is IfElse))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new IfElseTask();
	}
}

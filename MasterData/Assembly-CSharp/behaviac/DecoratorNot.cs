using System.Collections.Generic;

namespace behaviac;

public class DecoratorNot : DecoratorNode
{
	private class DecoratorNotTask : DecoratorTask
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

		protected override EBTStatus _0024fUc(EBTStatus _1)
		{
			return _1 switch
			{
				EBTStatus.BT_FAILURE => EBTStatus.BT_SUCCESS, 
				EBTStatus.BT_SUCCESS => EBTStatus.BT_FAILURE, 
				_ => _1, 
			};
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorNot))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	public override bool _0024Puc(Agent _1)
	{
		return !m_children.get_Item(0)._0024Puc(_1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new DecoratorNotTask();
	}
}

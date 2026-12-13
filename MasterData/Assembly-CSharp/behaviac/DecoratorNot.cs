using System.Collections.Generic;

namespace behaviac;

public class DecoratorNot : DecoratorNode
{
	private class DecoratorNotTask : DecoratorTask
	{
		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override EBTStatus _0024bzc(EBTStatus _1)
		{
			return _1 switch
			{
				EBTStatus.BT_FAILURE => EBTStatus.BT_SUCCESS, 
				EBTStatus.BT_SUCCESS => EBTStatus.BT_FAILURE, 
				_ => _1, 
			};
		}
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorNot))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public override bool _0024LYc(Agent _1)
	{
		return !m_children.get_Item(0)._0024LYc(_1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new DecoratorNotTask();
	}
}

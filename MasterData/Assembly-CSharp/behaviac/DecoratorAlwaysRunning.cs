using System.Collections.Generic;

namespace behaviac;

public class DecoratorAlwaysRunning : DecoratorNode
{
	private class DecoratorAlwaysRunningTask : DecoratorTask
	{
		protected override void _0024Azc(BehaviorTask _1)
		{
			base._0024Azc(_1);
		}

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
			return EBTStatus.BT_RUNNING;
		}
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorAlwaysRunning))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new DecoratorAlwaysRunningTask();
	}
}

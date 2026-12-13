using System.Collections.Generic;

namespace behaviac;

public class DecoratorAlwaysRunning : DecoratorNode
{
	private class DecoratorAlwaysRunningTask : DecoratorTask
	{
		protected override void _0024EUc(BehaviorTask _1)
		{
			base._0024EUc(_1);
		}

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
			return EBTStatus.BT_RUNNING;
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorAlwaysRunning))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new DecoratorAlwaysRunningTask();
	}
}

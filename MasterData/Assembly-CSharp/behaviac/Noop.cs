using System.Collections.Generic;

namespace behaviac;

public class Noop : BehaviorNode
{
	private class NoopTask : LeafTask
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
			return true;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Noop))
		{
			return false;
		}
		return true;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new NoopTask();
	}
}

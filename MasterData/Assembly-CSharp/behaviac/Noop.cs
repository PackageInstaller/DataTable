using System.Collections.Generic;

namespace behaviac;

public class Noop : BehaviorNode
{
	private class NoopTask : LeafTask
	{
		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Noop))
		{
			return false;
		}
		return true;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new NoopTask();
	}
}

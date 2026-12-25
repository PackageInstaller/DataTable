using System.Collections.Generic;

namespace behaviac;

public class DecoratorNot : DecoratorNode
{
	private class DecoratorNotTask : DecoratorTask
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

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			return p1 switch
			{
				EBTStatus.BT_FAILURE => EBTStatus.BT_SUCCESS, 
				EBTStatus.BT_SUCCESS => EBTStatus.BT_FAILURE, 
				_ => p1, 
			};
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is DecoratorNot))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public override bool _0024GZc(Agent p1)
	{
		return !m_children.get_Item(0)._0024GZc(p1);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorNotTask();
	}
}

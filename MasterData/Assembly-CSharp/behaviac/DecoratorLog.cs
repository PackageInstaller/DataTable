using System.Collections.Generic;

namespace behaviac;

public class DecoratorLog : DecoratorNode
{
	private class DecoratorLogTask : DecoratorTask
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
			_ = (DecoratorLog)_0024rD();
			return _1;
		}
	}

	protected string m_message;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Log")
			{
				m_message = property_t2.value;
			}
		}
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorLog))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new DecoratorLogTask();
	}
}

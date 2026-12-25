using behaviac;

namespace _0024a;

internal class _0024b : SingeChildTask
{
	private bool _0024fE;

	public _0024b()
	{
		_0024fE = false;
	}

	public override void _0024OZc(BehaviorTask p1)
	{
		base._0024OZc(p1);
		((_0024b)p1)._0024fE = _0024fE;
	}

	public override void _0024pZc(ISerializableNode p1)
	{
		base._0024pZc(p1);
		CSerializationID p2 = new CSerializationID("triggered");
		p1._0024bZc(p2, _0024fE);
	}

	protected override bool _0024TZc(Agent p1)
	{
		_0024fE = false;
		return true;
	}

	protected override void _0024uZc(Agent p1, EBTStatus p2)
	{
		base._0024uZc(p1, p2);
	}

	protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
	{
		if (p2 != EBTStatus.BT_RUNNING)
		{
			return p2;
		}
		if (!_0024fE)
		{
			WaitforSignal waitforSignal = m_node as WaitforSignal;
			_0024fE = waitforSignal._0024ie(p1);
		}
		if (_0024fE)
		{
			if (m_root == null)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return base._0024tZc(p1, p2);
		}
		return EBTStatus.BT_RUNNING;
	}
}
internal class _0024B : Sequence.SequenceTask
{
	public BehaviorTask PreconditionNode => m_children.get_Item(0);

	public BehaviorTask ActionNode => m_children.get_Item(1);

	protected override void _0024VZc(BehaviorTask p1)
	{
		base._0024VZc(p1);
	}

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
		_0024sD();
		return true;
	}

	protected override void _0024uZc(Agent p1, EBTStatus p2)
	{
		_0024sD();
	}

	protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
	{
		return _0024tZc(p1, p2);
	}

	protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
	{
		_0024sD();
		return EBTStatus.BT_RUNNING;
	}
}

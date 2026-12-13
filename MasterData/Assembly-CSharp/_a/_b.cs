using behaviac;

namespace _0024a;

internal class _0024b : SingeChildTask
{
	private bool _0024fE;

	public _0024b()
	{
		_0024fE = false;
	}

	public override void _0024TYc(BehaviorTask _1)
	{
		base._0024TYc(_1);
		((_0024b)_1)._0024fE = _0024fE;
	}

	public override void _0024uYc(ISerializableNode _1)
	{
		base._0024uYc(_1);
		CSerializationID cSerializationID = new CSerializationID("triggered");
		_1._0024gYc(cSerializationID, _0024fE);
	}

	protected override bool _0024YYc(Agent _1)
	{
		_0024fE = false;
		return true;
	}

	protected override void _0024zYc(Agent _1, EBTStatus _1)
	{
		base._0024zYc(_1, _1);
	}

	protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		if (_1 != EBTStatus.BT_RUNNING)
		{
			return _1;
		}
		if (!_0024fE)
		{
			WaitforSignal waitforSignal = m_node as WaitforSignal;
			_0024fE = waitforSignal._0024ie(_1);
		}
		if (_0024fE)
		{
			if (m_root == null)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return base._0024yYc(_1, _1);
		}
		return EBTStatus.BT_RUNNING;
	}
}
internal class _0024B : Sequence.SequenceTask
{
	public BehaviorTask PreconditionNode => m_children.get_Item(0);

	public BehaviorTask ActionNode => m_children.get_Item(1);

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

	protected override bool _0024YYc(Agent _1)
	{
		_0024sD();
		return true;
	}

	protected override void _0024zYc(Agent _1, EBTStatus _1)
	{
		_0024sD();
	}

	protected override EBTStatus _0024XYc(Agent _1, EBTStatus _1)
	{
		return _0024yYc(_1, _1);
	}

	protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		_0024sD();
		return EBTStatus.BT_RUNNING;
	}
}

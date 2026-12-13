using behaviac;

namespace _0024a;

internal class _0024c : Sequence.SequenceTask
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

	protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		for (int i = 0; i < m_children.Count; i++)
		{
			EBTStatus eBTStatus = m_children.get_Item(i)._0024KD(_1);
			if (eBTStatus == EBTStatus.BT_FAILURE)
			{
				return eBTStatus;
			}
		}
		return EBTStatus.BT_SUCCESS;
	}
}
internal class _0024C : LeafTask
{
	protected override bool _0024YYc(Agent _1)
	{
		return true;
	}

	protected override void _0024zYc(Agent _1, EBTStatus _1)
	{
	}

	protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
	{
		return EBTStatus.BT_SUCCESS;
	}
}

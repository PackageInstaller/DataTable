using behaviac;

namespace _0024a;

internal class _0024c : Sequence.SequenceTask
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

	protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
	{
		for (int i = 0; i < m_children.Count; i++)
		{
			EBTStatus eBTStatus = m_children.get_Item(i)._0024KD(p1);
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

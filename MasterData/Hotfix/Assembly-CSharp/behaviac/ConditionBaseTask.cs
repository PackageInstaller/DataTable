namespace behaviac;

internal class ConditionBaseTask : LeafTask
{
	protected override bool onenter(Agent pAgent)
	{
		return true;
	}

	protected override void onexit(Agent pAgent, EBTStatus s)
	{
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		return EBTStatus.BT_SUCCESS;
	}
}

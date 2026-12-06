namespace behaviac;

public class LeafTask : BehaviorTask
{
	public override void traverse(bool childFirst, NodeHandler_t handler, Agent pAgent, object user_data)
	{
		handler(this, pAgent, user_data);
	}

	protected LeafTask()
	{
	}
}

namespace behaviac;

public class AttachmentTask : BehaviorTask
{
	protected AttachmentTask()
	{
	}

	public override void traverse(bool childFirst, NodeHandler_t handler, Agent pAgent, object user_data)
	{
		handler(this, pAgent, user_data);
	}
}

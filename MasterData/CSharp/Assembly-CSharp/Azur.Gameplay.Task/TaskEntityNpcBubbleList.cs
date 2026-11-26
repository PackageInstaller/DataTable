namespace Azur.Gameplay.Task;

public class TaskEntityNpcBubbleList : TaskEntityBase
{
	private TaskNpcBubbleListData m_Data => GetContentData<TaskNpcBubbleListData>();

	public override void Execute()
	{
		base.Execute();
		StepOver();
		Complate();
	}
}

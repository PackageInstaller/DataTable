namespace Azur.Gameplay.Task;

public class TaskEntityNpcBubble : TaskEntityBase
{
	private TaskNpcBubbleData m_Data => GetContentData<TaskNpcBubbleData>();

	public override void Execute()
	{
		base.Execute();
		StepOver();
		Complate();
	}
}

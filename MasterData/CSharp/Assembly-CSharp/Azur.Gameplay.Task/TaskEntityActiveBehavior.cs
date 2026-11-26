namespace Azur.Gameplay.Task;

public class TaskEntityActiveBehavior : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		TaskHelper.SendActiveBehavior();
		StepOver();
		Complate();
	}
}

namespace Azur.Gameplay.Task;

public class TaskEntityPlaying : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		StepOver();
	}
}

using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/Idle")]
[TaskIcon("{SkinColor}IdleIcon.png")]
[TaskDescription("永远Running")]
public class Idle : Havior
{
	public override ETaskResult Execute(ETaskResult result)
	{
		return ETaskResult.Running;
	}
}

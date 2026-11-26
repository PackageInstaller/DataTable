using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/Success")]
public class Success : Havior
{
	public override ETaskResult Execute(ETaskResult result)
	{
		return ETaskResult.Successed;
	}
}

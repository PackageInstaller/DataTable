using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/Failure")]
public class Failure : Havior
{
	public override ETaskResult Execute(ETaskResult result)
	{
		return ETaskResult.Failed;
	}
}

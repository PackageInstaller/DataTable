using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "Decorator/Inverter")]
[TaskIcon("{SkinColor}InverterIcon.png")]
[TaskDescription("对子节点的运行结果取反。")]
public class Inverter : DecoratorTask
{
	public override ETaskResult Execute(ETaskResult result)
	{
		return result switch
		{
			ETaskResult.Running => ETaskResult.Running, 
			ETaskResult.Successed => ETaskResult.Failed, 
			_ => ETaskResult.Successed, 
		};
	}
}

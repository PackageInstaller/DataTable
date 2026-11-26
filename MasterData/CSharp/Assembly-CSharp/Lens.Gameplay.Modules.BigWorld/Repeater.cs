using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "Decorator/Repeater")]
[TaskIcon("{SkinColor}RepeaterIcon.png")]
[TaskDescription("子节点返回成功后继续执行多次（0为无限）后返回成功。勾选'失败时结束'时，若子节点失败，立刻结束并且返回成功。")]
public class Repeater : DecoratorTask
{
	[TaskProperty("重复次数")]
	public int repeatCount;

	[TaskProperty("失败时结束")]
	public bool repeatUntilFailure;

	private int executedCount;

	public override void Parse(MyDictionary<string, MyFloat> data)
	{
		repeatCount = data["repeatCount"].ToInt();
		repeatUntilFailure = data["repeatUntilFailure"] > 0;
	}

	public override void OnEnter()
	{
		executedCount = 0;
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		if (result == ETaskResult.Failed && repeatUntilFailure)
		{
			return ETaskResult.Successed;
		}
		if (result == ETaskResult.Successed)
		{
			executedCount++;
		}
		if (repeatCount == 0 || executedCount < repeatCount)
		{
			return ETaskResult.Running;
		}
		return ETaskResult.Successed;
	}
}

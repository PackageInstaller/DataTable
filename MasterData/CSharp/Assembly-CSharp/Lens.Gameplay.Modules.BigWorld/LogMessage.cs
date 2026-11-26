using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/Log")]
public class LogMessage : Havior
{
	[TaskProperty("内容")]
	public string message;

	[TaskProperty("logError")]
	public bool logError;

	public override void Parse(MyDictionary<string, MyFloat> data)
	{
		base.Parse(data);
		logError = data["logError"] > 0;
	}

	public override void ParseString(MyDictionary<string, string> data)
	{
		base.ParseString(data);
		message = data["message"];
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		return ETaskResult.Successed;
	}
}

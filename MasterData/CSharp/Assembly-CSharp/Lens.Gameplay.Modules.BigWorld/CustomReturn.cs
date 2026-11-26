using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Leaf, "Action/CustomReturn")]
[TaskDescription("自定义返回数据，主要用于Debug调试。战斗中点击应用参数修改可以立刻应用于该节点的下一次运行。")]
public class CustomReturn : Havior
{
	public enum ReturnType
	{
		Success,
		Failed,
		Running
	}

	[TaskProperty("返回类型")]
	public ReturnType returnType;

	public override void Parse(MyDictionary<string, MyFloat> data)
	{
		base.Parse(data);
		returnType = (ReturnType)data["returnType"].ToInt();
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		return returnType switch
		{
			ReturnType.Failed => ETaskResult.Failed, 
			ReturnType.Success => ETaskResult.Successed, 
			ReturnType.Running => ETaskResult.Running, 
			_ => ETaskResult.Failed, 
		};
	}
}

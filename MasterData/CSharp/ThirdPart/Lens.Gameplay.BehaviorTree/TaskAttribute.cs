using System;

namespace Lens.Gameplay.BehaviorTree;

public class TaskAttribute : Attribute
{
	public ETaskType taskType { get; set; }

	public string name { get; set; }

	public TaskAttribute(ETaskType taskType, string name)
	{
		this.taskType = taskType;
		this.name = name;
	}
}

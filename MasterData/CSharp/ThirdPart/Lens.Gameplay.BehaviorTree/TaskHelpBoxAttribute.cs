using System;

namespace Lens.Gameplay.BehaviorTree;

[AttributeUsage(AttributeTargets.Field)]
public class TaskHelpBoxAttribute : Attribute
{
	public string msg { get; set; }

	public TaskHelpBoxAttribute(string _msg)
	{
		msg = _msg;
	}
}

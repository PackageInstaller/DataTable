using System;

namespace Lens.Gameplay.BehaviorTree;

[AttributeUsage(AttributeTargets.Field)]
public class TaskPropertyTooltip : Attribute
{
	public string info { get; set; }

	public TaskPropertyTooltip(string info)
	{
		this.info = info;
	}
}

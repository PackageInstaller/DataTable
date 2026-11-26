using System;

namespace Lens.Gameplay.BehaviorTree;

[AttributeUsage(AttributeTargets.Field)]
public class TaskPropertyAttribute : Attribute
{
	public string m_name;

	public TaskPropertyAttribute(string name)
	{
		m_name = name;
	}
}

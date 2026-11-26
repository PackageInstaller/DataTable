using System;

namespace Lens.Gameplay.BehaviorTree;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class TaskDescriptionAttribute : Attribute
{
	public readonly string m_description;

	public string Description => m_description;

	public TaskDescriptionAttribute(string description)
	{
		m_description = description;
	}
}

using System;

namespace Lens.Gameplay.Tools;

[AttributeUsage(AttributeTargets.Class)]
public class TableNameAttribute : Attribute
{
	public string name;

	public TableNameAttribute(string name)
	{
		this.name = name;
	}
}

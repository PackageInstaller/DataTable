using System;

namespace Azur.Gameplay;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class CSPageAttribute : Attribute
{
	public string name;

	public CSPageAttribute(string name)
	{
		this.name = name;
	}
}

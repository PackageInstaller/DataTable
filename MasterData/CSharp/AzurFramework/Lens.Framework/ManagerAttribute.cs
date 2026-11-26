using System;
using System.Runtime.CompilerServices;

namespace Lens.Framework;

[AttributeUsage(AttributeTargets.Property)]
public class ManagerAttribute : Attribute
{
	public string GameObjName { get; private set; }

	public int Order { get; private set; }

	public ManagerAttribute([CallerLineNumber] int order = 0)
	{
		Order = order;
	}

	public ManagerAttribute(string gameObjName, [CallerLineNumber] int order = 0)
	{
		GameObjName = gameObjName;
		Order = order;
	}
}

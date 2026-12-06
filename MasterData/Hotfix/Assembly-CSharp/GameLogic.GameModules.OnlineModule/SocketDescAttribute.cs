using System;

namespace GameLogic.GameModules.OnlineModule;

[AttributeUsage(AttributeTargets.Field)]
public class SocketDescAttribute : Attribute
{
	public string Name { get; set; }

	public SocketDescAttribute(string name)
	{
		Name = name;
	}
}

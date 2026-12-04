using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class PassiveEventAttribute : Attribute
{
	public CommandID CommandID;

	public int argCount;

	public PassiveEventAttribute(CommandID commandID)
	{
		CommandID = commandID;
	}
}

using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Field)]
public class CustomAliasAttribute : Attribute
{
	public string Alias;

	public CustomAliasAttribute(string alias)
	{
		Alias = alias;
	}
}

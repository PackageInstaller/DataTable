using System;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ConfigPrefixAttribute : Attribute
{
	public readonly string Prefix;

	public ConfigPrefixAttribute(string prefix)
	{
		Prefix = prefix;
	}
}

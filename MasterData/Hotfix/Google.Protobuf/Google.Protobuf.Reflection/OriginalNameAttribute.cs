using System;

namespace Google.Protobuf.Reflection;

[AttributeUsage(/*Could not decode attribute arguments.*/)]
public class OriginalNameAttribute : Attribute
{
	public string Name { get; set; }

	public bool PreferredAlias { get; set; }

	public OriginalNameAttribute(string name)
	{
		Name = ProtoPreconditions.CheckNotNull(name, "name");
		PreferredAlias = true;
	}
}

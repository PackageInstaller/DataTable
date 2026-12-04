using System;

namespace Alux.Runtime;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class AluxLabelAttribute : Attribute
{
	public string Label { get; private set; }

	public AluxLabelAttribute(string label)
	{
		Label = label;
	}
}

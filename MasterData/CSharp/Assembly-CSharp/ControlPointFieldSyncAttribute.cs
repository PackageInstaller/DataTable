using System;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ControlPointFieldSyncAttribute : Attribute
{
	public readonly string CpField;

	public readonly string LineField;

	public ControlPointFieldSyncAttribute(string cpField, string lineField)
	{
		CpField = cpField;
		LineField = lineField;
	}
}

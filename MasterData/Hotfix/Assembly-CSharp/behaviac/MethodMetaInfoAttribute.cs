using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public class MethodMetaInfoAttribute : TypeMetaInfoAttribute
{
	public MethodMetaInfoAttribute(string displayName, string description)
		: base(displayName, description)
	{
	}

	public MethodMetaInfoAttribute()
	{
	}
}

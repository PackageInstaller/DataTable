using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public class MethodMetaInfoAttribute : TypeMetaInfoAttribute
{
	public MethodMetaInfoAttribute(string p1, string p2)
		: base(p1, p2)
	{
	}

	public MethodMetaInfoAttribute()
	{
	}
}

using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public class MethodMetaInfoAttribute : TypeMetaInfoAttribute
{
	public MethodMetaInfoAttribute(string _1, string _1)
		: base(_1, _1)
	{
	}

	public MethodMetaInfoAttribute()
	{
	}
}

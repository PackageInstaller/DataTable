using System;
using System.Reflection;

namespace Google.Protobuf.Compatibility;

internal static class PropertyInfoExtensions : Object
{
	internal static MethodInfo GetGetMethod(this PropertyInfo target)
	{
		MethodInfo getMethod = target.GetMethod;
		if (!(getMethod != (MethodInfo)null) || !((MethodBase)getMethod).IsPublic)
		{
			return null;
		}
		return getMethod;
	}

	internal static MethodInfo GetSetMethod(this PropertyInfo target)
	{
		MethodInfo setMethod = target.SetMethod;
		if (!(setMethod != (MethodInfo)null) || !((MethodBase)setMethod).IsPublic)
		{
			return null;
		}
		return setMethod;
	}
}

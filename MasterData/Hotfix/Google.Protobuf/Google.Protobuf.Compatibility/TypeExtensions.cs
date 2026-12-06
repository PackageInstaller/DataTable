using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Google.Protobuf.Compatibility;

internal static class TypeExtensions : Object
{
	internal static bool IsAssignableFrom(this Type target, Type c)
	{
		return IntrospectionExtensions.GetTypeInfo(target).IsAssignableFrom(IntrospectionExtensions.GetTypeInfo(c));
	}

	[UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The BaseType of the target will have all properties because of the annotation.")]
	internal static PropertyInfo GetProperty([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties)] this Type target, string name)
	{
		while (target != (Type)null)
		{
			TypeInfo typeInfo = IntrospectionExtensions.GetTypeInfo(target);
			PropertyInfo declaredProperty = typeInfo.GetDeclaredProperty(name);
			if (declaredProperty != (PropertyInfo)null && ((declaredProperty.CanRead && ((MethodBase)declaredProperty.GetMethod).IsPublic) || (declaredProperty.CanWrite && ((MethodBase)declaredProperty.SetMethod).IsPublic)))
			{
				return declaredProperty;
			}
			target = ((Type)typeInfo).BaseType;
		}
		return null;
	}

	[UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The BaseType of the target will have all properties because of the annotation.")]
	internal static MethodInfo GetMethod([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods | DynamicallyAccessedMemberTypes.NonPublicMethods)] this Type target, string name)
	{
		while (target != (Type)null)
		{
			TypeInfo typeInfo = IntrospectionExtensions.GetTypeInfo(target);
			MethodInfo declaredMethod = typeInfo.GetDeclaredMethod(name);
			if (declaredMethod != (MethodInfo)null && ((MethodBase)declaredMethod).IsPublic)
			{
				return declaredMethod;
			}
			target = ((Type)typeInfo).BaseType;
		}
		return null;
	}
}

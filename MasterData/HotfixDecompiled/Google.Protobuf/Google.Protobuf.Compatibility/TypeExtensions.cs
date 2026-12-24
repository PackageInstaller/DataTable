namespace Google.Protobuf.Compatibility
{
	internal static class TypeExtensions
	{
		internal static bool IsAssignableFrom(this System.Type target, System.Type c)
		{
			return target.GetTypeInfo().IsAssignableFrom(c.GetTypeInfo());
		}

		internal static PropertyInfo GetProperty(this System.Type target, string name)
		{
			while (target != null)
			{
				TypeInfo typeInfo = target.GetTypeInfo();
				PropertyInfo declaredProperty = typeInfo.GetDeclaredProperty(name);
				if (declaredProperty != null && ((declaredProperty.CanRead && declaredProperty.GetMethod.IsPublic) || (declaredProperty.CanWrite && declaredProperty.SetMethod.IsPublic)))
				{
					return declaredProperty;
				}
				target = typeInfo.BaseType;
			}
			return null;
		}

		internal static MethodInfo GetMethod(this System.Type target, string name)
		{
			while (target != null)
			{
				TypeInfo typeInfo = target.GetTypeInfo();
				MethodInfo declaredMethod = typeInfo.GetDeclaredMethod(name);
				if (declaredMethod != null && declaredMethod.IsPublic)
				{
					return declaredMethod;
				}
				target = typeInfo.BaseType;
			}
			return null;
		}
	}
}

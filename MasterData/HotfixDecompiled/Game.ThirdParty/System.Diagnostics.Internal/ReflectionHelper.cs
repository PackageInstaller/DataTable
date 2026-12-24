namespace System.Diagnostics.Internal
{
	internal static class ReflectionHelper
	{
		private static PropertyInfo? tranformerNamesLazyPropertyInfo;

		public static bool IsValueTuple(this Type type)
		{
			if (type.Namespace == "System")
			{
				return type.Name.Contains("ValueTuple`");
			}
			return false;
		}

		public static bool IsTupleElementNameAttribue(this Attribute attribute)
		{
			Type type = attribute.GetType();
			if (type.Namespace == "System.Runtime.CompilerServices")
			{
				return type.Name == "TupleElementNamesAttribute";
			}
			return false;
		}

		public static IList<string>? GetTransformerNames(this Attribute attribute)
		{
			return GetTransformNamesPropertyInfo(attribute.GetType())?.GetValue(attribute) as IList<string>;
		}

		private static PropertyInfo? GetTransformNamesPropertyInfo(Type attributeType)
		{
			return LazyInitializer.EnsureInitialized(ref tranformerNamesLazyPropertyInfo, () => attributeType.GetProperty("TransformNames", BindingFlags.Instance | BindingFlags.Public));
		}
	}
}

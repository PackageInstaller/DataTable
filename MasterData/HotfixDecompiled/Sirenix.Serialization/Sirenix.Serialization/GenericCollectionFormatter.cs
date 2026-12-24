namespace Sirenix.Serialization
{
	public static class GenericCollectionFormatter
	{
		public static bool CanFormat(Type type, out Type elementType)
		{
			if (type == null)
			{
				throw new ArgumentNullException();
			}
			if (type.IsAbstract || type.IsGenericTypeDefinition || type.IsInterface || type.GetConstructor(Type.EmptyTypes) == null || !Sirenix.Serialization.Utilities.TypeExtensions.ImplementsOpenGenericInterface(type, typeof(ICollection<>)))
			{
				elementType = null;
				return false;
			}
			elementType = Sirenix.Serialization.Utilities.TypeExtensions.GetArgumentsOfInheritedOpenGenericInterface(type, typeof(ICollection<>))[0];
			return true;
		}
	}
}

namespace RuntimeInspectorNamespace
{
	public struct ExposedExtensionMethodHolder(Type extendedType, MethodInfo method, RuntimeInspectorButtonAttribute properties)
	{
		public readonly Type extendedType = extendedType;

		public readonly MethodInfo method = method;

		public readonly RuntimeInspectorButtonAttribute properties = properties;
	}
}

namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyConfigurationAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <Configuration>k__BackingField;

		public AssemblyConfigurationAttribute(string configuration)
		{
			<Configuration>k__BackingField = configuration;
		}
	}
}

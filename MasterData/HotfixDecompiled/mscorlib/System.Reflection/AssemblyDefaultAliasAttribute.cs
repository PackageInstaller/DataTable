namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyDefaultAliasAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <DefaultAlias>k__BackingField;

		public AssemblyDefaultAliasAttribute(string defaultAlias)
		{
			<DefaultAlias>k__BackingField = defaultAlias;
		}
	}
}

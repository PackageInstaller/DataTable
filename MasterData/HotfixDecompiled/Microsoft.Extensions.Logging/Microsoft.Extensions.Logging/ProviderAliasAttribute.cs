namespace Microsoft.Extensions.Logging
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class ProviderAliasAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <Alias>k__BackingField;

		public ProviderAliasAttribute(string alias)
		{
			<Alias>k__BackingField = alias;
		}
	}
}

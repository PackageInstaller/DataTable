namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	public sealed class NotNullIfNotNullAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <ParameterName>k__BackingField;

		public NotNullIfNotNullAttribute(string parameterName)
		{
			<ParameterName>k__BackingField = parameterName;
		}
	}
}

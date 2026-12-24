namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	internal sealed class NotNullWhenAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly bool <ReturnValue>k__BackingField;

		public NotNullWhenAttribute(bool returnValue)
		{
			<ReturnValue>k__BackingField = returnValue;
		}
	}
}

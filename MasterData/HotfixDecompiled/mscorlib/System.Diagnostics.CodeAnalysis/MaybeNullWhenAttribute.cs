namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	public sealed class MaybeNullWhenAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly bool <ReturnValue>k__BackingField;

		public MaybeNullWhenAttribute(bool returnValue)
		{
			<ReturnValue>k__BackingField = returnValue;
		}
	}
}

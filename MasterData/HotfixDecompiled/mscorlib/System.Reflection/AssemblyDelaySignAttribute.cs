namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyDelaySignAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly bool <DelaySign>k__BackingField;

		public AssemblyDelaySignAttribute(bool delaySign)
		{
			<DelaySign>k__BackingField = delaySign;
		}
	}
}

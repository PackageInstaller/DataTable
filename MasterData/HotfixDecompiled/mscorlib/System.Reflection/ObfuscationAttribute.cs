namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
	public sealed class ObfuscationAttribute : Attribute
	{
		[CompilerGenerated]
		private bool <StripAfterObfuscation>k__BackingField = true;

		[CompilerGenerated]
		private bool <ApplyToMembers>k__BackingField = true;

		[CompilerGenerated]
		private string <Feature>k__BackingField = "all";

		public bool Exclude { set; } = true;
	}
}

namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyDescriptionAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <Description>k__BackingField;

		public AssemblyDescriptionAttribute(string description)
		{
			<Description>k__BackingField = description;
		}
	}
}

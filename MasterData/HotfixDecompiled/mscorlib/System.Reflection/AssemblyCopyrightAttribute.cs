namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyCopyrightAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <Copyright>k__BackingField;

		public AssemblyCopyrightAttribute(string copyright)
		{
			<Copyright>k__BackingField = copyright;
		}
	}
}

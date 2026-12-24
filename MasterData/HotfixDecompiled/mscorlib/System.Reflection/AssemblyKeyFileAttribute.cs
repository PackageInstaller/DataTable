namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyKeyFileAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <KeyFile>k__BackingField;

		public AssemblyKeyFileAttribute(string keyFile)
		{
			<KeyFile>k__BackingField = keyFile;
		}
	}
}

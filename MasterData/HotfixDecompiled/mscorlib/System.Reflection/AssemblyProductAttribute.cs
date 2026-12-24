namespace System.Reflection
{
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyProductAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string <Product>k__BackingField;

		public AssemblyProductAttribute(string product)
		{
			<Product>k__BackingField = product;
		}
	}
}

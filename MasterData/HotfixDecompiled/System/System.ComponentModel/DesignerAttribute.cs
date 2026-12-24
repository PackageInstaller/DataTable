namespace System.ComponentModel
{
	[Conditional("FALSE")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = true)]
	public sealed class DesignerAttribute : Attribute
	{
		private readonly string designerTypeName;

		private readonly string designerBaseTypeName;

		public string DesignerBaseTypeName => designerBaseTypeName;

		public string DesignerTypeName => designerTypeName;
	}
}

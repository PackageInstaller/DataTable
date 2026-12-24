namespace HybridCLR.Runtime
{
	public class MethodInjectAttribute : Attribute
	{
		public MethodInjectMode Mode { get; }

		public MethodInjectAttribute(MethodInjectMode mode)
		{
			Mode = mode;
		}
	}
}

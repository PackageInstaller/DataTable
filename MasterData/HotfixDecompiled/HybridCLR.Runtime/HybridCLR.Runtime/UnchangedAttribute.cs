namespace HybridCLR.Runtime
{
	[AttributeUsage(AttributeTargets.Method)]
	public class UnchangedAttribute : Attribute
	{
		public bool Unchanged { get; }

		public UnchangedAttribute(bool unchanged = true)
		{
			Unchanged = unchanged;
		}
	}
}

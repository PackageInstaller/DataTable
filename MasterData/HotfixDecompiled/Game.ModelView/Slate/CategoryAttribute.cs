namespace Slate
{
	[AttributeUsage(AttributeTargets.Class)]
	public class CategoryAttribute : Attribute
	{
		public readonly string category;

		public CategoryAttribute(string category)
		{
			this.category = category;
		}
	}
}

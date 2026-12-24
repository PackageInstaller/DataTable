namespace Slate
{
	[AttributeUsage(AttributeTargets.Class)]
	public class MenuOrderAttribute : Attribute
	{
		public readonly int order;

		public MenuOrderAttribute(int order = 0)
		{
			this.order = order;
		}
	}
}

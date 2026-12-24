namespace Slate
{
	[AttributeUsage(AttributeTargets.Class)]
	public class DescriptionAttribute : Attribute
	{
		public readonly string description;

		public DescriptionAttribute(string description)
		{
			this.description = description;
		}
	}
}
